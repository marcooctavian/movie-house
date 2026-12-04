using MovieHouse.Core.Encoding;
using MovieHouse.Core.Media;
using MovieHouse.Media.FFmpeg;

namespace MovieHouse.Core.Tests;

public class FfmpegArgumentsTests
{
    private const string Input = @"C:\in\a.mkv";
    private const string Output = @"C:\out\a (smaller).moviehouse-partial.mp4";

    private static MediaInfo Source(string? transfer = null) =>
        new(Input, 1, "matroska,webm", TimeSpan.FromSeconds(10), null, null,
            [new VideoStream(0, "h264", null, 3840, 2160, 60, "yuv420p10le", 10, transfer, null, 0, false, null, null, true, null)],
            [new AudioStream(1, "aac", 2, null, 48000, null, null, true, null)], [], []);

    private static EncodePlan Plan(VideoPlan? video, string container = "mp4", AudioPlan[]? audio = null, SubtitlePlan[]? subtitles = null) =>
        new(Input, @"C:\out\a (smaller).mp4", container, video, audio ?? [new AudioPlan(1, "aac", 128, 2)], subtitles ?? [], KeepChapters: true);

    private static string Joined(IReadOnlyList<string> args) => string.Join(' ', args);

    [Fact]
    public void Builds_a_hardware_HEVC_encode_with_progress_on_stdout()
    {
        var video = new VideoPlan(0, "hevc_nvenc", 1920, 1080, null, new ConstantQuality(29), false, false, false);
        var args = Assert.Single(FfmpegArguments.Build(Plan(video), Source(), Output, "pass"));

        Assert.Equal(
            "-hide_banner -loglevel error -progress pipe:1 -nostats -y -i C:\\in\\a.mkv -map 0:0 -map 0:1 -map_metadata 0 -map_chapters 0 " +
            "-c:v hevc_nvenc -vf scale=1920:1080:flags=lanczos,format=nv12 -rc vbr -cq 29 -b:v 0 -preset p5 -tag:v hvc1 " +
            "-c:a:0 aac -b:a:0 128k -ac:a:0 2 -movflags +faststart -f mp4 " + Output,
            Joined(args));
        Assert.Equal(Output, args[^1]);
    }

