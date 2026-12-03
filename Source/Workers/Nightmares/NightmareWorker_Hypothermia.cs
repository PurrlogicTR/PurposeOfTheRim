using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public class NightmareWorker_Hypothermia : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick"
                && pawn?.health?.hediffSet != null
                && pawn.health.hediffSet.HasHediff(HediffDefOf.Hypothermia);
    }
}
