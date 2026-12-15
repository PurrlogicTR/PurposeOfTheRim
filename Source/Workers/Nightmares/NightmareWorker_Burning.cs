using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public class NightmareWorker_Burning : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick" && pawn != null && pawn.IsBurning();
    }
}
