using System.Globalization;
using MovieHouse.Core.Encoding;
using MovieHouse.Core.Media;

namespace MovieHouse.Media.FFmpeg;

/// <summary>Turns an <see cref="EncodePlan"/> into ffmpeg command lines: one per pass (two for target-size plans).</summary>
public static class FfmpegArguments
{
    /// <param name="plan">What to do.</param>
    /// <param name="source">The probed input, for its HDR transfer function.</param>
    /// <param name="outputPath">Where ffmpeg writes: Movie House's temporary <c>.moviehouse-partial</c> name, renamed when done.</param>
    /// <param name="passLogPrefix">Two-pass statistics file prefix (in a temporary folder).</param>
    /// <param name="nullDevice">Where the first pass's output goes: <c>NUL</c> on Windows.</param>
    public static IReadOnlyList<IReadOnlyList<string>> Build(EncodePlan plan, MediaInfo source, string outputPath, string passLogPrefix, string nullDevice = "NUL")
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(source);
        if (string.Equals(Path.GetFullPath(outputPath), Path.GetFullPath(plan.InputPath), StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("ffmpeg must never write to the original file.", nameof(outputPath));
        }

        if (!plan.IsTwoPass)
        {
            return [Single(plan, source, outputPath, pass: null, passLogPrefix)];
        }

        var first = new List<string>(Head(plan));
        first.AddRange(["-map", $"0:{plan.Video!.StreamIndex}"]);
        first.AddRange(Video(plan.Video, source, pass: 1, passLogPrefix));
        first.AddRange(["-an", "-sn", "-f", "null", nullDevice]);
        return [first, Single(plan, source, outputPath, pass: 2, passLogPrefix)];
    }

    private static List<string> Single(EncodePlan plan, MediaInfo source, string outputPath, int? pass, string passLogPrefix)
    {
        var args = Head(plan);

        if (plan.Video is { } video)
        {
            args.AddRange(["-map", $"0:{video.StreamIndex}"]);
        }

        foreach (var audio in plan.Audio)
        {
            args.AddRange(["-map", $"0:{audio.StreamIndex}"]);
        }

        foreach (var subtitle in plan.Subtitles)
        {
            args.AddRange(["-map", $"0:{subtitle.StreamIndex}"]);
        }

        args.AddRange(["-map_metadata", "0", "-map_chapters", plan.KeepChapters ? "0" : "-1"]);

        if (plan.Video is { } v)
        {
            args.AddRange(Video(v, source, pass, passLogPrefix));
        }

        for (var i = 0; i < plan.Audio.Count; i++)
        {
            args.AddRange(Audio(plan.Audio[i], i));
        }

        for (var i = 0; i < plan.Subtitles.Count; i++)
        {
            args.AddRange([$"-c:s:{i}", plan.Subtitles[i].Encoder ?? "copy"]);
        }

        if (plan.Container is "mp4" or "m4a")
        {
            // Index at the start, so the file plays while it downloads or streams.
            args.AddRange(["-movflags", "+faststart"]);
        }

        args.AddRange(["-f", Muxer(plan.Container), outputPath]);
        return args;
    }

    private static List<string> Head(EncodePlan plan)
    {
        List<string> args = ["-hide_banner", "-loglevel", "error", "-progress", "pipe:1", "-nostats", "-y"];
        if (plan.Video is { IsCopy: true })
        {
            // Some old containers (AVI, MPEG-PS) lack timestamps that MP4 and MKV need when copying.
            args.AddRange(["-fflags", "+genpts"]);
        }

        args.AddRange(["-i", plan.InputPath]);
        return args;
    }

    private static List<string> Video(VideoPlan video, MediaInfo source, int? pass, string passLogPrefix)
    {
        if (video.Encoder is not { } encoder)
        {
            return ["-c:v", "copy"];
        }

        var args = new List<string> { "-c:v", encoder };
        var filters = new List<string>();
        if (video.ToneMapToSdr)
        {
            // HDR (PQ or HLG) to SDR BT.709: linearise, map the brightness range with Hable's curve, convert primaries.
            filters.Add("zscale=t=linear:npl=100,format=gbrpf32le,zscale=p=bt709,tonemap=tonemap=hable:desat=0,zscale=t=bt709:m=bt709:r=tv");
        }

        if (video.Width is { } width && video.Height is { } height)
        {
            filters.Add($"scale={width}:{height}:flags=lanczos");
        }

        if (video.MaxFrameRate is { } fps)
        {
            filters.Add($"fps={Number(fps)}");
        }

        filters.Add($"format={PixelFormat(encoder, video.TenBit)}");
        args.AddRange(["-vf", string.Join(',', filters)]);
        args.AddRange(RateControl(encoder, video.Rate));

        if (encoder.StartsWith("hevc", StringComparison.Ordinal) || encoder == "libx265")
        {
            // Apple devices play HEVC in MP4 only with the hvc1 tag.
            args.AddRange(["-tag:v", "hvc1"]);
        }

        if (encoder == "libx265")
        {
            args.AddRange(["-x265-params", "log-level=error"]);
        }

        if (video.KeepHdr)
        {
            var transfer = source.Video.FirstOrDefault(s => s.Index == video.StreamIndex)?.ColorTransfer ?? "smpte2084";
            args.AddRange(["-color_primaries", "bt2020", "-color_trc", transfer, "-colorspace", "bt2020nc"]);
        }
        else if (video.ToneMapToSdr)
        {
            args.AddRange(["-color_primaries", "bt709", "-color_trc", "bt709", "-colorspace", "bt709"]);
        }

        if (pass is { } p)
        {
            args.AddRange(["-pass", p.ToString(CultureInfo.InvariantCulture), "-passlogfile", passLogPrefix]);
        }

        return args;
    }

