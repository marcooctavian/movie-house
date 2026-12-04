using MovieHouse.Core.Encoding;
using MovieHouse.Core.Goals;
using MovieHouse.Core.Media;

namespace MovieHouse.Core.Tests;

public class PlanResolverTests
{
    private static readonly GoalCatalog Catalog = GoalCatalog.Load(Path.Combine(AppContext.BaseDirectory, "presets"));
    private static readonly HardwareInfo AllGpu = new(
        new HashSet<string> { "h264_nvenc", "hevc_nvenc", "av1_nvenc" },
        new HashSet<string> { "hevc_nvenc", "av1_nvenc" });
    private static readonly HardwareInfo IntelEightBitOnly = new(
        new HashSet<string> { "h264_qsv", "hevc_qsv" }, new HashSet<string>());

    private const string Input = @"C:\Videos\Holiday.mkv";

    private static AudioStream Audio(int index = 1, string codec = "aac", int channels = 2, bool isDefault = true, string? language = null) =>
        new(index, codec, channels, null, 48000, language, null, isDefault, 128_000);

    private static MediaInfo Clip(
        int width = 1920, int height = 1080, double fps = 30, int bitDepth = 8, string? transfer = null, int rotation = 0,
        double seconds = 60, AudioStream[]? audio = null, SubtitleStream[]? subtitles = null, string container = "matroska,webm",
        bool noVideo = false, string videoCodec = "h264") =>
        new(Input, 100_000_000, container, seconds > 0 ? TimeSpan.FromSeconds(seconds) : null, 8_000_000, null,
            noVideo ? [] : [new VideoStream(0, videoCodec, null, width, height, fps, bitDepth > 8 ? "yuv420p10le" : "yuv420p", bitDepth,
                transfer, transfer is null ? null : "bt2020", rotation, false, null, null, true, null)],
            audio ?? [Audio()], subtitles ?? [], []);

    private static PlanResult Resolve(MediaInfo source, string goalId, HardwareInfo? hardware = null, PlanOptions? options = null,
        Func<string, bool>? exists = null) =>
        PlanResolver.Resolve(source, Catalog[goalId], hardware ?? HardwareInfo.None, options ?? new PlanOptions(), exists ?? (_ => false));

    private static EncodePlan Plan(MediaInfo source, string goalId, HardwareInfo? hardware = null, PlanOptions? options = null)
    {
        var result = Resolve(source, goalId, hardware, options);
        Assert.Null(result.Problem);
        return Assert.IsType<EncodePlan>(result.Plan);
    }

    [Fact]
    public void Ships_the_ten_MVP_goals_in_order()
    {
        Assert.Equal(
            ["smaller", "phone", "tv", "discord", "email", "web", "archive", "remux", "extract-audio", "convert-audio"],
            Catalog.Goals.Select(g => g.Id));
    }

    [Fact]
    public void Smaller_uses_the_GPU_and_HEVC_when_available()
    {
        var plan = Plan(Clip(), "smaller", AllGpu);

        Assert.Equal("hevc_nvenc", plan.Video!.Encoder);
        Assert.True(plan.Video.IsHardware);
        Assert.Equal(new ConstantQuality(29), plan.Video.Rate);
        Assert.Equal(@"C:\Videos\Holiday (smaller).mp4", plan.OutputPath);
    }

    [Fact]
    public void Prefers_a_GPU_encoder_for_a_second_choice_codec_over_the_processor()
    {
        var hardware = new HardwareInfo(new HashSet<string> { "h264_amf" }, new HashSet<string>());

        Assert.Equal("h264_amf", Plan(Clip(), "smaller", hardware).Video!.Encoder);
    }

    [Fact]
    public void Falls_back_to_the_processor_and_says_so()
    {
        var result = Resolve(Clip(), "smaller");

        Assert.Equal("libx265", result.Plan!.Video!.Encoder);
        Assert.Contains(result.Notes, n => n.Contains("processor", StringComparison.Ordinal));
    }

