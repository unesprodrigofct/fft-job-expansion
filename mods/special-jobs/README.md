# Legendary Jobs

Single Reloaded-II package for the Legendary Jobs mod. The technical folder and mod ID remain unchanged for compatibility.

## Initial roster

- Holy Knight
- Divine Knight
- Skyseer
- Netherseer
- Assassin (testing prototype; Squire level 1 unlock in game)
- Fallen Knight (planned, not implemented)

See [`../../docs/spec.md`](../../docs/spec.md) for shared design requirements and [`../../docs/balance-progression.md`](../../docs/balance-progression.md) for unlock research and balance guidance.

Target game: *Final Fantasy Tactics: The Ivalice Chronicles* (Enhanced).

## Prototype project

`SpecialJobs/SpecialJobs.csproj` is the Reloaded-II package. `SpecialJobs/JobDefinitions/` holds research manifests; `SpecialJobs/ModStudioJobs/` holds the five current deployable Mod Studio Framework jobs. See [`../../docs/special-jobs-data-mapping.md`](../../docs/special-jobs-data-mapping.md).

The current assets are prototypes and need in-game review. Skyseer is intended to be female-only and Netherseer male-only, but these restrictions are not yet implemented. Assassin uses Celia's Subdual Arts and unlocks at Squire level 1 temporarily; its planned requirement is Thief 8 and Ninja 8. Holy Knight and Divine Knight use original character sprite bases and adjusted palettes; their animations, portraits, and palette behavior still need testing.

## Build for Reloaded-II

From the repository root in PowerShell, set `RELOADEDIIMODS` to the directory where you want the package written, then build:

```powershell
$env:RELOADEDIIMODS = "C:\Reloaded-II\Mods"
dotnet build mods/special-jobs/SpecialJobs/SpecialJobs.csproj -c Release
```

This writes `fft-job-expansion.specialjobs` into that directory, including `ModConfig.json`, the five `ModStudioJobs/<job>/job.json` manifests, portrait assets, and the Reloaded-II assembly. The mod declares `fftivc.utility.modstudio.eventsetup` (Mod Studio Framework) and `fftivc.utility.modloader` as dependencies. Install Mod Studio Framework after the utility mod loader in Reloaded-II's load order.

For a non-installing package build, point `RELOADEDIIMODS` at a staging directory instead.
