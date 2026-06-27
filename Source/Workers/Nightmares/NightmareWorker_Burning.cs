using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Declenche quand le pawn est en train de bruler.
    public class NightmareWorker_Burning : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx) => pawn != null && pawn.IsBurning();
    }
}
