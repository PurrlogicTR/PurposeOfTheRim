using System;
using System.Collections.Generic;
using System.Reflection;
using Verse;

namespace PurposeOfTheRim
{
    // Pont optionnel vers Trauma of the Rim, par reflexion. Zero dependance dure :
    // si Trauma est absent (ou la methode cible inexistante), tout est no-op et Purpose
    // tourne identiquement. Quand Trauma expose AddExternalStress(Pawn, float) /
    // GrantExternalResilience(Pawn), le pont s'allume sans changer Purpose.
    // Les lookups de reflexion (MethodInfo, FieldInfo) sont caches : le type et ses
    // membres ne changent pas, et ce pont est sur un chemin chaud (lecture de personnalite
    // a chaque tick par colon).
    public static class TraumaBridge
    {
        private static bool resolved;
        private static Type watcherType;
        private static readonly Dictionary<string, MethodInfo> methodCache = new Dictionary<string, MethodInfo>();
        private static readonly Dictionary<string, FieldInfo> fieldCache = new Dictionary<string, FieldInfo>();

        private static Type WatcherType
        {
            get
            {
                if (!resolved)
                {
                    watcherType = GenTypes.GetTypeInAnyAssembly("TraumaOfTheRim.GameComponent_TraumaWatcher");
                    resolved = true;
                }
                return watcherType;
            }
        }

        private static bool Enabled => (PurposeMod.Settings?.traumaBridge ?? true) && WatcherType != null;

        // Cauchemar declenche : pousse de la pression de stress dans Trauma.
        public static void FeedStress(Pawn pawn, float stressAmount)
        {
            if (!Enabled || pawn == null || stressAmount <= 0f) return;
            Invoke("AddExternalStress", pawn, stressAmount);
        }

        // Arc accompli : petite resistance au trauma.
        public static void GrantResilience(Pawn pawn)
        {
            if (!Enabled || pawn == null) return;
            Invoke("GrantExternalResilience", pawn);
        }

        // Lit un champ float du profil de personnalite Trauma d'un pawn (empathy,
        // temperament, resilience, sociability, optimism, ambition, honesty). On force la
        // creation du profil (GetOrCreateProfile) pour que la valeur existe meme tot a la
        // generation. false si Trauma absent, personnalite desactivee, ou pawn non sujet.
        public static bool TryReadPersonality(Pawn pawn, string field, out float value)
        {
            value = 0f;
            if (!Enabled || pawn == null || string.IsNullOrEmpty(field)) return false;
            try
            {
                var w = Watcher();
                if (w == null) return false;
                var prof = Method("GetOrCreateProfile")?.Invoke(w, new object[] { pawn });
                if (prof == null) return false;

                if (!fieldCache.TryGetValue(field, out var fi))
                {
                    fi = prof.GetType().GetField(field, BindingFlags.Public | BindingFlags.Instance);
                    fieldCache[field] = fi;
                }
                if (fi == null || fi.FieldType != typeof(float)) return false;

                value = (float)fi.GetValue(prof);
                return true;
            }
            catch
            {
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
