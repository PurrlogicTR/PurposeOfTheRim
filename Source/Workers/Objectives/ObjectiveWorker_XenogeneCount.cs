using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn porte au moins def.targetCount xenogenes (Biotech) :
    // des genes implantes par xenogerme, pas ceux de naissance. Serialise nativement.
    public class ObjectiveWorker_XenogeneCount : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => ModsConfig.BiotechActive && Count(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => ModsConfig.BiotechActive ? Mathf.Clamp01((float)Count(pawn) / def.targetCount) : -1f;

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => ModsConfig.BiotechActive ? $"{Count(pawn)} / {def.targetCount}" : null;

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Xenogenes".Translate(def.targetCount.Named("TARGET")).ToString();

        private static int Count(Pawn pawn) => pawn?.genes?.Xenogenes?.Count ?? 0;
    }
}
