using System.Text.Json;
using JobExpansion.Domain;
using JobExpansion.Repositories;

namespace JobExpansion.Adapters.Json;

public sealed class JsonJobDefinitionRepository(string definitionsRoot) : IJobDefinitionRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public IReadOnlyList<JobDefinition> Load()
    {
        if (!Directory.Exists(definitionsRoot))
            throw new DirectoryNotFoundException($"Job definition directory not found: {definitionsRoot}");

        var paths = Directory.GetFiles(definitionsRoot, "*.json")
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase);
        var definitions = new List<JobDefinition>();

        foreach (var path in paths)
        {
            try
            {
                var definition = JsonSerializer.Deserialize<JobDefinition>(File.ReadAllText(path), JsonOptions);
                definitions.Add(definition ?? throw new InvalidDataException("JSON content was null."));
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException(
                    $"Could not parse job definition '{Path.GetFileName(path)}': {exception.Message}",
                    exception);
            }
        }

        return definitions;
    }
}
