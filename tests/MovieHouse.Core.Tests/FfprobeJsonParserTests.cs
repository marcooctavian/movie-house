using MovieHouse.Core.Media;
using MovieHouse.Media.FFmpeg;

namespace MovieHouse.Core.Tests;

public class FfprobeJsonParserTests
{
    private static MediaInfo Load(string name) =>
        FfprobeJsonParser.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Probe", name + ".json")), name);

    [Fact]
    public void Reads_an_h264_mp4()
    {
        var info = Load("h264_1080p30");

        Assert.Equal(13811389, info.SizeBytes);
        Assert.StartsWith("mov,mp4", info.Container);
        var video = Assert.IsType<VideoStream>(info.MainVideo);
        Assert.Equal(("h264", 1920, 1080), (video.Codec, video.Width, video.Height));
        Assert.Equal(30, video.FrameRate);
        Assert.Equal(8, video.BitDepth);
        Assert.False(video.IsHdr);
        Assert.Single(info.Audio);
        Assert.False(info.IsAudioOnly);
    }

    [Fact]
    public void Reads_hdr10_and_10_bit_from_the_pixel_format()
    {
        var video = Load("hevc10_hdr10_2160p60").MainVideo!;

        Assert.Equal(("hevc", "Main 10", 3840, 2160), (video.Codec, video.Profile, video.Width, video.Height));
        Assert.Equal(10, video.BitDepth);
        Assert.Equal(60, video.FrameRate);
        Assert.Equal("smpte2084", video.ColorTransfer);
        Assert.Equal("bt2020", video.ColorPrimaries);
        Assert.True(video.IsHdr);
    }

    [Fact]
    public void Reads_tracks_languages_titles_dispositions_and_chapters_from_mkv()
    {
        var info = Load("mkv_multi");

        Assert.Equal("matroska,webm", info.Container);
        Assert.Equal(TimeSpan.FromSeconds(6.023), info.Duration);
        Assert.Equal(24000.0 / 1001, info.MainVideo!.FrameRate!.Value, 6);

        Assert.Equal(2, info.Audio.Count);
        Assert.Equal(("aac", 6, "5.1", "eng", "Surround", true), (info.Audio[0].Codec, info.Audio[0].Channels, info.Audio[0].ChannelLayout, info.Audio[0].Language, info.Audio[0].Title, info.Audio[0].IsDefault));
        Assert.Equal(("opus", "deu", false), (info.Audio[1].Codec, info.Audio[1].Language, info.Audio[1].IsDefault));

        var subtitle = Assert.Single(info.Subtitles);
        Assert.Equal(("subrip", "eng", true, false), (subtitle.Codec, subtitle.Language, subtitle.IsForced, subtitle.IsImageBased));

        Assert.Equal(2, info.Chapters.Count);
        Assert.Equal(new Chapter(TimeSpan.Zero, TimeSpan.FromSeconds(3), "Opening"), info.Chapters[0]);
        Assert.Equal("Ending", info.Chapters[1].Title);
    }

    [Fact]
    public void Treats_und_language_as_unknown()
    {
        Assert.Null(Load("h264_1080p30").Audio[0].Language);
    }

    [Fact]
    public void Reads_audio_only_files()
    {
        var info = Load("audio_only");

        Assert.True(info.IsAudioOnly);
        Assert.Null(info.MainVideo);
        Assert.Equal("Test tone", info.Title);
        Assert.Equal(192000, info.Audio[0].BitRate);
    }

    [Fact]
    public void Swaps_display_size_for_rotated_video()
    {
        var video = Load("portrait_rot").MainVideo!;

        Assert.Equal(90, video.Rotation);
        Assert.Equal((1280, 720), (video.Width, video.Height));
        Assert.Equal((720, 1280), (video.DisplayWidth, video.DisplayHeight));
    }

    [Theory]
    [InlineData(-90, 270)]
    [InlineData(180, 180)]
    [InlineData(-180, 180)]
    [InlineData(89.97, 90)]
    public void Normalises_rotation(double reported, int expected)
    {
        var json = $$"""
            {"format": {"format_name": "mov"}, "streams": [{"index": 0, "codec_type": "video", "codec_name": "h264", "width": 1920, "height": 1080,
              "side_data_list": [{"side_data_type": "Display Matrix", "rotation": {{reported.ToString(System.Globalization.CultureInfo.InvariantCulture)}}}]}]}
            """;

        Assert.Equal(expected, FfprobeJsonParser.Parse(json, "x").MainVideo!.Rotation);
    }

    [Fact]
    public void Uses_matroska_statistics_tags_and_the_longest_stream_when_the_format_has_no_values()
    {
        var json = """
            {"format": {"format_name": "matroska,webm"}, "streams": [
              {"index": 0, "codec_type": "video", "codec_name": "hevc", "width": 1920, "height": 1080, "pix_fmt": "yuv420p10le", "duration": "60.5", "tags": {"BPS": "4500000"}},
              {"index": 1, "codec_type": "audio", "codec_name": "eac3", "channels": 6, "duration": "61.0", "tags": {"BPS-eng": "640000", "BPS": "640000"}}]}
            """;

        var info = FfprobeJsonParser.Parse(json, "x", fileSize: 1234);

        Assert.Equal(1234, info.SizeBytes);
        Assert.Equal(TimeSpan.FromSeconds(61), info.Duration);
        Assert.Equal(4500000, info.MainVideo!.BitRate);
        Assert.Equal(10, info.MainVideo.BitDepth);
        Assert.Equal(640000, info.Audio[0].BitRate);
    }

    [Fact]
    public void Ignores_cover_art_when_choosing_the_main_video()
    {
        var json = """
            {"format": {"format_name": "mp3"}, "streams": [
              {"index": 0, "codec_type": "audio", "codec_name": "mp3", "channels": 2},
              {"index": 1, "codec_type": "video", "codec_name": "mjpeg", "width": 500, "height": 500, "disposition": {"attached_pic": 1}}]}
            """;

        var info = FfprobeJsonParser.Parse(json, "x");

        Assert.True(info.IsAudioOnly);
        Assert.True(Assert.Single(info.Video).IsCoverArt);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{}")]
    public void Rejects_output_that_is_not_ffprobe_json(string json)
    {
        var e = Assert.Throws<MediaProbeException>(() => FfprobeJsonParser.Parse(json, "x"));
        Assert.False(string.IsNullOrWhiteSpace(e.Message));
    }
}
