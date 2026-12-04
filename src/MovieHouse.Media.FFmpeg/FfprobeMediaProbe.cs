using System.ComponentModel;
using MovieHouse.Core.Media;

namespace MovieHouse.Media.FFmpeg;

/// <summary>Reads media files with ffprobe, run as a separate process.</summary>
public sealed class FfprobeMediaProbe(string ffprobePath) : IMediaProbe
{
    public async Task<MediaInfo> ProbeAsync(string path, CancellationToken cancellationToken = default)
    {
        var file = new FileInfo(path);
        if (!file.Exists)
        {
            throw new MediaProbeException("The file can't be found. It may have been moved or deleted.");
        }

        ProcessResult result;
        try
        {
            result = await ProcessRunner.RunAsync(ffprobePath, [.. FfprobeJsonParser.Arguments, file.FullName], cancellationToken).ConfigureAwait(false);
        }
        catch (Win32Exception e)
        {
            throw new MediaProbeException("Movie House's video engine is missing. Reinstall Movie House.", e);
        }

        if (result.ExitCode != 0)
        {
            throw new MediaProbeException("This file can't be read. It may be damaged, or not a video or audio file.",
                new InvalidOperationException(result.StandardError.Trim()));
        }

        return FfprobeJsonParser.Parse(result.StandardOutput, file.FullName, file.Length);
    }
}
