using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Declenche quand le pawn brule. Check d'etat : uniquement sur le poll horaire.
    public class NightmareWorker_Burning : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick" && pawn != null && pawn.IsBurning();
    }
}
