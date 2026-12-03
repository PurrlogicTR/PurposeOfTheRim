using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le niveau de psylink du pawn atteint def.targetCount (Royalty).
    // Lit le Hediff_Psylink natif (serialise par le jeu) ; fonctionne aussi sous
    // Vanilla Psycasts Expanded, dont le hediff conserve un psylink vanilla.
    public class ObjectiveWorker_PsylinkLevel : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => ModsConfig.RoyaltyActive && Level(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => ModsConfig.RoyaltyActive ? Mathf.Clamp01((float)Level(pawn) / def.targetCount) : -1f;

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => ModsConfig.RoyaltyActive ? $"{Level(pawn)} / {def.targetCount}" : null;

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Psylink".Translate(def.targetCount.Named("TARGET")).ToString();

        private static int Level(Pawn pawn) => pawn?.GetPsylinkLevel() ?? 0;
    }
}
