using System.Collections.Generic;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    public enum DriveBehavior
    {
        PredatorMurder,
        HealerGrief,
        GloryRivalry,
        SocialWithdrawalCrowded,
        SocialWithdrawalIsolated,
    }

    public class DriveDef : Def
    {
        public float genWeight = 1f;
        public List<ObjectiveDef> arcObjectives = new List<ObjectiveDef>();
        public List<ObjectiveDef> mediumObjectives = new List<ObjectiveDef>();
        public List<ObjectiveDef> minorObjectives = new List<ObjectiveDef>();
        public List<NightmareDef> nightmares = new List<NightmareDef>();
        public List<DriveBehavior> behaviors = new List<DriveBehavior>();
        public List<PersonalityAffinity> personalityAffinities = new List<PersonalityAffinity>();
        public string requiredMod;
        public PurposeRarity rarity = PurposeRarity.Common;
        public string iconPath;

        public int minAge = -1;
        public List<TraitDef> excludeTraits;
        public WorkTags requiredWorkTags = WorkTags.None;

        public TraitDef failureScar;
        public float failureChance = 0f;
    }
}
