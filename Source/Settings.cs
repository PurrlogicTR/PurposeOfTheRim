using Verse;

namespace PurposeOfTheRim
{
    // Reglages : chaque categorie de comportement est desactivable (securite compat),
    // plus le pont Trauma. Pas de jauge a regler : le mod est event-driven.
    public class PurposeSettings : ModSettings
    {
        public bool behaviorPredatorMurder = true;
        public bool behaviorHealerGrief = true;
        public bool behaviorGloryRivalry = true;
        public bool behaviorSocialWithdrawal = true;
        public bool traumaBridge = true;

        // Presentation des grands moments (revelation, accomplissement, cauchemar) :
        // bandeau anime maison plutot que la lettre RimWorld classique. La lettre reste
        // archivee en sourdine pour garder l'historique cliquable.
        public bool useCustomBanners = true;
        public bool keepArchivedLetter = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref behaviorPredatorMurder, "behaviorPredatorMurder", true);
            Scribe_Values.Look(ref behaviorHealerGrief, "behaviorHealerGrief", true);
            Scribe_Values.Look(ref behaviorGloryRivalry, "behaviorGloryRivalry", true);
            Scribe_Values.Look(ref behaviorSocialWithdrawal, "behaviorSocialWithdrawal", true);
            Scribe_Values.Look(ref traumaBridge, "traumaBridge", true);
            Scribe_Values.Look(ref useCustomBanners, "useCustomBanners", true);
            Scribe_Values.Look(ref keepArchivedLetter, "keepArchivedLetter", true);
        }
    }
}
