using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public class ObjectiveWorker_LovePartner : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => pawn != null && LovePartnerRelationUtility.HasAnyLovePartner(pawn, allowDead: false);

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_LovePartner".Translate().ToString();
    }
}
