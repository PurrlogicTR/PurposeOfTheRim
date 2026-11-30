# Purpose of the Rim

RimWorld 1.6 mod targeting `net472`. Source code lives in `Source/`, game data in
`Defs/`, translations in `Languages/`, and the compiled mod assembly in `Assemblies/`.

## Invariants

- Keep the mod additive and compatibility-safe. Prefer native state and narrow Harmony Postfix hooks.
- Avoid global scans, per-frame work, and per-tick work. The purpose engine runs on an hourly cadence.
- Objectives must use state that survives save/load. Persist every new per-pawn lifecycle field with Scribe.
- Missing optional DLC or mod integrations must fail closed without breaking pawn generation.
- Keep English, French, German, Spanish, Russian, Japanese, and Simplified Chinese DefInjected labels aligned.

## Verification

- Tests: `dotnet test Tests/PurposeOfTheRim.Tests.csproj -c Release`
- Build: `dotnet build Source/PurposeOfTheRim.csproj -c Release`

