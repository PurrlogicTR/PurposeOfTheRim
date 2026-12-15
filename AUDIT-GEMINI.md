# Audit RimWorld 1.7 — Purpose of the Rim

## Synthèse

- **Périmètre audité** : `T:\Dev\PurposeOfTheRim` — 66 fichiers C# (`Source/`), 51 fichiers XML (`About/`, `LoadFolders.xml`, `Defs/`, `Languages/`), `Source/PurposeOfTheRim.csproj`, `Tests/PurposeOfTheRim.Tests.csproj`, comparaison EN/FR exhaustive (71 clés `Keyed`, 254 entrées `DefInjected`), vérification statique des références IL de `Assemblies/PurposeOfTheRim.dll` contre `Assembly-CSharp.dll` et `UnityStubs.dll` de RimWorld `1.7.5021 rev1365`.
- **Compteurs par gravité** :
  - **Critique** : 2
  - **Haute** : 5
  - **Moyenne** : 6
  - **Basse** : 4
  - **Total** : 17

### Points vérifiés sans anomalie

- **XML & Defs** : 51/51 fichiers XML bien formés, 168 Defs sans `defName` dupliqué, 0 référence croisée interne cassée, tous les `workerClass` résolus, tous les `StatDef` et `DefName` non-Core protégés par `MayRequire` ou `requiredMod`.
- **Harmony** : 2 patches uniquement (`Patch_PawnKill`, `Patch_UIRoot_Toasts`), tous deux Postfix additifs ; cibles uniques sans surcharge ambiguë dans `Assembly-CSharp.dll` 1.7 (`Verse.Pawn.Kill(Nullable<DamageInfo>, Hediff)` et `RimWorld.UIRoot_Play.UIRootOnGUI()`).
- **API RimWorld 1.7 (vérification IL)** : 0 type manquant et 0 membre manquant entre `Assemblies/PurposeOfTheRim.dll` et RimWorld `1.7.5021` (`Assembly-CSharp.dll` + `UnityStubs.dll`). Le comportement runtime complet sous WaylithCLR (`net10.0`) reste **à vérifier** en jeu.
- **Traductions EN/FR** : alignement complet — 71/71 clés `Keyed` (0 manquante, 0 en trop, 0 décalage de placeholders `{VAR}`), 254/254 clés `DefInjected` présentes en français.
- **`ExposeData`** : tous les champs de `PurposeSettings`, `ObjectiveState`, `NightmareState`, `PawnPurpose` et `GameComponent_PurposeTracker` sont sérialisés avec des clés uniques et des gardes `PostLoadInit`.

---

## Critique

### 1. Incompatibilité RimWorld 1.7 dans les métadonnées, `LoadFolders.xml` et le ciblage `.csproj`

- **Fichier et ligne** :
  - `About/About.xml:8-10`
  - `LoadFolders.xml:7-11`
  - `Source/PurposeOfTheRim.csproj:4-6,26`
- **Gravité** : Critique
- **Effet en jeu** : Le mod ne déclare que `1.6` dans `<supportedVersions>` et `<v1.6>` dans `LoadFolders.xml`. Sous RimWorld 1.7 (`1.7.5021 rev1365`), le jeu signale le mod comme incompatible et `LoadFolders.xml` n'a aucune entrée `<v1.7>` explicite. De plus, le projet compile contre `Krafs.Rimworld.Ref` `1.6.4850` (`net472`), alors que RimWorld 1.7 tourne sur `.NET 10` (`net10.0` / WaylithCLR). L'inspection IL de `PurposeOfTheRim.dll` contre `Assembly-CSharp.dll` et `UnityStubs.dll` 1.7 montre 0 type/membre manquant, mais la compatibilité binaire et Harmony à l'exécution sous WaylithCLR reste **à vérifier** en jeu.
- **Comment le reproduire** : Activer le mod dans le gestionnaire de mods de RimWorld 1.7.
- **Correctif proposé** :
  - Ajouter `<li>1.7</li>` dans `<supportedVersions>` de `About/About.xml`.
  - Ajouter `<v1.7><li>/</li></v1.7>` dans `LoadFolders.xml`.
  - Mettre à jour `Source/PurposeOfTheRim.csproj` vers la référence RimWorld 1.7 (ou multi-cibler 1.6/1.7 via dossiers `1.6/` et `1.7/` dans `LoadFolders.xml`) et recompiler + tester en jeu sous 1.7.

