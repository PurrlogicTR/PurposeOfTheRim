using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand la richesse de la colonie du pawn atteint def.targetCount.
    public class ObjectiveWorker_Wealth : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state) => Wealth(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01(Wealth(pawn) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => $"{Wealth(pawn):F0} / {def.targetCount}";

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Wealth".Translate(def.targetCount.Named("TARGET")).ToString();

        private float Wealth(Pawn pawn) => pawn?.MapHeld?.wealthWatcher?.WealthTotal ?? 0f;
    }
}
