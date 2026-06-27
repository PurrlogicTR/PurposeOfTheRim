using HarmonyLib;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Dessine le canal de notification maison apres toute l'UI de jeu (donc par-dessus).
    // Postfix sur UIRoot_Play : ne tourne qu'en partie, jamais dans les menus.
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
