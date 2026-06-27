using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand au moins un enfant du pawn a atteint l'age adulte, vivant. Lien
    // parent-enfant + age, tous deux serialises par le jeu. Objectif long et positif,
    // jamais penalisant s'il reste inaccompli.
    public class ObjectiveWorker_RaiseChild : ObjectiveWorker
    {
        private const float AdultAge = 18f;

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            if (pawn?.relations == null) return false;
            foreach (var c in pawn.relations.Children)
                if (c != null && !c.Dead && c.ageTracker != null
                    && c.ageTracker.AgeBiologicalYears >= AdultAge)
                    return true;
            return false;
        }
    }
}
