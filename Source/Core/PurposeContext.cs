using Verse;

namespace PurposeOfTheRim
{
    public class PurposeContext
    {
        public string eventTag;
        public Pawn otherPawn;

        public static readonly PurposeContext Tick = new PurposeContext { eventTag = "tick" };
    }
}
