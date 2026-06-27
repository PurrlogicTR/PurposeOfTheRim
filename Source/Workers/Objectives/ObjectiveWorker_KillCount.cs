using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le total de kills enregistres du pawn atteint def.targetCount.
    public class ObjectiveWorker_KillCount : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state) => Kills(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01((float)Kills(pawn) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state) => $"{Kills(pawn)} / {def.targetCount}";

        private int Kills(Pawn pawn)
            => pawn?.records == null ? 0 : pawn.records.GetAsInt(RecordDefOf.Kills);
    }
}
