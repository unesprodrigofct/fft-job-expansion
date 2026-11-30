# Special Jobs

Planned standalone package for Special Jobs.

## Initial roster

- Holy Knight
- Templar
- Divine Knight
- Dragonkin
- Sword Saint
- Skyseer
- Netherseer

See [`../../docs/spec.md`](../../docs/spec.md) for shared design requirements and [`../../docs/balance-progression.md`](../../docs/balance-progression.md) for unlock research and balance guidance.

Target game: *Final Fantasy Tactics: The Ivalice Chronicles* (Enhanced).

## Prototype project

`SpecialJobs/SpecialJobs.csproj` is the Reloaded-II package for Special Jobs. `SpecialJobs/JobDefinitions/` holds the research manifests; `SpecialJobs/ModStudioJobs/` holds deployable Mod Studio Framework `job.json` files for all seven jobs. The package copies these manifests to its output and declares the Framework dependency. See [`../../docs/special-jobs-data-mapping.md`](../../docs/special-jobs-data-mapping.md).

The jobs use generic records for their stats. Holy Knight now has its own male/female Knight-based sprite textures and five team palettes, recolored toward a navy, silver, and gold theme; the other six still inherit their generic appearance. The Holy Knight art is an initial palette-based pass, not newly drawn sprite geometry, and needs in-game review.

## Build for Reloaded-II

From the repository root in PowerShell, set `RELOADEDIIMODS` to the directory where you want the package written, then build:

```powershell
$env:RELOADEDIIMODS = "C:\Reloaded-II\Mods"
dotnet build mods/special-jobs/SpecialJobs/SpecialJobs.csproj -c Release
```

This writes `fft-job-expansion.specialjobs` into that directory, including `ModConfig.json`, the seven `ModStudioJobs/<job>/job.json` manifests, and the Reloaded-II assembly. The mod declares `fftivc.utility.modstudio.eventsetup` (Mod Studio Framework) and `fftivc.utility.modloader` as dependencies. Install Mod Studio Framework after the utility mod loader in Reloaded-II's load order.

For a non-installing package build, point `RELOADEDIIMODS` at a staging directory instead.
