using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public class ObjectiveWorker_HasTitle : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            if (!ModsConfig.RoyaltyActive) return false;
            var title = pawn?.royalty?.MostSeniorTitle;
            return title != null && title.def.seniority >= def.targetCount;
        }

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Title".Translate(def.targetCount.Named("TARGET")).ToString();
    }
}
