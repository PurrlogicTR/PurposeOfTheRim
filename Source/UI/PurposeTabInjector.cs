using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Ajoute l'onglet Purpose a tous les pawns humanlike (vanilla + races moddees) au
    // demarrage, apres resolution des Defs. Additif : on ajoute a une liste existante,
    // on ne patche aucune methode (zero conflit).
    [StaticConstructorOnStartup]
    public static class PurposeTabInjector
    {
        static PurposeTabInjector()
        {
            Type tabType = typeof(ITab_Pawn_Purpose);

            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.race == null || !def.race.Humanlike) continue;

                if (def.inspectorTabs == null) def.inspectorTabs = new List<Type>();
                if (def.inspectorTabs.Contains(tabType)) continue;

                int idx = def.inspectorTabs.IndexOf(typeof(ITab_Pawn_Health));
                int insertAt = idx >= 0 ? idx + 1 : def.inspectorTabs.Count;
                def.inspectorTabs.Insert(insertAt, tabType);

                if (def.inspectorTabsResolved == null)
                    def.inspectorTabsResolved = new List<InspectTabBase>();
                int insertResolved = Math.Min(insertAt, def.inspectorTabsResolved.Count);
                def.inspectorTabsResolved.Insert(insertResolved, InspectTabManager.GetSharedInstance(tabType));
            }
        }
    }
}
