using System.Globalization;

namespace MovieHouse.Media.FFmpeg;

/// <summary>
/// Reads the <c>key=value</c> lines that <c>ffmpeg -progress pipe:1</c> writes. Each block ends with
/// <c>progress=continue</c> or <c>progress=end</c>; <see cref="Feed"/> returns a report at that line.
/// </summary>
public sealed class FfmpegProgressParser
{
    private long? _frame;
    private double? _fps;
    private long? _totalSize;
    private TimeSpan? _outTime;
    private double? _speed;

    /// <summary>Feeds one line of output. Returns a report when the line ends a block, otherwise null.</summary>
    public FfmpegProgress? Feed(string? line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        var separator = line.IndexOf('=');
        if (separator <= 0)
        {
            return null;
        }

        var key = line[..separator].Trim();
        var value = line[(separator + 1)..].Trim();

        switch (key)
        {
            case "frame":
                _frame = ParseLong(value);
                break;
            case "fps":
                _fps = ParseDouble(value);
                break;
            case "total_size":
                _totalSize = ParseLong(value);
                break;
            case "out_time_us":
                // out_time_ms is also microseconds (an old naming mistake in ffmpeg); out_time_us is the clear one.
                var microseconds = ParseLong(value);
                _outTime = microseconds is >= 0 ? TimeSpan.FromMicroseconds(microseconds.Value) : null;
                break;
            case "speed":
                _speed = ParseDouble(value.EndsWith('x') ? value[..^1] : value);
                break;
            case "progress":
                return new FfmpegProgress(_frame, _fps, _totalSize, _outTime, _speed, IsEnd: value == "end");
        }

        return null;
    }

    private static long? ParseLong(string value) =>
        long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : null;

    private static double? ParseDouble(string value) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? result : null;
}
