using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn detient LE role de chef de son ideologie (Ideology).
    // Plus exigeant que ObjectiveWorker_HasRole (n'importe quel role). Binaire.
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
