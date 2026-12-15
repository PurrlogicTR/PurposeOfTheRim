using System.Collections.Generic;
using System;
using System.Linq;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Tire la vie interieure d'un pawn (appele uniquement sur un colon/prisonnier present
    // sur une map) : 1 drive, 1 arc, 1 objectif moyen, 2 mineurs, 1 cauchemar.
    // Verifie l'accomplissement AVANT d'attribuer : on ne donne jamais un objectif deja
    // rempli (mineurs sautes ; arc deja vecu marque accompli en silence, sans lettre).
    // Objectifs de skill : domaine concret choisi par pawn, sous la cible.
    public static class PurposeGenerator
    {
        public static PawnPurpose Generate(Pawn pawn)
        {
            // Un nourrisson n'a ni vocation ni peur : sans ce garde, un bebe affame "vivait
            // son pire cauchemar" (lettre, malus, cicatrice permanente). L'assignation horaire
            // reprend des qu'il devient enfant.
            if (pawn == null || pawn.DevelopmentalStage.Baby()) return null;

            var drives = DefDatabase<DriveDef>.AllDefsListForReading
                .Where(d => DriveEligible(pawn, d))
                .ToList();
            if (drives.Count == 0) return null;

            var drive = drives.RandomElementByWeight(d => d.genWeight * PersonalityReader.DriveBias(pawn, d));
            var purpose = new PawnPurpose
            {
                drive = drive,
            };
            int now = Find.TickManager?.TicksGame ?? 0;

            // Arc : prefere un arc PAS deja accompli. Si tous le sont, on garde le premier
            // mais marque accompli en silence (pas de lettre : il l'a deja vecu avant nous).
            var arcCandidates = drive.arcObjectives
                .Where(o => IsObjectiveEligible(pawn, o))
                .ToList();
            arcCandidates.Shuffle();
            ObjectiveState arcState = null;
            foreach (var a in arcCandidates)
            {
                var s = MakeState(pawn, a, now);
                if (arcState == null) arcState = s;        // fallback
                if (!IsComplete(pawn, s)) { arcState = s; break; }
            }
            if (arcState != null)
            {
                if (IsComplete(pawn, arcState)) { arcState.completed = true; arcState.revealed = true; }
                purpose.objectives.Add(arcState);
            }

            AddObjectives(pawn, purpose, ObjectiveTier.Medium,
                ObjectiveLifecyclePolicy.DesiredActiveSlots(ObjectiveTier.Medium), now);
            AddObjectives(pawn, purpose, ObjectiveTier.Small,
                ObjectiveLifecyclePolicy.DesiredActiveSlots(ObjectiveTier.Small), now);
            if (ObjectiveLifecyclePolicy.MissingActiveSlots(purpose, ObjectiveTier.Medium) == 0
                && ObjectiveLifecyclePolicy.MissingActiveSlots(purpose, ObjectiveTier.Small) == 0)
                purpose.objectiveSystemVersion = ObjectiveLifecyclePolicy.CurrentVersion;

            // Cauchemar
            var nmPool = DefDatabase<NightmareDef>.AllDefsListForReading
                .Where(n => ModActive(n.requiredMod))
                .ToList();
            if (nmPool.Count > 0)
            {
                // Les cauchemars du drive sont preferes sans exclure le pool global.
                var nm = nmPool.RandomElementByWeight(n => drive.nightmares.Contains(n) ? 4f : 1f);
                purpose.nightmare = new NightmareState { def = nm, revealed = nm.revealAfterTicks == 0 };
            }

            return purpose;
        }

        public static int AddObjectives(
            Pawn pawn, PawnPurpose purpose, ObjectiveTier tier, int count, int now)
        {
            if (pawn == null || purpose?.drive == null || count <= 0) return 0;

            var source = PoolFor(purpose.drive, tier);
            var candidates = source
                .Where(o => o != null
                    && IsObjectiveEligible(pawn, o)
                    && !ActiveDefinition(purpose, o))
                .ToList();
            candidates.Shuffle();
            candidates = candidates
                .OrderBy(o => EverAssigned(purpose, o) ? 1 : 0)
                .ToList();

            int added = 0;
            foreach (var candidate in candidates)
            {
                if (added >= count) break;
                var state = MakeState(pawn, candidate, now);
                if (IsComplete(pawn, state)) continue;
                purpose.objectives.Add(state);
                added++;
            }
            return added;
        }

        private static bool IsComplete(Pawn pawn, ObjectiveState s)
            => s?.def?.Worker != null && s.def.Worker.IsComplete(pawn, s);

        public static bool IsObjectiveEligible(Pawn pawn, ObjectiveDef objective)
            => objective != null
               && ModActive(objective.requiredMod)
               && PurposeUtil.Eligible(pawn, objective.minAge, objective.excludeTraits,
                   objective.requiredWorkTags)
               && objective.Worker != null
               && objective.Worker.CanAssign(pawn);

        // Revalide les objectifs actifs des anciennes sauvegardes sans toucher a l'historique.
        public static bool RepairInvalidActiveObjectives(
            Pawn pawn, PawnPurpose purpose, int now)
        {
            if (pawn == null || purpose?.drive == null || purpose.objectives == null)
                return false;

            var invalid = purpose.objectives
                .Where(s => s?.def != null && !s.completed
                    && !IsObjectiveEligible(pawn, s.def))
                .ToList();
            foreach (var state in invalid)
            {
                int index = purpose.objectives.IndexOf(state);
                purpose.objectives.RemoveAt(index);
                if (AddObjectives(pawn, purpose, state.def.tier, 1, now) == 0)
                {
                    if (state.def.tier == ObjectiveTier.Arc
                        && TryReplaceDriveAndArc(pawn, purpose, now,
                            out var replacementDrive, out var replacementArc))
                    {
                        purpose.drive = replacementDrive;
                        purpose.objectives.Insert(index, replacementArc);
                        continue;
                    }
                    purpose.objectives.Insert(index, state);
                    continue;
                }

                // AddObjectives ajoute en fin de liste; replace la carte dans son slot.
                int replacementIndex = purpose.objectives.Count - 1;
                var replacement = purpose.objectives[replacementIndex];
                purpose.objectives.RemoveAt(replacementIndex);
                purpose.objectives.Insert(index, replacement);
            }

            return purpose.objectives.All(s => s?.def == null || s.completed
                || IsObjectiveEligible(pawn, s.def));
        }

        private static bool TryReplaceDriveAndArc(
            Pawn pawn, PawnPurpose purpose, int now,
            out DriveDef replacementDrive, out ObjectiveState replacementArc)
        {
            var choices = new List<ArcReplacement>();
            foreach (var drive in DefDatabase<DriveDef>.AllDefsListForReading)
            {
                if (drive == purpose.drive || !DriveEligible(pawn, drive)) continue;
                var arcs = drive.arcObjectives.Where(o => IsObjectiveEligible(pawn, o)).ToList();
                arcs.Shuffle();
                foreach (var def in arcs)
                {
                    var state = MakeState(pawn, def, now);
                    if (IsComplete(pawn, state)) continue;
                    choices.Add(new ArcReplacement { drive = drive, state = state });
                    break;
                }
            }

            if (choices.Count == 0)
            {
                replacementDrive = null;
                replacementArc = null;
                return false;
            }

            var choice = choices.RandomElementByWeight(c =>
                c.drive.genWeight * PersonalityReader.DriveBias(pawn, c.drive));
            replacementDrive = choice.drive;
            replacementArc = choice.state;
            return true;
        }

        private static bool DriveEligible(Pawn pawn, DriveDef drive)
            => drive != null
               && ModActive(drive.requiredMod)
               && PurposeUtil.Eligible(pawn, drive.minAge, drive.excludeTraits,
                   drive.requiredWorkTags)
               && drive.arcObjectives.Any(o => IsObjectiveEligible(pawn, o));

        private sealed class ArcReplacement
        {
            public DriveDef drive;
            public ObjectiveState state;
        }

        private static ObjectiveState MakeState(Pawn pawn, ObjectiveDef def, int now)
        {
            var os = new ObjectiveState
            {
                def = def,
                assignedTick = now,
                revealed = def.revealAfterTicks <= 0,
            };
            if (def.workerClass != null && typeof(ObjectiveWorker_SkillLevel).IsAssignableFrom(def.workerClass))
                os.skill = ChooseSkillDomain(pawn, def);
            def.Worker?.InitializeState(pawn, os);
            return os;
        }

        // Arc : le metier signature (meilleure passion). Mineur : un domaine ou il a de la
        // marge (sous la cible), passion privilegiee. Garantit que l'objectif n'est pas
        // deja atteint a l'assignation.
        private static SkillDef ChooseSkillDomain(Pawn pawn, ObjectiveDef def)
        {
            if (def.skill != null) return def.skill;
            var skills = pawn?.skills?.skills;
            if (skills == null || skills.Count == 0) return null;

            if (def.tier == ObjectiveTier.Arc)
            {
                SkillRecord best = null;
                foreach (var s in skills)
                {
                    if (s.TotallyDisabled) continue;
                    if (best == null) { best = s; continue; }
                    int cmp = ((int)s.passion).CompareTo((int)best.passion);
                    if (cmp > 0 || (cmp == 0 && s.Level > best.Level)) best = s;
                }
                return best?.def;
            }

            SkillRecord pick = null;
            foreach (var s in skills)
            {
                if (s.TotallyDisabled || s.Level >= def.targetCount) continue;
                if (pick == null) { pick = s; continue; }
                int cmp = ((int)s.passion).CompareTo((int)pick.passion);
                if (cmp > 0 || (cmp == 0 && s.Level < pick.Level)) pick = s; // plus de marge
            }
            if (pick != null) return pick.def;

            SkillRecord lowest = null;
            foreach (var s in skills)
            {
                if (s.TotallyDisabled) continue;
                if (lowest == null || s.Level < lowest.Level) lowest = s;
            }
            return lowest?.def;
        }

        private static IEnumerable<ObjectiveDef> PoolFor(DriveDef drive, ObjectiveTier tier)
        {
            if (tier == ObjectiveTier.Arc)
                return drive.arcObjectives;
            if (tier == ObjectiveTier.Medium && drive.mediumObjectives.Count > 0)
                return drive.mediumObjectives;
            if (tier == ObjectiveTier.Small && drive.minorObjectives.Count > 0)
                return drive.minorObjectives;
            return GlobalObjectives(tier);
        }

        private static bool ActiveDefinition(PawnPurpose purpose, ObjectiveDef candidate)
        {
            foreach (var state in purpose.objectives)
                if (state?.def == candidate && !state.completed) return true;
            return false;
        }

        private static bool EverAssigned(PawnPurpose purpose, ObjectiveDef candidate)
        {
            foreach (var state in purpose.objectives)
                if (state?.def == candidate) return true;
            return false;
        }

        private static List<ObjectiveDef> GlobalObjectives(ObjectiveTier tier)
            => DefDatabase<ObjectiveDef>.AllDefsListForReading
                .Where(o => o.tier == tier).ToList();

        // Accepte une liste separee par virgules : actif si AU MOINS UN est present
        // (ex: "Ludeon.RimWorld.Odyssey,VanillaExpanded.VCEF" pour la peche).
        public static bool ModActive(string id)
        {
            return EvaluateModRequirement(id, ModActiveSingle);
        }

        // Virgule = OU, esperluette = ET. Exemple : "Odyssey&Royalty,VCEF"
        // signifie (Odyssey ET Royalty) OU VCEF.
        private static bool EvaluateModRequirement(string expression, Func<string, bool> isActive)
        {
            if (string.IsNullOrEmpty(expression)) return true;
            foreach (var alternative in expression.Split(
                new[] { ',' }, StringSplitOptions.None))
            {
                bool allActive = true;
                foreach (var requirement in alternative.Split(
                    new[] { '&' }, StringSplitOptions.None))
                {
                    string id = requirement.Trim();
                    if (id.Length == 0 || !isActive(id))
                    {
                        allActive = false;
                        break;
                    }
                }
                if (allActive) return true;
            }
            return false;
        }

        private static bool ModActiveSingle(string id)
        {
            switch (id)
            {
                case "Ludeon.RimWorld.Royalty": return ModsConfig.RoyaltyActive;
                case "Ludeon.RimWorld.Ideology": return ModsConfig.IdeologyActive;
                case "Ludeon.RimWorld.Biotech": return ModsConfig.BiotechActive;
                case "Ludeon.RimWorld.Anomaly": return ModsConfig.AnomalyActive;
                case "Ludeon.RimWorld.Odyssey": return ModsConfig.OdysseyActive;
                // ignorePostfix : les installs Workshop portent un packageId suffixe "_steam".
                default: return ModLister.GetActiveModWithIdentifier(id, ignorePostfix: true) != null;
            }
        }
    }
}
