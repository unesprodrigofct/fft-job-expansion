# Legendary Jobs — specification

## Scope

One Reloaded-II mod for *Final Fantasy Tactics: The Ivalice Chronicles* (Enhanced) gives generic units access to selected character jobs. Existing story characters and base-game jobs should remain unchanged.

| Job | Planned availability | Appearance |
| --- | --- | --- |
| Holy Knight | Male and female | Delita and Agrias bases, white and blue |
| Divine Knight | Male and female | Loffrey and Meliadoul bases, red and gold |
| Skyseer | Female only | Rapha base, blue and white |
| Netherseer | Male only | Marach base, brown and gray |
| Fallen Knight | Male and female | Gaffgarion and Balmafula bases, black and red |
| Assassin | Male and female | Argath and Celia bases, black clothes and dark hair |

## Current status

- Holy Knight and Divine Knight have prototype textures; their animations and portraits need further in-game validation.
- Skyseer and Netherseer exist, but their intended gender restrictions and updated appearances are not implemented.
- Assassin is a prototype using Subdual Arts. Its deployable test unlock is Squire level 1; the agreed final unlock is Thief level 8 and Ninja level 8. Validate skills, art and animations in game.
- Fallen Knight is planned, not implemented. Its abilities and requirements still need confirmation.
- Holy Knight's planned unlock is Knight 8 and White Mage 8; Divine Knight's is Knight 8 and Geomancer 8.
- Divine Knight portraits based on Loffrey and Meliadoul remain to be added. Assassin portraits have not been configured.

## Requirements

- Reuse appropriate original abilities and preserve the original characters.
- Preserve the game's sprite layout, dimensions, transparency and animation alignment. Validate each presentation in game.
- Use Reloaded-II, the FFTIVC utility mod loader and Mod Studio Framework.
- Keep the existing technical mod ID until a migration strategy for existing installations and saves is agreed.
- Test progression, gameplay balance, visual assets, portraits and compatibility before release.
