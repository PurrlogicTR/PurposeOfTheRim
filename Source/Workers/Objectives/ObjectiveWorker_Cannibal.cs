using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Requiert les victimes humanoides et un souvenir d'ingestion de chair humaine.
    public class ObjectiveWorker_Cannibal : ObjectiveWorker
    {
        private RecordDef killsInt;

        private RecordDef Kills
            => killsInt ?? (killsInt = DefDatabase<RecordDef>.GetNamedSilentFail("KillsHumanlikes"));

        public override void InitializeState(Pawn pawn, ObjectiveState state)
            => state.progressBaseline = ObjectiveLifecyclePolicy.ProgressBaseline(
                def.tier, CurrentKills(pawn));

        public override bool CanAssign(Pawn pawn) => pawn?.records != null && Kills != null;

        public override void SampleTick(Pawn pawn, ObjectiveState state)
        {
            if (state == null) return;
            bool thresholdReached = CurrentKills(pawn) - state.progressBaseline >= def.targetCount;
            if (ShouldLatchConsumption(state.tally > 0, thresholdReached, HasEatenHumanMeat(pawn)))
                state.tally = 1;
        }

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => CurrentKills(pawn) - state.progressBaseline >= def.targetCount
               && (state?.tally > 0 || HasEatenHumanMeat(pawn));

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Kills == null ? -1f : Mathf.Clamp01(
                (CurrentKills(pawn) - state.progressBaseline) / def.targetCount);

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => Kills == null ? null :
                $"{Mathf.Max(0f, CurrentKills(pawn) - state.progressBaseline):0} / {def.targetCount}";

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => def.completionHint;

        private float CurrentKills(Pawn pawn)
            => Kills != null && pawn?.records != null ? pawn.records.GetValue(Kills) : 0f;

        private static bool ShouldLatchConsumption(
            bool alreadyLatched, bool thresholdReached, bool ateHumanMeat)
            => alreadyLatched || (thresholdReached && ateHumanMeat);

        private static bool HasEatenHumanMeat(Pawn pawn)
        {
            var memories = pawn?.needs?.mood?.thoughts?.memories?.Memories;
            if (memories == null) return false;
            for (int i = 0; i < memories.Count; i++)
            {
                string name = memories[i]?.def?.defName;
                if (name == null) continue;
                if (name.StartsWith("AteHumanlikeMeat")) return true;
                if (name.StartsWith("AteHumanMeat_") && !name.Contains("_Know_")) return true;
            }
            return false;
        }
    }
}
