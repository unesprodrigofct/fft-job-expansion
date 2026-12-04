using JobExpansion.Core;
using JobExpansion.Domain;
using JobExpansion.Repositories;

namespace JobExpansion.Services;

public sealed class JobDefinitionService(IJobDefinitionRepository repository)
{
    public IReadOnlyList<JobDefinition> LoadAndValidate(IJobModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        ArgumentException.ThrowIfNullOrWhiteSpace(module.PackageId);

        var definitions = repository.Load();
        var errors = Validate(module.PackageId, definitions);
        if (errors.Count > 0)
        {
            throw new InvalidDataException(
                $"Invalid job definitions for package '{module.PackageId}':{Environment.NewLine}- " +
                string.Join($"{Environment.NewLine}- ", errors));
        }

        return definitions;
    }

    public static IReadOnlyList<string> Validate(
        string packageId,
        IReadOnlyList<JobDefinition> definitions)
    {
        var errors = new List<string>();
        if (definitions.Count == 0)
            errors.Add("No job definitions were found.");

        foreach (var definition in definitions)
        {
            if (definition.SchemaVersion != 2)
                errors.Add($"{definition.JobKey}: unsupported schema version {definition.SchemaVersion}.");

            if (string.IsNullOrWhiteSpace(definition.JobKey) ||
                string.IsNullOrWhiteSpace(definition.DisplayName) ||
                string.IsNullOrWhiteSpace(definition.SourceCharacter) ||
                string.IsNullOrWhiteSpace(definition.SourceCommand))
            {
                errors.Add("A definition is missing required identity or source fields.");
            }

            if (definition.UnlockRequirements.Count is 1 or > 4)
                errors.Add($"{definition.DisplayName}: define either no provisional requirements or 2–4 requirements.");

            if (definition.TargetJobRecords.Any(x => x.JobId < 0 || x.CommandId < 0))
                errors.Add($"{definition.DisplayName}: target job and command IDs cannot be negative.");

            var abilityReferences = definition.ReactionAbilities
                .Concat(definition.SupportAbilities)
                .Concat(definition.MovementAbilities)
                .Concat(definition.TargetJobRecords.SelectMany(x => x.CommandAbilities))
                .Concat(definition.TargetJobRecords.SelectMany(x => x.InnateAbilities));
            if (abilityReferences.Any(x => x.Id < 0 || string.IsNullOrWhiteSpace(x.Name)))
                errors.Add($"{definition.DisplayName}: ability references need a non-negative ID and a name.");

            if (definition.UnlockRequirements.Any(x =>
                    string.IsNullOrWhiteSpace(x.Job) || x.JobLevel is < 1 or > 8))
            {
                errors.Add($"{definition.DisplayName}: each prerequisite needs a job and a level from 1 to 8.");
            }
        }

        foreach (var duplicateKey in definitions
                     .Where(x => !string.IsNullOrWhiteSpace(x.JobKey))
                     .GroupBy(x => x.JobKey, StringComparer.OrdinalIgnoreCase)
                     .Where(x => x.Count() > 1))
        {
            errors.Add($"Duplicate job key in package '{packageId}': {duplicateKey.Key}.");
        }

        errors.AddRange(FindUnlockCycles(definitions));
        return errors;
    }

    private static IEnumerable<string> FindUnlockCycles(IReadOnlyList<JobDefinition> definitions)
    {
        var byName = definitions
            .Where(x => !string.IsNullOrWhiteSpace(x.DisplayName))
            .GroupBy(x => x.DisplayName, StringComparer.OrdinalIgnoreCase)
            .Where(x => x.Count() == 1)
            .ToDictionary(x => x.Key, x => x.Single(), StringComparer.OrdinalIgnoreCase);
        var state = new Dictionary<string, VisitState>(StringComparer.OrdinalIgnoreCase);
        var path = new List<string>();
        var reported = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var name in byName.Keys)
            Visit(name);

        return reported.Select(x => $"Unlock dependency cycle detected: {x}.");

        void Visit(string name)
        {
            if (state.TryGetValue(name, out var existing))
            {
                if (existing == VisitState.Visiting)
                {
                    var start = path.FindIndex(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
                    var cycle = path.Skip(start).Append(name);
                    reported.Add(string.Join(" -> ", cycle));
                }
                return;
            }

            state[name] = VisitState.Visiting;
            path.Add(name);
            foreach (var requirement in byName[name].UnlockRequirements)
            {
                if (byName.ContainsKey(requirement.Job))
                    Visit(requirement.Job);
            }
            path.RemoveAt(path.Count - 1);
            state[name] = VisitState.Visited;
        }
    }

    private enum VisitState
    {
        Visiting,
        Visited
    }
}
