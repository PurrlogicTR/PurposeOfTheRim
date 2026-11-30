using System;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public enum ObjectiveTier { Small, Medium, Arc }

    // Un objectif de vie. workerClass evalue l'accomplissement. revealAfterTicks 0 =
    // visible direct, > 0 = cache puis revele par lettre. signatureTrait pose a
    // l'accomplissement complet (arcs). requiredMod : gate DLC (degradation gracieuse).
    public class ObjectiveDef : Def
    {
        public ObjectiveTier tier = ObjectiveTier.Small;
        public Type workerClass;
        public int revealAfterTicks = 0;
        public int targetCount = 1;
        public int opinionThreshold = 40; // pour les objectifs de lien (force d'amitie requise)
        public SkillDef skill;
        public string record; // defName d'un RecordDef pour ObjectiveWorker_Record (resolu silent-fail)
        public string job;    // defName d'un JobDef pour ObjectiveWorker_TimeInJob (resolu silent-fail)
        public string hediff; // defName d'un HediffDef pour ObjectiveWorker_HasHediff (resolu silent-fail)
        public string thought; // defName d'un ThoughtDef pour ObjectiveWorker_HasThought (resolu silent-fail)
        public string apparelClass; // nom complet d'un type d'apparel pour ObjectiveWorker_WornApparelType (resolu silent-fail)
        public string completionHint; // instruction explicite, optionnelle ; le worker genere le fallback dynamique

        // Eligibilite (verifiee a l'assignation ; voir PurposeUtil.Eligible).
        public int minAge = -1;
        public System.Collections.Generic.List<TraitDef> excludeTraits;
        public WorkTags requiredWorkTags = WorkTags.None;
        public TraitDef signatureTrait;
        public ThoughtDef completionThought;
        public string requiredMod;
        public PurposeRarity rarity = PurposeRarity.Common;
        public string iconPath;

        private ObjectiveWorker workerInt;
        public ObjectiveWorker Worker
        {
            get
            {
                if (workerInt == null && workerClass != null)
                {
                    workerInt = (ObjectiveWorker)Activator.CreateInstance(workerClass);
                    workerInt.def = this;
                }
                return workerInt;
            }
        }
    }
}
