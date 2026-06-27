using Verse;

namespace PurposeOfTheRim
{
    // Declenche quand le pawn est mis a terre. Check d'etat : uniquement sur le poll
    // horaire (eventTag "tick"), jamais sur un event externe (ex: la mort d'un autre colon).
    public class NightmareWorker_Downed : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick" && pawn != null && pawn.Downed;
    }
}
