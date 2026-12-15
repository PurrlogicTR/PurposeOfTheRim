using RimWorld;

namespace PurposeOfTheRim
{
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
