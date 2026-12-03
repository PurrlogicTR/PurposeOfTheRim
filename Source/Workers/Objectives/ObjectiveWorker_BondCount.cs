using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn a au moins def.targetCount colons a opinion >= def.opinionThreshold.
    public class ObjectiveWorker_BondCount : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state) => Count(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Mathf.Clamp01((float)Count(pawn) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state) => $"{Count(pawn)} / {def.targetCount}";

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Friends".Translate(
                def.targetCount.Named("TARGET"), def.opinionThreshold.Named("OPINION")).ToString();

        private int Count(Pawn pawn)
        {
            if (pawn?.relations == null) return 0;
            int n = 0;
            // Tous les colons libres, toutes maps : un lien est durable et ne depend pas de
            // qui est co-localise au moment du check (sinon l'arc peut etre refuse en colonie
            // multi-map ou pendant une caravane). OpinionOf est deja cross-map.
            foreach (var other in PawnsFinder.AllMaps_FreeColonists)
            {
                if (other == pawn) continue;
                if (other.relations.OpinionOf(pawn) >= def.opinionThreshold) n++;
            }
            return n;
        }
    }
}
