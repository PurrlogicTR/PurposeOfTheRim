using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn est mechanitor (mechlink implante, Biotech). Binaire.
    public class ObjectiveWorker_Mechlink : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => ModsConfig.BiotechActive && pawn != null && MechanitorUtility.IsMechanitor(pawn);

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Mechlink".Translate().ToString();
    }
}
