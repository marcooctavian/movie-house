using MovieHouse.Core.Goals;

namespace MovieHouse.Core.Encoding;

/// <summary>FFmpeg encoder names and their constant-quality settings. Values chosen for Movie House, not copied from any preset set.</summary>
public static class EncoderTable
{
    /// <summary>Software encoder for a codec. Always available in Movie House's FFmpeg build.</summary>
    public static string Software(VideoCodec codec) => codec switch
    {
        VideoCodec.H264 => "libx264",
        VideoCodec.Hevc => "libx265",
        VideoCodec.Av1 => "libsvtav1",
        _ => throw new ArgumentOutOfRangeException(nameof(codec)),
    };

    /// <summary>GPU encoders for a codec, in order of preference.</summary>
    public static IEnumerable<string> Hardware(VideoCodec codec)
    {
        var name = codec switch
        {
            VideoCodec.H264 => "h264",
            VideoCodec.Hevc => "hevc",
            VideoCodec.Av1 => "av1",
            _ => throw new ArgumentOutOfRangeException(nameof(codec)),
        };
        return [$"{name}_nvenc", $"{name}_qsv", $"{name}_amf"];
    }

    /// <summary>Constant-quality value for an encoder and level, on the encoder's own scale (lower is better).</summary>
    public static int Quality(string encoder, QualityLevel level)
    {
        // Columns: archival, high, balanced, small.
        int[] values = encoder switch
        {
            "libx264" => [17, 20, 23, 26],
            "libx265" => [19, 22, 25, 28],
            "libsvtav1" => [22, 27, 32, 36],
            "h264_nvenc" or "h264_qsv" or "h264_amf" => [18, 21, 24, 27],
            "hevc_nvenc" or "hevc_qsv" or "hevc_amf" => [20, 23, 26, 29],
            "av1_nvenc" or "av1_qsv" or "av1_amf" => [24, 29, 33, 37],
            _ => throw new ArgumentOutOfRangeException(nameof(encoder), encoder, "No quality table for this encoder."),
        };
        return level switch
        {
            QualityLevel.Archival => values[0],
            QualityLevel.High => values[1],
            QualityLevel.Balanced => values[2],
            QualityLevel.Small => values[3],
            _ => throw new ArgumentOutOfRangeException(nameof(level)),
        };
    }

    /// <summary>FFmpeg audio encoder for a codec.</summary>
    public static string Audio(AudioCodec codec) => codec switch
    {
        AudioCodec.Aac => "aac",
        AudioCodec.Mp3 => "libmp3lame",
        AudioCodec.Opus => "libopus",
        AudioCodec.Flac => "flac",
        AudioCodec.Pcm => "pcm_s16le",
        _ => throw new ArgumentOutOfRangeException(nameof(codec)),
    };
}
