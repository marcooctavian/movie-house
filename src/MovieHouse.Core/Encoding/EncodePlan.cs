namespace MovieHouse.Core.Encoding;

/// <summary>Everything needed to run one conversion. Built by <see cref="PlanResolver"/>, turned into ffmpeg arguments by the media layer.</summary>
public sealed record EncodePlan(
    string InputPath,
    string OutputPath,
    string Container,
    VideoPlan? Video,
    IReadOnlyList<AudioPlan> Audio,
    IReadOnlyList<SubtitlePlan> Subtitles,
    bool KeepChapters)
{
    /// <summary>Target-size plans run twice: an analysis pass, then the real one.</summary>
    public bool IsTwoPass => Video?.Rate is TargetBitrate { TwoPass: true };
}

/// <param name="StreamIndex">Source stream index (ffprobe's <c>index</c>).</param>
/// <param name="Encoder">FFmpeg encoder name, or null to copy the stream as it is.</param>
/// <param name="Width">Output width after scaling, or null to keep the size.</param>
/// <param name="Height">Output height after scaling, or null to keep the size.</param>
/// <param name="MaxFrameRate">Frame rate cap, or null to keep the source rate.</param>
/// <param name="Rate">How the encoder spends bits; null when copying.</param>
/// <param name="TenBit">Encode 10-bit (HDR or 10-bit sources kept as such).</param>
/// <param name="ToneMapToSdr">Convert HDR to SDR before encoding.</param>
/// <param name="KeepHdr">Carry HDR colour information (PQ or HLG, BT.2020) into the output.</param>
public sealed record VideoPlan(
    int StreamIndex,
    string? Encoder,
    int? Width,
    int? Height,
    double? MaxFrameRate,
    RateControl? Rate,
    bool TenBit,
    bool ToneMapToSdr,
    bool KeepHdr)
{
    public bool IsCopy => Encoder is null;

    public bool IsHardware => Encoder is not null && (Encoder.EndsWith("_nvenc", StringComparison.Ordinal)
        || Encoder.EndsWith("_qsv", StringComparison.Ordinal) || Encoder.EndsWith("_amf", StringComparison.Ordinal));
}

/// <summary>How the video encoder spends bits.</summary>
public abstract record RateControl;

/// <summary>Constant quality: the encoder's own scale (CRF, CQ, ICQ or QVBR level). Lower is better.</summary>
public sealed record ConstantQuality(int Value) : RateControl;

/// <summary>Average bitrate, used to hit a file size.</summary>
public sealed record TargetBitrate(long BitsPerSecond, bool TwoPass) : RateControl;

/// <param name="StreamIndex">Source stream index.</param>
/// <param name="Encoder">FFmpeg encoder name, or null to copy the track.</param>
/// <param name="BitrateKbps">Constant/average bitrate, or null for the encoder's quality mode or lossless codecs.</param>
/// <param name="Channels">Output channel count, or null to keep the source's.</param>
public sealed record AudioPlan(int StreamIndex, string? Encoder, int? BitrateKbps, int? Channels)
{
    public bool IsCopy => Encoder is null;
}

/// <param name="StreamIndex">Source stream index.</param>
/// <param name="Encoder">FFmpeg encoder name (such as <c>mov_text</c> for MP4), or null to copy the track.</param>
public sealed record SubtitlePlan(int StreamIndex, string? Encoder);
