using System.Collections.Generic;
using Verse;

namespace PurposeOfTheRim
{
    public class ObjectiveState : IExposable
    {
        public ObjectiveDef def;
        public RimWorld.SkillDef skill; // domaine concret choisi par pawn (objectifs de skill)
        public bool revealed;
        public bool completed;
        public int assignedTick;
        public int completedTick = -1;
        public bool replacementConsumed;
        public float progressBaseline;
        public int tally; // compteur d'echantillonnage (workers a SampleTick, ex: heures au volant)

        public void ExposeData()
        {
            Scribe_Defs.Look(ref def, "def");
            Scribe_Defs.Look(ref skill, "skill");
            Scribe_Values.Look(ref revealed, "revealed", false);
            Scribe_Values.Look(ref completed, "completed", false);
            Scribe_Values.Look(ref assignedTick, "assignedTick", 0);
            Scribe_Values.Look(ref completedTick, "completedTick", -1);
            Scribe_Values.Look(ref replacementConsumed, "replacementConsumed", false);
            Scribe_Values.Look(ref progressBaseline, "progressBaseline", 0f);
            Scribe_Values.Look(ref tally, "tally", 0);
        }
    }

    public class NightmareState : IExposable
    {
        public NightmareDef def;
        public bool revealed;
        public bool triggered;

        public void ExposeData()
        {
            Scribe_Defs.Look(ref def, "def");
            Scribe_Values.Look(ref revealed, "revealed", false);
            Scribe_Values.Look(ref triggered, "triggered", false);
        }
    }

    public class PawnPurpose : IExposable
    {
        public DriveDef drive;
        public List<ObjectiveState> objectives = new List<ObjectiveState>();
        public NightmareState nightmare;
        public int objectiveSystemVersion;

        public ObjectiveState Arc
            => objectives.Find(o => o.def != null && o.def.tier == ObjectiveTier.Arc);

        public void ExposeData()
        {
            Scribe_Defs.Look(ref drive, "drive");
            Scribe_Collections.Look(ref objectives, "objectives", LookMode.Deep);
            Scribe_Deep.Look(ref nightmare, "nightmare");
            Scribe_Values.Look(ref objectiveSystemVersion, "objectiveSystemVersion", 0);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && objectives == null)
                objectives = new List<ObjectiveState>();
        }
    }
}
