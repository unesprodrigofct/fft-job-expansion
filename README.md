# fft-job-expansion

A modular *Final Fantasy Tactics* project that makes Special, Enemy, and Guest Jobs available to generic units, with custom unlock requirements, abilities, and sprites.

## Repository layout

- `docs/spec.md` — project scope, class roster, and shared design requirements.
- `docs/balance-progression.md` — research and methodology for class unlock requirements and balance.
- `docs/wiki-research.md` — preliminary job wiki research and version-specific cautions.
- `docs/compatibility.md` — compatibility notes for installing the mods together.
- `docs/software-architecture.md` — modular-monolith boundaries, adapters, and implementation sequence.
- `docs/example-mod-analysis.md` — notes from the `FFTGenericJobs` reference project.
- `assets/img/` — image references and concepts, organized by package and job.
- `mods/special-jobs/` — Special Jobs package.
- `mods/enemy-jobs/` — Enemy Jobs package.
- `mods/guest-jobs/` — Guest Jobs package.
- `tools/` — development utilities, if needed.

Each package is intended to be independently installable and releasable through Reloaded-II, with the FFTIVC utility mod loader as a dependency. Prefer its supported table merging and asset override features; use custom runtime hooks only if a required change cannot be implemented through the shared loader. The current Special Jobs implementation is still a data-loading/validation scaffold and does not change gameplay.

## Development

The solution targets .NET 8. Set `RELOADEDIIMODS` to a Reloaded-II mods output directory to build the Special Jobs package:

```bash
RELOADEDIIMODS=/path/to/Reloaded-II/Mods \
  dotnet build mods/special-jobs/SpecialJobs/SpecialJobs.csproj
```

On Linux, add `-p:EnableWindowsTargeting=true` to the build command.

Run the loader-independent service tests with:

```bash
dotnet test tests/JobExpansion.Services.Tests/JobExpansion.Services.Tests.csproj
```
