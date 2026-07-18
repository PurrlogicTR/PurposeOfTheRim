# Extending Purpose of the Rim

Drives, life goals, and nightmares are custom Defs. Adding your own is pure XML in a patch mod that loads after this one. No C# and no Harmony patch are needed: the worker classes that read the game state already exist, and your Def just points at one.

All three Def types are loaded by their full type name as the XML node:

```xml
<PurposeOfTheRim.DriveDef> ... </PurposeOfTheRim.DriveDef>
<PurposeOfTheRim.ObjectiveDef> ... </PurposeOfTheRim.ObjectiveDef>
<PurposeOfTheRim.NightmareDef> ... </PurposeOfTheRim.NightmareDef>
```

Put your files in your own mod's `Defs/` folder and list `fandeline.purposeoftherim` in your `loadAfter`.

---

## DriveDef

The core of a pawn's identity. One drive is rolled per pawn at generation, weighted by `genWeight` and biased by personality.

```xml
<PurposeOfTheRim.DriveDef>
  <defName>Drive_Smuggler</defName>
  <label>smuggler</label>
  <description>Lives for the deal nobody else would dare.</description>
  <rarity>Rare</rarity>                <!-- Common | Uncommon | Rare | Legendary -->
  <genWeight>0.8</genWeight>            <!-- relative roll weight -->
  <iconPath>YourMod/Drives/Smuggler</iconPath>

  <arcObjectives>                       <!-- one is picked as the lifelong arc -->
    <li>Goal_Smuggler_Fortune</li>
  </arcObjectives>

  <nightmares>                          <!-- one is picked as the private fear -->
    <li>Purpose_NM_Helpless</li>
  </nightmares>

  <!-- Bias the roll toward a coherent personality. weight > 0 favours the high pole,
       < 0 the low pole. Read from Trauma of the Rim if present, else from vanilla traits. -->
  <personalityAffinities>
    <li><channel>Ambition</channel><weight>0.8</weight></li>
    <li><channel>Honesty</channel><weight>-0.5</weight></li>
  </personalityAffinities>

  <!-- Optional: a small chance of a permanent scar when the defining failure hits. -->
  <failureScar>Purpose_Scar_Bitter</failureScar>
  <failureChance>0.10</failureChance>

  <!-- Optional: gate the whole drive behind a DLC / mod. Omitted = always available. -->
  <!-- <requiredMod>Ludeon.RimWorld.Royalty</requiredMod> -->
</PurposeOfTheRim.DriveDef>
```

Optional fields:

- `minorObjectives` — a list of `ObjectiveDef` for this drive's small goals. If omitted, the global pool of every `tier=Small` objective is used.
- `behaviors` — active behaviours the drive enables: `PredatorMurder`, `HealerGrief`, `GloryRivalry`, `SocialWithdrawalCrowded`, `SocialWithdrawalIsolated`.

`personalityAffinities` channels: `Empathy`, `Temperament`, `Resilience`, `Sociability`, `Optimism`, `Ambition`, `Honesty`.

---

## ObjectiveDef

A life goal. `workerClass` decides when it is complete. Pick one of the built-in workers below; none of them need any setup beyond the fields they read.

```xml
<PurposeOfTheRim.ObjectiveDef>
  <defName>Goal_Smuggler_Fortune</defName>
  <label>build a smuggler's fortune</label>
  <tier>Arc</tier>                       <!-- Small | Medium | Arc -->
  <rarity>Legendary</rarity>
  <iconPath>YourMod/Goals/Smuggler</iconPath>
  <workerClass>PurposeOfTheRim.ObjectiveWorker_Wealth</workerClass>
  <targetCount>150000</targetCount>
  <revealAfterTicks>60000</revealAfterTicks>   <!-- > 0 = hidden, revealed by letter -->
  <signatureTrait>Purpose_Magnate</signatureTrait>  <!-- granted on completion (arcs) -->
  <completionThought>Purpose_DreamFulfilled</completionThought>
</PurposeOfTheRim.ObjectiveDef>
```

### Built-in objective workers

