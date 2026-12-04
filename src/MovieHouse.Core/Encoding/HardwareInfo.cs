namespace MovieHouse.Core.Encoding;

/// <summary>GPU encoders that passed a test encode on this PC (see docs/architecture.md, hardware detection).</summary>
/// <param name="Encoders">FFmpeg encoder names that work, such as <c>hevc_nvenc</c>.</param>
/// <param name="TenBitEncoders">The subset that also encoded 10-bit (needed to keep HDR).</param>
public sealed record HardwareInfo(IReadOnlySet<string> Encoders, IReadOnlySet<string> TenBitEncoders)
{
    public static HardwareInfo None { get; } = new(new HashSet<string>(), new HashSet<string>());
}
