# fft-job-expansion

A modular *Final Fantasy Tactics* project that makes Special, Enemy, and Guest Jobs available to generic units, with custom unlock requirements, abilities, and sprites.

## Repository layout

- `docs/spec.md` — project scope, class roster, and shared design requirements.
- `docs/balance-progression.md` — research and methodology for class unlock requirements and balance.
- `docs/wiki-research.md` — preliminary job wiki research and version-specific cautions.
- `docs/compatibility.md` — compatibility notes for installing the mods together.
- `docs/example-mod-analysis.md` — notes from the `FFTGenericJobs` reference project.
- `assets/img/` — image references and concepts, organized by package and job.
- `mods/special-jobs/` — Special Jobs package.
- `mods/enemy-jobs/` — Enemy Jobs package.
- `mods/guest-jobs/` — Guest Jobs package.
- `tools/` — development utilities, if needed.

Each package is intended to be independently installable and releasable. The target game is *Final Fantasy Tactics: The Ivalice Chronicles*; the modding toolchain is still being finalized.

## Development

The initial Special Jobs scaffold targets .NET 8 and Reloaded-II. Set `RELOADEDIIMODS` to a Reloaded-II mods output directory, then build from the repository root:

```bash
RELOADEDIIMODS=/path/to/Reloaded-II/Mods \
  dotnet build mods/special-jobs/SpecialJobs/SpecialJobs.csproj
```

On Linux, add `-p:EnableWindowsTargeting=true` to the build command.
