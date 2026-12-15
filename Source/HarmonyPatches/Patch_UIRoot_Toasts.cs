using HarmonyLib;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    [HarmonyPatch(typeof(UIRoot_Play), nameof(UIRoot_Play.UIRootOnGUI))]
    public static class Patch_UIRoot_Toasts
    {
        public static void Postfix()
        {
            if (Current.ProgramState != ProgramState.Playing) return;
            PurposeNotify.OnGUI();
        }
    }
}
