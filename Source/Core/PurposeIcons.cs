using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Cache de textures d'icones (iconPath sur les defs). Retourne null si l'icone
    // n'existe pas encore : l'onglet retombe alors sur une pastille de rarete.
    public static class PurposeIcons
    {
        private static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        public static Texture2D Get(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (!cache.TryGetValue(path, out var t))
            {
                t = ContentFinder<Texture2D>.Get(path, false);
                cache[path] = t;
            }
            return t;
        }
    }
}
