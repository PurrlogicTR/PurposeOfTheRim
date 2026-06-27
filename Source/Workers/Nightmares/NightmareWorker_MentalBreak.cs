using Verse;

namespace PurposeOfTheRim
{
    // Declenche en crise mentale (perte de controle). Check d'etat : uniquement sur le poll horaire.
    public class NightmareWorker_MentalBreak : NightmareWorker
    {
        public override bool IsTriggered(Pawn pawn, PurposeContext ctx)
            => ctx?.eventTag == "tick" && pawn != null && pawn.InMentalState;
    }
}
