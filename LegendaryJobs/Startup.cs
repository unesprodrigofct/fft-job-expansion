using JobExpansion.Adapters.Json;
using JobExpansion.Plugins.Special;
using JobExpansion.Services;
using Reloaded.Mod.Interfaces;
using Reloaded.Mod.Interfaces.Internal;

namespace FftJobExpansion.SpecialJobs;

public sealed class Startup : IMod
{
    private Mod? _mod;

    public void StartEx(IModLoaderV1 loaderApi, IModConfigV1 modConfig)
    {
        var loader = (IModLoader)loaderApi;
        var logger = (ILogger)loader.GetLogger();
        var definitionsDirectory = Path.Combine(AppContext.BaseDirectory, "JobDefinitions");
        var repository = new JsonJobDefinitionRepository(definitionsDirectory);
        var service = new JobDefinitionService(repository);
        var module = new SpecialJobsModule();
        _mod = new Mod(logger, (IModConfig)modConfig, service, module);
    }

    public void Suspend() => _mod?.Suspend();

    public void Resume() => _mod?.Resume();

    public void Unload() => _mod?.Unload();

    public bool CanUnload() => false;

    public bool CanSuspend() => false;

    public Action Disposing => () => _mod?.Disposing();
}
