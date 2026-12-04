namespace MovieHouse.Core.Media;

/// <summary>What a media file contains, as read by the probe. Unknown values are null.</summary>
public sealed record MediaInfo(
    string Path,
    long SizeBytes,
    string Container,
    TimeSpan? Duration,
    long? BitRate,
    string? Title,
    IReadOnlyList<VideoStream> Video,
    IReadOnlyList<AudioStream> Audio,
    IReadOnlyList<SubtitleStream> Subtitles,
    IReadOnlyList<Chapter> Chapters)
{
    /// <summary>The main picture: the first video stream that is not cover art.</summary>
    public VideoStream? MainVideo => Video.FirstOrDefault(v => !v.IsCoverArt);

    /// <summary>True when there is no real picture, only sound (cover art does not count).</summary>
    public bool IsAudioOnly => MainVideo is null && Audio.Count > 0;
}

/// <summary>Fields every stream has.</summary>
public abstract record MediaStream(int Index, string Codec, string? Language, string? Title, bool IsDefault, long? BitRate);

public sealed record VideoStream(
    int Index,
    string Codec,
    string? Profile,
    int Width,
    int Height,
    double? FrameRate,
    string? PixelFormat,
    int? BitDepth,
    string? ColorTransfer,
    string? ColorPrimaries,
    int Rotation,
    bool IsCoverArt,
    string? Language,
    string? Title,
    bool IsDefault,
    long? BitRate) : MediaStream(Index, Codec, Language, Title, IsDefault, BitRate)
{
    /// <summary>HDR10 / HDR10+ (PQ) or HLG.</summary>
    public bool IsHdr => ColorTransfer is "smpte2084" or "arib-std-b67";

    /// <summary>Width as shown on screen, after rotation.</summary>
    public int DisplayWidth => Rotation is 90 or 270 ? Height : Width;

    /// <summary>Height as shown on screen, after rotation.</summary>
    public int DisplayHeight => Rotation is 90 or 270 ? Width : Height;
}

public sealed record AudioStream(
    int Index,
    string Codec,
    int Channels,
    string? ChannelLayout,
    int? SampleRate,
    string? Language,
    string? Title,
    bool IsDefault,
    long? BitRate) : MediaStream(Index, Codec, Language, Title, IsDefault, BitRate);

public sealed record SubtitleStream(
    int Index,
    string Codec,
    bool IsForced,
    string? Language,
    string? Title,
    bool IsDefault) : MediaStream(Index, Codec, Language, Title, IsDefault, BitRate: null)
{
    /// <summary>Picture-based subtitles (PGS, VobSub, DVB) can be burned in but not converted to text.</summary>
    public bool IsImageBased => Codec is "hdmv_pgs_subtitle" or "dvd_subtitle" or "dvb_subtitle" or "xsub";
}

public sealed record Chapter(TimeSpan Start, TimeSpan End, string? Title);
