using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand un RecordDef du pawn (def.record) atteint def.targetCount. Resolu en
    // silent-fail : un record absent (DLC manquant, nom errone) => jamais accompli, pas de
    // crash. Couvre massacre (KillsHumanlikes), folie (TimesInMentalState), chasse au vide
    // (KillsEntities), encaisse (DamageTaken), etc.
    public class ObjectiveWorker_Record : ObjectiveWorker
    {
        private RecordDef recordInt;
        private bool resolved;

        private RecordDef Rec
        {
            get
            {
                if (!resolved)
                {
                    recordInt = DefDatabase<RecordDef>.GetNamedSilentFail(def.record);
                    resolved = true;
                }
                return recordInt;
            }
        }

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => Rec != null && pawn?.records != null && pawn.records.GetAsInt(Rec) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
        {
            if (Rec == null || pawn?.records == null) return -1f;
            return Mathf.Clamp01((float)pawn.records.GetAsInt(Rec) / def.targetCount);
        }

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
        {
            if (Rec == null || pawn?.records == null) return null;
            return $"{pawn.records.GetAsInt(Rec)} / {def.targetCount}";
        }
    }
}
