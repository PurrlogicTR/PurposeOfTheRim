using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Echantillonne a chaque check horaire : si le job courant du pawn est def.job,
    // state.tally gagne 1 heure. Accompli a targetCount heures echantillonnees.
    // def.job est resolu en silent-fail et accepte une liste separee par virgules :
    // le premier JobDef existant gagne (ex: "Fish,VCEF_FishJob" couvre la peche
    // Odyssey ET Vanilla Fishing Expanded). Un job absent => jamais accompli, pas
    // de crash. Couvre n'importe quel job long de mod en pur XML.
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
                    if (!string.IsNullOrEmpty(def.job))
                        foreach (var name in def.job.Split(','))
                        {
                            jobInt = DefDatabase<JobDef>.GetNamedSilentFail(name.Trim());
                            if (jobInt != null) break;
                        }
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
