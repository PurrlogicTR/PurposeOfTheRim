# Extending Purpose of the Rim

Drives, goals, and nightmares are custom Defs. An addon can declare them in XML and reuse the workers shipped with Purpose. Write C# only when none of those workers matches the game state you need.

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
  <description>Lives for risky deals.</description>
  <rarity>Rare</rarity>                 <!-- Common | Uncommon | Rare | Legendary -->
  <genWeight>0.8</genWeight>            <!-- relative roll weight -->
  <iconPath>YourMod/Drives/Smuggler</iconPath>

  <arcObjectives>                       <!-- one becomes the life arc -->
    <li>Goal_Smuggler_Fortune</li>
  </arcObjectives>

  <nightmares>                          <!-- preferred nightmares for this drive -->
    <li>Purpose_NM_Helpless</li>
  </nightmares>

  <!-- Positive weights favour the high pole. Negative weights favour the low pole. -->
  <personalityAffinities>
    <li><channel>Ambition</channel><weight>0.8</weight></li>
    <li><channel>Honesty</channel><weight>-0.5</weight></li>
  </personalityAffinities>

  <failureScar>Purpose_Scar_Bitter</failureScar>
  <failureChance>0.10</failureChance>

  <!-- <requiredMod>Ludeon.RimWorld.Royalty</requiredMod> -->
</PurposeOfTheRim.DriveDef>
```

Optional fields:

- `mediumObjectives`: preferred medium goals. Purpose uses the global Medium pool when the list is empty.
- `minorObjectives`: preferred small goals. Purpose uses the global Small pool when the list is empty.
- `behaviors`: `PredatorMurder`, `HealerGrief`, `GloryRivalry`, `SocialWithdrawalCrowded`, or `SocialWithdrawalIsolated`.

`personalityAffinities` channels: `Empathy`, `Temperament`, `Resilience`, `Sociability`, `Optimism`, `Ambition`, `Honesty`.

---

## ObjectiveDef

`workerClass` decides whether a goal is eligible, how it reports progress, and when it completes.

```xml
<PurposeOfTheRim.ObjectiveDef>
  <defName>Goal_Smuggler_Fortune</defName>
  <label>build a smuggler's fortune</label>
  <tier>Arc</tier>                       <!-- Small | Medium | Arc -->
  <rarity>Legendary</rarity>
  <iconPath>YourMod/Goals/Smuggler</iconPath>
  <workerClass>PurposeOfTheRim.ObjectiveWorker_Wealth</workerClass>
  <targetCount>150000</targetCount>
  <completionHint>Reach 150,000 colony wealth.</completionHint>
  <revealAfterTicks>60000</revealAfterTicks>   <!-- hidden until this delay passes -->
  <signatureTrait>Purpose_Magnate</signatureTrait>
  <completionThought>Purpose_DreamFulfilled</completionThought>
