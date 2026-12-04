namespace MovieHouse.Media.FFmpeg;

/// <summary>One progress report from <c>ffmpeg -progress pipe:1</c>. Values ffmpeg reports as N/A are null.</summary>
/// <param name="Frame">Frames written so far.</param>
/// <param name="Fps">Encoding speed in frames per second.</param>
/// <param name="TotalSizeBytes">Bytes written to the output so far.</param>
/// <param name="OutTime">Position reached in the output.</param>
/// <param name="Speed">Encoding speed relative to real time (2.0 = twice as fast as playback).</param>
/// <param name="IsEnd">True on the last report, when ffmpeg has finished.</param>
public sealed record FfmpegProgress(
    long? Frame,
    double? Fps,
    long? TotalSizeBytes,
    TimeSpan? OutTime,
    double? Speed,
    bool IsEnd);
