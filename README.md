# Purpose of the Rim

A backend mod that gives colonists an inner life. Every pawn is generated with a deep drive, one to three life goals, and a private nightmare, and they act on it: a healer grieves a death on their watch, a predator's hatred can boil over when their mood breaks.

It is built entirely on vanilla systems, fully additive, Harmony Postfix only. No vanilla method is replaced.

## What a pawn gets

- **A drive** — the core of who they are. 23 of them, from healer, predator and glory-seeker to cannibal, ascetic and gardener. The drive is biased by personality, so you don't end up with a compassionate butcher.
- **Life goals** — some quick, some lifelong. The hard ones stay hidden and surface a few days in, with a letter. Fulfilling one grants a permanent, positive signature trait.
- **A nightmare** — the thing they dread most. When it actually happens (a loved one dies, they burn, they break), it hits hard, and can rarely leave a lasting scar.
- **No nagging meter.** Not chasing a dream costs nothing. Failure only stings, lightly.

Everything shows in a dedicated "Aspiration" tab, and the big moments surface through a custom on-screen banner.

## Compatibility

- Vanilla 1.6. Pure addition, safe to drop into an existing save.
- All four DLCs (Royalty, Ideology, Biotech, Anomaly). DLC-specific content is gated and degrades gracefully when a DLC is absent.
- Reads **Trauma of the Rim**'s personality layer when it is installed. Optional, reflection-based, no hard dependency.
- No known conflicts with the Vanilla Expanded suite.

## Requirements

- RimWorld 1.6
- [Harmony](https://github.com/pardeike/HarmonyRimWorld/releases/latest)

## For modders

Adding your own drives, goals, and nightmares is pure XML. The worker classes that read the game state already exist; a patch just references them. See [docs/MODDING.md](docs/MODDING.md).

## Building

The compiled assembly ships in `Assemblies/`. To build from source, open `Source/PurposeOfTheRim.csproj` (net472, references `Krafs.Rimworld.Ref` and `Lib.Harmony` from NuGet). The build drops the DLL into `Assemblies/`.

## License

MIT. Do what you want with it. A credit is appreciated.

RimWorld is a trademark of Ludeon Studios. This mod is not affiliated with or endorsed by Ludeon Studios.
