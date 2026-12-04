using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using MovieHouse.Core.Media;

namespace MovieHouse.Media.FFmpeg;

/// <summary>
/// Turns the JSON from <c>ffprobe -print_format json -show_format -show_streams -show_chapters</c> into
/// <see cref="MediaInfo"/>.
/// </summary>
public static partial class FfprobeJsonParser
{
    /// <summary>The ffprobe arguments whose output <see cref="Parse"/> reads; the file path goes last.</summary>
    public static readonly IReadOnlyList<string> Arguments =
        ["-v", "error", "-print_format", "json", "-show_format", "-show_streams", "-show_chapters", "-i"];

    /// <exception cref="MediaProbeException">The JSON is not ffprobe output for a media file.</exception>
    public static MediaInfo Parse(string json, string path, long? fileSize = null)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException e)
        {
            throw new MediaProbeException("The file's information could not be read.", e);
        }

        using (document)
        {
            var root = document.RootElement;
            if (!root.TryGetProperty("format", out var format))
            {
                throw new MediaProbeException("This file is not a video or audio file Movie House can read.");
            }

            var video = new List<VideoStream>();
            var audio = new List<AudioStream>();
            var subtitles = new List<SubtitleStream>();
            TimeSpan? longestStream = null;

            if (root.TryGetProperty("streams", out var streams))
            {
                foreach (var s in streams.EnumerateArray())
                {
                    if (Seconds(s, "duration") is { } streamDuration && (longestStream is null || streamDuration > longestStream))
                    {
                        longestStream = streamDuration;
                    }

                    var index = Int(s, "index") ?? 0;
                    var codec = String(s, "codec_name") ?? "unknown";
                    var language = Language(s);
                    var title = Tag(s, "title");
                    var isDefault = Disposition(s, "default");

                    switch (String(s, "codec_type"))
                    {
                        case "video":
                            var pixelFormat = String(s, "pix_fmt");
                            video.Add(new VideoStream(
                                index, codec, String(s, "profile"),
                                Int(s, "width") ?? 0, Int(s, "height") ?? 0,
                                FrameRate(s), pixelFormat,
                                Int(s, "bits_per_raw_sample") ?? BitDepthFromPixelFormat(pixelFormat),
                                String(s, "color_transfer"), String(s, "color_primaries"),
                                Rotation(s), Disposition(s, "attached_pic"),
                                language, title, isDefault, StreamBitRate(s)));
                            break;
                        case "audio":
                            audio.Add(new AudioStream(
                                index, codec, Int(s, "channels") ?? 0, String(s, "channel_layout"),
                                Int(s, "sample_rate"), language, title, isDefault, StreamBitRate(s)));
                            break;
                        case "subtitle":
                            subtitles.Add(new SubtitleStream(index, codec, Disposition(s, "forced"), language, title, isDefault));
                            break;
                    }
                }
            }

            var chapters = new List<Chapter>();
            if (root.TryGetProperty("chapters", out var chapterArray))
            {
                foreach (var c in chapterArray.EnumerateArray())
                {
                    if (Seconds(c, "start_time") is { } start && Seconds(c, "end_time") is { } end)
                    {
                        chapters.Add(new Chapter(start, end, Tag(c, "title")));
                    }
                }
            }

            return new MediaInfo(
                path,
                Long(format, "size") ?? fileSize ?? 0,
                String(format, "format_name") ?? "unknown",
                Seconds(format, "duration") ?? longestStream,
                Long(format, "bit_rate"),
                Tag(format, "title"),
                video, audio, subtitles, chapters);
        }
    }

    private static string? String(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String && v.GetString() is { Length: > 0 } s ? s : null;

    // ffprobe writes some numbers as strings ("size", "bit_rate", "sample_rate") and others as numbers.
    private static long? Long(JsonElement e, string name)
    {
        if (!e.TryGetProperty(name, out var v))
        {
            return null;
        }

        return v.ValueKind switch
        {
            JsonValueKind.Number when v.TryGetInt64(out var n) => n,
            JsonValueKind.String when long.TryParse(v.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) => n,
            _ => null,
        };
    }

    private static int? Int(JsonElement e, string name) => Long(e, name) is { } n and >= int.MinValue and <= int.MaxValue ? (int)n : null;

    private static TimeSpan? Seconds(JsonElement e, string name) =>
        String(e, name) is { } s && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) && seconds >= 0
            ? TimeSpan.FromSeconds(seconds)
            : null;

    private static string? Tag(JsonElement e, string name)
    {
        if (!e.TryGetProperty("tags", out var tags) || tags.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        // Matroska and MP4 differ in tag letter case.
        foreach (var tag in tags.EnumerateObject())
        {
            if (string.Equals(tag.Name, name, StringComparison.OrdinalIgnoreCase) && tag.Value.GetString() is { Length: > 0 } value)
            {
                return value;
            }
        }

        return null;
    }

    private static string? Language(JsonElement e) => Tag(e, "language") is { } language && language != "und" ? language : null;

    private static bool Disposition(JsonElement e, string name) =>
        e.TryGetProperty("disposition", out var d) && Long(d, name) == 1;

    private static long? StreamBitRate(JsonElement s)
    {
        if (Long(s, "bit_rate") is { } bitRate)
        {
            return bitRate;
        }

        // Matroska files muxed by mkvmerge carry statistics tags instead.
        return Tag(s, "BPS") is { } bps && long.TryParse(bps, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : null;
    }

    private static double? FrameRate(JsonElement s) => Ratio(String(s, "avg_frame_rate")) ?? Ratio(String(s, "r_frame_rate"));

    private static double? Ratio(string? value)
    {
        if (value?.Split('/') is [var a, var b]
            && double.TryParse(a, NumberStyles.Float, CultureInfo.InvariantCulture, out var numerator)
            && double.TryParse(b, NumberStyles.Float, CultureInfo.InvariantCulture, out var denominator)
            && numerator > 0 && denominator > 0)
        {
            return numerator / denominator;
        }

        return null;
    }

    private static int? BitDepthFromPixelFormat(string? pixelFormat)
    {
        if (pixelFormat is null)
        {
            return null;
        }

        // yuv420p10le -> 10, p010le -> 10, yuv444p12le -> 12; plain yuv420p, nv12, rgb24 are 8-bit.
        var match = BitDepthPattern().Match(pixelFormat);
        return match.Success ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 8;
    }

    [GeneratedRegex(@"p0?(9|10|12|14|16)(le|be)?$")]
    private static partial Regex BitDepthPattern();

    private static int Rotation(JsonElement s)
    {
        double? degrees = null;
        if (s.TryGetProperty("side_data_list", out var sideData))
        {
            foreach (var item in sideData.EnumerateArray())
            {
                if (item.TryGetProperty("rotation", out var r) && r.ValueKind == JsonValueKind.Number)
                {
                    degrees = r.GetDouble();
                }
            }
        }

        // Older files and ffprobe versions report a "rotate" tag instead.
        if (degrees is null && Tag(s, "rotate") is { } tag &&
            double.TryParse(tag, NumberStyles.Float, CultureInfo.InvariantCulture, out var tagDegrees))
        {
            degrees = tagDegrees;
        }

        if (degrees is null)
        {
            return 0;
        }

        var rounded = (int)Math.Round(degrees.Value / 90.0) * 90;
        return ((rounded % 360) + 360) % 360;
    }
}
