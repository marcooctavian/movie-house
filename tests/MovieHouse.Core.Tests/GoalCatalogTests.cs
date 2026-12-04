using MovieHouse.Core.Goals;

namespace MovieHouse.Core.Tests;

public class GoalCatalogTests
{
    private const string Valid = """
        {"id": "x", "order": 1, "name": "X", "description": "d", "kind": "video", "container": "mp4", "subtitles": "none",
         "video": {"codecs": ["h264"], "quality": "balanced", "hdr": "toSdr", "preferHardware": true},
         "audio": {"codec": "aac", "bitrateKbps": 128}}
        """;

    [Fact]
    public void Parses_a_goal_with_optional_fields_left_out()
    {
        var goal = GoalCatalog.Parse(Valid, "x.json");

        Assert.Equal(GoalKind.Video, goal.Kind);
        Assert.Equal([VideoCodec.H264], goal.Video!.Codecs);
        Assert.Null(goal.Video.MaxLongEdge);
        Assert.Equal(AudioTracks.Main, goal.Audio!.Tracks);
        Assert.Null(goal.Suffix);
    }

    [Theory]
    [InlineData("\"quality\": \"balanced\", ", "", "needs \"quality\" or \"targetSizeMB\"")]
    [InlineData("\"codecs\": [\"h264\"]", "\"codecs\": [\"h266\"]", "codecs")]
    [InlineData("\"name\": \"X\", ", "", "name")]
    [InlineData("\"audio\": {", "\"unused\": {", "needs \"audio\"")]
    public void Rejects_invalid_goals_naming_the_file(string replace, string with, string expected)
    {
        var e = Assert.Throws<InvalidDataException>(() => GoalCatalog.Parse(Valid.Replace(replace, with, StringComparison.Ordinal), "broken.json"));

        Assert.StartsWith("broken.json: ", e.Message, StringComparison.Ordinal);
        Assert.Contains(expected, e.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Rejects_two_goals_with_the_same_id()
    {
        var folder = Directory.CreateTempSubdirectory("moviehouse-goals-");
        try
        {
            File.WriteAllText(Path.Combine(folder.FullName, "a.json"), Valid);
            File.WriteAllText(Path.Combine(folder.FullName, "b.json"), Valid);

            Assert.Contains("'x'", Assert.Throws<InvalidDataException>(() => GoalCatalog.Load(folder.FullName)).Message, StringComparison.Ordinal);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void Every_shipped_goal_has_a_name_and_description_and_valid_settings()
    {
        var catalog = GoalCatalog.Load(Path.Combine(AppContext.BaseDirectory, "presets"));

        Assert.All(catalog.Goals, g =>
        {
            Assert.False(string.IsNullOrWhiteSpace(g.Name));
            Assert.EndsWith(".", g.Description, StringComparison.Ordinal);
        });
        Assert.Equal(catalog.Goals.Count, catalog.Goals.Select(g => g.Order).Distinct().Count());
    }
}
