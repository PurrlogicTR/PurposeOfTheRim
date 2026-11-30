using System;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Vanilla Psycasts Expanded (VanillaExpanded.VPsycastsE) : accompli quand le niveau
    // de psycaster VPE atteint def.targetCount. Le hediff VPE Hediff_PsycastAbilities
    // herite du vanilla Hediff_Level : on matche le type par reflexion (zero dependance
    // dure) puis on lit .level par cast. No-op si VPE est absent.
    public class ObjectiveWorker_PsycastLevel : ObjectiveWorker
    {
        private static bool resolved;
        private static Type hediffType;

        private static Type HediffType
        {
            get
            {
                if (!resolved)
                {
                    hediffType = GenTypes.GetTypeInAnyAssembly(
                        "VanillaPsycastsExpanded.Hediff_PsycastAbilities");
                    resolved = true;
                }
                return hediffType;
            }
        }

        private static int Level(Pawn pawn)
        {
            var type = HediffType;
            var hediffs = pawn?.health?.hediffSet?.hediffs;
            if (type == null || hediffs == null) return 0;
            for (int i = 0; i < hediffs.Count; i++)
                if (type.IsInstanceOfType(hediffs[i]) && hediffs[i] is Hediff_Level lvl)
                    return lvl.level;
            return 0;
        }

        public override bool CanAssign(Pawn pawn) => pawn != null && HediffType != null;

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => Level(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => HediffType != null ? Mathf.Clamp01((float)Level(pawn) / def.targetCount) : -1f;

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => HediffType != null ? $"{Level(pawn)} / {def.targetCount}" : null;

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Psycast".Translate(def.targetCount.Named("TARGET")).ToString();
    }
}
