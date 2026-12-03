using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn controle au moins def.targetCount mechanoides (Biotech).
    public class ObjectiveWorker_MechCount : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => ModsConfig.BiotechActive && Count(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => ModsConfig.BiotechActive ? Mathf.Clamp01((float)Count(pawn) / def.targetCount) : -1f;

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => ModsConfig.BiotechActive ? $"{Count(pawn)} / {def.targetCount}" : null;

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Mechs".Translate(def.targetCount.Named("TARGET")).ToString();

        private int Count(Pawn pawn) => pawn?.mechanitor?.ControlledPawns?.Count ?? 0;
    }
}
