using System;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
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
