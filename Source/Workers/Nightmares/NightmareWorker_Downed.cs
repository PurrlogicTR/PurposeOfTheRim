using Verse;

namespace PurposeOfTheRim
{
    // Declenche quand le pawn est mis a terre (check horaire).
    public class NightmareWorker_Downed : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => pawn != null && pawn.Downed;
    }
}
