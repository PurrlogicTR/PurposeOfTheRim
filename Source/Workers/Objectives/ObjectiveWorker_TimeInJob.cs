using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Echantillonne a chaque check horaire : si le job courant du pawn est def.job,
    // state.tally gagne 1 heure. Accompli a targetCount heures echantillonnees.
    // def.job est resolu en silent-fail : un JobDef absent (DLC ou mod manquant, nom
    // errone) => jamais accompli, pas de crash. Couvre la peche Odyssey (Fish) et
    // n'importe quel job long de mod en pur XML.
    public class ObjectiveWorker_TimeInJob : ObjectiveWorker
    {
        private JobDef jobInt;
        private bool resolved;

        private JobDef Job
        {
            get
            {
                if (!resolved)
                {
                    jobInt = DefDatabase<JobDef>.GetNamedSilentFail(def.job);
                    resolved = true;
                }
                return jobInt;
            }
        }

        public override void SampleTick(Pawn pawn, ObjectiveState state)
        {
            if (Job != null && pawn?.CurJobDef == Job) state.tally++;
        }

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => Job != null && state != null && state.tally >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Job != null && def.targetCount > 1 && state != null
                ? Mathf.Clamp01((float)state.tally / def.targetCount) : -1f;

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => Job != null && def.targetCount > 1 && state != null
                ? $"{state.tally} / {def.targetCount}" : null;
    }
}
