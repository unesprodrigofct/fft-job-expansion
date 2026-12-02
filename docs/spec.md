# Legendary Jobs

> **Current scope:** one mod with Holy Knight, Divine Knight, Skyseer (female only), Netherseer (male only), Fallen Knight and Assassin. Fallen Knight is planned; Assassin is a testing prototype, and the gender restrictions still need implementation. Fallen Knight uses Gaffgarion and Balmafula as visual bases with a black/red palette. Assassin uses Argath Thadalfus for the male base and Celia for the female base, with black clothing and dark hair. Assassin temporarily unlocks at Squire level 1 for testing; the agreed final requirement is Thief 8 and Ninja 8. The older multi-package proposal below is historical and superseded wherever it conflicts with this scope.

## Overview

Create an expansion that lets generic characters use jobs originally exclusive to story, enemy, or guest characters in *Final Fantasy Tactics*.

The project is maintained as one repository containing three independently installable and releasable mods: **Special Jobs**, **Enemy Jobs**, and **Guest Jobs**.

**Target game:** *Final Fantasy Tactics: The Ivalice Chronicles*.

**Mod manager and loader compatibility:** All three packages must be installable through Reloaded-II and compatible with the FFTIVC utility mod loader. Prefer its supported asset and table-editing mechanisms; add custom runtime hooks only when a required gameplay change cannot be expressed through them.

**Software architecture:** Use a modular monolith in one solution, with shared domain/application/contracts, three independently packaged job modules, and adapters isolating Reloaded-II and FFTIVC integration. See [`software-architecture.md`](software-architecture.md). Do not assume runtime plugin discovery; each installable package must compose its modules explicitly.

## Mod rosters

- **Special Jobs:** Holy Knight, Divine Knight, Skyseer, and Netherseer.
- **Enemy Jobs:** Assassin, Ark Knight, Fell Knight, Rune Knight, Nightblade, Sorcerer, and Celebrant.
- **Guest Jobs:** Astrologer, Cleric, Fell Knight, Princess, and Ark Knight.

A job may appear in more than one package. Each occurrence is a separate implementation and may have its own reference character or variant, abilities, unlock requirements, and appearance. In particular, Ark Knight and Fell Knight are planned for both Enemy Jobs and Guest Jobs.

## Shared design requirements

- Make each listed job available to generic characters.
- Preserve the original character's job and abilities unless a technical change is necessary.
- Reuse abilities and skillsets that already exist in the game; do not invent new skills for these jobs.
- Do not block access to other jobs when a generic unlocks or uses one of these jobs.
- Provide male and female generic visuals where the game supports them.
- Use the original character/job as a visual reference, but create or adapt generic-compatible sprites rather than directly reusing a character-exclusive sprite.
- Final sprites must match the target game's formats, dimensions, palettes, and animation conventions.
- Final sprite quality must match the game's native visual fidelity; generated concept-sheet pixel art is only a reference and must not be used as-is if it falls below that quality.
- AI-generated images may be used as concept art, but must be adapted to the game's actual sprite requirements.
- Research each job and its version-specific references before defining abilities or unlock requirements.

## Holy Knight — Special Jobs

### Abilities

- Reuse Agrias's skillset, including the **Holy Sword** command and its abilities.
- Use Agrias's version of the job: do not add Delita's Squire ability **Chant** or substitute Wiegraf's **White Knight** variant.
- Preserve the original behavior of the abilities wherever possible.

### Unlock requirement

A generic character must reach both:

- **Knight Job Level 8**
- **White Mage Job Level 8**

Both requirements must be met by the same character. This is the currently agreed starting requirement.

### Appearance

- Create male and female generic-compatible versions of the Holy Knight appearance.
- Use Agrias as the visual reference, adapting the look to each generic body type.
- Do not directly use Agrias's character-exclusive sprites for generic characters.
- Reuse Agrias's existing Holy Knight battle animations and ability effects where the game supports it; adapt them to the generic male/female bodies if needed rather than inventing a new animation set.

### Acceptance criteria

- A generic who meets both Job Level requirements can access Holy Knight.
- A generic who does not meet them cannot access Holy Knight.
- Holy Knight provides Agrias's skillset.
- Male and female generics display the corresponding class appearance.
- Unlocking or using Holy Knight does not restrict access to any other job.
- Agrias continues to work as in the base game.

## Special Jobs — remaining initial roster

The following jobs are in the Special Jobs package. The proposed unlock requirements are custom mod progression, not canonical requirements from the original game. All listed prerequisites must be met by the same generic character.