### 2. Tous les 43 traits signature et cicatrices sont générés aléatoirement sur tous les pawns du jeu

- **Fichier et ligne** :
  - `Defs/TraitDefs_Signature.xml:11-560` (38 `TraitDef`, ex. ligne 17)
  - `Defs/TraitDefs_Scars.xml:12-80` (5 `TraitDef`, ex. ligne 18)
- **Gravité** : Critique
- **Effet en jeu** : `<commonality>0</commonality>` est placé à l'intérieur de `<degreeDatas><li>` au lieu d'être placé directement sous `<TraitDef>`. Vérifié dans l'IL de RimWorld 1.7 (`RimWorld.TraitDef..ctor` et `Verse.PawnGenerator.RandomTraitDegree`) : `TraitDef.commonality` vaut `1f` par défaut, et `RandomTraitDegree` court-circuite et retourne `degreeDatas[0].degree` dès que `degreeDatas.Count == 1` sans lire `TraitDegreeData.commonality`. Résultat : les 38 traits de fin d'arc (`lifebinder`, `bloodsworn`, `the chosen`, `archon`, etc.) et les 5 cicatrices (`feverish`, `shaken`, `bitter`, `heartbroken`, `hollow`) sont tirés au sort lors de toute génération de pawn (colons, raiders, visiteurs, marchands) avec un poids de `1.0`, polluant tout le jeu et cassant la progression du mod.
- **Comment le reproduire** : Lancer une nouvelle partie et générer quelques colons ou un raid ; des pawns apparaissent avec des traits `Purpose_*` / `Purpose_Scar_*` dès la naissance.
- **Correctif proposé** : Déplacer `<commonality>0</commonality>` directement sous chaque `<TraitDef>` (frère de `<defName>` et `<degreeDatas>`) dans `Defs/TraitDefs_Signature.xml` et `Defs/TraitDefs_Scars.xml` :
  ```xml
  <TraitDef>
    <defName>Purpose_Lifebinder</defName>
    <commonality>0</commonality>
    <degreeDatas>
      <li>
        <label>lifebinder</label>
  ```

---

## Haute

### 3. `NightmareWorker_LovedOneDied` interroge `PawnRelationDefOf.Child` comme relation directe (relation implicite)

- **Fichier et ligne** : `Source/Workers/Nightmares/NightmareWorker_LovedOneDied.cs:14,17-20`
- **Gravité** : Haute
- **Effet en jeu** : Vérifié dans `Data/Core/Defs/PawnRelationDefs/PawnRelations_FamilyByBlood.xml:32-50` (`<implied>true</implied>`) et dans l'IL de `RimWorld.Pawn_RelationsTracker.DirectRelationExists` : appeler `DirectRelationExists(PawnRelationDefOf.Child, ctx.otherPawn)` logue un avertissement `"Child is not a direct relation."` à chaque mort d'un humanlike (raid, visiteur, colon) pour chaque colon ayant le cauchemar `Purpose_NM_LoseLovedOne` (si opinion < 40 et pas Spouse/Lover), et retourne toujours `false`. Le cauchemar rate donc la mort d'un enfant à faible opinion (ex. nouveau-né). De plus, `PawnRelationDefOf.Fiance` n'est pas vérifié (contrairement à `NightmareWorker_PartnerDied.cs:14`) et `pawn` n'est pas null-checké ligne 14.
- **Comment le reproduire** : Assigner `Purpose_NM_LoseLovedOne` à un colon, puis tuer un humanlike quelconque (log spam immédiat) ou un nouveau-né du colon avec opinion < 40 (le cauchemar ne se déclenche pas).
- **Correctif proposé** : Remplacer la ligne 19 par `pawn.relations.Children.Contains(ctx.otherPawn)` (comme `NightmareWorker_ChildDied.cs:13`), ajouter `PawnRelationDefOf.Fiance` et garder `if (pawn?.relations == null) return false;`.

