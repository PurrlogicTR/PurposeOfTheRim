# Purpose of the Rim

RimWorld 1.6 and 1.7 mod built from one set of sources: `net472` with Harmony 2 for 1.6,
`net10.0` with Harmony 3 for 1.7. Source code lives in `Source/`, game data in `Defs/`,
translations in `Languages/`, and the compiled mod assemblies in `1.6/Assemblies/` and
`1.7/Assemblies/`. There is no `Assemblies/` folder at the mod root: `LoadFolders.xml`
loads the root for both versions.

## Invariants

- Keep the mod additive and compatibility-safe. Prefer native state and narrow Harmony Postfix hooks.
- Avoid global scans, per-frame work, and per-tick work. The purpose engine runs on an hourly cadence.
- Objectives must use state that survives save/load. Persist every new per-pawn lifecycle field with Scribe.
- Missing optional DLC or mod integrations must fail closed without breaking pawn generation.
- Keep English, French, German, Spanish, Russian, Japanese, and Simplified Chinese DefInjected labels aligned.

## Verification

- Tests: `dotnet test Tests/PurposeOfTheRim.Tests.csproj -c Release`
- Build 1.7: `powershell -File Build/build-1.7.ps1` (no .NET 10 SDK needed), or
  `dotnet build Source/PurposeOfTheRim.csproj -c Release` with the .NET 10 SDK.
- Build 1.6: `dotnet build Build/1.6/PurposeOfTheRim.csproj -c Release`
- The tests run on the `net472` build. They need the 1.6 game assemblies at run time
  (`RimWorldManaged` property, or a copy in `Tests/lib/1.6-managed`).

