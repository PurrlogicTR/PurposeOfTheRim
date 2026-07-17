using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn porte le hediff def.hediff (implant, condition, mutation).
    // Resolu en silent-fail : un HediffDef absent (DLC ou mod manquant, nom errone)
    // => jamais accompli, pas de crash. Les hediffs sont serialises nativement.
    // Couvre l'assistant de pilotage Odyssey et n'importe quel implant de mod en XML.
    public class ObjectiveWorker_HasHediff : ObjectiveWorker
    {
        private HediffDef hediffInt;
        private bool resolved;

        private HediffDef Hediff
        {
            get
            {
                if (!resolved)
                {
                    hediffInt = DefDatabase<HediffDef>.GetNamedSilentFail(def.hediff);
                    resolved = true;
                }
                return hediffInt;
            }
        }

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => Hediff != null
               && pawn?.health?.hediffSet?.GetFirstHediffOfDef(Hediff) != null;
    }
}