### 4. Boucle infinie de migration horaire pour les pawns ayant déjà terminé leur Arc

- **Fichier et ligne** : `Source/Core/PurposeEngine.cs:252-269` (en lien avec `Source/Core/ObjectiveLifecyclePolicy.cs:32-42`)
- **Gravité** : Haute
- **Effet en jeu** : `MigrateObjectiveSlots` n'incrémente `purpose.objectiveSystemVersion` vers `CurrentVersion` (2) que si `MissingActiveSlots(purpose, ObjectiveTier.Arc) == 0`. Or `MissingActiveSlots` ne compte que les objectifs `!state.completed`. Si un colon issu d'une ancienne sauvegarde (`objectiveSystemVersion < 2`) ou généré avec un slot Medium/Small manquant a déjà terminé son Arc (`completed == true`), `MissingActiveSlots(Arc)` vaut toujours `1`. `MigrateObjectiveSlots` tourne alors **toutes les heures indéfiniment**, et court-circuite le délai de renouvellement de 60 000 ticks (1 jour) en remplissant immédiatement les slots Medium et Small dès l'heure suivante après complétion.
- **Comment le reproduire** : Charger une sauvegarde avec `objectiveSystemVersion < 2` où un colon a un Arc complété (ou compléter l'Arc d'un enfant généré sans slot Medium/Small complet) et terminer un objectif Small : il est remplacé à l'heure suivante au lieu d'attendre 60 000 ticks.
- **Correctif proposé** : Vérifier que le pawn possède un Arc (actif OU complété), par ex. `purpose.Arc != null` au lieu de `MissingActiveSlots(purpose, ObjectiveTier.Arc) == 0` à la ligne 265 de `PurposeEngine.cs`.

### 5. Crash non protégé par réflexion dans `ObjectiveWorker_Expertise` (Vanilla Skills Expanded)

- **Fichier et ligne** : `Source/Workers/Objectives/ObjectiveWorker_Expertise.cs:37-46`
- **Gravité** : Haute
- **Effet en jeu** : Ligne 40-41, `tracker` retourné par `expertiseOf.Invoke(null, new object[] { pawn })` n'est pas vérifié avant `allExpertise.GetValue(tracker)`, et aucun bloc `try/catch` n'entoure la réflexion. Si VSE retourne `null` pour un pawn ou change de signature interne, une `TargetException` / `TargetInvocationException` non interceptée interrompt `PurposeEngine.Tick` (bloquant la boucle pour tous les colons suivants) et fait planter le rendu de `ITab_Pawn_Purpose.FillTab`.
- **Comment le reproduire** : Avec Vanilla Skills Expanded actif, évaluer un pawn dont `Expertise(pawn)` retourne `null` ou dont l'API VSE a évolué.
- **Correctif proposé** : Vérifier `if (tracker == null) return 0;` et encapsuler l'invocation dans un `try/catch` qui échoue silencieusement (`return 0;`), comme le fait déjà `TraumaBridge.TryReadPersonality`.

### 6. Toasts fantômes et fuites mémoire inter-sauvegardes (`PurposeNotify.Clear` jamais appelé)

- **Fichier et ligne** :
  - `Source/UI/PurposeToast.cs:60-61,88-92,180-185`
  - `Source/GameComponent_PurposeTracker.cs:17-52`
