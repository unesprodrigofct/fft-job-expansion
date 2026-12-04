# Legendary Jobs

A single *Final Fantasy Tactics: The Ivalice Chronicles* mod bringing selected legendary jobs to generic units.

The planned roster is Holy Knight, Divine Knight, Skyseer, Fallen Knight, and Assassin. All five have prototype job definitions with their agreed unlock requirements. Skyseer uses Rapha's appearance for women and Marach's for men, with the same Sky Mantra command. Artwork and gameplay still need in-game validation.

## Jobs and unlock requirements

Each job is available to generic units after **the same unit** meets all of its listed requirements. Job levels refer to the prerequisite jobs, not the unit's character level. These are custom mod requirements, not the original story characters' unlocks.

| Job | Command | Requirements |
| --- | --- | --- |
| **Holy Knight** | Holy Sword | Knight Lv. 8 + White Mage Lv. 8 |
| **Divine Knight** | Unyielding Blade | Knight Lv. 8 + Geomancer Lv. 8 |
| **Skyseer** | Sky Mantra | Time Mage Lv. 8 + Mystic Lv. 8 |
| **Fallen Knight** | Fell Sword | Knight Lv. 8 + Black Mage Lv. 8 |
| **Assassin** | Subdual Arts | Thief Lv. 8 + Ninja Lv. 8 |

The requirements and abilities are configured but still need validation in the target game. Skyseer uses the same Sky Mantra command for both appearances. The jobs are not currently added to the random-enemy selection.

## Repository layout

- `CHANGELOG.md` — release history.
- `docs/spec.md` — project scope, class roster, and shared design requirements.
- `docs/balance-progression.md` — research and methodology for class unlock requirements and balance.
- `docs/wiki-research.md` — preliminary job wiki research and version-specific cautions.
- `docs/compatibility.md` — compatibility notes (historical multi-package plan).
- `docs/software-architecture.md` — modular-monolith boundaries, adapters, and implementation sequence.
- `docs/example-mod-analysis.md` — notes from the `FFTGenericJobs` reference project.
- `assets/portraits/` — generated source images for the Celia- and Balmafula-inspired dialogue portraits.
- `LegendaryJobs/` — the Legendary Jobs package.
- `tools/` — development utilities, if needed.

The mod targets Reloaded-II, the FFTIVC utility mod loader and Mod Studio Framework. The existing technical mod ID is retained to avoid breaking installed data; renaming it requires a separate migration.

## Credits

- Thanks to the creators of Reloaded-II, the FFTIVC Utility Mod Loader, and Mod Studio Framework for the modding tools.
- Thanks to the *Final Fantasy Tactics* community for its documentation and technical research.
- Celia- and Balmafula-inspired static portrait artwork was generated with PixelLab.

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
