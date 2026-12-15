using System;
using Verse;

namespace PurposeOfTheRim
{
    // Nom de type complet resolu par reflexion (ex: VFEPirates.Apparel_Warcasket) ; no-op si le mod est absent.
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
