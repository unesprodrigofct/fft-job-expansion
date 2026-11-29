namespace JobExpansion.Domain;

public sealed record JobDefinition
{
    public int SchemaVersion { get; init; }
    public string JobKey { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string SourceCharacter { get; init; } = string.Empty;
    public string SourceCommand { get; init; } = string.Empty;
    public int? TargetJobId { get; init; }
    public List<string> CommandAbilities { get; init; } = [];
    public bool AbilitiesVerifiedInTargetBuild { get; init; }
    public List<string> ReactionAbilities { get; init; } = [];
    public List<string> SupportAbilities { get; init; } = [];
    public List<string> MovementAbilities { get; init; } = [];
    public List<JobRequirement> UnlockRequirements { get; init; } = [];
}

public sealed record JobRequirement
{
    public string Job { get; init; } = string.Empty;
    public int JobLevel { get; init; }
}
