using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le total de kills enregistres du pawn atteint def.targetCount.
    public class ObjectiveWorker_KillCount : ObjectiveWorker
    {
        public override void InitializeState(Pawn pawn, ObjectiveState state)
            => state.progressBaseline = ObjectiveLifecyclePolicy.ProgressBaseline(
                def.tier, Kills(pawn));

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => Kills(pawn) - state.progressBaseline >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01((Kills(pawn) - state.progressBaseline) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => $"{Mathf.Max(0f, Kills(pawn) - state.progressBaseline):0} / {def.targetCount}";

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => (def.tier == ObjectiveTier.Arc
                ? "Purpose_Requirement_Kills"
                : "Purpose_Requirement_NewKills")
                .Translate(def.targetCount.Named("TARGET")).ToString();

        private int Kills(Pawn pawn)
            => pawn?.records == null ? 0 : pawn.records.GetAsInt(RecordDefOf.Kills);
    }
}
