# Job Wiki Research

> Historical research: the original scope included jobs and packages that are no longer planned. See `spec.md` for the current roster.

## Research status

This is a **preliminary research log**, not a final unlock-requirement proposal. Direct requests to the Final Fantasy Wiki/Fandom pages returned HTTP 403 in the research environment, so the notes below use indexed wiki excerpts and cross-references, checked against available game guides where possible. Revisit the linked pages and verify the details against the confirmed target game version before finalizing any design.

The confirmed target is *Final Fantasy Tactics: The Ivalice Chronicles*. Some linked wiki pages describe *The War of the Lions* additions or use version-specific names. Treat those as references only: verify that each job, character, and ability exists in the target game's data before planning to reuse it.

## Planned research order

1. Finish wiki/skillset research for every Special Job, saving the source pages outside the public repository.
2. Inspect the installed game build and verify job records, ability data/IDs, unlock handling, animations, and visual assets.
3. Use those verified findings to implement and test Special Jobs.
4. Apply the same research and verification process to Enemy Jobs and Guest Jobs.

## Why the wiki research matters to progression

The special, enemy, and guest jobs generally do **not** have ordinary generic-job unlock trees in the original game. Their original jobs belong to named story characters or enemies. Therefore, the new generic unlock requirements are a mod design decision informed by:

1. The job's abilities, combat role, and thematic associations.
2. Canonical prerequisites for related generic jobs.
3. The target job's power and breadth compared with other jobs in this expansion.
4. How many prerequisite jobs and high Job Levels are appropriate under this project's 2/3/4-job difficulty rule.

Do not present a proposed mod requirement as a canonical wiki requirement.

The wiki research is primarily needed to identify each job's existing in-game skillset and reference character. The design should reuse abilities that already exist in the game; creating new abilities is not part of the current scope.

## Reference progression in generic jobs

The *Ivalice Chronicles* job guide lists these examples of existing progression:

- **Samurai:** Knight Lv. 4, Monk Lv. 5, Dragoon Lv. 2.
- **Ninja:** Archer Lv. 4, Thief Lv. 5, Geomancer Lv. 2.
- **Arithmetician:** White Mage Lv. 5, Black Mage Lv. 5, Time Mage Lv. 4, Mystic Lv. 4.
- **Mime:** Squire Lv. 8, Chemist Lv. 8, Summoner Lv. 5, Orator Lv. 5, Geomancer Lv. 5, Dragoon Lv. 5.
- *War of the Lions* **Dark Knight:** Knight, Black Mage, Dragoon, Samurai, Ninja, and Geomancer Lv. 8, plus 20 human kills.

These examples show that multiple high-level prerequisites are part of FFT's existing job-progression language. The Dark Knight's six-job requirement is a reference for exceptional difficulty, not a proposed recipe: this project currently intends to use 2, 3, or 4 prerequisite jobs per added class.

