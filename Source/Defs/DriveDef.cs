using System.Collections.Generic;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Comportements qu'un drive peut declencher (couche action). Le worker concret
    // de chaque comportement lit cette liste pour savoir s'il s'applique au pawn.
    public enum DriveBehavior
    {
        PredatorMurder,
        HealerGrief,
        GloryRivalry,
        SocialWithdrawalCrowded,
        SocialWithdrawalIsolated,
    }

    // Le temperament profond d'un pawn. Biaise ses objectifs et son cauchemar, et
    // declare les comportements qu'il active. requiredMod : si renseigne et le
    // mod/DLC absent, ce drive n'est jamais tire (degradation gracieuse).
    public class DriveDef : Def
    {
        public float genWeight = 1f;
        public List<ObjectiveDef> arcObjectives = new List<ObjectiveDef>();
        public List<ObjectiveDef> minorObjectives = new List<ObjectiveDef>();
        public List<NightmareDef> nightmares = new List<NightmareDef>();
        public List<DriveBehavior> behaviors = new List<DriveBehavior>();
        public List<PersonalityAffinity> personalityAffinities = new List<PersonalityAffinity>();
        public string requiredMod;
        public PurposeRarity rarity = PurposeRarity.Common;
        public string iconPath;

        // Eligibilite (verifiee a l'assignation ; voir PurposeUtil.Eligible).
        public int minAge = -1;
        public List<TraitDef> excludeTraits;
        public WorkTags requiredWorkTags = WorkTags.None;

        // Version ratee : faible chance (failureChance) d'une cicatrice (trait signature
        // negatif) quand l'echec defini du drive frappe vraiment. Jamais sur l'inaction.
        public TraitDef failureScar;
        public float failureChance = 0f;
    }
}
