using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn detient un role d'ideologie (Ideology). Objectif binaire.
    public class ObjectiveWorker_HasRole : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            if (!ModsConfig.IdeologyActive) return false;
            return pawn?.Ideo?.GetRole(pawn) != null;
        }
    }
}
