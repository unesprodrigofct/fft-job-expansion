using JobExpansion.Core;
using JobExpansion.Domain;
using JobExpansion.Services;
using Reloaded.Mod.Interfaces;

namespace FftJobExpansion.SpecialJobs;

public sealed class Mod
{
    private readonly ILogger _logger;
    private readonly IModConfig _modConfig;
    private readonly JobDefinitionService _jobDefinitionService;
    private readonly IJobModule _jobModule;

    public Mod(
        ILogger logger,
        IModConfig modConfig,
        JobDefinitionService jobDefinitionService,
        IJobModule jobModule)
    {
        _logger = logger;
        _modConfig = modConfig;
        _jobDefinitionService = jobDefinitionService;
        _jobModule = jobModule;
        Initialize();
    }

    private void Initialize()
    {
        _logger.WriteLine($"[{_modConfig.ModId}] Initializing Special Jobs scaffold...");

        try
        {
            var definitions = _jobDefinitionService.LoadAndValidate(_jobModule);
            foreach (var definition in definitions)
            {
                var jobId = new JobId(_jobModule.PackageId, definition.JobKey);
                var requirements = definition.UnlockRequirements.Count == 0
                    ? "unlock requirements not assigned"
                    : string.Join(" + ", definition.UnlockRequirements.Select(x => $"{x.Job} Lv. {x.JobLevel}"));

                _logger.WriteLine(
                    $"[{_modConfig.ModId}] Loaded {jobId} — {definition.DisplayName} ({requirements}); " +
                    $"commands: {string.Join(", ", definition.TargetJobRecords.SelectMany(x => x.CommandAbilities).Select(x => $"{x.Name} [{x.Id}]").Distinct())}.");
            }

            _logger.WriteLine(
                $"[{_modConfig.ModId}] Definitions validated. Gameplay integration is not implemented yet.");
        }
        catch (Exception exception)
        {
            _logger.WriteLine(
                $"[{_modConfig.ModId}] Initialization check failed: {exception.Message}",
                _logger.ColorRed);
        }
    }

    public void Suspend() { }

    public void Resume() { }

    public void Unload() { }

    public void Disposing() { }
}
