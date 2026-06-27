using Verse;

namespace PurposeOfTheRim
{
    // Contexte d'evenement passe aux workers de cauchemar (ex: le pawn mort, le
    // rival qui a pris le titre). Les checks horaires passent PurposeContext.Tick.
    public class PurposeContext
    {
        public string eventTag;
        public Pawn otherPawn;

        public static readonly PurposeContext Tick = new PurposeContext { eventTag = "tick" };
    }
}
