using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand au moins un enfant du pawn a atteint l'age adulte, vivant. Lien
    // parent-enfant + age, tous deux serialises par le jeu. Objectif long et positif,
    // jamais penalisant s'il reste inaccompli.
    public class ObjectiveWorker_RaiseChild : ObjectiveWorker
    {
        public override bool CanAssign(Pawn pawn) => HasLivingChild(pawn);

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            if (pawn?.relations == null) return false;
            foreach (var c in pawn.relations.Children)
                if (c != null && !c.Dead && IsAdultStage(c.DevelopmentalStage))
                    return true;
            return false;
        }

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_RaiseChild".Translate().ToString();

        private static bool HasLivingChild(Pawn pawn)
        {
            if (pawn?.relations == null) return false;
            foreach (var child in pawn.relations.Children)
                if (child != null && !child.Dead) return true;
            return false;
        }

        private static bool IsAdultStage(DevelopmentalStage stage)
            => (stage & DevelopmentalStage.Adult) != 0;
    }
}
