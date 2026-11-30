using System;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn porte un apparel dont la classe est def.apparelClass
    // (nom de type complet, resolu en silent-fail par reflexion). Couvre les apparels
    // typés de mods : warcaskets VFE Pirates (VFEPirates.Apparel_Warcasket), etc.
    // L'apparel porte est serialise nativement ; no-op si le mod est absent.
    public class ObjectiveWorker_WornApparelType : ObjectiveWorker
    {
        private Type typeInt;
        private bool resolved;

        private Type ApparelType
        {
            get
            {
                if (!resolved)
                {
                    if (!string.IsNullOrEmpty(def?.apparelClass))
                        typeInt = GenTypes.GetTypeInAnyAssembly(def.apparelClass);
                    resolved = true;
                }
                return typeInt;
            }
        }

        public override bool CanAssign(Pawn pawn) => pawn != null && ApparelType != null;

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            var type = ApparelType;
            var worn = pawn?.apparel?.WornApparel;
            if (type == null || worn == null) return false;
            for (int i = 0; i < worn.Count; i++)
                if (type.IsInstanceOfType(worn[i])) return true;
            return false;
        }

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => !def.completionHint.NullOrEmpty() ? def.completionHint :
                "Purpose_Requirement_Apparel".Translate().ToString();
    }
}
