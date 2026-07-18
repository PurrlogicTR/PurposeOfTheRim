using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Tire la vie interieure d'un pawn (appele uniquement sur un colon/prisonnier present
    // sur une map) : 1 drive (pondere, filtre DLC), 1 arc, 0 a 2 mineurs, 1 cauchemar.
    // Verifie l'accomplissement AVANT d'attribuer : on ne donne jamais un objectif deja
    // rempli (mineurs sautes ; arc deja vecu marque accompli en silence, sans lettre).
    // Objectifs de skill : domaine concret choisi par pawn, sous la cible.
    public static class PurposeGenerator
    {
        public static PawnPurpose Generate(Pawn pawn)
        {
            var drives = DefDatabase<DriveDef>.AllDefsListForReading
                .Where(d => ModActive(d.requiredMod)
                    && PurposeUtil.Eligible(pawn, d.minAge, d.excludeTraits, d.requiredWorkTags))
                .ToList();
            if (drives.Count == 0) return null;

            var drive = drives.RandomElementByWeight(d => d.genWeight * PersonalityReader.DriveBias(pawn, d));
            var purpose = new PawnPurpose { drive = drive };
            int now = Find.TickManager?.TicksGame ?? 0;

            // Arc : prefere un arc PAS deja accompli. Si tous le sont, on garde le premier
            // mais marque accompli en silence (pas de lettre : il l'a deja vecu avant nous).
            var arcCandidates = drive.arcObjectives
                .Where(o => ModActive(o.requiredMod)
                    && PurposeUtil.Eligible(pawn, o.minAge, o.excludeTraits, o.requiredWorkTags))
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

            // Mineurs : 0 a 2, en SAUTANT ceux deja accomplis.
            var minorPool = (drive.minorObjectives.Count > 0 ? drive.minorObjectives : GlobalMinors())
                .Where(o => ModActive(o.requiredMod)
                    && PurposeUtil.Eligible(pawn, o.minAge, o.excludeTraits, o.requiredWorkTags))
                .ToList();
            minorPool.Shuffle();
            int want = Rand.RangeInclusive(0, 2);
            int added = 0;
            foreach (var m in minorPool)
            {
                if (added >= want) break;
                var s = MakeState(pawn, m, now);
                if (IsComplete(pawn, s)) continue;
                purpose.objectives.Add(s);
                added++;
            }

            // Cauchemar
            var nmPool = drive.nightmares.Where(n => ModActive(n.requiredMod)).ToList();
            if (nmPool.Count > 0)
            {
                var nm = nmPool.RandomElement();
                purpose.nightmare = new NightmareState { def = nm, revealed = nm.revealAfterTicks == 0 };
            }

            return purpose;
        }

        private static bool IsComplete(Pawn pawn, ObjectiveState s)
            => s?.def?.Worker != null && s.def.Worker.IsComplete(pawn, s);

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

        private static List<ObjectiveDef> GlobalMinors()
            => DefDatabase<ObjectiveDef>.AllDefsListForReading
                .Where(o => o.tier == ObjectiveTier.Small).ToList();

        // Accepte une liste separee par virgules : actif si AU MOINS UN est present
        // (ex: "Ludeon.RimWorld.Odyssey,VanillaExpanded.VCEF" pour la peche).
        public static bool ModActive(string id)
        {
            if (string.IsNullOrEmpty(id)) return true;
            if (id.IndexOf(',') >= 0)
            {
                foreach (var part in id.Split(','))
                    if (ModActive(part.Trim())) return true;
                return false;
            }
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
