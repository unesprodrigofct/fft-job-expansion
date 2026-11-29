# Class Unlock Progression and Balance

## Goal

Unlocking these jobs should feel like a meaningful, late-game achievement. Requirements should be challenging without being arbitrary, thematically disconnected, or so restrictive that the class is impractical to use.

## Research before assigning requirements

Research each job individually before proposing its unlock path. Use its wiki page and, where possible, version-specific game data or reliable gameplay references to record:

- The FFT version and the job's name in that version.
- Whether it is a Special, Enemy, or Guest implementation in this project.
- The original character(s) and job variant being used as references.
- The job's abilities, combat role, strengths, and limitations.
- Any canonical job prerequisites or progression associations.
- Differences between versions or between characters who use variants of the job.

Wiki information is a starting point, not the sole authority. Confirm details against the selected game version before implementation.

See [`wiki-research.md`](wiki-research.md) for the current preliminary findings. Those findings do not yet constitute final unlock recipes.

## Requirement design principles

- Each unlock should require a combination of **2, 3, or 4 jobs** at high Job Levels.
- Choose the number of prerequisite jobs and their levels based on the target job's power, breadth, and specialization.
- Prefer prerequisites that fit the target job's theme and role.
- Use the original game's progression as a reference where appropriate, while allowing a more demanding path for this expansion.
- Avoid circular dependencies, dead ends, and requirements that force the player to unlock the target job before they can satisfy its prerequisites.
- Make sure every prerequisite is available to the intended generic character and can be earned through normal play.
- Do not assign one universal recipe to every job. Document the reasoning for each recipe.
- Treat jobs with the same name in different mod packages as separate implementations; their prerequisites may differ.

## Suggested difficulty bands

These bands guide discussion; they are not fixed formulas. Exact Job Levels must be chosen after research and playtesting.

| Band | Typical use | Initial design direction |
| --- | --- | --- |
| Advanced | Narrower or less powerful jobs | 2 prerequisite jobs at high levels |
| Expert | Strong or versatile jobs | 3 prerequisite jobs at high levels |
| Apex | Exceptional, highly specialized, or especially powerful jobs | 4 prerequisite jobs at very high levels |

The number of prerequisites alone does not determine difficulty. Consider the effort required to unlock and level each prerequisite, as well as when the target job becomes useful in the campaign.

## Per-job research and balance record

Create one record for every job implementation:

```text
Mod package:
Job:
Game version:
Wiki/source links:
Original character or variant:
Abilities and combat role:
Canonical progression/prerequisites:
Proposed difficulty band:
Proposed prerequisite jobs and Job Levels:
Thematic rationale:
Estimated unlock timing:
Potential progression or compatibility issues:
Balance review notes:
```

## Review process

1. Research the job and record sources.
2. Propose a 2-, 3-, or 4-job unlock path with high Job Levels.
3. Check the path for theme, campaign timing, accessibility, and dependency loops.
4. Compare the effort and power against other jobs in the same package.
5. Review the proposed balance with an agent before finalizing.
6. Revisit the requirement after implementation and playtesting.

## Current provisional decisions

- **Holy Knight (Special Jobs):** Job Level 8 Knight + Job Level 8 White Mage. This is the currently agreed starting requirement.
- **Divine Knight (Special Jobs):** Knight Lv. 8 + Geomancer Lv. 8.
- **Dragonkin (Special Jobs):** Black Mage Lv. 4 + Dragoon Lv. 8 + Monk Lv. 8.
- **Templar (Special Jobs):** Knight Lv. 8 + Mystic Lv. 8.
- **Sword Saint (Special Jobs):** Knight Lv. 8 + Holy Knight Lv. 5 + Divine Knight Lv. 5 + Samurai Lv. 8. This four-job recipe remains demanding while accounting for the difficulty of reaching the special jobs themselves.
- **Skyseer (Special Jobs):** White Mage Lv. 8 + Time Mage Lv. 8 + Mystic Lv. 8. Keep this as a top-tier unlock candidate: Sky Mantra costs no MP, ignores Faith, and cannot be reflected. Its number of strikes is random (with 5–6 most likely), but strikes are biased toward the center tile, so multiple hits can stack on one target; evaluate it as high-variance burst, not simply unreliable damage.
- **Player observation:** Holy Breath on Dragonkin has reportedly landed 6–8 hits of roughly 200 damage on one target. Use this as a warning that multi-hit concentration can greatly out-damage ordinary abilities; verify exact behavior in The Ivalice Chronicles and compare Sky Mantra against it during balance testing.
- **Skyseer build synergy:** Unlike Dragonkin's reported instant Holy Breath, Sky Mantra has a casting time and can be interrupted by Silence while charging. However, a generic mage can pair Sky Mantra with Summoner or another MP-intensive secondary command, then continue attacking after MP runs out. Treat this flexibility and its strong magick scaling as part of Skyseer's power budget, not just its stand-alone job stats.
- **Netherseer (Special Jobs):** Black Mage Lv. 8 + Time Mage Lv. 8 + Summoner Lv. 8. It resembles Skyseer but is Faith-dependent; the wiki reports The Ivalice Chronicles changes the usual low-Faith interaction, so confirm the game's actual formula before balancing. Its multi-hit attacks can likewise concentrate on one target.
- **Netherseer (Special Jobs):** Black Mage Lv. 8 + Time Mage Lv. 8 + Summoner Lv. 8.
- **Ark Knight (Guest Jobs):** Job Level 8 Samurai is a proposed thematic requirement; confirm it during the research and balance review.

These are proposed design requirements, not canonical game unlock conditions. They remain subject to wiki research, checking that prerequisite job levels are achievable for generic units in the target build, and the planned balance review. Requirements for other jobs remain undecided.

## Special-job balance philosophy

Preserve the distinctive strength of jobs such as Skyseer and Netherseer rather than weakening them or making their unlocks easy. Their proposed high-level recipes are intentional; players who want a different balance can adjust their own local configuration.