- **Gravité** : Haute
- **Effet en jeu** : `PurposeNotify.Clear()` est défini mais n'est jamais appelé. Les collections statiques `pending` et `active` conservent les toasts (et leurs références `Pawn` de la partie précédente) après un chargement de sauvegarde ou retour au menu. Les anciens bandeaux continuent de s'afficher dans la nouvelle partie, `PortraitsCache.Get(t.target, ...)` est appelé sans vérifier `!t.target.Destroyed`, et la référence au `Pawn` retient l'ancien graphe `Game`/`Map` en mémoire.
- **Comment le reproduire** : Déclencher plusieurs bandeaux (ex. debug action `Fire sample banners`), puis charger immédiatement une autre sauvegarde ou démarrer une nouvelle partie : les anciens bandeaux apparaissent dans la nouvelle partie.
- **Correctif proposé** : Appeler `PurposeNotify.Clear()` dans `GameComponent_PurposeTracker.StartedNewGame()`, `LoadedGame()` et/ou le constructeur `GameComponent_PurposeTracker(Game game)`, et vérifier `t.target != null && !t.target.Destroyed` avant `PortraitsCache.Get` dans `PurposeToast.cs:180`.

### 7. Objectifs Ideology assignables et impossibles à accomplir en mode Classic Ideology

- **Fichier et ligne** :
  - `Source/Workers/Objectives/ObjectiveWorker_Certainty.cs:9-25`
  - `Source/Workers/Objectives/ObjectiveWorker_HasRole.cs:7-17`
  - `Source/Workers/Objectives/ObjectiveWorker_IdeoLeader.cs:8-19`
- **Gravité** : Haute
- **Effet en jeu** : Ces trois workers ne surchargent pas `CanAssign(Pawn pawn)`. Quand le DLC Ideology est installé mais que la partie est jouée en mode Classic (`Find.IdeoManager.classicMode == true`, `pawn.Ideo == null`), ou pour un enfant sans idéologie, `ModsConfig.IdeologyActive` vaut `true` : les colons reçoivent donc des objectifs (`Certainty`, `HasRole`, `IdeoLeader`) impossibles à valider.
- **Comment le reproduire** : Lancer une partie avec Ideology actif en mode « Classic » ; les colons peuvent tirer les drives/objectifs `Certainty`, `HasRole` ou `IdeoLeader` qui restent bloqués à 0%.
- **Correctif proposé** : Ajouter `public override bool CanAssign(Pawn pawn) => ModsConfig.IdeologyActive && !Find.IdeoManager.classicMode && pawn?.Ideo != null;` dans ces trois workers (et `pawn?.ideo != null` pour `ObjectiveWorker_Certainty`).

---

## Moyenne

### 8. Déréférencements null non gardés dans plusieurs workers, `PurposeEngine` et `PurposeDebugActions`

- **Fichier et ligne** :
  - `Source/Workers/Objectives/ObjectiveWorker_BondCount.cs:31` (`other.relations.OpinionOf(pawn)` sans check `other.relations != null`)
  - `Source/Workers/Objectives/ObjectiveWorker_Cannibal.cs:16,30,35,39` (`state.progressBaseline` sans check `state != null`)
  - `Source/Workers/Objectives/ObjectiveWorker_Record.cs:38,42,47,53` (`state.progressBaseline` sans check `state != null`)
  - `Source/Workers/Objectives/ObjectiveWorker_KillCount.cs:11,15,18,21` (`state.progressBaseline` sans check `state != null`)
  - `Source/Workers/Objectives/ObjectiveWorker_TimeDriving.cs:48,53` (`prop.GetValue(holder)` sans `try/catch` ; `state.tally++` sans `state != null`)
  - `Source/Workers/Objectives/ObjectiveWorker_TimeInJob.cs:23,44` (`def.job` sans `def != null` ; `state.tally++` sans `state != null`)
  - `Source/Core/PurposeEngine.cs:43,52` (`os.completed` et `os.def` sans `os == null`)
  - `Source/Debug/PurposeDebugActions.cs:68` (`comp.Set(p, pp)` sans check `comp != null`)
- **Gravité** : Moyenne
- **Effet en jeu** : `NullReferenceException` potentielle en présence de pawns moddés sans `relations` (`BondCount`), d'un état corrompu au chargement (`os == null`), d'un changement d'API Vehicle Framework (`TimeDriving`), ou d'un appel direct aux workers.
- **Comment le reproduire** : Avoir un colon moddé avec `relations == null` et un colon portant un objectif `BondCount`, ou appeler un worker avec `state == null`.
- **Correctif proposé** : Ajouter `if (other == pawn || other?.relations == null) continue;` dans `BondCount`, `if (state == null) return ...;` (ou `state?.progressBaseline ?? 0f`) dans les workers concernés, `if (os?.def == null) continue;` dans `PurposeEngine`, un `try/catch` dans `TimeDriving.IsDriving`, et `if (comp != null && pp != null)` dans `PurposeDebugActions.Reassign`.