| Job | Proposed requirements |
| --- | --- |
| Holy Knight | Knight Lv. 8 + White Mage Lv. 8 |
| Divine Knight | Knight Lv. 8 + Geomancer Lv. 8 |
| Skyseer | White Mage Lv. 8 + Time Mage Lv. 8 + Mystic Lv. 8 |
| Netherseer | Black Mage Lv. 8 + Time Mage Lv. 8 + Summoner Lv. 8 |

For each, complete wiki-based skillset research, validate the proposed Job Level requirements against the target build, and define the male/female sprite approach before implementation.

## Ark Knight

Ark Knight is planned for both **Guest Jobs** and **Enemy Jobs** as two separate implementations.

- Make each implementation available to generic characters.
- Preserve the abilities of the selected reference character/variant.
- Create male and female generic-compatible visuals without directly reusing character-exclusive sprites.
- Keep the original character unchanged and do not block other jobs.

### Provisional Guest Jobs requirement and open research

- Proposed unlock requirement: **Samurai Job Level 8**.
- Ark Knight is associated with Messam Elmdore.
- Confirm which character/variant informs each package's abilities and appearance.
- Confirm or revise the proposed requirement during research and balance review.

## Fell Knight

Fell Knight is planned for both **Guest Jobs** and **Enemy Jobs** as two separate implementations.

- Make each implementation available to generic characters.
- Preserve the abilities of the selected reference character/variant.
- Create male and female generic-compatible visuals without directly reusing character-exclusive sprites.
- Keep the original character unchanged and do not block other jobs.

For each implementation, determine the reference character or variant, skillset, Job Level requirements, and sprite approach before implementation.

## Other Guest Jobs

The following jobs are in the Guest Jobs package:

- Astrologer
- Cleric
- Princess

For each, determine the reference character or variant, skillset, Job Level requirements, and male/female sprite approach before implementation.

## Assassin

Assassin is planned for the **Enemy Jobs** package.

- Make the job available to generic characters.
- Preserve the abilities of the selected reference character/variant.
- Create male and female generic-compatible visuals without directly reusing character-exclusive sprites.
- Keep the original character unchanged and do not block other jobs.

Determine the reference, skillset, Job Level requirements, and sprite approach before implementation.

## Other Enemy Jobs

The following jobs are also in the Enemy Jobs package:

- Rune Knight
- Nightblade
- Sorcerer
- Celebrant

For each, determine the reference character or variant, skillset, Job Level requirements, and male/female sprite approach before implementation.

## Unlock progression and balance

- Review the wiki and game information for each job before setting requirements. Record its theme, abilities, reference character, and relationship to other jobs.
- Keep unlocks intentionally challenging: each job should require combinations of **2, 3, or 4 jobs at high Job Levels**.
- Use more demanding combinations (more prerequisite jobs and/or higher levels) for more powerful or specialized jobs.
- Define requirements individually after research; do not assume every job follows the same progression.
- Check the proposed requirements for thematic fit, availability, campaign timing, and dependency loops.
- Record and validate the final requirements before implementation.
- Have an agent review balance before finalizing the release.

See [`balance-progression.md`](balance-progression.md) for the research template and balancing methodology.

## Work sequence

1. Complete wiki research for every Special Job, using the saved pages as references.
2. Inspect the installed *Ivalice Chronicles* game build to verify job records, ability IDs/data, unlock handling, animations, and visual assets.
3. Use the verified game data to plan and implement the Special Jobs package.
4. Repeat the wiki research and in-game verification process for Enemy Jobs and Guest Jobs.
5. Test package combinations and review balance before release.

## Repository and package structure

Maintain one monorepo with three independently installable/releasable packages:

```text
fft-job-expansion/
├── docs/
├── assets/
│   └── img/
├── mods/
│   ├── special-jobs/
│   ├── enemy-jobs/
│   └── guest-jobs/
└── tools/
```

Test combined installation of Enemy Jobs and Guest Jobs, particularly where they contain a same-named job, and prevent duplicate registrations or menu entries. Document shared files, dependencies, load order, and compatibility constraints.

## Open technical questions

Before implementation, confirm:

- The modding toolchain and Nexus packaging format.
- The data formats and limits for jobs, abilities, icons, sprites, animations, and job-tree/menu entries.
- How the game selects male/female sprites for generic characters.
- How separate packages can safely modify shared game structures.

## Out of scope

- Implementing jobs beyond the initial roster before their research and requirements are defined.
- Changing Agrias's original balance, unlock requirements, or abilities.
- Blocking or removing existing jobs.
- Adding jobs or story characters outside the agreed initial roster.
