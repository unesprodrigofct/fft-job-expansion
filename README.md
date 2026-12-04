# Legendary Jobs

A single *Final Fantasy Tactics: The Ivalice Chronicles* mod bringing selected legendary jobs to generic units.

The planned roster is Holy Knight, Divine Knight, Skyseer, Fallen Knight, and Assassin. All five have prototype job definitions with temporary Squire level 1 unlocks for testing. Skyseer uses Rapha's appearance for women and Marach's for men, with the same Sky Mantra command. Artwork and gameplay still need in-game validation.

## Repository layout

- `docs/spec.md` — project scope, class roster, and shared design requirements.
- `docs/balance-progression.md` — research and methodology for class unlock requirements and balance.
- `docs/wiki-research.md` — preliminary job wiki research and version-specific cautions.
- `docs/compatibility.md` — compatibility notes (historical multi-package plan).
- `docs/software-architecture.md` — modular-monolith boundaries, adapters, and implementation sequence.
- `docs/example-mod-analysis.md` — notes from the `FFTGenericJobs` reference project.
- `LegendaryJobs/` — the Legendary Jobs package.
- `tools/` — development utilities, if needed.

The mod targets Reloaded-II, the FFTIVC utility mod loader and Mod Studio Framework. The existing technical mod ID is retained to avoid breaking installed data; renaming it requires a separate migration.

## Development

The solution targets .NET 8. Set `RELOADEDIIMODS` to a Reloaded-II mods output directory to build the Legendary Jobs package:

```bash
RELOADEDIIMODS=/path/to/Reloaded-II/Mods \
  dotnet build LegendaryJobs/LegendaryJobs.csproj
```

On Linux, add `-p:EnableWindowsTargeting=true` to the build command.

Run the loader-independent service tests with:

```bash
dotnet test tests/JobExpansion.Services.Tests/JobExpansion.Services.Tests.csproj
```
