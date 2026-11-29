using System.Diagnostics;
using System.Text.Json;
using Reloaded.Mod.Interfaces;

namespace FftJobExpansion.SpecialJobs;

public sealed class Mod
{
    private const string SupportedExecutable = "FFT_enhanced.exe";

    private readonly ILogger _logger;
    private readonly IModConfig _modConfig;

    public Mod(ILogger logger, IModConfig modConfig)
    {
        _logger = logger;
        _modConfig = modConfig;
        Initialize();
    }

    private void Initialize()
    {
        _logger.WriteLine($"[{_modConfig.ModId}] Initializing Special Jobs scaffold...");

        try
        {
            var definitionsDirectory = Path.Combine(
                AppContext.BaseDirectory,
                "JobDefinitions");
            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var definitionFiles = Directory.GetFiles(definitionsDirectory, "*.json");

            if (definitionFiles.Length == 0)
                throw new InvalidDataException("No job definitions were found.");

            foreach (var definitionPath in definitionFiles.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
            {
                var definition = JsonSerializer.Deserialize<JobDefinition>(
                    File.ReadAllText(definitionPath),
                    jsonOptions);

                if (definition is null)
                    throw new InvalidDataException($"Job definition could not be read: {Path.GetFileName(definitionPath)}.");

                ValidateDefinition(definition);
                var requirements = definition.UnlockRequirements.Count == 0
                    ? "unlock requirements not assigned"
                    : string.Join(" + ", definition.UnlockRequirements.Select(x => $"{x.Job} Lv. {x.JobLevel}"));

                _logger.WriteLine(
                    $"[{_modConfig.ModId}] Loaded {definition.DisplayName} ({requirements}); " +
                    $"command: {string.Join(", ", definition.CommandAbilities)}.");
            }

            var process = Process.GetCurrentProcess();
            var executableName = process.MainModule?.ModuleName;

            if (!string.Equals(executableName, SupportedExecutable, StringComparison.OrdinalIgnoreCase))
            {
                _logger.WriteLine(
                    $"[{_modConfig.ModId}] Unsupported executable: {executableName ?? "(unknown)"}. " +
                    $"Expected {SupportedExecutable}.",
                    _logger.ColorRed);
                return;
            }

            _logger.WriteLine(
                $"[{_modConfig.ModId}] Target process detected. Gameplay hooks are not implemented yet.");
        }
        catch (Exception exception)
        {
            _logger.WriteLine(
                $"[{_modConfig.ModId}] Initialization check failed: {exception.Message}",
                _logger.ColorRed);
        }
    }

    private static void ValidateDefinition(JobDefinition definition)
    {
        if (definition.SchemaVersion != 1)
            throw new InvalidDataException($"Unsupported job definition schema: {definition.SchemaVersion}.");

        if (string.IsNullOrWhiteSpace(definition.JobKey) ||
            string.IsNullOrWhiteSpace(definition.DisplayName) ||
            string.IsNullOrWhiteSpace(definition.SourceCharacter) ||
            string.IsNullOrWhiteSpace(definition.SourceCommand))
        {
            throw new InvalidDataException("Job definition is missing required identity or source fields.");
        }

        if (definition.UnlockRequirements.Count is > 4)
            throw new InvalidDataException("A job cannot define more than 4 prerequisite jobs.");

        if (definition.UnlockRequirements.Count is 1)
            throw new InvalidDataException("A job must define either no provisional requirements or 2 to 4 prerequisite jobs.");

        if (definition.CommandAbilities.Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException("Command ability names cannot be empty.");

        if (definition.UnlockRequirements.Any(x =>
                string.IsNullOrWhiteSpace(x.Job) || x.JobLevel is < 1 or > 8))
        {
            throw new InvalidDataException("Each prerequisite must have a job name and Job Level from 1 to 8.");
        }
    }

    public void Suspend() { }

    public void Resume() { }

    public void Unload() { }

    public void Disposing() { }
}
