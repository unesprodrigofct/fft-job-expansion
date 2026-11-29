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

Target game: *Final Fantasy Tactics: The Ivalice Chronicles*. The modding toolchain is still being finalized.

## Prototype project

`SpecialJobs/SpecialJobs.csproj` is the initial Reloaded-II mod scaffold for Special Jobs. `JobDefinitions/` contains records and proposed unlock requirements for all seven Special Jobs; full skillset research and target-build verification are still in progress.

The scaffold currently does **not** modify game data or add the job, unlock requirements, abilities, sprites, or animations at runtime.

Build prerequisites and package dependencies are still being verified. Set `RELOADEDIIMODS` to the Reloaded-II mods directory before building.
