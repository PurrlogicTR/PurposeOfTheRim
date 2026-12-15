using System.Linq;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Declenche quand un proche fortement lie du pawn meurt (event "death").
    public class NightmareWorker_LovedOneDied : NightmareWorker
    {
        private const int LoveThreshold = 40;

        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
        {
            if (ctx?.eventTag != "death" || ctx.otherPawn == null || ctx.otherPawn == pawn) return false;
            if (pawn.relations == null) return false;

            return pawn.relations.OpinionOf(ctx.otherPawn) >= LoveThreshold
                || pawn.relations.DirectRelationExists(PawnRelationDefOf.Spouse, ctx.otherPawn)
                || pawn.relations.DirectRelationExists(PawnRelationDefOf.Lover, ctx.otherPawn)
                || pawn.relations.DirectRelationExists(PawnRelationDefOf.Fiance, ctx.otherPawn)
                // Child est une relation implicite : DirectRelationExists la refuse et loggue.
                || pawn.relations.Children.Contains(ctx.otherPawn)
                || pawn.relations.DirectRelationExists(PawnRelationDefOf.Parent, ctx.otherPawn);
        }
    }
}
