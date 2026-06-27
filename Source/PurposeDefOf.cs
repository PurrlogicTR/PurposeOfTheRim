using RimWorld;

namespace PurposeOfTheRim
{
    // Refs DefOf du mod. Se remplit au fur et a mesure du contenu : drives,
    // objectifs, cauchemars, traits signature, thoughts, lettres.
    [DefOf]
    public static class PurposeDefOf
    {
        public static ThoughtDef Purpose_HealerGrief;
        public static ThoughtDef Purpose_Withdrawn;
        public static ThoughtDef Purpose_Envy;

        static PurposeDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(PurposeDefOf));
        }
    }
}