    [Fact]
    public void Keeps_HDR_in_HEVC_on_a_GPU_that_encodes_10_bit()
    {
        var plan = Plan(Clip(3840, 2160, 60, bitDepth: 10, transfer: "smpte2084"), "tv", AllGpu);

        Assert.Equal("hevc_nvenc", plan.Video!.Encoder);
        Assert.True(plan.Video.KeepHdr);
        Assert.True(plan.Video.TenBit);
        Assert.False(plan.Video.ToneMapToSdr);
        Assert.Null(plan.Video.Width);
    }

    [Fact]
    public void Does_not_send_10_bit_HDR_to_a_GPU_that_only_encodes_8_bit()
    {
        var plan = Plan(Clip(3840, 2160, 60, bitDepth: 10, transfer: "smpte2084"), "tv", IntelEightBitOnly);

        // HEVC 10-bit is not possible on this GPU; H.264 on the GPU is, but H.264 can't carry HDR.
        Assert.Equal("h264_qsv", plan.Video!.Encoder);
        Assert.True(plan.Video.ToneMapToSdr);
        Assert.False(plan.Video.TenBit);
    }

    [Fact]
    public void Phone_converts_HDR_to_SDR_and_scales_4K_to_1080p()
    {
        var result = Resolve(Clip(3840, 2160, 60, bitDepth: 10, transfer: "smpte2084"), "phone", AllGpu);
        var video = result.Plan!.Video!;

        Assert.Equal("h264_nvenc", video.Encoder);
        Assert.True(video.ToneMapToSdr);
        Assert.False(video.KeepHdr);
        Assert.Equal((1920, 1080), (video.Width, video.Height));
        Assert.Contains(result.Notes, n => n.Contains("HDR", StringComparison.Ordinal));
    }

    [Fact]
    public void Scales_portrait_video_by_its_long_edge()
    {
        // A phone video stored 3840x2160 with a 90 degree rotation is shown 2160x3840.
        var video = Plan(Clip(3840, 2160, rotation: 90), "phone", AllGpu).Video!;

        Assert.Equal((1080, 1920), (video.Width, video.Height));
    }

    [Fact]
    public void Caps_high_frame_rates()
    {
        Assert.Equal(60, Plan(Clip(fps: 120), "phone", AllGpu).Video!.MaxFrameRate);
        Assert.Null(Plan(Clip(fps: 59.94), "phone", AllGpu).Video!.MaxFrameRate);
    }

    [Fact]
    public void Never_scales_up()
    {
        Assert.Null(Plan(Clip(1280, 720), "tv", AllGpu).Video!.Width);
    }

    [Fact]
    public void Discord_fits_10_MB_with_two_pass_x264()
    {
        var plan = Plan(Clip(seconds: 30), "discord", AllGpu);
        var rate = Assert.IsType<TargetBitrate>(plan.Video!.Rate);

        Assert.Equal("libx264", plan.Video.Encoder);
        Assert.True(rate.TwoPass);
        Assert.True(plan.IsTwoPass);
        // 10 MB * 0.95 over 30 s, minus 96 kb/s audio.
        Assert.Equal((long)((10_000_000 * 8 * 0.95 / 30) - 96_000), rate.BitsPerSecond);
        var totalBytes = ((rate.BitsPerSecond + 96_000) * 30) / 8;
        Assert.True(totalBytes < 10_000_000);
        Assert.Equal(1, Assert.Single(plan.Audio).Channels ?? 1);
    }

    [Fact]
    public void Lowers_resolution_and_frame_rate_when_the_size_target_is_tight()
    {
        // 2 minutes in 10 MB leaves about 540 kb/s for video.
        var video = Plan(Clip(fps: 60, seconds: 120), "discord").Video!;

        Assert.Equal((852, 480), (video.Width, video.Height));
        Assert.Equal(30, video.MaxFrameRate);
    }

