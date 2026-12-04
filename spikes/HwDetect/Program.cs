// Spike: detect usable hardware encoders with a short test encode per encoder.
// Usage: dotnet run -- <path-to-ffmpeg.exe>
using System.Diagnostics;

var ffmpeg = args.Length > 0 ? args[0] : "ffmpeg";
string[] candidates =
[
    "h264_nvenc", "hevc_nvenc", "av1_nvenc",
    "h264_qsv", "hevc_qsv", "av1_qsv",
    "h264_amf", "hevc_amf", "av1_amf",
];

// Step 1: what was compiled in (cheap, but says nothing about the hardware).
var compiled = Run(ffmpeg, "-hide_banner -encoders", TimeSpan.FromSeconds(10)).Output;
Console.WriteLine($"{"encoder",-12} {"built in",-9} {"works",-6} {"time",7}  reason");

foreach (var enc in candidates)
{
    bool built = compiled.Contains($" {enc} ");
    if (!built) { Console.WriteLine($"{enc,-12} {"no",-9} {"-",-6} {"-",7}"); continue; }

    // Step 2: a 1-second 1080p test pattern through the encoder, output discarded.
    // QSV wants nv12 frames; NVENC and AMF accept yuv420p.
    var pix = enc.EndsWith("_qsv") ? "nv12" : "yuv420p";
    var argsLine = $"-hide_banner -nostdin -loglevel error -f lavfi -i testsrc2=size=1920x1080:rate=30:duration=1 " +
                   $"-pix_fmt {pix} -c:v {enc} -f null -";
    var sw = Stopwatch.StartNew();
    var r = Run(ffmpeg, argsLine, TimeSpan.FromSeconds(15));
    sw.Stop();
    var reason = r.ExitCode == 0 ? "" : FirstLine(r.Error);
    Console.WriteLine($"{enc,-12} {"yes",-9} {(r.ExitCode == 0 ? "yes" : "no"),-6} {sw.ElapsedMilliseconds,5}ms  {reason}");
}

static string FirstLine(string s) =>
    s.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault() ?? "";

static (int ExitCode, string Output, string Error) Run(string exe, string arguments, TimeSpan timeout)
{
    var psi = new ProcessStartInfo(exe, arguments)
    {
        RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true,
    };
    using var p = Process.Start(psi)!;
    var stdout = p.StandardOutput.ReadToEndAsync();
    var stderr = p.StandardError.ReadToEndAsync();
    if (!p.WaitForExit(timeout)) { p.Kill(entireProcessTree: true); return (-1, "", "timed out"); }
    return (p.ExitCode, stdout.Result, stderr.Result);
}
