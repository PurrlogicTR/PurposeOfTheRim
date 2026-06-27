using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Rareté d'un drive / objectif / cauchemar : donne la couleur d'accent et le label
    // dans l'onglet (côté collection). Palette familière facon loot (gris / vert / bleu / or).
    public enum PurposeRarity { Common, Uncommon, Rare, Legendary }

    public static class PurposeRarityUtil
    {
        public static Color Color(this PurposeRarity r)
        {
            switch (r)
            {
                case PurposeRarity.Uncommon: return new Color(0.40f, 0.80f, 0.45f);
                case PurposeRarity.Rare: return new Color(0.36f, 0.62f, 1.00f);
                case PurposeRarity.Legendary: return new Color(1.00f, 0.66f, 0.22f);
                default: return new Color(0.78f, 0.78f, 0.80f);
            }
        }

        public static string Label(this PurposeRarity r) => ("Purpose_Rarity_" + r).Translate();
    }
}
