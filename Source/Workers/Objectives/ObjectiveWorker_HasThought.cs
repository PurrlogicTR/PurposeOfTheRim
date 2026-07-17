using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn porte le souvenir def.thought (memoire de mood). Les
    // pensees vanilla servent de capteurs d'evenements gratuits : aurore vue,
    // catharsis, etc. Resolu en silent-fail. Reserver aux objectifs MINEURS
    // (visibles direct) : un souvenir expire en quelques jours, un arc cache
    // pourrait manquer le sien pendant sa fenetre de revelation.
    public class ObjectiveWorker_HasThought : ObjectiveWorker
    {
        private ThoughtDef thoughtInt;
        private bool resolved;

        private ThoughtDef Thought
        {
            get
            {
                if (!resolved)
                {
                    thoughtInt = DefDatabase<ThoughtDef>.GetNamedSilentFail(def.thought);
                    resolved = true;
                }
                return thoughtInt;
            }
        }

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => Thought != null
               && pawn?.needs?.mood?.thoughts?.memories?.GetFirstMemoryOfDef(Thought) != null;
    }
}
