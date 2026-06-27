using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn a au moins def.targetCount enfants vivants.
    public class ObjectiveWorker_ChildrenCount : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state) => Count(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01((float)Count(pawn) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state) => $"{Count(pawn)} / {def.targetCount}";

        private int Count(Pawn pawn)
        {
            if (pawn?.relations == null) return 0;
            int n = 0;
            foreach (var c in pawn.relations.Children)
                if (c != null && !c.Dead) n++;
            return n;
        }
    }
}
