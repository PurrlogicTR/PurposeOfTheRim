using Verse;

namespace PurposeOfTheRim
{
    public abstract class NightmareWorker
    {
        public NightmareDef def;

        public abstract bool IsTriggered(Pawn pawn, PurposeContext ctx);
    }
}
