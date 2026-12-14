# Legendary Jobs — specification

## Scope

One Reloaded-II mod for *Final Fantasy Tactics: The Ivalice Chronicles* (Enhanced) gives generic units access to selected character jobs. Existing story characters and base-game jobs should remain unchanged.

| Job | Planned availability | Appearance |
| --- | --- | --- |
| Holy Knight | Male and female | Delita (Chapter 2/3) sprite and portrait, Agrias base, white and blue |
| Divine Knight | Male and female | Loffrey and Meliadoul bases, red and gold |
| Skyseer | Male and female | Marach base, brown and gray; Rapha base, gray with blue accents |
| Fell Knight | Male and female | Gaffgarion and Balmafula bases, black and red |
| Assassin | Male and female | Argath and Celia bases, dark clothes with original warm hair colors |

## Current status

- Holy Knight and Divine Knight have prototype textures; their animations and portraits need further in-game validation.
- Skyseer has prototype original-character sprites, palettes and portraits. Both presentations use Sky Mantra; all appearances need in-game validation.
- Assassin is a prototype using Subdual Arts. Its unlock is Thief level 8 and Ninja level 8. Validate skills, art and animations in game.
- Fell Knight has a prototype using Gaffgarion and Balmafula sprite bases and Fell Sword. It requires Knight 8 and Black Mage 8; its abilities still need in-game confirmation.
- Holy Knight requires Knight 8 and White Mage 8; Divine Knight requires Knight 8 and Geomancer 8.
- Divine Knight has prototype Loffrey and Meliadoul portraits. Assassin uses Argath's original portrait for men and the original Dancer portrait used by Celia for women; Fell Knight uses Gaffgarion's portrait for men and Balmafula's original NPC portrait for women. All require in-game validation.
- Portrait clothing and armor colors follow the corresponding male and female sprite palettes while preserving each portrait's face, skin, hair and expression.
- Assassin palette slots used by hair retain the original Argath and Dancer colors while the clothing slots remain dark.

## Requirements

- Reuse appropriate original abilities and preserve the original characters.
- Preserve the game's sprite layout, dimensions, transparency and animation alignment. Validate each presentation in game.
- Allow Legendary Jobs as possible jobs for human enemies in the game's existing non-story world-map random encounters. Preserve monster encounters and encounter variety; do not change story battles. Selection, spawn balance and compatibility still require research and testing.
- Use Reloaded-II, the FFTIVC utility mod loader and Mod Studio Framework.
- Keep the existing technical mod ID until a migration strategy for existing installations and saves is agreed.
- Test progression, gameplay balance, visual assets, portraits and compatibility before release.
