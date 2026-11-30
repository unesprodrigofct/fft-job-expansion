# Special Jobs — NXD ID Mapping

The seven Special Job manifests use schema version 2. Each `targetJobRecords` entry keeps a job ID paired with its linked command ID and that command's ordered ability IDs. Reaction, support, and movement entries use the IDs from the linked `JobCommandData.xml` record. Dragonkin's innate IDs come from `JobData.xml`.

## Mapped records

| Job | NXD job ID → command ID | Command ability IDs |
| --- | --- | --- |
| Holy Knight | 30 → 40; 52 → 33 | 155–159 |
| Templar | 31 → 69 | 234–247, 256 |
| Divine Knight | 36 → 64; 37 → 60; 42 → 67; 47 → 66 | 160–163, varying by command variant |
| Dragonkin | 15 → 43 | 248–255 |
| Sword Saint | 13 → 74 | 155–165 |
| Skyseer | 25 → 45; 41 → 50 | 169–174 |
| Netherseer | 26 → 46 | 175–180 |

Holy Knight job 5 / command 29 is Delita's distinct variant and is intentionally not used for Agrias's five-ability set. The standard Holy Knight records 30/40 and 52/33 have the same five abilities; the export does not prove which character each row represents, so both are retained as candidates. Divine Knight and Skyseer rows are also kept paired as exported rather than guessing the source character for each variant. Netherseer job 18 is excluded because the loader reference has KO as its innate status and zeroed job stats; job 26 is the generic-capable candidate.

The six reaction/support/movement IDs present on the selected command records are:

- Reaction: `436` Counter Tackle
- Support: `460` Equip Axes, `478` Beastmaster, `479` Evasive Stance, `463` JP Boost
- Movement: `486` Movement +1

Dragonkin job 15 additionally lists innate ability IDs `473` Beast Tongue, `477` Dual Wield, `478` Beastmaster, and `470` Tame.

## Evidence and limitation

Names are from the supplied English `jobs.sqlite` tables (`Job-en`, `JobCommand-en`, and `Ability-en`). Job-to-command links and ability slots are cross-checked against the Mod Studio reference `data/JobData.xml` and `data/JobCommandData.xml`. The export's exact game build and active mode have not been confirmed, so every manifest keeps `abilitiesVerifiedInTargetBuild` set to `false`. Character-to-record mapping for repeated job variants also remains unverified.

The deployable files are under `mods/special-jobs/SpecialJobs/ModStudioJobs/<job-key>/job.json`. They use Mod Studio Framework's `Mod Studio job` version 2 format, generic job records for stats, the selected command ability IDs, and proposed unlock requirements. Holy Knight additionally has male/female Knight-based textures and five recolored team palettes in its job folder; the other six still inherit their generic appearance. `ModConfig.json` declares the Framework dependency, and the project copies manifests and texture binaries into its Reloaded-II output.

The Holy Knight textures are a palette-based first pass using the game's extracted Knight sprite sheets, not newly drawn sprite geometry. In-game appearance and palette behavior still need validation.
