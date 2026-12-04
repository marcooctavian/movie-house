using System.Text.Json.Serialization;

namespace MovieHouse.Core.Goals;

/// <summary>One goal on the Home screen, such as "Make it smaller". Loaded from <c>presets/*.json</c>.</summary>
public sealed record Goal(
    string Id,
    int Order,
    string Name,
    string Description,
    GoalKind Kind,
    string Container,
    SubtitlePolicy Subtitles,
    string? Suffix = null,
    VideoGoal? Video = null,
    AudioGoal? Audio = null);

[JsonConverter(typeof(JsonStringEnumConverter<GoalKind>))]
public enum GoalKind
{
    /// <summary>Re-encode the video (and usually the audio).</summary>
    Video,

    /// <summary>Copy every stream into another container.</summary>
    Remux,

    /// <summary>Copy the main audio track out as it is.</summary>
    ExtractAudio,

    /// <summary>Encode the main audio track to another format.</summary>
    ConvertAudio,
}

public sealed record VideoGoal(
    IReadOnlyList<VideoCodec> Codecs,
    HdrPolicy Hdr,
    bool PreferHardware,
    int? MaxLongEdge = null,
    int? MaxShortEdge = null,
    double? MaxFrameRate = null,
    QualityLevel? Quality = null,
    [property: JsonPropertyName("targetSizeMB")] double? TargetSizeMB = null);

public sealed record AudioGoal(AudioCodec Codec, int? BitrateKbps = null, int? MaxChannels = null, IReadOnlyList<string>? CopyCodecs = null, AudioTracks Tracks = AudioTracks.Main)
{
    /// <summary>True if a source track in this codec is kept as it is.</summary>
    public bool Keeps(string sourceCodec) =>
        CopyCodecs is { } codecs && (codecs.Contains("*") || codecs.Contains(sourceCodec, StringComparer.OrdinalIgnoreCase));
}

[JsonConverter(typeof(JsonStringEnumConverter<AudioTracks>))]
public enum AudioTracks
{
    /// <summary>Only the main (default) track: smaller files, fewer surprises on phones and in chats.</summary>
    Main,

    /// <summary>Every track, for TVs and archives (all languages, commentary).</summary>
    All,
}

[JsonConverter(typeof(JsonStringEnumConverter<VideoCodec>))]
public enum VideoCodec
{
    H264,
    Hevc,
    Av1,
}

[JsonConverter(typeof(JsonStringEnumConverter<AudioCodec>))]
public enum AudioCodec
{
    Aac,
    Mp3,
    Opus,
    Flac,
    Pcm,
    Copy,
}

/// <summary>How much quality to trade for size, when there is no size target.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<QualityLevel>))]
public enum QualityLevel
{
    Small,
    Balanced,
    High,
    Archival,
}

[JsonConverter(typeof(JsonStringEnumConverter<HdrPolicy>))]
public enum HdrPolicy
{
    /// <summary>Keep HDR when the codec can carry it (HEVC, AV1); otherwise convert to SDR.</summary>
    Keep,

    /// <summary>Always convert to SDR, for devices and sites that show HDR washed out.</summary>
    ToSdr,
}

[JsonConverter(typeof(JsonStringEnumConverter<SubtitlePolicy>))]
public enum SubtitlePolicy
{
    None,

    /// <summary>Text subtitles (SRT, ASS, ...) kept as selectable tracks; picture subtitles dropped.</summary>
    KeepText,

    /// <summary>Every subtitle track kept as it is.</summary>
    KeepAll,
}
