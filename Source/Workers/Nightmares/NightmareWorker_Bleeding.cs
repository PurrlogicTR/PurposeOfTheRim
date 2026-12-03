using Verse;

namespace PurposeOfTheRim
{
    public class NightmareWorker_Bleeding : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick"
                && pawn?.health?.hediffSet != null
                && pawn.health.hediffSet.BleedRateTotal >= 0.20f;
    }
}