    [Fact]
    public void Tone_maps_HDR_to_SDR_and_tags_the_output_as_BT709()
    {
        var video = new VideoPlan(0, "libx264", null, null, 30, new ConstantQuality(23), false, true, false);
        var args = Joined(FfmpegArguments.Build(Plan(video), Source("smpte2084"), Output, "pass")[0]);

        Assert.Contains("-vf zscale=t=linear:npl=100,format=gbrpf32le,zscale=p=bt709,tonemap=tonemap=hable:desat=0,zscale=t=bt709:m=bt709:r=tv,fps=30,format=yuv420p", args, StringComparison.Ordinal);
        Assert.Contains("-color_primaries bt709 -color_trc bt709 -colorspace bt709", args, StringComparison.Ordinal);
        Assert.Contains("-crf 23 -preset medium", args, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("smpte2084")]
    [InlineData("arib-std-b67")]
    public void Keeps_HDR_tags_with_the_source_transfer(string transfer)
    {
        var video = new VideoPlan(0, "libx265", null, null, null, new ConstantQuality(22), true, false, true);
        var args = Joined(FfmpegArguments.Build(Plan(video), Source(transfer), Output, "pass")[0]);

        Assert.Contains("format=yuv420p10le", args, StringComparison.Ordinal);
        Assert.Contains($"-color_primaries bt2020 -color_trc {transfer} -colorspace bt2020nc", args, StringComparison.Ordinal);
        Assert.Contains("-x265-params log-level=error", args, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("h264_qsv", "-global_quality 24 -preset medium", "format=nv12")]
    [InlineData("hevc_amf", "-rc qvbr -qvbr_quality_level 24 -quality balanced", "format=nv12")]
    [InlineData("libsvtav1", "-crf 24 -preset 6", "format=yuv420p")]
    public void Uses_each_encoders_own_quality_mode(string encoder, string expected, string format)
    {
        var video = new VideoPlan(0, encoder, null, null, null, new ConstantQuality(24), false, false, false);
        var args = Joined(FfmpegArguments.Build(Plan(video), Source(), Output, "pass")[0]);

        Assert.Contains(expected, args, StringComparison.Ordinal);
        Assert.Contains(format, args, StringComparison.Ordinal);
    }

    [Fact]
    public void Runs_two_passes_for_a_size_target()
    {
        var video = new VideoPlan(0, "libx264", 1280, 720, null, new TargetBitrate(2_000_000, TwoPass: true), false, false, false);
        var passes = FfmpegArguments.Build(Plan(video), Source(), Output, @"C:\tmp\job1");

        Assert.Equal(2, passes.Count);
        var first = Joined(passes[0]);
        Assert.Contains("-b:v 2000000 -preset medium -pass 1 -passlogfile C:\\tmp\\job1 -an -sn -f null NUL", first, StringComparison.Ordinal);
        Assert.DoesNotContain(Output, first, StringComparison.Ordinal);
        Assert.Contains("-pass 2 -passlogfile C:\\tmp\\job1", Joined(passes[1]), StringComparison.Ordinal);
        Assert.Equal(Output, passes[1][^1]);
    }

    [Fact]
    public void Caps_peaks_for_a_single_pass_GPU_size_target()
    {
        var video = new VideoPlan(0, "h264_nvenc", null, null, null, new TargetBitrate(2_000_000, TwoPass: false), false, false, false);

        Assert.Contains("-b:v 2000000 -maxrate 3000000 -bufsize 4000000",
            Joined(Assert.Single(FfmpegArguments.Build(Plan(video), Source(), Output, "pass"))), StringComparison.Ordinal);
    }

    [Fact]
    public void Copies_streams_for_a_remux_and_generates_timestamps()
    {
        var plan = Plan(new VideoPlan(0, null, null, null, null, null, false, false, false), "mkv",
            [new AudioPlan(1, null, null, null)], [new SubtitlePlan(2, null)]);
        var args = Joined(Assert.Single(FfmpegArguments.Build(plan, Source(), @"C:\out\a.moviehouse-partial.mkv", "pass")));

        Assert.Contains("-fflags +genpts -i", args, StringComparison.Ordinal);
        Assert.Contains("-map 0:0 -map 0:1 -map 0:2", args, StringComparison.Ordinal);
        Assert.Contains("-c:v copy -c:a:0 copy -c:s:0 copy -f matroska", args, StringComparison.Ordinal);
        Assert.DoesNotContain("faststart", args, StringComparison.Ordinal);
    }

    [Fact]
    public void Uses_LAME_V0_when_mp3_has_no_bitrate_and_drops_chapters_for_audio()
    {
        var plan = new EncodePlan(Input, @"C:\out\a.mp3", "mp3", null, [new AudioPlan(1, "libmp3lame", null, 2)], [], KeepChapters: false);
        var args = Joined(Assert.Single(FfmpegArguments.Build(plan, Source(), @"C:\out\a.moviehouse-partial.mp3", "pass")));

        Assert.Contains("-map 0:1 -map_metadata 0 -map_chapters -1 -c:a:0 libmp3lame -q:a:0 0 -ac:a:0 2 -f mp3", args, StringComparison.Ordinal);
        Assert.DoesNotContain("-c:v", args, StringComparison.Ordinal);
    }

    [Fact]
    public void Numbers_audio_and_subtitle_options_per_output_track()
    {
        var plan = Plan(new VideoPlan(0, null, null, null, null, null, false, false, false), "mp4",
            [new AudioPlan(1, null, null, null), new AudioPlan(3, "aac", 192, null)], [new SubtitlePlan(4, "mov_text")]);
        var args = Joined(Assert.Single(FfmpegArguments.Build(plan, Source(), Output, "pass")));

        Assert.Contains("-c:a:0 copy -c:a:1 aac -b:a:1 192k -c:s:0 mov_text", args, StringComparison.Ordinal);
    }

    [Fact]
    public void Refuses_to_write_to_the_original()
    {
        var plan = Plan(new VideoPlan(0, null, null, null, null, null, false, false, false));

        Assert.Throws<ArgumentException>(() => FfmpegArguments.Build(plan, Source(), @"C:\IN\A.MKV", "pass"));
    }
}
