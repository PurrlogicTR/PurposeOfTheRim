using Verse;

namespace PurposeOfTheRim
{
    // Evalue si un objectif est accompli pour un pawn. Recoit l'etat de l'objectif
    // (porte les parametres par-pawn, ex: le domaine de skill choisi a l'assignation).
    public abstract class ObjectiveWorker
    {
        public ObjectiveDef def;

        public abstract bool IsComplete(Pawn pawn, ObjectiveState state);

        // Refuse un objectif dont le signal ne peut pas fonctionner pour ce pawn.
        public virtual bool CanAssign(Pawn pawn) => true;

        // A activer si SampleTick gere les pawns contenus et despawnes.
        public virtual bool CanSampleUnspawned => false;

        // Appele par le moteur a chaque check horaire sur un objectif non accompli.
        // Permet aux workers d'echantillonner un etat transitoire dans state.tally
        // (ex: le pawn est au volant en ce moment). No-op par defaut.
        public virtual void SampleTick(Pawn pawn, ObjectiveState state) { }

        // Indice de progression pour l'onglet (ex: "cooking 3 / 8"). null = pas d'indice.
        public virtual string ProgressLabel(Pawn pawn, ObjectiveState state) => null;

        // Texte affiche sous le titre.
        public virtual string RequirementLabel(Pawn pawn, ObjectiveState state) => def?.completionHint;

        // Capture le point de depart des objectifs cumulatifs.
        public virtual void InitializeState(Pawn pawn, ObjectiveState state) { }

        // Progression 0..1 pour la barre de l'onglet. < 0 = pas de barre (objectif binaire).
        public virtual float Progress(Pawn pawn, ObjectiveState state) => -1f;
    }
}