| workerClass | Complete when | Reads |
|---|---|---|
| `ObjectiveWorker_SkillLevel` | a skill reaches the target | `skill` (optional; best passion if omitted), `targetCount` |
| `ObjectiveWorker_KillCount` | total kills reach the target | `targetCount` |
| `ObjectiveWorker_Record` | any `RecordDef` reaches the target | `record` (RecordDef defName), `targetCount` |
| `ObjectiveWorker_BondCount` | N colonists like the pawn enough | `targetCount`, `opinionThreshold` |
| `ObjectiveWorker_LovePartner` | the pawn has a spouse, lover or fiance | — |
| `ObjectiveWorker_RaiseChild` | a child of theirs reaches adulthood | — |
| `ObjectiveWorker_ChildrenCount` | N living children (Biotech) | `targetCount` |
| `ObjectiveWorker_AnimalBond` | N bonded animals | `targetCount` |
| `ObjectiveWorker_OwnBedroom` | owns a private bedroom | — |
| `ObjectiveWorker_HasTitle` | royal title seniority reaches the target (Royalty) | `targetCount` |
| `ObjectiveWorker_HasRole` | holds an ideoligion role (Ideology) | — |
| `ObjectiveWorker_MechCount` | controls N mechs (Biotech) | `targetCount` |
| `ObjectiveWorker_BionicCount` | N installed bionic/archotech parts | `targetCount` |
| `ObjectiveWorker_Wealth` | colony wealth reaches the target | `targetCount` |
| `ObjectiveWorker_AgeReached` | biological age reaches the target | `targetCount` |
| `ObjectiveWorker_PsylinkLevel` | psylink level reaches the target (Royalty) | `targetCount` |
| `ObjectiveWorker_IdeoLeader` | holds the leader role of their ideoligion (Ideology) | — |
| `ObjectiveWorker_Certainty` | ideoligion certainty reaches the target percent (Ideology) | `targetCount` (0–100) |
| `ObjectiveWorker_XenogeneCount` | carries N implanted xenogenes (Biotech) | `targetCount` |
| `ObjectiveWorker_Mechlink` | is a mechanitor (Biotech) | — |
| `ObjectiveWorker_TimeDriving` | sampled in-game hours spent crewing a movement seat of any Vehicle Framework vehicle; `targetCount` 1 = has driven at least once | `targetCount` |
| `ObjectiveWorker_PsycastLevel` | Vanilla Psycasts Expanded psycaster level reaches the target | `targetCount` |
| `ObjectiveWorker_TimeInJob` | sampled in-game hours spent in any `JobDef` (silent-fail); `job` accepts a comma-separated list, first existing JobDef wins — e.g. `Fish,VCEF_FishJob` covers Odyssey and Vanilla Fishing Expanded | `job` (JobDef defName(s)), `targetCount` |
| `ObjectiveWorker_WornApparelType` | wears an apparel of the given class (full type name, silent-fail), e.g. `VFEPirates.Apparel_Warcasket` | `apparelClass` |
| `ObjectiveWorker_Expertise` | holds N Vanilla Skills Expanded expertises (reflection, no-op without VSE) | `targetCount` |
| `ObjectiveWorker_HasHediff` | carries any `HediffDef` — implant, condition, mutation (silent-fail), e.g. `PilotAssistant` (Odyssey) | `hediff` (HediffDef defName) |
| `ObjectiveWorker_HasThought` | carries a mood memory of any `ThoughtDef` (silent-fail) — vanilla thoughts double as free event sensors: `Aurora`, `Catharsis`… | `thought` (ThoughtDef defName) |

Memories expire after a few days, so `ObjectiveWorker_HasThought` belongs on **Small** objectives only: a hidden Arc could miss its thought during the reveal window.

### Eligibility filters

Both `DriveDef` and `ObjectiveDef` accept optional eligibility fields, checked once at assignment. Use them to keep the roll coherent — no bloodthirsty dreams for a pacifist, no romance goals for a child:

```xml
<minAge>16</minAge>                                <!-- minimum biological age -->
<requiredWorkTags>Violent</requiredWorkTags>       <!-- skip if any listed WorkTag is disabled -->
<excludeTraits><li>Kind</li></excludeTraits>       <!-- skip if the pawn has any of these traits -->
```

`excludeTraits` is a hard cross-reference: only list traits from the base game or from mods your addon already depends on.

`ObjectiveWorker_TimeDriving`, `ObjectiveWorker_PsycastLevel`, `ObjectiveWorker_Expertise` and `ObjectiveWorker_WornApparelType` resolve their mod types by reflection and are no-ops when the mod is absent — always pair them with the matching `requiredMod` (`SmashPhil.VehicleFramework`, `VanillaExpanded.VPsycastsE`, `vanillaexpanded.skills`, `OskarPotocki.VFE.Pirates`) so the objective is never rolled without its mod.

`requiredMod` accepts a comma-separated list meaning *any of* — e.g. `Ludeon.RimWorld.Odyssey,VanillaExpanded.VCEF` keeps the fishing content available whether fishing comes from Odyssey or from Vanilla Fishing Expanded.

Use metrics the game actually records. Avoid anything that depends on tracking which pawn did what to whom: it is fragile and tends to cause problems.

---

## NightmareDef

The fear. Triggered by a real event through its worker; when it fires, the pawn takes a mood hit and, if the bridge is on, a push of Trauma stress.

```xml
<PurposeOfTheRim.NightmareDef>
  <defName>NM_BrokenBody</defName>
  <label>being broken and helpless</label>
  <workerClass>PurposeOfTheRim.NightmareWorker_Downed</workerClass>
  <hitThought>YourMod_DreadHit</hitThought>       <!-- your ThoughtDef, gained when it fires -->
  <traumaStress>2.0</traumaStress>                <!-- days of stress fed to Trauma, if present -->
  <iconPath>YourMod/Nightmares/BrokenBody</iconPath>
</PurposeOfTheRim.NightmareDef>
```

### Built-in nightmare workers

| workerClass | Fires when |
|---|---|
| `NightmareWorker_LovedOneDied` | a bonded pawn dies |
| `NightmareWorker_Downed` | the pawn is downed |
| `NightmareWorker_Burning` | the pawn catches fire |
| `NightmareWorker_MentalBreak` | the pawn enters a mental state |

---

## Icons

`iconPath` is resolved with `ContentFinder` against any active mod's `Textures/` folder, without the extension. A white silhouette on transparent reads best in the tab and the banner. If the texture is missing, a coloured rarity pip is drawn instead, so you can ship a Def before its art.

## Translations

Custom Def types need the full namespace as the `DefInjected` folder name, for example:

```
Languages/<Lang>/DefInjected/PurposeOfTheRim.DriveDef/YourDrives.xml
```

Vanilla types injected by your patch (`ThoughtDef`, `TraitDef`) use their plain names as usual.

## Writing your own worker

If none of the built-in workers fit, subclass `ObjectiveWorker` (override `IsComplete`, optionally `Progress` and `ProgressLabel`) or `NightmareWorker` (override `IsTriggered`) in your own assembly and point `workerClass` at it.
