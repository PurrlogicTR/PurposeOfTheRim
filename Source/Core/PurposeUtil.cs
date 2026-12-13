using System.Collections.Generic;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public static class PurposeUtil
    {
        // Filtres d'eligibilite communs aux drives et objectifs, verifies a l'assignation
        // uniquement (l'identite ne change pas apres coup). Evite les incoherences :
        // objectif violent sur un pacifiste, objectif d'amour sur un enfant, etc.
        public static bool Eligible(Pawn pawn, int minAge, List<TraitDef> excludeTraits,
            WorkTags requiredWorkTags)
        {
            if (pawn == null) return false;
            if (minAge > 0 && pawn.ageTracker != null
                && pawn.ageTracker.AgeBiologicalYears < minAge) return false;
            if (requiredWorkTags != WorkTags.None
                && (pawn.CombinedDisabledWorkTags & requiredWorkTags) != WorkTags.None) return false;
            if (excludeTraits != null && pawn.story?.traits != null)
                foreach (var t in excludeTraits)
                    if (t != null && pawn.story.traits.HasTrait(t)) return false;
            return true;
        }

        public static bool CanUseSkill(Pawn pawn, SkillDef skill)
        {
            if (pawn?.skills == null || skill == null) return false;
            var record = pawn.skills.GetSkill(skill);
            return record != null && !record.TotallyDisabled;
        }

        public static bool CanUseSkill(Pawn pawn, string skillDefName)
            => CanUseSkill(pawn, DefDatabase<SkillDef>.GetNamedSilentFail(skillDefName));

        // "A nous" : colon, esclave ou prisonnier de la colonie (peu importe la presence). Sert
        // au nettoyage : tout ce qui n'est pas a nous est purge de la memoire.
        public static bool IsOurs(Pawn p)
            => p?.RaceProps != null && p.RaceProps.Humanlike && p.RaceProps.IsFlesh
               && (p.IsColonist || p.IsPrisonerOfColony || IsSlaveOfColony(p));

        // IsColonist exclut l'esclave en crise mentale, en revolte ou en fuite
        // (guest.SlaveIsSecure) : il reste a nous, la purge ne doit pas effacer sa vie interieure.
        private static bool IsSlaveOfColony(Pawn p)
            => p.IsSlave && p.Faction != null && p.Faction.IsPlayer && !p.IsSubhuman;

        // Entree a oublier : pawn detruit (sa reference ne se resout plus au chargement) ou
        // qui n'est plus a nous. Partage par la purge horaire et la sauvegarde.
        public static bool ShouldForget(Pawn p) => p == null || p.Destroyed || !IsOurs(p);

        // "Suivi" : a nous ET present sur une map. Seuls les suivis sont traites (assignation,
        // lettres, comportements). Exclut les pawns hors map (monde, quetes, caravanes) : on
        // ne declenche jamais sur quelqu'un qu'on ne peut pas localiser.
        public static bool IsTracked(Pawn p) => IsOurs(p) && p.Spawned;

        public static PawnPurpose GetOrAssign(Pawn p)
        {
            var comp = GameComponent_PurposeTracker.Get();
            if (comp == null || p == null) return null;

            var pp = comp.Get(p);
            if (pp != null) return pp;
            if (!IsTracked(p)) return null;

            pp = PurposeGenerator.Generate(p);
            if (pp != null) comp.Set(p, pp);
            return pp;
        }
    }
}
