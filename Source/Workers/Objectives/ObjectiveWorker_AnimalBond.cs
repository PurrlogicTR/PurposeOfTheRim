using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn est lie (Bond) a au moins def.targetCount animaux.
    public class ObjectiveWorker_AnimalBond : ObjectiveWorker
    {
        public override bool CanAssign(Pawn pawn) => PurposeUtil.CanUseSkill(pawn, "Animals");

        public override bool IsComplete(Pawn pawn, ObjectiveState state) => Count(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01((float)Count(pawn) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state) => $"{Count(pawn)} / {def.targetCount}";

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_AnimalBonds".Translate(def.targetCount.Named("TARGET")).ToString();

        private int Count(Pawn pawn)
        {
            if (pawn?.relations == null) return 0;
            int n = 0;
            foreach (var r in pawn.relations.DirectRelations)
                if (r.def == PawnRelationDefOf.Bond && r.otherPawn?.RaceProps?.Animal == true
                    && !r.otherPawn.Dead) n++;
            return n;
        }
    }
}
