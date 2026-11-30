using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public class NightmareWorker_PartnerDied : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "death"
                && pawn?.relations != null
                && ctx.otherPawn != null
                && (pawn.relations.DirectRelationExists(PawnRelationDefOf.Spouse, ctx.otherPawn)
                    || pawn.relations.DirectRelationExists(PawnRelationDefOf.Lover, ctx.otherPawn)
                    || pawn.relations.DirectRelationExists(PawnRelationDefOf.Fiance, ctx.otherPawn));
    }
}
