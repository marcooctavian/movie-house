using System.Diagnostics;
using MovieHouse.Core.Encoding;

namespace MovieHouse.Media.FFmpeg;

/// <summary>Outcome of one test encode.</summary>
public sealed record EncoderTest(string Encoder, bool TenBit, bool Works, TimeSpan Time, string? Reason);

/// <summary>
/// Finds the GPU encoders that really work on this PC. <c>ffmpeg -encoders</c> only lists what was compiled in, and
/// NVENC/QSV/AMF only fail when an encode starts, so each one encodes a 1-second test pattern (docs/architecture.md).
/// The caller caches the result per GPU driver version.
/// </summary>
public sealed class HardwareDetector(string ffmpegPath)
{
    public static IReadOnlyList<string> Candidates { get; } =
        ["h264_nvenc", "hevc_nvenc", "av1_nvenc", "h264_qsv", "hevc_qsv", "av1_qsv", "h264_amf", "hevc_amf", "av1_amf"];

    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(15);

    public async Task<(HardwareInfo Info, IReadOnlyList<EncoderTest> Tests)> DetectAsync(CancellationToken cancellationToken = default)
    {
        var listing = await ProcessRunner.RunAsync(ffmpegPath, ["-hide_banner", "-encoders"], cancellationToken).ConfigureAwait(false);
        var compiled = Candidates.Where(c => listing.StandardOutput.Contains($" {c} ", StringComparison.Ordinal)).ToList();

        // All encoders at once: each test is short and mostly waits on the driver.
        var eightBit = await Task.WhenAll(compiled.Select(e => TestAsync(e, tenBit: false, cancellationToken))).ConfigureAwait(false);
        var tenBitCandidates = eightBit.Where(t => t.Works && !t.Encoder.StartsWith("h264", StringComparison.Ordinal));
        var tenBit = await Task.WhenAll(tenBitCandidates.Select(t => TestAsync(t.Encoder, tenBit: true, cancellationToken))).ConfigureAwait(false);

        var info = new HardwareInfo(
            eightBit.Where(t => t.Works).Select(t => t.Encoder).ToHashSet(),
            tenBit.Where(t => t.Works).Select(t => t.Encoder).ToHashSet());
        return (info, [.. eightBit, .. tenBit]);
    }

    private async Task<EncoderTest> TestAsync(string encoder, bool tenBit, CancellationToken cancellationToken)
    {
        string[] args =
        [
            "-hide_banner", "-nostdin", "-loglevel", "error",
            "-f", "lavfi", "-i", "testsrc2=size=1920x1080:rate=30:duration=1",
            "-vf", tenBit ? "format=p010le" : "format=nv12",
            "-c:v", encoder, "-f", "null", "-",
        ];
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TestTimeout);
        var watch = Stopwatch.StartNew();
        try
        {
            var result = await ProcessRunner.RunAsync(ffmpegPath, args, timeout.Token).ConfigureAwait(false);
            var reason = result.ExitCode == 0 ? null : FirstLine(result.StandardError);
            return new EncoderTest(encoder, tenBit, result.ExitCode == 0, watch.Elapsed, reason);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new EncoderTest(encoder, tenBit, false, watch.Elapsed, "timed out");
        }
    }

    private static string? FirstLine(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault();
}