    private static string PixelFormat(string encoder, bool tenBit)
    {
        if (encoder.EndsWith("_qsv", StringComparison.Ordinal) || encoder.EndsWith("_nvenc", StringComparison.Ordinal) || encoder.EndsWith("_amf", StringComparison.Ordinal))
        {
            return tenBit ? "p010le" : "nv12";
        }

        return tenBit ? "yuv420p10le" : "yuv420p";
    }

    private static IEnumerable<string> RateControl(string encoder, RateControl? rate)
    {
        switch (rate)
        {
            case ConstantQuality { Value: var q }:
                var value = q.ToString(CultureInfo.InvariantCulture);
                return encoder switch
                {
                    "libx264" or "libx265" => ["-crf", value, "-preset", "medium"],
                    "libsvtav1" => ["-crf", value, "-preset", "6"],
                    _ when encoder.EndsWith("_nvenc", StringComparison.Ordinal) => ["-rc", "vbr", "-cq", value, "-b:v", "0", "-preset", "p5"],
                    _ when encoder.EndsWith("_qsv", StringComparison.Ordinal) => ["-global_quality", value, "-preset", "medium"],
                    _ when encoder.EndsWith("_amf", StringComparison.Ordinal) => ["-rc", "qvbr", "-qvbr_quality_level", value, "-quality", "balanced"],
                    _ => throw new ArgumentOutOfRangeException(nameof(encoder), encoder, "No constant-quality mode for this encoder."),
                };
            case TargetBitrate { BitsPerSecond: var bps }:
                var bitrate = bps.ToString(CultureInfo.InvariantCulture);
                var max = (bps * 3 / 2).ToString(CultureInfo.InvariantCulture);
                var buffer = (bps * 2).ToString(CultureInfo.InvariantCulture);
                return encoder switch
                {
                    "libx264" or "libx265" => ["-b:v", bitrate, "-preset", "medium"],
                    "libsvtav1" => ["-b:v", bitrate, "-preset", "6"],
                    _ when encoder.EndsWith("_amf", StringComparison.Ordinal) => ["-rc", "vbr_peak", "-b:v", bitrate, "-maxrate", max, "-bufsize", buffer],
                    _ => ["-b:v", bitrate, "-maxrate", max, "-bufsize", buffer],
                };
            default:
                throw new ArgumentException("An encoded video stream needs a rate control.", nameof(rate));
        }
    }

    private static List<string> Audio(AudioPlan audio, int outputIndex)
    {
        var i = outputIndex.ToString(CultureInfo.InvariantCulture);
        if (audio.Encoder is not { } encoder)
        {
            return [$"-c:a:{i}", "copy"];
        }

        var args = new List<string> { $"-c:a:{i}", encoder };
        if (audio.BitrateKbps is { } kbps)
        {
            args.AddRange([$"-b:a:{i}", $"{kbps.ToString(CultureInfo.InvariantCulture)}k"]);
        }
        else if (encoder == "libmp3lame")
        {
            // LAME's best variable-bitrate setting (V0).
            args.AddRange([$"-q:a:{i}", "0"]);
        }

        if (audio.Channels is { } channels)
        {
            args.AddRange([$"-ac:a:{i}", channels.ToString(CultureInfo.InvariantCulture)]);
        }

        return args;
    }

    private static string Muxer(string container) => container switch
    {
        "mp4" => "mp4",
        "mkv" or "mka" => "matroska",
        "webm" => "webm",
        "m4a" => "ipod",
        "mp3" => "mp3",
        "flac" => "flac",
        "opus" => "opus",
        "ogg" => "ogg",
        "wav" => "wav",
        "ac3" => "ac3",
        "eac3" => "eac3",
        _ => throw new ArgumentOutOfRangeException(nameof(container), container, "No muxer for this container."),
    };

    private static string Number(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
