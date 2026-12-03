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
                    if (!string.IsNullOrEmpty(def?.thought))
                        thoughtInt = DefDatabase<ThoughtDef>.GetNamedSilentFail(def.thought);
                    resolved = true;
                }
                return thoughtInt;
            }
        }

        public override bool CanAssign(Pawn pawn) => pawn != null && Thought != null;

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            if (Thought == null || pawn == null) return false;
            if (Thought.IsMemory)
                return pawn.needs?.mood?.thoughts?.memories?.GetFirstMemoryOfDef(Thought) != null;
            return Thought.Worker?.CurrentState(pawn).Active == true;
        }

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
        {
            if (!def.completionHint.NullOrEmpty()) return def.completionHint;
            return Thought == null ? base.RequirementLabel(pawn, state) :
                "Purpose_Requirement_Thought".Translate(Thought.LabelCap.Named("THOUGHT")).ToString();
        }
    }
}
