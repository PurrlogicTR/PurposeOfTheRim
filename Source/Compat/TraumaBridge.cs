using System;
using System.Collections.Generic;
using System.Reflection;
using Verse;

namespace PurposeOfTheRim
{
    // Pont optionnel vers Trauma of the Rim, par reflexion. Zero dependance dure :
    // si Trauma est absent (ou la cible inexistante), tout est no-op et Purpose tourne
    // identiquement.
    //
    // Depuis la refonte Psyche v2 de Trauma, la personnalite se lit via l'API publique
    // stable `Psyche.PsycheApi` (PSYCHE_API.md, Version >= 1) : nodes et facettes,
    // -1..+1, no-tick, cache cote Trauma. L'ancien PersonalityProfile (champs float
    // sur le watcher) n'existe plus.
    //
    // Les hooks de stress/resilience restent adresses au GameComponent_TraumaWatcher :
    // Trauma n'expose pas (encore) AddExternalStress / GrantExternalResilience, donc
    // ils sont dormants par design et s'allumeront sans changer Purpose.
    // Les lookups de reflexion (Type, MethodInfo, Def) sont caches : stables sur la
    // duree de vie du jeu.
    public static class TraumaBridge
    {
        // --- Watcher (hooks stress/resilience, dormants) ---------------------

        private static bool watcherResolved;
        private static Type watcherType;
        private static readonly Dictionary<string, MethodInfo> methodCache = new Dictionary<string, MethodInfo>();

        private static Type WatcherType
        {
            get
            {
                if (!watcherResolved)
                {
                    watcherType = GenTypes.GetTypeInAnyAssembly("TraumaOfTheRim.GameComponent_TraumaWatcher");
                    watcherResolved = true;
                }
                return watcherType;
            }
        }

        private static bool BridgeWanted => PurposeMod.Settings?.traumaBridge ?? true;

        // Cauchemar declenche : pousse de la pression de stress dans Trauma.
        public static void FeedStress(Pawn pawn, float stressAmount)
        {
            if (!BridgeWanted || WatcherType == null || pawn == null || stressAmount <= 0f) return;
            Invoke("AddExternalStress", pawn, stressAmount);
        }

        // Arc accompli : petite resistance au trauma.
        public static void GrantResilience(Pawn pawn)
        {
            if (!BridgeWanted || WatcherType == null || pawn == null) return;
            Invoke("GrantExternalResilience", pawn);
        }

        // --- Psyche (lecture de personnalite) ---------------------------------

        private static bool psycheResolved;
        private static MethodInfo hasPsycheRead;   // PsycheApi.HasPsyche(Pawn)
        private static MethodInfo nodeRead;        // PsycheApi.Node(Pawn, PsycheNodeDef)
        private static MethodInfo facetRead;       // PsycheApi.Facet(Pawn, PsycheFacetDef)
        private static Type nodeDefType;
        private static Type facetDefType;
        // Les null sont caches aussi : un defName introuvable ne se re-cherche pas.
        private static readonly Dictionary<string, Def> psycheDefCache = new Dictionary<string, Def>();

        private static void ResolvePsyche()
        {
            if (psycheResolved) return;
            psycheResolved = true;

            Type api = GenTypes.GetTypeInAnyAssembly("Psyche.PsycheApi");
            nodeDefType = GenTypes.GetTypeInAnyAssembly("Psyche.PsycheNodeDef");
            facetDefType = GenTypes.GetTypeInAnyAssembly("Psyche.PsycheFacetDef");
            if (api == null || nodeDefType == null || facetDefType == null) return;

            // Check de compat recommande par PSYCHE_API.md : Version >= 1.
            var versionField = api.GetField("Version", BindingFlags.Public | BindingFlags.Static);
            if (versionField == null || !(versionField.GetRawConstantValue() is int v) || v < 1) return;

            hasPsycheRead = api.GetMethod("HasPsyche", BindingFlags.Public | BindingFlags.Static);
            nodeRead = api.GetMethod("Node", BindingFlags.Public | BindingFlags.Static);
            facetRead = api.GetMethod("Facet", BindingFlags.Public | BindingFlags.Static);
        }

        // Lit un node ("Psyche_Node_...") ou une facette ("Psyche_Facet_...") de la psyche
        // Trauma d'un pawn, -1..+1. false si Trauma absent, pont coupe en settings, ou pawn
        // sans psyche (non-humanlike, non charnel) : l'appelant retombe alors sur son proxy
        // vanilla, comme du temps de l'ancien PersonalityProfile.
        public static bool TryReadPersonality(Pawn pawn, string psycheDefName, out float value)
        {
            value = 0f;
            if (!BridgeWanted || pawn == null || string.IsNullOrEmpty(psycheDefName)) return false;
            try
            {
                ResolvePsyche();
                bool isFacet = psycheDefName.StartsWith("Psyche_Facet_");
                MethodInfo reader = isFacet ? facetRead : nodeRead;
                Type defType = isFacet ? facetDefType : nodeDefType;
                if (reader == null || defType == null || hasPsycheRead == null) return false;

                if (!(bool)hasPsycheRead.Invoke(null, new object[] { pawn })) return false;

                if (!psycheDefCache.TryGetValue(psycheDefName, out Def def))
                {
                    def = GenDefDatabase.GetDef(defType, psycheDefName, errorOnFail: false);
                    psycheDefCache[psycheDefName] = def;
                }
                if (def == null) return false;

                value = (float)reader.Invoke(null, new object[] { pawn, def });
                return true;
            }
            catch
            {
                // Pont best-effort : ne jamais bloquer Purpose sur une erreur de Trauma.
                return false;
            }
        }

        // MethodInfo cache : le type et ses methodes sont stables sur la duree de vie du jeu.
        private static MethodInfo Method(string name)
        {
            if (!methodCache.TryGetValue(name, out var mi))
            {
                mi = WatcherType?.GetMethod(name, BindingFlags.Public | BindingFlags.Instance);
                methodCache[name] = mi;
            }
            return mi;
        }

        private static object Watcher()
        {
            var t = WatcherType;
            if (t == null || Current.Game == null) return null;
            foreach (var c in Current.Game.components)
                if (t.IsInstanceOfType(c)) return c;
            return null;
        }

        private static void Invoke(string method, params object[] args)
        {
            try
            {
                var w = Watcher();
                if (w == null) return;
                Method(method)?.Invoke(w, args);
            }
            catch
            {
                // Pont best-effort : ne jamais bloquer Purpose sur une erreur de Trauma.
            }
        }
    }
}
