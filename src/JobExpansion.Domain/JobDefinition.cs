namespace JobExpansion.Domain;

public sealed record JobDefinition
{
    public int SchemaVersion { get; init; }
    public string JobKey { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string SourceCharacter { get; init; } = string.Empty;
    public string SourceCommand { get; init; } = string.Empty;
    public string DataEvidence { get; init; } = string.Empty;
    public string EvidenceNote { get; init; } = string.Empty;
    public List<JobRecordDefinition> TargetJobRecords { get; init; } = [];
    public bool AbilitiesVerifiedInTargetBuild { get; init; }
    public List<AbilityReference> ReactionAbilities { get; init; } = [];
    public List<AbilityReference> SupportAbilities { get; init; } = [];
    public List<AbilityReference> MovementAbilities { get; init; } = [];
    public List<JobRequirement> UnlockRequirements { get; init; } = [];
}

public sealed record JobRecordDefinition
{
    public int JobId { get; init; }
    public int CommandId { get; init; }
    public string EvidenceNote { get; init; } = string.Empty;
    public List<AbilityReference> CommandAbilities { get; init; } = [];
    public List<AbilityReference> InnateAbilities { get; init; } = [];
}

public sealed record AbilityReference
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed record JobRequirement
{
    public string Job { get; init; } = string.Empty;
    public int JobLevel { get; init; }
}
