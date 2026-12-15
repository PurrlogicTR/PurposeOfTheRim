using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn detient un role d'ideologie (Ideology). Objectif binaire.
    public class ObjectiveWorker_HasRole : ObjectiveWorker
    {
        public override bool CanAssign(Pawn pawn)
            => ModsConfig.IdeologyActive && pawn?.Ideo != null && !(Find.IdeoManager?.classicMode ?? false);

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            if (!ModsConfig.IdeologyActive) return false;
            return pawn?.Ideo?.GetRole(pawn) != null;
        }

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Role".Translate().ToString();
    }
}
