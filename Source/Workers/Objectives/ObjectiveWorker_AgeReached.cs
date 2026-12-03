using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand l'age biologique du pawn atteint def.targetCount (annees).
    public class ObjectiveWorker_AgeReached : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state) => Age(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01((float)Age(pawn) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state) => $"{Age(pawn)} / {def.targetCount}";

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Age".Translate(def.targetCount.Named("TARGET")).ToString();

        private int Age(Pawn pawn) => pawn?.ageTracker?.AgeBiologicalYears ?? 0;
    }
}
