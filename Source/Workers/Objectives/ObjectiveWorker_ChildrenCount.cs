using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn a au moins def.targetCount enfants vivants.
    public class ObjectiveWorker_ChildrenCount : ObjectiveWorker
    {
        // StatDefOf.Fertility est [MayRequireBiotech] : nulle sans Biotech.
        public override bool CanAssign(Pawn pawn)
            => Count(pawn) >= def.targetCount
               || (pawn != null && StatDefOf.Fertility != null
                   && pawn.GetStatValue(StatDefOf.Fertility) > 0.01f);

        public override bool IsComplete(Pawn pawn, ObjectiveState state) => Count(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01((float)Count(pawn) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state) => $"{Count(pawn)} / {def.targetCount}";

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Children".Translate(def.targetCount.Named("TARGET")).ToString();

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
