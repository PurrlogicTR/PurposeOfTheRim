using Verse;

namespace PurposeOfTheRim
{
    // Detecte si le cauchemar d'un pawn se declenche, selon le contexte d'evenement.
    // Sous-classes concretes en T5.
    public abstract class NightmareWorker
    {
        public NightmareDef def;

        public abstract bool IsTriggered(Pawn pawn, PurposeContext ctx);
    }
}
