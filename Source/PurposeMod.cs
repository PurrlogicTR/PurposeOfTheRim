using HarmonyLib;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Point d'entree objet du mod : charge les settings et dessine la fenetre d'options.
    public class PurposeMod : Mod
    {
        public static PurposeSettings Settings { get; private set; }

        public PurposeMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<PurposeSettings>();
        }

        public override string SettingsCategory() => "Purpose of the Rim";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var l = new Listing_Standard();
            l.Begin(inRect);

            l.Label("Purpose_Settings_BehaviorsHeader".Translate());
            l.CheckboxLabeled("Purpose_Settings_PredatorMurder".Translate(),
                ref Settings.behaviorPredatorMurder);
            l.CheckboxLabeled("Purpose_Settings_HealerGrief".Translate(),
                ref Settings.behaviorHealerGrief);
            l.CheckboxLabeled("Purpose_Settings_GloryRivalry".Translate(),
                ref Settings.behaviorGloryRivalry);
            l.CheckboxLabeled("Purpose_Settings_SocialWithdrawal".Translate(),
                ref Settings.behaviorSocialWithdrawal);

            l.GapLine();
            l.CheckboxLabeled("Purpose_Settings_TraumaBridge".Translate(),
                ref Settings.traumaBridge,
                "Purpose_Settings_TraumaBridgeTip".Translate());

            l.GapLine();
            l.Label("Purpose_Settings_NotifHeader".Translate());
            l.CheckboxLabeled("Purpose_Settings_CustomBanners".Translate(),
                ref Settings.useCustomBanners,
                "Purpose_Settings_CustomBannersTip".Translate());
            if (Settings.useCustomBanners)
                l.CheckboxLabeled("Purpose_Settings_KeepArchived".Translate(),
                    ref Settings.keepArchivedLetter,
                    "Purpose_Settings_KeepArchivedTip".Translate());

            l.End();
            base.DoSettingsWindowContents(inRect);
        }
    }

    // Application des patches Harmony une fois tous les Def charges.
    [StaticConstructorOnStartup]
    public static class HarmonyInit
    {
        static HarmonyInit()
        {
            var harmony = new Harmony("fandeline.purposeoftherim");
            harmony.PatchAll();
            // Marqueur de version : si tu ne vois pas cette ligne au demarrage, le jeu
            // charge un vieux DLL (probleme de deploiement, pas de code).
            Log.Message("[Purpose of the Rim] loaded - build B13 (audit fixes: valid nourisher stat, cached bridge reflection, read-only tab, tick-gated nightmares)");
        }
    }
}
