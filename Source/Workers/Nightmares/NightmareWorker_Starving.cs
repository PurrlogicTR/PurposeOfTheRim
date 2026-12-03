using Verse;

namespace PurposeOfTheRim
{
    public class NightmareWorker_Starving : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick"
                && pawn?.needs?.food != null
                && pawn.needs.food.CurLevelPercentage <= 0.10f;
    }
}