### 9. `InCrowdedQuarters` parcourt toute la carte extérieure si le lit est dehors

- **Fichier et ligne** : `Source/Behaviors/PurposeBehaviors.cs:110-119`
- **Gravité** : Moyenne
- **Effet en jeu** : Si un colon possède un lit placé en extérieur (`room.PsychologicallyOutdoors == true`), `bed.GetRoom()` retourne la région extérieure. `room.ContainedAndAdjacentThings` parcourt alors tous les objets de la zone extérieure de la carte (coût CPU inutile) et compte tous les colons dehors : dès 4 colons présents dehors, le pawn reçoit à tort le malus `Purpose_Withdrawn` (« quartiers surpeuplés »).
- **Comment le reproduire** : Placer le lit d'un colon ayant `SocialWithdrawalCrowded` dehors (ex. début de partie ou campement) avec au moins 4 colons sur la carte.
- **Correctif proposé** : Ajouter `if (room == null || room.PsychologicallyOutdoors) return false;` à la ligne 114 de `PurposeBehaviors.cs`.

### 10. Perte définitive du `PawnPurpose` lorsqu'un colon est temporairement kidnappé

- **Fichier et ligne** : `Source/Core/PurposeEngine.cs:21-23`, `Source/Core/PurposeUtil.cs:38-40`
- **Gravité** : Moyenne
- **Effet en jeu** : À chaque tick horaire, `PurposeEngine.Tick` purge de `data` tout pawn pour lequel `!PurposeUtil.IsOurs(kv.Key)`. Lorsqu'un colon est enlevé par des raiders ou passe temporairement hors colonie (faction ennemie/prisonnier d'une autre faction), son `PawnPurpose` (drive, progression d'arc, historique des objectifs, cauchemar) est définitivement détruit. S'il est ensuite secouru ou racheté, il reçoit une toute nouvelle identité aléatoire.
- **Comment le reproduire** : Laisser un raid kidnapper un colon, attendre 1 heure en jeu, puis le secourir via une quête de sauvetage : son drive et son historique sont perdus.
- **Correctif proposé** : Ne purger que les pawns `null`, `Destroyed` ou définitivement morts sans corps (`Dead && Corpse == null`), ou conserver les pawns vivants tant qu'ils ne sont pas nettoyés par `WorldPawnGC` (ex. ne purger `!IsOurs` que si le pawn n'est pas un ancien colon / `Find.WorldPawns.Contains(pawn)`).

### 11. `completionHint` ignoré par 23 des 28 `ObjectiveWorker` malgré la documentation

- **Fichier et ligne** : `docs/MODDING.md:81` vs `Source/Workers/Objectives/ObjectiveWorker_*.cs` (tous sauf `Cannibal`, `HasThought`, `Record`, `TimeInJob`, `WornApparelType`)
- **Gravité** : Moyenne
- **Effet en jeu** : La documentation affirme que `completionHint` remplace l'instruction générée par le worker. En pratique, 23 workers (dont `SkillLevel`, `KillCount`, `Wealth`, `BondCount`, `AgeReached`, etc.) surchargent `RequirementLabel` sans vérifier `!def.completionHint.NullOrEmpty()`. Les 4 Defs du mod de base utilisant `completionHint` tombent sur des workers compatibles, mais tout addon suivant `MODDING.md` verra son `completionHint` silencieusement ignoré.
- **Comment le reproduire** : Déclarer un `ObjectiveDef` avec `workerClass` = `ObjectiveWorker_Wealth` et un `<completionHint>` personnalisé : l'onglet affiche toujours le texte générique `Purpose_Requirement_Wealth`.
- **Correctif proposé** : Dans `ObjectiveWorker.RequirementLabel`, implémenter le pattern Template Method : retourner `def.completionHint` si non vide, sinon déléguer à une méthode `protected virtual string DefaultRequirementLabel(Pawn pawn, ObjectiveState state)`.

