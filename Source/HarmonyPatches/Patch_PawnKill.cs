using System;
using HarmonyLib;
using Verse;

namespace PurposeOfTheRim
{
    // Mort d'un pawn : nourrit les cauchemars de type "perte d'un proche" et declenche
    // le deuil des soigneurs. Postfix additif sur Pawn.Kill.
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.Kill))]
    public static class Patch_PawnKill
    {
        public static void Postfix(Pawn __instance)
        {
            var dead = __instance;
            // Pre-filtre : seules les morts humanlike concernent le mod (cauchemar "perte d'un
            // proche", deuil du soigneur). On evite de parcourir la memoire a chaque mort
            // d'animal / mecanoide / insecte (path tres chaud en raid ou en chasse).
            if (dead?.RaceProps == null || !dead.RaceProps.Humanlike) return;

            // Postfix sur un chemin vanilla : une erreur du mod ne doit jamais remonter
            // dans l'appelant de Pawn.Kill (degats, raid, execution).
            try
            {
                PurposeEngine.NotifyEvent(new PurposeContext { eventTag = "death", otherPawn = dead });
                PurposeBehaviors.OnColonistDeath(dead);
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Purpose of the Rim] death hook failed: " + e, 0x5D3A7B);
            }
        }
    }
}
