# Compatibility

> Historical multi-package planning: Legendary Jobs is now a single package. The guidance below must be reviewed before release.

## Package model

Special Jobs, Enemy Jobs, and Guest Jobs are separate mod packages maintained in this repository. Each package should be independently installable and releasable.

All packages target Reloaded-II and must declare the FFTIVC utility mod loader as a dependency. Prefer its supported table merging and asset override features over package-specific executable hooks or signature scans. First verify that the job data and unlock logic needed by this project are exposed; if not, investigate extending the shared loader or using its supported modding API before adding custom runtime patches.

## Same-named jobs across packages

Ark Knight and Fell Knight are included in both Enemy Jobs and Guest Jobs as separate implementations. They may have different references, abilities, unlock requirements, and appearance assets.

## Combined installation

Before release, test each package individually and all supported combinations together. In particular:

- Check that installing Enemy Jobs and Guest Jobs together does not create duplicate job registrations or menu entries.
- Check shared IDs, assets, and data edits for collisions.
- Document any load order, dependency, or incompatibility requirements.
- Keep package-specific variants distinct where the game and modding tools allow it.

The target game is *Final Fantasy Tactics: The Ivalice Chronicles*. Validate behavior against Enhanced and Classic modes as applicable, and record loader/game build requirements. Runtime signature scanning is a fallback for features the shared loader cannot expose, not the default integration strategy.
