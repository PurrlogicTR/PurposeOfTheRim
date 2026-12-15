using Verse;

namespace PurposeOfTheRim
{
    public class NightmareWorker_MentalBreak : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick" && pawn != null && pawn.InMentalState;
    }
}
