using JobExpansion.Domain;
using JobExpansion.Adapters.Json;
using JobExpansion.Services;
using Xunit;

namespace JobExpansion.Services.Tests;

public sealed class JobDefinitionServiceTests
{
    [Fact]
    public void Validate_AcceptsAWellFormedDefinition()
    {
        var errors = JobDefinitionService.Validate(
            "special-jobs",
            [CreateDefinition("holy-knight", "Holy Knight")]);

        Assert.Empty(errors);
    }

    [Fact]
    public void JobId_DistinguishesSameKeyAcrossPackages()
    {
        var enemyJob = new JobId("enemy-jobs", "ark-knight");
        var guestJob = new JobId("guest-jobs", "ark-knight");

        Assert.NotEqual(enemyJob, guestJob);
        Assert.Equal("enemy-jobs:ark-knight", enemyJob.ToString());
    }

    [Fact]
    public void Validate_ReportsDuplicateKeysWithinPackage()
    {
        var errors = JobDefinitionService.Validate(
            "special-jobs",
            [
                CreateDefinition("same-key", "First Job"),
                CreateDefinition("SAME-KEY", "Second Job")
            ]);

        Assert.Contains(errors, x => x.Contains("Duplicate job key", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ReportsUnlockDependencyCycles()
    {
        var first = CreateDefinition("first", "First Job", ("Second Job", 8));
        var second = CreateDefinition("second", "Second Job", ("First Job", 8));

        var errors = JobDefinitionService.Validate("special-jobs", [first, second]);

        Assert.Contains(errors, x => x.Contains("cycle", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void SpecialJobManifests_AreReadableAndHaveValidUnlockGraphs()
    {
        var definitionsDirectory = Path.Combine(AppContext.BaseDirectory, "JobDefinitions");
        var repository = new JsonJobDefinitionRepository(definitionsDirectory);
        var definitions = repository.Load();

        Assert.Equal(7, definitions.Count);
        Assert.Empty(JobDefinitionService.Validate("special-jobs", definitions));
        Assert.All(definitions, definition => Assert.NotEmpty(definition.TargetJobRecords));
        Assert.All(
            definitions.SelectMany(x => x.TargetJobRecords),
            record =>
            {
                Assert.True(record.JobId > 0);
                Assert.True(record.CommandId > 0);
                Assert.NotEmpty(record.CommandAbilities);
                Assert.All(record.CommandAbilities, ability => Assert.True(ability.Id > 0));
            });
    }

    private static JobDefinition CreateDefinition(
        string key,
        string displayName,
        params (string Job, int Level)[] requirements) =>
        new()
        {
            SchemaVersion = 2,
            JobKey = key,
            DisplayName = displayName,
            SourceCharacter = "Test Character",
            SourceCommand = "Test Command",
            UnlockRequirements = requirements
                .Select(x => new JobRequirement { Job = x.Job, JobLevel = x.Level })
                .ToList()
        };
}
