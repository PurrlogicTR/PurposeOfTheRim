using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand la certitude ideologique du pawn atteint def.targetCount pourcent
    // (Ideology). Certainty est serialisee nativement par Pawn_IdeoTracker.
    public class ObjectiveWorker_Certainty : ObjectiveWorker
    {
        public override bool CanAssign(Pawn pawn)
            => ModsConfig.IdeologyActive && pawn?.Ideo != null && !(Find.IdeoManager?.classicMode ?? false);

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => ModsConfig.IdeologyActive && Percent(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => ModsConfig.IdeologyActive ? Mathf.Clamp01((float)Percent(pawn) / def.targetCount) : -1f;

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => ModsConfig.IdeologyActive ? $"{Percent(pawn)}% / {def.targetCount}%" : null;

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Certainty".Translate(def.targetCount.Named("TARGET")).ToString();

        private static int Percent(Pawn pawn)
            => pawn?.ideo != null ? Mathf.RoundToInt(pawn.ideo.Certainty * 100f) : 0;
    }
}