### 12. Allocations répétées dans le tick horaire et à chaque frame IMGUI de l'onglet Aspiration

- **Fichier et ligne** :
  - `Source/Core/PurposeEngine.cs:21`
  - `Source/UI/ITab_Pawn_Purpose.cs:77-102`
- **Gravité** : Moyenne
- **Effet en jeu** :
  - `PurposeEngine.Tick` alloue `comp.All.ToList()` à chaque heure même quand aucun pawn n'est à supprimer.
  - `ITab_Pawn_Purpose.FillTab` tourne à chaque appel `OnGUI` (`Layout` + `Repaint`, ~120 fois/sec quand l'onglet est ouvert), alloue 6 `List<>` par appel et réévalue tous les workers (`Progress`, `ProgressLabel`, `RequirementLabel`), y compris `PawnsFinder.AllMaps_FreeColonists` (`BondCount`), `relations.Children` (`RaiseChild`/`ChildrenCount`) et la réflexion VSE (`Expertise`). Sur une grande colonie, garder l'onglet ouvert génère du GC et du travail redondant par frame.
- **Comment le reproduire** : Ouvrir l'onglet Aspiration sur un colon ayant un objectif `BondCount` ou `Expertise` dans une colonie de 30+ colons et observer le profiler / GC.
- **Correctif proposé** : Utiliser un tampon `static readonly List<Pawn> purgeBuffer = new List<Pawn>();` dans `PurposeEngine.Tick`, et réutiliser les listes membres de `ITab_Pawn_Purpose` (ou mettre en cache les mesures/progressions par pawn + `TicksGame` / toutes les 30-60 ticks).

### 13. Chaîne codée en dur en anglais dans `PurposeBehaviors.TickPredator`

- **Fichier et ligne** : `Source/Behaviors/PurposeBehaviors.cs:94`
- **Gravité** : Moyenne
- **Effet en jeu** : Lorsqu'un colon avec le comportement `PredatorMurder` entre en `MurderousRage`, la raison affichée dans la lettre de crise mentale est en dur en anglais (`"Purpose: a predator's hatred boiled over"`), même si le jeu est en français (ou toute autre langue traduite).
- **Comment le reproduire** : Mettre le jeu en français et déclencher `TickPredator` sur un colon `Predator` à moral < 25% avec un colon haï (< -40).
- **Correctif proposé** : Remplacer la chaîne littérale par `"Purpose_MentalBreak_Predator".Translate()` et ajouter la clé dans les fichiers `Languages/*/Keyed/Keys.xml`.

---

## Basse

### 14. 3 textures d'icônes référencées en XML mais absentes de `Textures/`

- **Fichier et ligne** :
  - `Defs/DriveDefs.xml:575-577` (`Drive_Juggernaut` -> `Purpose/Drives/Juggernaut`)
  - `Defs/ObjectiveDefs.xml:861-862` (`Purpose_Arc_Specialist` -> `Purpose/Goals/Arc_Specialist`)
  - `Defs/ObjectiveDefs.xml:875-876` (`Purpose_Arc_Warcasket` -> `Purpose/Goals/Arc_Warcasket`)
- **Gravité** : Basse
- **Effet en jeu** : Les fichiers `.png` correspondants n'existent pas dans `Textures/`. `PurposeIcons.Get` utilise `reportFailure: false` et retombe proprement sur la pastille de rareté (pas d'erreur console), mais ces 3 éléments n'ont pas leur icône dédiée.
- **Comment le reproduire** : Assigner `Drive_Juggernaut` ou `Purpose_Arc_Specialist` / `Purpose_Arc_Warcasket` (avec VSE / VFE Pirates) et ouvrir l'onglet Aspiration.
- **Correctif proposé** : Ajouter les 3 fichiers `.png` manquants (`Textures/Purpose/Drives/Juggernaut.png`, `Textures/Purpose/Goals/Arc_Specialist.png`, `Textures/Purpose/Goals/Arc_Warcasket.png`) ou pointer vers des icônes existantes.

