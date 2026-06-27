using Verse;

namespace PurposeOfTheRim
{
    // Declenche quand le pawn entre/est en crise mentale (perte de controle).
    public class NightmareWorker_MentalBreak : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx) => pawn != null && pawn.InMentalState;
    }
}
