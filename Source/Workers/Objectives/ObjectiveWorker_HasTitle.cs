using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn detient un titre royal de seniorite >= def.targetCount.
    public class ObjectiveWorker_HasTitle : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            if (!ModsConfig.RoyaltyActive) return false;
            var title = pawn?.royalty?.MostSeniorTitle;
            return title != null && title.def.seniority >= def.targetCount;
        }
    }
}
