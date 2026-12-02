# Software Architecture

> Historical multi-package planning: the current project ships one Legendary Jobs package; the Enemy and Guest plugin projects have been removed.

## Goal

Build this repository as a **modular monolith**: one solution and shared domain/application code, split into explicit modules with narrow contracts. The architecture should be understandable as a portfolio project without adding infrastructure that the game or loader does not need.

The three job packages remain separately installable Reloaded-II mods. They are module boundaries in the solution and packaging boundaries at release time; they do not require runtime plugin discovery or a separate service process.

## Proposed solution structure

```text
src/
  JobExpansion.Domain/             # Job, package-qualified JobId, unlock rules
  JobExpansion.Core/               # Shared module contract and boundaries
  JobExpansion.Services/           # Application use cases/orchestration
  JobExpansion.Repositories/       # Repository ports and manifest data access
  JobExpansion.Adapters.Json/      # JSON repository implementation
  JobExpansion.Plugins.Special/    # Special Jobs module and definitions
  JobExpansion.Plugins.Enemy/      # Enemy Jobs module and definitions
  JobExpansion.Plugins.Guest/      # Guest Jobs module and definitions
mods/
  special-jobs/SpecialJobs/        # Current Reloaded-II composition root
  enemy-jobs/                      # Future independent Reloaded-II package
  guest-jobs/                      # Future independent Reloaded-II package
tests/
  JobExpansion.Services.Tests/
```

The first implementation slice is now present: `Domain`, `Core`, `Services`, `Repositories`, a JSON repository adapter, and the Special/Enemy/Guest module identities. The Reloaded-II Special Jobs project is the current composition root and adapter. Dedicated FFTIVC table/gameplay adapters and Enemy/Guest Reloaded-II packages remain future work pending target-build inspection.

- **Domain:** immutable job identity and unlock rules. A `JobId` includes its package, so `special:ark-knight` and `guest:ark-knight` are different jobs. No file system, JSON, Reloaded-II, or game-process references.
- **Core:** small shared contracts, result/diagnostic types, and ports used across layers. It should not duplicate domain models or become a general-purpose utility bucket.
- **Services:** application use cases: load a package, validate definitions and unlock graphs, then coordinate registration. Services depend on Domain and Core abstractions.
- **Repositories:** define how services request and store job/package definitions. Keep repository interfaces independent of JSON and the game; implement them in adapters (for example, a JSON manifest repository).
- **Plugins:** Special, Enemy, and Guest modules each contribute their own definitions and package identity via a narrow plugin contract. They cannot depend on each other's internals.
- **Adapters:** Reloaded-II lifecycle/logging, FFTIVC loader APIs, and JSON repository implementations. These are the only projects allowed to reference those external APIs or formats.
- **Package composition roots:** each Reloaded-II package explicitly composes the shared application with its one job module and publishes only that package's content. They are the actual installable plugins; do not build a custom dynamic plugin scanner unless the loader requires it.
- **Tests:** Domain and Services tests run without the game or Reloaded-II. Adapter tests use synthetic fixtures; do not commit proprietary game data.

Start with fewer projects if the code is still tiny: layers may be folders/namespaces until there is enough code to justify separate assemblies. Keep the dependency boundaries explicit even before splitting every assembly.

## Dependency rules

1. Domain depends on no infrastructure.
2. Core contains abstractions and contracts but no game/loader implementation.
3. Services depend on Domain/Core, not adapters.
4. Repository interfaces belong inward (Core or a small repository-contract project); concrete JSON/game implementations belong in Adapters.
5. Plugins depend on Domain and the minimal module contract; they do not depend on one another.
6. Each package composition root wires Services, one plugin, repositories, and adapters explicitly.
7. Preserve separate `ModConfig.json`/package metadata and dependency declarations where Reloaded-II requires one mod entry per installable package.
8. Decide explicitly how shared assemblies are distributed (bundled per package versus a common Reloaded dependency) after checking Reloaded-II's assembly loading and packaging rules. Do not accidentally require users to install a fourth package.

## Runtime integration strategy

Use the FFTIVC utility mod loader's supported file, table-merging, and asset-override capabilities first. The adapter layer should isolate those mechanisms behind ports. If job registration or unlock behavior is not exposed, verify the gap against the target build before choosing an extension:

1. Prefer extending/contributing a reusable capability to the shared FFTIVC loader or its supported API.
2. Use a Reloaded-II code hook only for behavior that genuinely requires runtime logic and cannot be expressed through supported data edits.
3. If a hook is unavoidable, isolate signatures, version checks, and patch lifecycle in the adapter; fail safely on unknown builds.

This keeps the core portable and testable while making the actual integration constraints visible rather than pretending the initial scaffold already changes gameplay.

## Packaging and compatibility

- Keep Special Jobs, Enemy Jobs, and Guest Jobs independently installable and releaseable.
- Share only the minimal common runtime/library needed by package adapters; document whether it is bundled or installed as a dependency.
- Give every job a package-qualified key, for example `special-jobs:ark-knight` and `guest-jobs:ark-knight`.
- Define conflict/merge behavior for shared game tables and test standalone and combined installs.
- Record supported game modes/builds and required FFTIVC loader versions in package metadata and release notes.

## Incremental implementation

1. Keep the current Special Jobs assembly as a composition root only; do not add domain rules, JSON parsing, or game data edits to `Mod`.
2. Expand loader-independent tests for schema/semantic errors, package-qualified identities, and unlock graph cycles.
3. Define one narrow job-registration/game-data port and verify which operations the FFTIVC loader actually exposes on the Windows game installation.
4. Implement one end-to-end Holy Knight vertical slice, including a Reloaded package adapter, then reuse the pattern.
5. Add package-specific composition roots and combined-install tests, including same-named jobs and shared table edits.

Do not create a generic plugin framework or hook/signature abstraction until a concrete game integration demonstrates the need.
