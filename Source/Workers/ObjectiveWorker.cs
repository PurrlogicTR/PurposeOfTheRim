using Verse;

namespace PurposeOfTheRim
{
    public abstract class ObjectiveWorker
    {
        public ObjectiveDef def;

        public abstract bool IsComplete(Pawn pawn, ObjectiveState state);

        // Refuse un objectif dont le signal ne peut pas fonctionner pour ce pawn.
        public virtual bool CanAssign(Pawn pawn) => true;

        // A activer si SampleTick gere les pawns contenus et despawnes.
        public virtual bool CanSampleUnspawned => false;

        // Echantillonne un etat transitoire dans state.tally. No-op par defaut.
        public virtual void SampleTick(Pawn pawn, ObjectiveState state) { }

        public virtual string ProgressLabel(Pawn pawn, ObjectiveState state) => null;

        public virtual string RequirementLabel(Pawn pawn, ObjectiveState state) => def?.completionHint;

        public virtual void InitializeState(Pawn pawn, ObjectiveState state) { }

        // Progression 0..1 pour la barre de l'onglet. < 0 = pas de barre (objectif binaire).
        public virtual float Progress(Pawn pawn, ObjectiveState state) => -1f;
    }
}
