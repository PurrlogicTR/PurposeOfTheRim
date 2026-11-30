using System;
using System.Collections.Generic;
using System.Reflection;
using Verse;

namespace PurposeOfTheRim
{
    // Pont optionnel vers Psyche et les hooks Trauma, sans dependance dure.
    public static class TraumaBridge
    {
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

        public static void FeedStress(Pawn pawn, float stressAmount)
        {
            if (!BridgeWanted || WatcherType == null || pawn == null || stressAmount <= 0f) return;
            Invoke("AddExternalStress", pawn, stressAmount);
        }

        public static void GrantResilience(Pawn pawn)
        {
            if (!BridgeWanted || WatcherType == null || pawn == null) return;
            Invoke("GrantExternalResilience", pawn);
        }

        private static bool psycheResolved;
        private static MethodInfo hasPsycheRead;
        private static MethodInfo nodeRead;
        private static MethodInfo facetRead;
        private static Type nodeDefType;
        private static Type facetDefType;
        private static readonly Dictionary<string, Def> psycheDefCache = new Dictionary<string, Def>();

        private static void ResolvePsyche()
        {
            if (psycheResolved) return;
            psycheResolved = true;

            Type api = GenTypes.GetTypeInAnyAssembly("Psyche.PsycheApi");
            nodeDefType = GenTypes.GetTypeInAnyAssembly("Psyche.PsycheNodeDef");
            facetDefType = GenTypes.GetTypeInAnyAssembly("Psyche.PsycheFacetDef");
            if (api == null || nodeDefType == null || facetDefType == null) return;

            var versionField = api.GetField("Version", BindingFlags.Public | BindingFlags.Static);
            if (versionField == null || !(versionField.GetRawConstantValue() is int v) || v < 1) return;

            hasPsycheRead = api.GetMethod("HasPsyche", BindingFlags.Public | BindingFlags.Static);
            nodeRead = api.GetMethod("Node", BindingFlags.Public | BindingFlags.Static);
            facetRead = api.GetMethod("Facet", BindingFlags.Public | BindingFlags.Static);
        }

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
                return false;
            }
        }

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
            }
        }
    }
}