### 15. Division par zéro non gardée dans `Progress()` si `def.targetCount <= 0`

- **Fichier et ligne** : 14 workers, dont `Source/Workers/Objectives/ObjectiveWorker_AgeReached.cs:12`, `ObjectiveWorker_AnimalBond.cs:15`, `ObjectiveWorker_BionicCount.cs:13`, `ObjectiveWorker_BondCount.cs:13`, `ObjectiveWorker_Cannibal.cs:35`, `ObjectiveWorker_Certainty.cs:15`, `ObjectiveWorker_ChildrenCount.cs:17`, `ObjectiveWorker_KillCount.cs:18`, `ObjectiveWorker_MechCount.cs:14`, `ObjectiveWorker_PsycastLevel.cs:47`, `ObjectiveWorker_PsylinkLevel.cs:16`, `ObjectiveWorker_Record.cs:47`, `ObjectiveWorker_SkillLevel.cs:30`, `ObjectiveWorker_Wealth.cs:12`, `ObjectiveWorker_XenogeneCount.cs:15`.
- **Gravité** : Basse
- **Effet en jeu** : Aucun `ObjectiveDef` du mod de base n'a `targetCount <= 0`, mais si un addon XML définit `targetCount = 0`, la division flottante produit `NaN` ou `Infinity`, ce qui corrompt la largeur de la barre de progression dans `ITab_Pawn_Purpose.cs:342`.
- **Comment le reproduire** : Créer un `ObjectiveDef` d'addon avec `<targetCount>0</targetCount>` et ouvrir l'onglet Aspiration.
- **Correctif proposé** : Garder `def.targetCount <= 0 ? 1f : ...` (ou un helper `PurposeUtil.Ratio(current, def.targetCount)`).

### 16. 2 clés de traduction `Keyed` inutilisées

- **Fichier et ligne** :
  - `Languages/English/Keyed/Keys.xml:28,31` (`Purpose_GoalsHeader`, `Purpose_NoGoals`)
  - `Languages/French/Keyed/Keys.xml:28,31` (`Purpose_GoalsHeader`, `Purpose_NoGoals`)
- **Gravité** : Basse
- **Effet en jeu** : Aucun impact en jeu ; clés mortes laissées après une refonte de l'UI.
- **Comment le reproduire** : Rechercher `Purpose_GoalsHeader` et `Purpose_NoGoals` dans `Source/` : 0 occurrence.
- **Correctif proposé** : Supprimer ces deux clés des fichiers `Languages/*/Keyed/Keys.xml` (dans les 7 langues) lors d'un nettoyage.

### 17. Null-checks défensifs mineurs dans `PurposeBehaviors` et `ObjectiveWorker_HasTitle`

- **Fichier et ligne** :
  - `Source/Behaviors/PurposeBehaviors.cs:60` (`dead.RaceProps.Humanlike` sans `dead.RaceProps != null` dans la méthode `public OnColonistDeath`)
  - `Source/Behaviors/PurposeBehaviors.cs:93` (`pawn.mindState.mentalStateHandler` sans `?.`)
  - `Source/Workers/Objectives/ObjectiveWorker_HasTitle.cs:13` (`title.def.seniority` sans `title.def != null`)
- **Gravité** : Basse
- **Effet en jeu** : Risque faible (les appelants actuels filtrent en amont), mais pourrait lever une `NullReferenceException` en cas d'appel externe ou d'état anormal de titre/pawn.
- **Comment le reproduire** : Appeler `PurposeBehaviors.OnColonistDeath` sur un pawn avec `RaceProps == null`, ou évaluer un `RoyalTitle` corrompu avec `def == null`.
- **Correctif proposé** : Utiliser `dead?.RaceProps?.Humanlike != true`, `pawn.mindState?.mentalStateHandler?.TryStartMentalState(...)` et `title?.def != null && title.def.seniority >= def.targetCount`.
