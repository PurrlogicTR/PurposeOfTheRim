using Verse;

namespace PurposeOfTheRim
{
    public class NightmareWorker_SeverePain : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick"
                && pawn?.health?.hediffSet != null
                && pawn.health.hediffSet.PainTotal >= 0.60f;
    }
}
