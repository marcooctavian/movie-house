using MovieHouse.Media.FFmpeg;

namespace MovieHouse.Core.Tests;

public class FfmpegProgressParserTests
{
    private static List<FfmpegProgress> FeedAll(string output)
    {
        var parser = new FfmpegProgressParser();
        var reports = new List<FfmpegProgress>();
        foreach (var line in output.Split('\n'))
        {
            if (parser.Feed(line.TrimEnd('\r')) is { } report)
            {
                reports.Add(report);
            }
        }

        return reports;
    }

    [Fact]
    public void Reads_a_block_ending_in_progress_continue()
    {
        var reports = FeedAll("""
            frame=240
            fps=118.40
            stream_0_0_q=28.0
            bitrate=1543.2kbits/s
            total_size=1572912
            out_time_us=8150000
            out_time_ms=8150000
            out_time=00:00:08.150000
            dup_frames=0
            drop_frames=0
            speed=4.02x
            progress=continue
            """);

        var report = Assert.Single(reports);
        Assert.Equal(240, report.Frame);
        Assert.Equal(118.4, report.Fps);
        Assert.Equal(1572912, report.TotalSizeBytes);
        Assert.Equal(TimeSpan.FromSeconds(8.15), report.OutTime);
        Assert.Equal(4.02, report.Speed);
        Assert.False(report.IsEnd);
    }

    [Fact]
    public void Marks_the_last_block()
    {
        var reports = FeedAll("frame=10\nprogress=continue\nframe=20\nprogress=end\n");

        Assert.Equal(2, reports.Count);
        Assert.Equal(20, reports[1].Frame);
        Assert.True(reports[1].IsEnd);
    }

    [Fact]
    public void Treats_N_A_as_unknown()
    {
        var report = Assert.Single(FeedAll("frame=0\nfps=0.00\ntotal_size=N/A\nout_time_us=N/A\nspeed=N/A\nprogress=continue"));

        Assert.Null(report.TotalSizeBytes);
        Assert.Null(report.OutTime);
        Assert.Null(report.Speed);
    }

    [Fact]
    public void Treats_negative_out_time_as_unknown()
    {
        // ffmpeg reports a large negative out_time before the first packet is written.
        var report = Assert.Single(FeedAll("out_time_us=-9223372036854775807\nprogress=continue"));

        Assert.Null(report.OutTime);
    }

    [Fact]
    public void Ignores_blank_and_malformed_lines()
    {
        var parser = new FfmpegProgressParser();

        Assert.Null(parser.Feed(null));
        Assert.Null(parser.Feed(""));
        Assert.Null(parser.Feed("no separator here"));
        Assert.Null(parser.Feed("=value without key"));
    }

    [Fact]
    public void Keeps_values_from_earlier_blocks_when_a_key_is_missing()
    {
        var reports = FeedAll("total_size=1000\nprogress=continue\nframe=5\nprogress=continue");

        Assert.Equal(1000, reports[1].TotalSizeBytes);
    }
}
