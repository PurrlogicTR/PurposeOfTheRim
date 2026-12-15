# Purpose of the Rim

![](About/Preview.png)

Purpose of the Rim gives colonists personal ambitions and fears without turning them into another needs bar.

Each colonist receives:

- one personality-weighted drive;
- four active goals: one life arc, one medium goal, and two small goals;
- one private nightmare tied to events such as death, pain, starvation, or a mental break.

The Aspiration tab shows the completion condition and current progress for every revealed goal. Medium and small goals renew one day after completion. Finished goals remain visible in the pawn's history.

The mod currently contains 33 drives, 76 goals, and 10 nightmares.

## Gameplay

Life arcs stay hidden at first, then reveal themselves through a letter. Completing an arc grants its signature trait. Completing smaller goals gives a mood memory and opens a replacement slot.

Ignoring a goal has no penalty. Nightmares react to events that happen in play and may leave a lasting scar.

## Compatibility

- RimWorld 1.6 and 1.7, and existing saves.
- Royalty, Ideology, Biotech, Anomaly, and Odyssey. DLC content only enters the pool when its requirements are active.
- Optional personality data from Trauma of the Rim through reflection.
- Optional goals for Vehicle Framework, Vanilla Psycasts Expanded, Vanilla Skills Expanded, Vanilla Fishing Expanded, and Vanilla Factions Expanded: Pirates.
- Harmony Postfix patches only. Purpose does not replace vanilla methods.

Purpose checks objectives once per in-game hour. It does not add a per-tick pawn scan.

## Languages

English, French, German, Spanish, Russian, Japanese, Korean, Simplified Chinese.

## Requirements

- RimWorld 1.6 or 1.7
- [Harmony](https://github.com/pardeike/HarmonyRimWorld/releases/latest)

## Addons

Addon authors can add drives, goals, and nightmares through XML. Built-in workers cover records, skills, relationships, thoughts, hediffs, titles, mod integrations, and other serialized game state. See [docs/MODDING.md](docs/MODDING.md).

## Building

Run:

```text
powershell -File Build/build-1.7.ps1
dotnet build Build/1.6/PurposeOfTheRim.csproj -c Release
```

The first line builds the RimWorld 1.7 assembly (.NET 10, Harmony 3) into `1.7/Assemblies/`, against the installed game. The second builds the RimWorld 1.6 assembly (.NET Framework 4.7.2, Harmony 2) into `1.6/Assemblies/`. Both use the same sources. Tests: `dotnet test Tests/PurposeOfTheRim.Tests.csproj -c Release`.

## Publishing

`powershell -File Build/make-release.ps1` copies only what the game loads (About, Defs, Languages, Textures, both DLL folders, LoadFolders.xml, LICENSE) to `../_release/PurposeOfTheRim`. Upload that folder to the Workshop, not the repository.

## License

MIT. Do what you want with it. A credit is appreciated.

RimWorld is a trademark of Ludeon Studios. This mod is not affiliated with or endorsed by Ludeon Studios.
