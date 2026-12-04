using MovieHouse.Core.Goals;
using MovieHouse.Core.Media;

namespace MovieHouse.Core.Encoding;

/// <summary>Choices the user can make on top of a goal.</summary>
/// <param name="OutputFolder">Where to save; null = next to the original.</param>
/// <param name="Container">Container for "Keep as is, new container" (mp4 or mkv); null = Movie House picks.</param>
/// <param name="AudioFormat">Format for "Convert audio"; null = the goal's default (MP3).</param>
public sealed record PlanOptions(string? OutputFolder = null, string? Container = null, AudioCodec? AudioFormat = null);

/// <summary>A plan, or the reason there isn't one. <see cref="Notes"/> are short sentences to show the user.</summary>
public sealed record PlanResult(EncodePlan? Plan, string? Problem, IReadOnlyList<string> Notes)
{
    public static PlanResult Refuse(string problem) => new(null, problem, []);
}

/// <summary>
/// Turns a goal and a probed file into an <see cref="EncodePlan"/>. A pure function apart from <c>fileExists</c>,
/// which it uses to never reuse the name of an existing file (docs/architecture.md, "Never touch the original").
/// </summary>
public static class PlanResolver
{
    /// <summary>Share of a size target kept back for container overhead and encoder overshoot.</summary>
    private const double SizeTargetMargin = 0.95;

    /// <summary>Below this video bitrate a size target is refused: the picture would be unwatchable.</summary>
    private const long MinimumVideoBitRate = 150_000;

