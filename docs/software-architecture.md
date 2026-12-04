# Software architecture

Legendary Jobs is one Reloaded-II package in `LegendaryJobs/`. Shared domain, validation and adapter projects live in `src/`; tests live in `tests/`. The Special plugin remains an internal component of the single package, not a separate mod.

The package uses Mod Studio Framework job definitions under `LegendaryJobs/ModStudioJobs/` and research manifests under `LegendaryJobs/JobDefinitions/`. Keep game integration behind adapters and preserve the existing technical mod ID until migration is planned.
