namespace PurposeOfTheRim
{
    public static class ObjectiveLifecyclePolicy
    {
        public const int CurrentVersion = 2;
        public const int ReplacementDelayTicks = 60000;
        public const int MaxCompletedHistory = 24;

        public static bool NeedsSlotMigration(int version) => version < CurrentVersion;

        public static float ProgressBaseline(ObjectiveTier tier, float current)
            => tier == ObjectiveTier.Arc ? 0f : current;

        public static int DesiredActiveSlots(ObjectiveTier tier)
        {
            switch (tier)
            {
                case ObjectiveTier.Arc: return 1;
                case ObjectiveTier.Medium: return 1;
                case ObjectiveTier.Small: return 2;
                default: return 0;
            }
        }

        public static bool ReadyForReplacement(
            bool completed, bool replacementConsumed, int completedTick, int now)
            => completed
               && !replacementConsumed
               && completedTick >= 0
               && now - completedTick >= ReplacementDelayTicks;

        public static int MissingActiveSlots(PawnPurpose purpose, ObjectiveTier tier)
        {
            int active = 0;
            if (purpose?.objectives != null)
            {
                foreach (var state in purpose.objectives)
                    if (state?.def != null && state.def.tier == tier && !state.completed)
                        active++;
            }
            return System.Math.Max(0, DesiredActiveSlots(tier) - active);
        }

        public static bool ConsumeReplacementCredit(PawnPurpose purpose, ObjectiveTier tier, int now)
        {
            if (purpose?.objectives == null) return false;
            foreach (var state in purpose.objectives)
            {
                if (state?.def == null || state.def.tier != tier) continue;
                if (!ReadyForReplacement(state.completed, state.replacementConsumed, state.completedTick, now))
                    continue;
                state.replacementConsumed = true;
                return true;
            }
            return false;
        }

        public static bool HasReplacementCredit(PawnPurpose purpose, ObjectiveTier tier, int now)
        {
            if (purpose?.objectives == null) return false;
            foreach (var state in purpose.objectives)
                if (state?.def != null && state.def.tier == tier
                    && ReadyForReplacement(
                        state.completed, state.replacementConsumed, state.completedTick, now))
                    return true;
            return false;
        }

        public static bool FinalizeSuccessfulReplacement(
            PawnPurpose purpose, ObjectiveTier tier, int now, bool added)
            => added && ConsumeReplacementCredit(purpose, tier, now);

        public static void TrimCompletedHistory(PawnPurpose purpose)
        {
            if (purpose?.objectives == null) return;

            int completed = 0;
            foreach (var state in purpose.objectives)
                if (state?.def != null && state.def.tier != ObjectiveTier.Arc && state.completed)
                    completed++;

            while (completed > MaxCompletedHistory)
            {
                ObjectiveState oldest = null;
                foreach (var state in purpose.objectives)
                {
                    if (state?.def == null || state.def.tier == ObjectiveTier.Arc
                        || !state.completed || !state.replacementConsumed) continue;
                    if (oldest == null || state.completedTick < oldest.completedTick)
                        oldest = state;
                }
                if (oldest == null) break;
                purpose.objectives.Remove(oldest);
                completed--;
            }
        }
    }
}
