using System.Text.Json;
using System.Text.Json.Serialization;

namespace MovieHouse.Core.Goals;

/// <summary>The goals shown on the Home screen, in display order.</summary>
public sealed class GoalCatalog
{
    private static readonly JsonSerializerOptions Options = new(GoalJsonContext.Default.Options);

    private GoalCatalog(IReadOnlyList<Goal> goals) => Goals = goals;

    public IReadOnlyList<Goal> Goals { get; }

    public Goal this[string id] =>
        Goals.FirstOrDefault(g => g.Id == id) ?? throw new KeyNotFoundException($"No goal with id '{id}'.");

    /// <summary>Loads every <c>*.json</c> goal in a folder (the schema file is skipped).</summary>
    /// <exception cref="InvalidDataException">A file is not a valid goal.</exception>
    public static GoalCatalog Load(string folder)
    {
        var goals = new List<Goal>();
        foreach (var file in Directory.EnumerateFiles(folder, "*.json").Where(f => !f.EndsWith(".schema.json", StringComparison.OrdinalIgnoreCase)))
        {
            goals.Add(Parse(File.ReadAllText(file), Path.GetFileName(file)));
        }

        var duplicate = goals.GroupBy(g => g.Id).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidDataException($"Two goals have the id '{duplicate.Key}'.");
        }

        return new GoalCatalog([.. goals.OrderBy(g => g.Order)]);
    }

    /// <exception cref="InvalidDataException">The JSON is not a valid goal.</exception>
    public static Goal Parse(string json, string source)
    {
        Goal? goal;
        try
        {
            goal = JsonSerializer.Deserialize(json, (System.Text.Json.Serialization.Metadata.JsonTypeInfo<Goal>)Options.GetTypeInfo(typeof(Goal)));
        }
        catch (JsonException e)
        {
            throw new InvalidDataException($"{source}: {e.Message}", e);
        }

        if (goal is null)
        {
            throw new InvalidDataException($"{source}: empty goal.");
        }

        var problem = goal.Kind switch
        {
            GoalKind.Video when goal.Video is null => "a video goal needs \"video\"",
            GoalKind.Video when goal.Video.Quality is null && goal.Video.TargetSizeMB is null => "\"video\" needs \"quality\" or \"targetSizeMB\"",
            GoalKind.Video when goal.Audio is null => "a video goal needs \"audio\"",
            GoalKind.ExtractAudio or GoalKind.ConvertAudio when goal.Audio is null => "an audio goal needs \"audio\"",
            _ => null,
        };
        return problem is null ? goal : throw new InvalidDataException($"{source}: {problem}.");
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, ReadCommentHandling = JsonCommentHandling.Skip,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip, RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true,
    UseStringEnumConverter = true)]
[JsonSerializable(typeof(Goal))]
internal sealed partial class GoalJsonContext : JsonSerializerContext;
