using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn a un partenaire amoureux (conjoint, amant ou fiance).
    // Lien que le jeu serialise nativement : stable, zero mecanique a probleme.
    public class ObjectiveWorker_LovePartner : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => pawn != null && LovePartnerRelationUtility.HasAnyLovePartner(pawn);
    }
}
