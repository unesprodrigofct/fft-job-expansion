# Reference Mod Analysis: FFTGenericJobs

Reference: [cipherxof/FFTGenericJobs](https://github.com/cipherxof/FFTGenericJobs)

Reviewed as an implementation example for the project's confirmed target, *Final Fantasy Tactics: The Ivalice Chronicles*. This document records architectural observations only; it does not copy the reference project's code.

## What the example does

The project describes itself as a mod for *The Ivalice Chronicles* that expands generic jobs. Its current implementation exposes the existing Dark Knight and Onion Knight jobs to generic units and extends the job-selection UI to display them.

This is useful precedent for making existing special jobs usable by generics. It is not, by itself, evidence that arbitrary new jobs, new abilities, or custom sprites can be added using the same approach.

## Technical observations

- It is a **Reloaded-II mod**, configured through `ModConfig.json`.
- The mod targets `fft_enhanced.exe` and uses the game's x64 process.
- The project is written in C# and targets `.NET 8` (`net8.0-windows7.0`).
- It depends on the FFT Ivalice Chronicles mod loader and Reloaded hook/signature-scanning libraries.
- It locates game functions using byte-pattern/signature scans, then hooks functions or applies guarded memory patches.
- It handles job-menu paging and extends the job-tree UI, not just the job's unlock data.
- The implementation refers to Dark Knight and Onion Knight job IDs `0xA0` and `0xA1`, and extends job-tree handling from 20 to 22 entries.
- `ModConfig.json` declares package metadata, dependencies, supported executable, and GitHub release details.

These observations come from the repository files, particularly `GenericJobs/Mod.cs`, `GenericJobs/JobTree.cs`, `GenericJobs/GenericJobs.csproj`, and `GenericJobs/ModConfig.json`.

## Implications for this project

1. **Confirmed game target:** The example targets the same game as this project: *The Ivalice Chronicles*.
2. **Separate unlock work from UI work:** Requirements, job-list visibility, job-tree display, ability data, and visuals may be distinct game systems that each need investigation.
3. **Check whether a job already exists:** Reusing a job already present in the game may be substantially different from defining a genuinely new job or adding a job ID.
4. **Investigate engine limits early:** Job slots, job-tree entries, menu pages, IDs, and save data may have fixed bounds. Adding several jobs could require broader changes than the reference mod's two-job extension.
5. **Guard version-specific patches:** The example checks expected bytes before applying patches. Any future hooks must be validated against the selected game build and fail safely when signatures or bytes do not match.
6. **Plan package compatibility:** Multiple packages that modify the same job tables, UI functions, or job-tree structures may conflict even when their job content differs. Test combined installation early.
7. **Do not assume sprite support:** The inspected job-menu/tree code does not establish how custom male/female battle sprites, animations, icons, or portraits are authored or registered. Research those systems separately.

## Questions to answer from further research

- Which existing job records can be reused, and which jobs require genuinely new records?
- How are unlock requirements stored and how does the game display multi-job requirements?
- What are the limits and data formats for job IDs, abilities, job-tree nodes, and menu slots?
- How are battle sprites, animations, palettes, and job icons loaded?
- Can the three planned packages safely extend the same job/UI structures together?