Source: [RPG Site — The Ivalice Chronicles Jobs Guide](https://rpgsite.net/guide/18138-final-fantasy-tactics-the-ivalice-chronicles-jobs-guide). The guide also identifies version-specific jobs and characters.

## Preliminary class findings

| Package / job | Wiki-indexed reference and role | Progression implications / open points |
| --- | --- | --- |
| **Special — Holy Knight** | Agrias; Holy Sword sword techniques. | Proposed custom generic unlock: Knight Lv. 8 + White Mage Lv. 8. This is not the original character's unlock condition. |
| **Special — Templar** | Beowulf; Spellblade, combining sword combat and status magick. | Proposed custom unlock: Knight Lv. 8 + Mystic Lv. 8. |
| **Special — Divine Knight** | Meliadoul (also Folmarv and Loffrey); Unyielding Blade, the sword command that damages and destroys equipment. | Proposed custom unlock: Knight Lv. 8 + Geomancer Lv. 8. The Ivalice Chronicles weakens damage against monsters and humans without the targeted equipment slot; Loffrey lacks Crush Accessory. Job stats are high attack/HP, low magic/MP; Move 4, Jump 3, Speed 6. |
| **Special — Dragonkin** | Reis Duelar; Dragon is a compact command focused on a small set of elemental breath attacks. | Proposed custom unlock: Black Mage Lv. 4 + Dragoon Lv. 8 + Monk Lv. 8. Do not assume the wiki's additional taming, healing, buff, or CT effects are present in the target game; verify the actual Ivalice Chronicles skill list and innates before defining the job. |
| **Special — Sword Saint** | Cidolfus Orlandeau; Swordplay combines Holy Sword, Unyielding Blade, and Fell Sword techniques. The PDF lists Judgment Blade, Cleansing Strike, Northswain's Strike, Hallowed Bolt, Divine Ruination, four Crush techniques, Duskblade, and Shadowblade. Sword or knight sword is required to use the command. | Proposed custom unlock: Knight Lv. 8 + Holy Knight Lv. 5 + Divine Knight Lv. 5 + Samurai Lv. 8. The special-job prerequisites are lower to account for the difficulty of unlocking those jobs in the first place. Orlandeau is the only playable user in the reference game; validate listed abilities and names in The Ivalice Chronicles before implementation. |
| **Special — Skyseer** | Rapha Galthena; Sky Mantra is an MP-free, faith-independent area command with randomized strikes: Heaven's Wrath (lightning), Ashura (fire), Adamantine Blade (wind), Maelstrom (water), Celestial Void (status effects), and Divinity (earth). The Ivalice Chronicles version has 1–10 strikes per cast, with strikes biased toward the center tile. | Proposed custom unlock: White Mage Lv. 8 + Time Mage Lv. 8 + Mystic Lv. 8. Rapha is the only playable reference user; confirm target-build behavior and whether generic access/sprites work as expected. |
| **Special — Netherseer** | Marach Galthena; Nether Mantra mirrors Sky Mantra's MP-free, randomized elemental/status area attacks, but damage depends on Faith. Unlike Skyseer, it is affected by Faith and Atheist; the page notes a target-version change in The Ivalice Chronicles where Faith raises damage and Atheist nullifies it. | Proposed custom unlock: Black Mage Lv. 8 + Time Mage Lv. 8 + Summoner Lv. 8. Marach is the only playable reference user; verify the precise Faith formula in the target build. As with Skyseer, 1–10 strikes are biased toward 5–6 and toward the center tile, allowing heavy single-target burst. |
| **Guest — Astrologer** | Orran Durai; guest-exclusive Astrology, including Celestial Stasis; indexed descriptions compare its base to Squire. | No standard generic unlock tree; define a demanding custom path based on support/control power. Confirm target-version availability. |
| **Guest — Cleric** | Alma Beoulve; Holy Magicks focused on protecting and supporting allies. | No standard generic unlock tree; distinguish it from White Mage and Princess by its actual unique abilities. |
| **Guest — Princess** | Ovelia Atkascha; Holy Magicks with defensive/support abilities. | Shares some abilities with Cleric; decide whether the generic versions remain distinct enough and use separate requirements/visuals. |
| **Guest — Fell Knight** | Gaffgarion's dark sword job; Fell Sword includes damage/drain effects. The name distinguishes it from the generic Dark Knight in *The War of the Lions*. | The package-specific guest variant still needs a confirmed character/version reference. Avoid confusing Fell Knight with the separate generic Dark Knight. |
| **Guest — Ark Knight** | Elmdore; an enhanced Samurai-like job. | Proposed Guest requirement: Samurai Lv. 8. Treat as provisional until progression review. |
| **Enemy — Assassin** | Celia and Lede; enemy job with Subdual Arts / execution-themed abilities. | Investigate status/instant-defeat effects and their balance before selecting a 2/3/4-job recipe. |
| **Enemy — Ark Knight** | Elmdore or the distinct Zalbaag variant; Samurai-like skills. | Separate Enemy implementation from Guest Ark Knight. The reference character and custom unlock path remain undecided. |
| **Enemy — Fell Knight** | Enemy dark-sword job; related to Gaffgarion, with version-specific naming. | Separate Enemy implementation from Guest Fell Knight. Confirm the specific enemy/variant and avoid confusion with generic Dark Knight. |
| **Enemy — Rune Knight** | Dycedarg; combines sword techniques associated with Holy/Divine Knight and high-level Black Magick. | Its hybrid role suggests a multi-branch path; confirm spells and exact version before proposing requirements. |
| **Enemy — Nightblade** | Isilud; enemy-exclusive improved Knight job with equipment-breaking skills and Jump. | Investigate the overlap with Knight and Dragoon, then compare its power to Knight/Dragoon before setting levels. |
| **Enemy — Sorcerer** | Cletienne; enemy-exclusive powerful magick job with high-level spells. | Confirm whether the target version includes this enemy job and identify its exact spell list before designing an advanced mage path. |
| **Enemy — Celebrant** | Bremondt; defensive/support job with debilitating magick; associated with his Dark Dragon encounter/form. | Verify which parts of the boss encounter belong to the job versus the transformation; assess support and dragon abilities separately. |

## Detailed review: Holy Knight HTML

The locally saved [Holy Knight (Tactics)](https://finalfantasy.fandom.com/wiki/Holy_Knight_(Tactics)) page has now been reviewed. It identifies Agrias's job as Holy Knight and lists the **Holy Sword** command with five actions:

| Ability | Range / area | JP in the page | Listed status effect |
| --- | --- | ---: | --- |
| Judgment Blade | Range 2 / area 2 | 100 | Stop |
| Cleansing Strike | Range 3 / area 1 | 400 | Doom |
| Northswain's Strike | Range 3 / area 1 | 500 | KO |
| Hallowed Bolt | Range 3 / area 2 | 700 | Silence |
| Divine Ruination | Range 4 / area 5 | 800 | Confusion |

The page states that these actions resolve immediately without charge time or MP, require a sword or knight sword, and calculate damage from physical attack and the right-hand weapon's strength. The attack element follows the equipped weapon rather than inherently being Holy.

The page also lists these job abilities for Agrias's Holy Knight:

- **Reaction:** Counter Tackle.
- **Support:** Equip Axes, Beastmaster, Evasive Stance, JP Boost.
- **Movement:** Movement +1.

Important distinctions for the generic implementation:

- Agrias's listed action set is the reference. Delita's Holy Knight additionally has **Chant**; do not include it in Agrias's copied skillset.
- Wiegraf's **White Knight** is a distinct variant and does not have Divine Ruination.
- The page gives no ordinary generic-job prerequisite for Holy Knight; it is a character-specific job. Knight Lv. 8 + White Mage Lv. 8 remains this project's custom unlock, not a canonical requirement.
- The proposed unlock requirements for the other Special Jobs are also custom mod progression, not canonical generic-job unlock conditions.
- The Divine Knight page confirms Meliadoul's job has no prerequisite in the base game; the mod recipe is custom. Its Unyielding Blade requires a sword or knight sword and weapon-element inheritance.
- The Dragonkin page identifies Reis as the sole playable user and its gendered pronoun is “her”; do not infer that its job or sprite is generic-compatible without checking the target build. Reuse the existing Dragon command rather than inventing abilities.
- The Sword Saint page identifies Orlandeau as the sole playable user. Its Swordplay command requires a sword or knight sword and reuses techniques associated with Holy Knight, Divine Knight, and Fell Knight; confirm target-build ability names and effects before adopting the full wiki list.
- The Skyseer page identifies Rapha as the sole playable user. Sky Mantra ignores Faith and Reflect, costs no MP, and can randomly strike tiles in its area; The Ivalice Chronicles increases the range to 1–10 strikes, with 5–6 strikes most likely and each strike biased toward the center tile. Several hits can therefore land on one target, creating high burst potential despite the random count.
- Player-reported target-game observation: Dragonkin's Holy Breath has landed 6–8 hits of about 200 damage on a single target. Treat this as anecdotal pending controlled testing, but account for concentrated multi-hit burst when comparing Sky Mantra and Dragonkin.
- The user notes that Sky Mantra's casting time is a practical drawback compared with Dragonkin's Holy Breath, but a generic mage can combine Sky Mantra with Summoner and retain a no-MP attack option after exhausting MP. Test this secondary-command synergy when evaluating generic access and balance.
- Netherseer is the counterpart to Skyseer: same broad randomized multi-hit, no-MP pattern, but its damage is Faith-dependent rather than Faith-independent. The wiki says The Ivalice Chronicles reverses the older low-Faith damage behavior (Faith raises damage; Atheist nullifies it), so verify this carefully in the target build. Its cast time is another drawback relative to Dragonkin's reported instant Holy Breath.
- Design direction from the project owner: Skyseer and Netherseer may be strong and somewhat different in overall power (Skyseer is considered stronger), but do not weaken the jobs or make their unlocks easier for that reason. Any personal rebalance is left to players' local choices.
- The listed JP, ranges, status chances, and formulas are reference data and still need verification against the installed *Ivalice Chronicles* build before implementation.

## Detailed review: Templar HTML

The locally saved [Templar (Tactics)](https://finalfantasy.fandom.com/wiki/Templar_(Tactics)) page has now been reviewed. Beowulf Cadmus is the target-game reference character.

Templar's command is **Spellblade**. It uses single-target sword techniques based on Mystic-style effects. The page describes them as instant/no-charge, with higher hit rates than Mystic spells, but they cost MP and are affected by the caster's Magick Attack/Faith and target's Faith. A sword or knight sword is required. The listed actions are:

| Ability | MP | Range | JP | Effect |
| --- | ---: | ---: | ---: | --- |
| Blind | 6 | 4 | 50 | Blind |
| Syphon | 2 | 4 | 100 | Drain 25% of target max MP |
| Drain | 12 | 4 | 180 | Drain 25% of target max HP |
| Faith | 10 | 4 | 200 | Faith |
| Doubt | 10 | 4 | 200 | Atheist |
| Zombie | 14 | 4 | 150 | Undead |
| Silence | 16 | 4 | 90 | Silence |
| Berserk | 16 | 4 | 200 | Berserk |
| Chicken | 12 | 4 | 500 | Reduce Bravery by 50 |
| Confuse | 14 | 4 | 200 | Confusion |
| Dispel | 20 | 4 | 300 | Removes selected positive statuses |
| Disable | 14 | 4 | 50 | Disable |
| Sleep | 20 | 4 | 170 | Sleep |
| Break | 24 | 4 | 300 | Stone |
| Vengeance | 20 | 8 | 600 | Damage equal to the Templar's missing HP; listed as guaranteed hit |

All listed abilities target one unit. Vengeance is the exception to the normal Faith/Magick Attack success formula. Spellblade animations are described as matching Mystic animations, except Vengeance; the Templar animation omits the Mystic shikigami at the start.

Other listed job abilities:

- **Reaction:** Counter Tackle.
- **Support:** Equip Axes, Beastmaster, Evasive Stance, JP Boost.
- **Movement:** Movement +1.
- The page lists Move 4, Jump 3, Speed 9, and 14% physical evasion; attack, magic, HP, and MP are described as high.
- The wiki gives no generic-job prerequisite for Beowulf's character-specific Templar. Any generic unlock recipe is a project decision and remains unassigned.
- The page's ability data and voice quotes include *The Ivalice Chronicles* localization, but actual IDs, costs, formulas, and effects must still be checked against the installed build.

## Local NXD job/command records

The local research handoff includes an FF16Tools SQLite export at `../../special-jobs/jobs.sqlite` and a report at `../../special-jobs/fft-game-data-report.md`. The NXD `Job-en`, `JobCommand-en`, and `Ability-en` records were queried locally. The installed game build and active mode were not established, so treat these as verified records from the supplied export, not yet as a fully build-qualified implementation map.

| Job | NXD Job keys | `jobtype+Id` value(s) | Linked command key(s) |
| --- | --- | --- | --- |
| Holy Knight | 5, 30, 52 | 2 | 29 (description explicitly says Delita-specific techniques), 40, 33 |
| Templar | 31 | 21 | 69 (Spellblade) |
| Divine Knight | 36, 37, 42, 47 | 25 | 64, 60, 67, 66 (Unyielding Blade variants) |
| Dragonkin | 15 | 9 | 43 (Dragon) |
| Sword Saint | 13 | 7 | 74 (Swordplay) |
| Skyseer | 25, 41 | 18 | 45, 50 (Sky Mantra) |
| Netherseer | 18, 26 | 12 | 46 (Nether Mantra) |

The repeated keys are distinct NXD job records/variants. The Holy Knight data specifically distinguishes Delita's command record (29) from the standard Holy Sword descriptions (33/40). For the project manifest, provisionally select **Holy Knight job key 30** (linked to standard Holy Sword command 40) as the Agrias-based implementation; do not use Delita's job key 5/command 29. This is a practical fallback selection, not proof that key 30 is uniquely Agrias's record. Key 52/command 33 is another standard-looking record and remains a fallback if later inspection shows key 30 is unsuitable.

The loader's public [`JobCommandData.xml`](https://raw.githubusercontent.com/Nenkai/fftivc.utility.modloader/master/fftivc.utility.modloader/TableData/JobCommandData.xml) maps the standard Holy Sword command records 33 and 40 to ability IDs **155–159**, ending in **Divine Ruination**. Delita's command 29 has those five plus ability 45 (**Sanguine Sword**), consistent with its NXD description calling out Delita-specific techniques. This supports using job key 30 / command 40 for the Agrias-style five-skill set; key 52 / command 33 is an equivalent-looking five-skill candidate. The installed game build still needs to be matched against the loader source version.

Other command/ability mappings from that loader table, cross-referenced to the supplied English `Ability` table:

- Templar / Spellblade (command 69): IDs 234–247 plus Vengeance (256).
- Divine Knight / Unyielding Blade (commands 60, 64, 66, 67): subsets of IDs 160–163; command variants differ in which Crush actions they expose.
- Sword Saint / Swordplay (command 74): IDs 155–165, combining Holy Sword, equipment-breaking, and Fell Sword actions.
- Dragonkin / Dragon (command 43): IDs 248–255, including three elemental breaths, Dragon's Charm/Gift/Might/Speed, and Holy Breath.
- Skyseer / Sky Mantra (commands 45, 50): IDs 169–174.
- Netherseer / Nether Mantra (command 46): IDs 175–180.

These mappings are verified against the supplied Mod Studio loader table and English ability records, but not yet checked against the exact installed loader/game build. Do not infer that duplicate job records are interchangeable: in particular, use the standard five-skill Holy Sword set rather than Delita's extra Sanguine Sword. The Special Jobs schema-v2 manifests pair each NXD job ID with its command and ability IDs; see [`special-jobs-data-mapping.md`](special-jobs-data-mapping.md). Character-to-record matching for repeated variants is still unverified.

## Important version and naming cautions

- In *The War of the Lions*, Gaffgarion's enemy job is called **Fell Knight** to distinguish it from the generic **Dark Knight**. The project must keep these as distinct job implementations where both are present.
- Wiki names such as **Dragonkin/Dragoner**, **Astrologer/Astrologist**, and **Skyseer/Netherseer/Hell Knight** can vary by localization or source. Record the target game's displayed names separately from research aliases.
- A character's story recruitment chapter is not a generic unit's job unlock requirement.

## Sources

- [Final Fantasy Wiki — Final Fantasy Tactics jobs](https://finalfantasy.fandom.com/wiki/Final_Fantasy_Tactics_jobs)
- [Final Fantasy Wiki — version differences](https://finalfantasy.fandom.com/wiki/Final_Fantasy_Tactics_version_differences)
- [Holy Knight](https://finalfantasy.fandom.com/wiki/Holy_Knight_(Tactics))
- [Templar](https://finalfantasy.fandom.com/wiki/Templar_(Tactics))
- [Divine Knight](https://finalfantasy.fandom.com/wiki/Divine_Knight_(Tactics))
- [Dragonkin](https://finalfantasy.fandom.com/wiki/Dragonkin)
- [Sword Saint](https://finalfantasy.fandom.com/wiki/Sword_Saint_(Tactics))
- [Skyseer](https://finalfantasy.fandom.com/wiki/Skyseer)
- [Netherseer](https://finalfantasy.fandom.com/wiki/Netherseer)
- [Astrologer](https://finalfantasy.fandom.com/wiki/Astrologer_(Tactics))
- [Cleric](https://finalfantasy.fandom.com/wiki/Cleric_(Tactics))
- [Fell Knight](https://finalfantasy.fandom.com/wiki/Fell_Knight_(Tactics))
- [Princess](https://finalfantasy.fandom.com/wiki/Princess_(job))
- [Ark Knight](https://finalfantasy.fandom.com/wiki/Ark_Knight)
- [Assassin](https://finalfantasy.fandom.com/wiki/Assassin_(Tactics))
- [Rune Knight](https://finalfantasy.fandom.com/wiki/Rune_Knight_(Tactics))
- [Nightblade](https://finalfantasy.fandom.com/wiki/Nightblade_(Tactics))
- [Sorcerer](https://finalfantasy.fandom.com/wiki/Sorcerer_(Tactics))
- [Celebrant](https://finalfantasy.fandom.com/wiki/Celebrant)
