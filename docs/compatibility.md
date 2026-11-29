# Compatibility

## Package model

Special Jobs, Enemy Jobs, and Guest Jobs are separate mod packages maintained in this repository. Each package should be independently installable and releasable.

## Same-named jobs across packages

Ark Knight and Fell Knight are included in both Enemy Jobs and Guest Jobs as separate implementations. They may have different references, abilities, unlock requirements, and appearance assets.

## Combined installation

Before release, test each package individually and all supported combinations together. In particular:

- Check that installing Enemy Jobs and Guest Jobs together does not create duplicate job registrations or menu entries.
- Check shared IDs, assets, and data edits for collisions.
- Document any load order, dependency, or incompatibility requirements.
- Keep package-specific variants distinct where the game and modding tools allow it.

The target game version and modding toolchain are not yet selected, so implementation-specific compatibility behavior remains open.