    public static PlanResult Resolve(MediaInfo source, Goal goal, HardwareInfo hardware, PlanOptions options, Func<string, bool> fileExists)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(goal);
        return goal.Kind switch
        {
            GoalKind.Video => ResolveVideo(source, goal, hardware, options, fileExists),
            GoalKind.Remux => ResolveRemux(source, goal, options, fileExists),
            GoalKind.ExtractAudio => ResolveExtractAudio(source, goal, options, fileExists),
            GoalKind.ConvertAudio => ResolveConvertAudio(source, goal, options, fileExists),
            _ => throw new ArgumentOutOfRangeException(nameof(goal), goal.Kind, null),
        };
    }

    private static PlanResult ResolveVideo(MediaInfo source, Goal goal, HardwareInfo hardware, PlanOptions options, Func<string, bool> fileExists)
    {
        var videoGoal = goal.Video!;
        var audioGoal = goal.Audio!;
        if (source.MainVideo is not { } video)
        {
            return PlanResult.Refuse("This file has no picture. Use \"Extract the audio\" or \"Convert audio\" instead.");
        }

        var notes = new List<string>();
        var sourceTenBit = (video.BitDepth ?? 8) > 8;
        var (codec, encoder) = ChooseEncoder(videoGoal, video, hardware, notes);
        var keepHdr = video.IsHdr && videoGoal.Hdr == HdrPolicy.Keep && codec != VideoCodec.H264;
        var toneMap = video.IsHdr && !keepHdr;
        var tenBit = codec != VideoCodec.H264 && sourceTenBit && !toneMap;
        if (video.IsHdr && toneMap)
        {
            notes.Add("HDR will be converted to standard colour, so it looks right on every screen.");
        }

        var audioTracks = PickAudioTracks(source, audioGoal);
        var audio = audioTracks.Select(a => PlanAudio(a, audioGoal)).ToList();

        int? maxShortEdge = videoGoal.MaxShortEdge;
        int? maxLongEdge = videoGoal.MaxLongEdge;
        var maxFrameRate = videoGoal.MaxFrameRate;
        RateControl rate;

        if (videoGoal.TargetSizeMB is { } targetMB)
        {
            if (source.Duration is not { TotalSeconds: > 0 } duration)
            {
                return PlanResult.Refuse($"Movie House can't tell how long this video is, so it can't make it fit {targetMB:0.#} MB.");
            }

            var totalBits = targetMB * 1_000_000 * 8 * SizeTargetMargin;
            var audioBits = audio.Sum(a => (a.BitrateKbps ?? 128) * 1000.0) * duration.TotalSeconds;
            var videoBitRate = (long)((totalBits - audioBits) / duration.TotalSeconds);
            if (videoBitRate < MinimumVideoBitRate)
            {
                return PlanResult.Refuse($"This video is too long to fit in {targetMB:0.#} MB and still be watchable. Try \"Make it smaller\" instead.");
            }

            // Fewer bits per second need fewer pixels: pick the size the bitrate can carry.
            var shortEdgeForRate = videoBitRate switch
            {
                >= 4_000_000 => 1080,
                >= 2_000_000 => 720,
                >= 1_000_000 => 540,
                >= 500_000 => 480,
                _ => 360,
            };
            maxShortEdge = Math.Min(maxShortEdge ?? int.MaxValue, shortEdgeForRate);
            maxLongEdge = Math.Min(maxLongEdge ?? int.MaxValue, shortEdgeForRate * 16 / 9);
            if (videoBitRate < 2_000_000)
            {
                maxFrameRate = Math.Min(maxFrameRate ?? double.MaxValue, 30);
            }

            rate = new TargetBitrate(videoBitRate, TwoPass: !IsHardware(encoder));
        }
        else
        {
            rate = new ConstantQuality(EncoderTable.Quality(encoder, videoGoal.Quality!.Value));
        }

        var (width, height) = FitSize(video.DisplayWidth, video.DisplayHeight, maxLongEdge, maxShortEdge);
        var frameRateCap = video.FrameRate is { } fps && maxFrameRate is { } cap && fps > cap + 0.01 ? cap : (double?)null;

        var container = goal.Container;
        var subtitles = PlanSubtitles(source, goal.Subtitles, container, notes);
        var output = OutputPath(source.Path, options.OutputFolder, goal.Suffix, container, fileExists);
        var plan = new EncodePlan(source.Path, output, container,
            new VideoPlan(video.Index, encoder, width, height, frameRateCap, rate, tenBit, toneMap, keepHdr),
            audio, subtitles, KeepChapters: true);
        return new PlanResult(plan, null, notes);
    }

    private static (VideoCodec Codec, string Encoder) ChooseEncoder(VideoGoal goal, VideoStream video, HardwareInfo hardware, List<string> notes)
    {
        if (goal.PreferHardware)
        {
            // A GPU encoder for any acceptable codec beats the processor for the preferred one: it is many times faster.
            foreach (var codec in goal.Codecs)
            {
                var needsTenBit = codec != VideoCodec.H264 && (video.BitDepth ?? 8) > 8 && !(video.IsHdr && goal.Hdr == HdrPolicy.ToSdr);
                var encoder = EncoderTable.Hardware(codec).FirstOrDefault(e =>
                    hardware.Encoders.Contains(e) && (!needsTenBit || hardware.TenBitEncoders.Contains(e)));
                if (encoder is not null)
                {
                    return (codec, encoder);
                }
            }

            notes.Add("Your graphics card can't do this conversion, so the processor will. It will take longer.");
        }

        return (goal.Codecs[0], EncoderTable.Software(goal.Codecs[0]));
    }

    private static bool IsHardware(string encoder) =>
        encoder.EndsWith("_nvenc", StringComparison.Ordinal) || encoder.EndsWith("_qsv", StringComparison.Ordinal) || encoder.EndsWith("_amf", StringComparison.Ordinal);

    /// <summary>Scales down (never up) to fit the long and short edge limits; even numbers, as encoders need.</summary>
    internal static (int? Width, int? Height) FitSize(int width, int height, int? maxLongEdge, int? maxShortEdge)
    {
        if (width <= 0 || height <= 0)
        {
            return (null, null);
        }

        var longEdge = Math.Max(width, height);
        var shortEdge = Math.Min(width, height);
        var scale = Math.Min(1.0, Math.Min(
            maxLongEdge is { } l ? (double)l / longEdge : 1.0,
            maxShortEdge is { } s ? (double)s / shortEdge : 1.0));
        if (scale >= 1.0)
        {
            return (null, null);
        }

        static int Even(double value) => Math.Max(2, (int)Math.Round(value / 2) * 2);
        return (Even(width * scale), Even(height * scale));
    }

    private static List<AudioStream> PickAudioTracks(MediaInfo source, AudioGoal goal)
    {
        if (source.Audio.Count == 0)
        {
            return [];
        }

        return goal.Tracks == AudioTracks.All ? [.. source.Audio] : [MainAudio(source)!];
    }

    private static AudioStream? MainAudio(MediaInfo source) => source.Audio.FirstOrDefault(a => a.IsDefault) ?? source.Audio.FirstOrDefault();

    private static AudioPlan PlanAudio(AudioStream track, AudioGoal goal)
    {
        if (goal.Codec == AudioCodec.Copy || goal.Keeps(track.Codec))
        {
            return new AudioPlan(track.Index, null, null, null);
        }

        var channels = goal.MaxChannels is { } max && track.Channels > max ? max : (int?)null;
        var outputChannels = channels ?? track.Channels;
        var bitrate = goal.BitrateKbps;
        if (bitrate is { } b && outputChannels <= 2 && goal.MaxChannels > 2)
        {
            // Surround bitrates are wasted on stereo.
            bitrate = Math.Min(b, 192);
        }

        return new AudioPlan(track.Index, EncoderTable.Audio(goal.Codec), bitrate, channels);
    }

    private static List<SubtitlePlan> PlanSubtitles(MediaInfo source, SubtitlePolicy policy, string container, List<string> notes)
    {
        if (policy == SubtitlePolicy.None || source.Subtitles.Count == 0)
        {
            return [];
        }

        var plans = new List<SubtitlePlan>();
        var droppedPictureSubtitles = false;
        foreach (var subtitle in source.Subtitles)
        {
            if (container == "mkv")
            {
                if (policy == SubtitlePolicy.KeepAll || !subtitle.IsImageBased)
                {
                    plans.Add(new SubtitlePlan(subtitle.Index, null));
                }
                else
                {
                    droppedPictureSubtitles = true;
                }
            }
            else if (container == "mp4" && !subtitle.IsImageBased)
            {
                // MP4 carries text subtitles as mov_text.
                plans.Add(new SubtitlePlan(subtitle.Index, subtitle.Codec == "mov_text" ? null : "mov_text"));
            }
            else
            {
                droppedPictureSubtitles = true;
            }
        }

        if (droppedPictureSubtitles)
        {
            notes.Add("Picture-based subtitles can't go into this file type, so they are left out.");
        }

        return plans;
    }

    private static readonly HashSet<string> Mp4VideoCodecs = ["h264", "hevc", "av1", "vp9", "mpeg4", "mpeg2video", "mjpeg"];
    private static readonly HashSet<string> Mp4AudioCodecs = ["aac", "ac3", "eac3", "mp3", "opus", "flac", "alac"];

    private static PlanResult ResolveRemux(MediaInfo source, Goal goal, PlanOptions options, Func<string, bool> fileExists)
    {
        if (source.Video.Count == 0 && source.Audio.Count == 0)
        {
            return PlanResult.Refuse("This file has no picture or sound to copy.");
        }

        var notes = new List<string>();
        var fitsMp4 = source.Video.All(v => Mp4VideoCodecs.Contains(v.Codec)) && source.Audio.All(a => Mp4AudioCodecs.Contains(a.Codec))
            && source.Subtitles.All(s => !s.IsImageBased);
        var sourceIsMp4 = source.Container.StartsWith("mov,mp4", StringComparison.Ordinal);
        var container = options.Container ?? (fitsMp4 && !sourceIsMp4 ? "mp4" : "mkv");
        if (container == "mp4" && !fitsMp4)
        {
            return PlanResult.Refuse("Some tracks in this file can't go into MP4. Choose MKV instead.");
        }

        var main = source.MainVideo;
        var video = main is null ? null : new VideoPlan(main.Index, null, null, null, null, null, false, false, false);
        var audio = source.Audio.Select(a => new AudioPlan(a.Index, null, null, null)).ToList();
        var subtitles = PlanSubtitles(source, goal.Subtitles, container, notes);
        var output = OutputPath(source.Path, options.OutputFolder, goal.Suffix, container, fileExists);
        return new PlanResult(new EncodePlan(source.Path, output, container, video, audio, subtitles, KeepChapters: true), null, notes);
    }

    private static PlanResult ResolveExtractAudio(MediaInfo source, Goal goal, PlanOptions options, Func<string, bool> fileExists)
    {
        if (MainAudio(source) is not { } track)
        {
            return PlanResult.Refuse("This file has no sound.");
        }

        var container = track.Codec switch
        {
            "aac" or "alac" => "m4a",
            "mp3" => "mp3",
            "opus" => "opus",
            "vorbis" => "ogg",
            "flac" => "flac",
            "ac3" => "ac3",
            "eac3" => "eac3",
            _ when track.Codec.StartsWith("pcm_", StringComparison.Ordinal) => "wav",
            _ => "mka",
        };
        var notes = new List<string>();
        if (source.Audio.Count > 1)
        {
            notes.Add($"This file has {source.Audio.Count} sound tracks; the main one is saved.");
        }

        var output = OutputPath(source.Path, options.OutputFolder, goal.Suffix, container, fileExists);
        var plan = new EncodePlan(source.Path, output, container, null, [new AudioPlan(track.Index, null, null, null)], [], KeepChapters: false);
        return new PlanResult(plan, null, notes);
    }

    private static PlanResult ResolveConvertAudio(MediaInfo source, Goal goal, PlanOptions options, Func<string, bool> fileExists)
    {
        if (MainAudio(source) is not { } track)
        {
            return PlanResult.Refuse("This file has no sound.");
        }

        var format = options.AudioFormat ?? goal.Audio!.Codec;
        var surround = track.Channels > 2;
        var (container, bitrate, channels) = format switch
        {
            // MP3 is stereo at most; it uses the encoder's best variable-bitrate setting.
            AudioCodec.Mp3 => ("mp3", (int?)null, surround ? 2 : (int?)null),
            AudioCodec.Aac => ("m4a", surround ? 384 : 256, null),
            AudioCodec.Opus => ("opus", surround ? 320 : 160, null),
            AudioCodec.Flac => ("flac", null, null),
            AudioCodec.Pcm => ("wav", null, null),
            _ => throw new ArgumentOutOfRangeException(nameof(options), format, "Not an audio format to convert to."),
        };
        var output = OutputPath(source.Path, options.OutputFolder, goal.Suffix, container, fileExists);
        var plan = new EncodePlan(source.Path, output, container, null,
            [new AudioPlan(track.Index, EncoderTable.Audio(format), bitrate, channels)], [], KeepChapters: false);
        return new PlanResult(plan, null, []);
    }

    /// <summary>
    /// "Holiday.mkv" + suffix "smaller" + mp4 → "Holiday (smaller).mp4" in the chosen folder. Never the input's own path,
    /// never an existing file: "Holiday (smaller 2).mp4", "Holiday (smaller 3).mp4", ...
    /// </summary>
    internal static string OutputPath(string input, string? folder, string? suffix, string container, Func<string, bool> fileExists)
    {
        var directory = folder ?? Path.GetDirectoryName(input) ?? "";
        var stem = Path.GetFileNameWithoutExtension(input);
        var extension = "." + container;
        for (var n = 1; ; n++)
        {
            var label = (suffix, n) switch
            {
                (null, 1) => "",
                (null, _) => $" ({n})",
                (_, 1) => $" ({suffix})",
                _ => $" ({suffix} {n})",
            };
            var candidate = Path.Combine(directory, stem + label + extension);
            if (!string.Equals(Path.GetFullPath(candidate), Path.GetFullPath(input), StringComparison.OrdinalIgnoreCase) && !fileExists(candidate))
            {
                return candidate;
            }
        }
    }
}
