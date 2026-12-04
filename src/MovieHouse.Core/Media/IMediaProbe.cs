namespace MovieHouse.Core.Media;

/// <summary>Reads what a media file contains.</summary>
public interface IMediaProbe
{
    /// <exception cref="MediaProbeException">The file can't be read as media.</exception>
    Task<MediaInfo> ProbeAsync(string path, CancellationToken cancellationToken = default);
}

/// <summary>The file could not be read as media. <see cref="Exception.Message"/> is safe to show to the user.</summary>
public sealed class MediaProbeException(string message, Exception? inner = null) : Exception(message, inner);
