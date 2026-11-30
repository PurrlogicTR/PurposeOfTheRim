using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn porte au moins def.targetCount parties ajoutees (protheses,
    // bioniques, archotech : tout hediff dont la def a addedPartProps).
    public class ObjectiveWorker_BionicCount : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state) => Count(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01((float)Count(pawn) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state) => $"{Count(pawn)} / {def.targetCount}";

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Bionics".Translate(def.targetCount.Named("TARGET")).ToString();

        private int Count(Pawn pawn)
        {
            var hs = pawn?.health?.hediffSet;
            if (hs == null) return 0;
            int n = 0;
            foreach (var h in hs.hediffs)
                if (h.def?.addedPartProps != null) n++;
            return n;
        }
    }
}