</PurposeOfTheRim.ObjectiveDef>
```

Purpose keeps one Arc, one Medium, and two Small goals active. Medium and Small slots refill 60,000 ticks after completion. Arcs do not repeat. `completionHint` overrides the worker's generated instruction and should describe an action the player can recognize in game.

### Built-in objective workers

| workerClass | Complete when | Reads |
|---|---|---|
| `ObjectiveWorker_SkillLevel` | a skill reaches the target | `skill` (optional; best passion if omitted), `targetCount` |
| `ObjectiveWorker_KillCount` | total kills reach the target | `targetCount` |
| `ObjectiveWorker_Record` | any `RecordDef` reaches the target | `record` (RecordDef defName), `targetCount` |
| `ObjectiveWorker_BondCount` | N colonists like the pawn enough | `targetCount`, `opinionThreshold` |
| `ObjectiveWorker_LovePartner` | the pawn has a living spouse, lover or fiance | none |
| `ObjectiveWorker_RaiseChild` | a living child reaches the game's Adult developmental stage | none |
| `ObjectiveWorker_ChildrenCount` | N living children (Biotech) | `targetCount` |
| `ObjectiveWorker_AnimalBond` | N bonded animals | `targetCount` |
| `ObjectiveWorker_OwnBedroom` | owns a private bedroom | none |
| `ObjectiveWorker_HasTitle` | royal title seniority reaches the target (Royalty) | `targetCount` |
| `ObjectiveWorker_HasRole` | holds an ideoligion role (Ideology) | none |
| `ObjectiveWorker_MechCount` | controls N mechs (Biotech) | `targetCount` |
| `ObjectiveWorker_BionicCount` | N installed bionic/archotech parts | `targetCount` |
| `ObjectiveWorker_Wealth` | colony wealth reaches the target | `targetCount` |
| `ObjectiveWorker_AgeReached` | biological age reaches the target | `targetCount` |
| `ObjectiveWorker_PsylinkLevel` | psylink level reaches the target (Royalty) | `targetCount` |
| `ObjectiveWorker_IdeoLeader` | holds the leader role of their ideoligion (Ideology) | none |
| `ObjectiveWorker_Certainty` | ideoligion certainty reaches the target percent (Ideology) | `targetCount` (0 to 100) |
| `ObjectiveWorker_XenogeneCount` | carries N implanted xenogenes (Biotech) | `targetCount` |
| `ObjectiveWorker_Mechlink` | is a mechanitor (Biotech) | none |
| `ObjectiveWorker_TimeDriving` | sampled in-game hours spent crewing a movement seat of any Vehicle Framework vehicle; `targetCount` 1 = has driven at least once | `targetCount` |
| `ObjectiveWorker_PsycastLevel` | Vanilla Psycasts Expanded psycaster level reaches the target | `targetCount` |
| `ObjectiveWorker_TimeInJob` | sampled in-game hours spent in a `JobDef`; a comma-separated list uses the first existing JobDef | `job` (JobDef defName(s)), `targetCount` |
| `ObjectiveWorker_WornApparelType` | wears an apparel of the given class (full type name, silent-fail), e.g. `VFEPirates.Apparel_Warcasket` | `apparelClass` |
| `ObjectiveWorker_Expertise` | holds N Vanilla Skills Expanded expertises (reflection, no-op without VSE) | `targetCount` |
| `ObjectiveWorker_HasHediff` | carries a matching implant, condition, or mutation | `hediff` (HediffDef defName) |
| `ObjectiveWorker_HasThought` | has a matching memory or active situational thought | `thought` (ThoughtDef defName) |
| `ObjectiveWorker_Cannibal` | kills the target number of humanlikes, then eats human meat | `targetCount` |

Memories expire after a few days, so `ObjectiveWorker_HasThought` belongs on **Small** objectives only: a hidden Arc could miss its thought during the reveal window.

### Eligibility filters

Both `DriveDef` and `ObjectiveDef` accept eligibility fields. Purpose checks them before assignment and when migrating older saves.

```xml
<minAge>16</minAge>                                <!-- minimum biological age -->
<requiredWorkTags>Violent</requiredWorkTags>       <!-- skip if any listed WorkTag is disabled -->
<excludeTraits><li>Kind</li></excludeTraits>       <!-- skip if the pawn has any of these traits -->
```

`excludeTraits` is a hard cross-reference: only list traits from the base game or from mods your addon already depends on.

`ObjectiveWorker_TimeDriving`, `ObjectiveWorker_PsycastLevel`, `ObjectiveWorker_Expertise`, and `ObjectiveWorker_WornApparelType` resolve mod APIs through reflection. Pair them with the matching `requiredMod`: `SmashPhil.VehicleFramework`, `VanillaExpanded.VPsycastsE`, `vanillaexpanded.skills`, or `OskarPotocki.VFE.Pirates`. Workers reject the goal when their runtime signal cannot be resolved.

`requiredMod` supports OR groups separated by commas and AND terms separated by `&amp;` in XML.

```xml
<!-- Odyssey OR Vanilla Fishing Expanded -->
<requiredMod>Ludeon.RimWorld.Odyssey,VanillaExpanded.VCEF</requiredMod>

<!-- Odyssey AND Royalty -->
<requiredMod>Ludeon.RimWorld.Odyssey&amp;Ludeon.RimWorld.Royalty</requiredMod>
```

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
| `NightmareWorker_Bleeding` | total bleed rate reaches 20% per day |
| `NightmareWorker_Downed` | the pawn is downed |
| `NightmareWorker_Burning` | the pawn catches fire |
| `NightmareWorker_ChildDied` | one of the pawn's children dies |
| `NightmareWorker_Hypothermia` | the pawn has hypothermia |
| `NightmareWorker_LovedOneDied` | a loved one or close relative dies |
| `NightmareWorker_MentalBreak` | the pawn enters a mental state |
| `NightmareWorker_PartnerDied` | a spouse, lover, or fiance dies |
| `NightmareWorker_SeverePain` | pain reaches 60% |
| `NightmareWorker_Starving` | food falls to 10% or lower |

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

If the built-in workers do not fit, subclass `ObjectiveWorker` or `NightmareWorker` in your own assembly and point `workerClass` at it.

An objective worker must implement `IsComplete`. Override `CanAssign` when the goal depends on a pawn capability, DLC Def, or reflected API. Use `InitializeState` for a starting record value and `SampleTick` for short-lived signals. `CanSampleUnspawned` should remain false unless the worker supports contained pawns such as Vehicle Framework occupants. Implement `RequirementLabel`, `Progress`, and `ProgressLabel` when the base fields cannot explain the condition.

Purpose calls workers once per in-game hour. Keep checks local to the pawn and use game state that survives save and load.
