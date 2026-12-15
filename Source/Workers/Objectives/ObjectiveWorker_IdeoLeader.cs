using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public class ObjectiveWorker_IdeoLeader : ObjectiveWorker
    {
        public override bool CanAssign(Pawn pawn)
            => ModsConfig.IdeologyActive && pawn?.Ideo != null && !(Find.IdeoManager?.classicMode ?? false);

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            if (!ModsConfig.IdeologyActive) return false;
            var role = pawn?.Ideo?.GetRole(pawn);
            return role != null && role.def.leaderRole;
        }

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_IdeoLeader".Translate().ToString();
    }
}