    [Fact]
    public void Refuses_a_size_target_that_cannot_be_watchable()
    {
        var result = Resolve(Clip(seconds: 3600), "discord");

        Assert.Null(result.Plan);
        Assert.Contains("too long", result.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Refuses_a_size_target_when_the_length_is_unknown()
    {
        Assert.Contains("how long", Resolve(Clip(seconds: 0), "email").Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Refuses_video_goals_for_audio_only_files()
    {
        Assert.Contains("no picture", Resolve(Clip(noVideo: true), "smaller").Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Main_track_goals_keep_the_default_audio_track_only()
    {
        var source = Clip(audio: [Audio(1, isDefault: false, language: "deu"), Audio(2, isDefault: true, language: "eng")]);

        Assert.Equal(2, Assert.Single(Plan(source, "phone", AllGpu).Audio).StreamIndex);
    }

    [Fact]
    public void TV_keeps_every_track_copying_what_TVs_play_and_converting_the_rest()
    {
        var source = Clip(audio: [Audio(1, "eac3", 6), Audio(2, "truehd", 8, isDefault: false), Audio(3, "opus", 2, isDefault: false)]);
        var audio = Plan(source, "tv", AllGpu).Audio;

        Assert.Equal(3, audio.Count);
        Assert.True(audio[0].IsCopy);
        Assert.Equal(new AudioPlan(2, "aac", 384, 6), audio[1]);
        Assert.Equal(new AudioPlan(3, "aac", 192, null), audio[2]);
    }

    [Fact]
    public void Downmixes_surround_to_stereo_for_phones()
    {
        Assert.Equal(new AudioPlan(1, "aac", 160, 2), Assert.Single(Plan(Clip(audio: [Audio(1, "ac3", 6)]), "phone", AllGpu).Audio));
    }

    [Fact]
    public void Converts_text_subtitles_for_mp4_and_leaves_out_picture_subtitles()
    {
        var source = Clip(subtitles: [new SubtitleStream(2, "subrip", false, "eng", null, true), new SubtitleStream(3, "hdmv_pgs_subtitle", false, "eng", null, false)]);
        var result = Resolve(source, "smaller", AllGpu);

        Assert.Equal(new SubtitlePlan(2, "mov_text"), Assert.Single(result.Plan!.Subtitles));
        Assert.Contains(result.Notes, n => n.Contains("Picture-based subtitles", StringComparison.Ordinal));
    }

    [Fact]
    public void Archive_uses_AV1_keeps_everything_and_writes_mkv()
    {
        var source = Clip(3840, 2160, bitDepth: 10, transfer: "smpte2084",
            audio: [Audio(1, "truehd", 8), Audio(2, "ac3", 2, isDefault: false)],
            subtitles: [new SubtitleStream(3, "hdmv_pgs_subtitle", false, "eng", null, false)]);
        var plan = Plan(source, "archive", AllGpu);

        Assert.Equal(("libsvtav1", "mkv"), (plan.Video!.Encoder, plan.Container));
        Assert.Equal(new ConstantQuality(22), plan.Video.Rate);
        Assert.True(plan.Video.KeepHdr);
        Assert.All(plan.Audio, a => Assert.True(a.IsCopy));
        Assert.Equal(2, plan.Audio.Count);
        Assert.Equal(new SubtitlePlan(3, null), Assert.Single(plan.Subtitles));
        Assert.EndsWith("Holiday (archive).mkv", plan.OutputPath, StringComparison.Ordinal);
    }

    [Fact]
    public void Remux_copies_everything_into_mp4_when_it_fits()
    {
        var plan = Plan(Clip(subtitles: [new SubtitleStream(2, "subrip", false, null, null, false)]), "remux");

        Assert.Equal("mp4", plan.Container);
        Assert.True(plan.Video!.IsCopy);
        Assert.All(plan.Audio, a => Assert.True(a.IsCopy));
        Assert.Equal(new SubtitlePlan(2, "mov_text"), Assert.Single(plan.Subtitles));
        Assert.Equal(@"C:\Videos\Holiday (copy).mp4", plan.OutputPath);
    }

    [Fact]
    public void Remux_uses_mkv_for_mp4_sources_and_tracks_mp4_cannot_hold()
    {
        Assert.Equal("mkv", Plan(Clip(container: "mov,mp4,m4a,3gp,3g2,mj2"), "remux").Container);
        Assert.Equal("mkv", Plan(Clip(audio: [Audio(1, "truehd", 8)]), "remux").Container);
    }

    [Fact]
    public void Remux_refuses_mp4_when_a_track_cannot_go_in()
    {
        var result = Resolve(Clip(audio: [Audio(1, "dts", 6)]), "remux", options: new PlanOptions(Container: "mp4"));

        Assert.Contains("MKV", result.Problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("aac", "m4a")]
    [InlineData("mp3", "mp3")]
    [InlineData("opus", "opus")]
    [InlineData("flac", "flac")]
    [InlineData("eac3", "eac3")]
    [InlineData("pcm_s24le", "wav")]
    [InlineData("truehd", "mka")]
    public void Extract_audio_keeps_the_codec_in_a_matching_file_type(string codec, string container)
    {
        var plan = Plan(Clip(audio: [Audio(1, codec)]), "extract-audio");

        Assert.Equal(container, plan.Container);
        Assert.True(Assert.Single(plan.Audio).IsCopy);
        Assert.Null(plan.Video);
        Assert.Equal($@"C:\Videos\Holiday.{container}", plan.OutputPath);
    }

    [Fact]
    public void Convert_audio_defaults_to_mp3_stereo()
    {
        var plan = Plan(Clip(noVideo: true, audio: [Audio(1, "flac", 6)]), "convert-audio");

        Assert.Equal("mp3", plan.Container);
        Assert.Equal(new AudioPlan(1, "libmp3lame", null, 2), Assert.Single(plan.Audio));
    }

    [Theory]
    [InlineData(AudioCodec.Aac, "m4a", "aac", 256)]
    [InlineData(AudioCodec.Opus, "opus", "libopus", 160)]
    [InlineData(AudioCodec.Flac, "flac", "flac", null)]
    [InlineData(AudioCodec.Pcm, "wav", "pcm_s16le", null)]
    public void Convert_audio_to_a_chosen_format(AudioCodec format, string container, string encoder, int? bitrate)
    {
        var plan = Plan(Clip(), "convert-audio", options: new PlanOptions(AudioFormat: format));

        Assert.Equal(container, plan.Container);
        Assert.Equal(new AudioPlan(1, encoder, bitrate, null), Assert.Single(plan.Audio));
    }

    [Fact]
    public void Never_writes_over_the_original_or_an_existing_file()
    {
        var source = Clip(noVideo: true, audio: [Audio(1, "mp3")]) with { Path = @"C:\Music\Song.mp3" };
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { @"C:\Music\Song (2).mp3" };

        var result = Resolve(source, "extract-audio", exists: existing.Contains);

        Assert.Equal(@"C:\Music\Song (3).mp3", result.Plan!.OutputPath);
    }

    [Fact]
    public void Numbers_the_name_when_the_output_already_exists()
    {
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { @"C:\Videos\Holiday (smaller).mp4" };

        var result = Resolve(Clip(), "smaller", AllGpu, exists: existing.Contains);

        Assert.Equal(@"C:\Videos\Holiday (smaller 2).mp4", result.Plan!.OutputPath);
    }

    [Fact]
    public void Saves_to_a_chosen_folder()
    {
        var plan = Plan(Clip(), "phone", AllGpu, new PlanOptions(OutputFolder: @"D:\Out"));

        Assert.Equal(@"D:\Out\Holiday (phone).mp4", plan.OutputPath);
    }

    [Theory]
    [InlineData(3840, 2160, 1920, 1080, 1920, 1080)]
    [InlineData(1920, 1080, 1920, 1080, null, null)]
    [InlineData(1440, 1080, 1920, 720, 960, 720)]
    [InlineData(1918, 1078, 1280, 720, 1280, 720)]
    public void Fits_sizes_to_even_numbers(int w, int h, int maxLong, int maxShort, int? expectedW, int? expectedH)
    {
        Assert.Equal((expectedW, expectedH), PlanResolver.FitSize(w, h, maxLong, maxShort));
    }
}
