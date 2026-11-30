using System.Linq;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public class NightmareWorker_ChildDied : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "death"
                && pawn?.relations != null
                && ctx.otherPawn != null
                && pawn.relations.Children.Contains(ctx.otherPawn);
    }
}
