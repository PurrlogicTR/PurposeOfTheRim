using System;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Une peur profonde. workerClass detecte le declenchement. hitThought = coup de
    // moral leger (event-driven, jamais une jauge). traumaStress = pression envoyee
    // a Trauma si le pont est actif. requiredMod : gate DLC.
    public class NightmareDef : Def
    {
        public Type workerClass;
        public int revealAfterTicks = -1; // -1 : revele seulement au declenchement
        public ThoughtDef hitThought;
        public float traumaStress = 0f;
        public string requiredMod;
        public PurposeRarity rarity = PurposeRarity.Common;
        public string iconPath;

        private NightmareWorker workerInt;
        public NightmareWorker Worker
        {
            get
            {
                if (workerInt == null && workerClass != null)
                {
                    workerInt = (NightmareWorker)Activator.CreateInstance(workerClass);
                    workerInt.def = this;
                }
                return workerInt;
            }
        }
    }
}
