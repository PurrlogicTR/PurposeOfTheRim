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
                    if (!string.IsNullOrEmpty(def?.record))
                        recordInt = DefDatabase<RecordDef>.GetNamedSilentFail(def.record);
                    resolved = true;
                }
                return recordInt;
            }
        }

        public override bool CanAssign(Pawn pawn)
        {
            string skill = RequiredSkill(def?.record);
            return pawn?.records != null && Rec != null
                && (skill == null || PurposeUtil.CanUseSkill(pawn, skill));
        }

        public override void InitializeState(Pawn pawn, ObjectiveState state)
            => state.progressBaseline = ObjectiveLifecyclePolicy.ProgressBaseline(
                def.tier, Current(pawn));

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => Current(pawn) - state.progressBaseline >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
        {
            if (Rec == null || pawn?.records == null) return -1f;
            return Mathf.Clamp01((Current(pawn) - state.progressBaseline) / def.targetCount);
        }

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
        {
            if (Rec == null || pawn?.records == null) return null;
            return $"{Mathf.Max(0f, Current(pawn) - state.progressBaseline):0} / {def.targetCount}";
        }

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
        {
            if (!def.completionHint.NullOrEmpty()) return def.completionHint;
            return Rec == null ? base.RequirementLabel(pawn, state) :
                (def.tier == ObjectiveTier.Arc
                    ? "Purpose_Requirement_RecordTotal"
                    : "Purpose_Requirement_Record").Translate(
                    Rec.LabelCap.Named("RECORD"), def.targetCount.Named("TARGET")).ToString();
        }

        private float Current(Pawn pawn)
            => Rec != null && pawn?.records != null ? pawn.records.GetValue(Rec) : 0f;

        private static string RequiredSkill(string recordDefName)
        {
            switch (recordDefName)
            {
                case "AnimalsTamed": return "Animals";
                case "CellsMined": return "Mining";
                case "MealsCooked": return "Cooking";
                case "PlantsHarvested": return "Plants";
                case "PrisonersRecruited": return "Social";
                case "ResearchPointsResearched": return "Intellectual";
                case "ThingsConstructed": return "Construction";
                case "TimesTendedOther": return "Medicine";
                default: return null;
            }
        }
    }
}
