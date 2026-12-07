using System;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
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

    [StaticConstructorOnStartup]
    public static class HarmonyInit
    {
        static HarmonyInit()
        {
            // Harmony 3 : PatchAll() sans assembly est obsolete. Classe par classe pour qu'un
            // patch casse ne coupe pas les suivants.
            var harmony = new Harmony("fandeline.purposeoftherim");
            foreach (Type type in typeof(HarmonyInit).Assembly.GetTypes())
            {
                if (!type.IsDefined(typeof(HarmonyPatch), false)) continue;
                try { harmony.CreateClassProcessor(type).Patch(); }
                catch (Exception e) { Log.Error($"[Purpose of the Rim] patch {type.Name} failed: {e}"); }
            }
            Log.Message("[Purpose of the Rim] loaded");
        }
    }
}
