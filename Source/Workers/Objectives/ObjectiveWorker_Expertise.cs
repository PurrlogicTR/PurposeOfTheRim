using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Vanilla Skills Expanded (vanillaexpanded.skills) : accompli quand le pawn detient
    // au moins def.targetCount expertises. Reflexion sur la methode d'extension statique
    // VSE.ExpertiseTrackers.Expertise(Pawn) -> ExpertiseTracker.AllExpertise (liste
    // d'ExpertiseRecord, champ def). Zero dependance dure, no-op si VSE est absent.
    public class ObjectiveWorker_Expertise : ObjectiveWorker
    {
        private static bool resolved;
        private static MethodInfo expertiseOf;
        private static PropertyInfo allExpertise;
        private static FieldInfo recordDef;

        private static bool Resolve()
        {
            if (!resolved)
            {
                var trackers = GenTypes.GetTypeInAnyAssembly("VSE.ExpertiseTrackers");
                expertiseOf = trackers?.GetMethod("Expertise",
                    BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Pawn) }, null);
                var trackerType = GenTypes.GetTypeInAnyAssembly("VSE.ExpertiseTracker");
                allExpertise = trackerType?.GetProperty("AllExpertise",
                    BindingFlags.Public | BindingFlags.Instance);
                recordDef = GenTypes.GetTypeInAnyAssembly("VSE.ExpertiseRecord")
                    ?.GetField("def", BindingFlags.Public | BindingFlags.Instance);
                resolved = true;
            }
            return expertiseOf != null && allExpertise != null && recordDef != null;
        }

        private static int Count(Pawn pawn)
        {
            if (!Resolve() || pawn?.skills == null) return 0;
            try
            {
                var tracker = expertiseOf.Invoke(null, new object[] { pawn });
                if (tracker == null || !(allExpertise.GetValue(tracker) is IEnumerable list)) return 0;
                int n = 0;
                foreach (var rec in list)
                    if (rec != null && recordDef.GetValue(rec) != null) n++;
                return n;
            }
            catch (Exception e)
            {
                // Integration optionnelle : une API VSE changee ne doit jamais casser le
                // moteur horaire ni l'onglet. L'objectif reste simplement inaccompli.
                Log.WarningOnce("[Purpose of the Rim] Vanilla Skills Expanded expertise read failed: "
                    + e.Message, 0x50E1A7);
                return 0;
            }
        }

        public override bool CanAssign(Pawn pawn) => pawn != null && Resolve();

        public override bool IsComplete(Pawn pawn, ObjectiveState state)
            => Count(pawn) >= def.targetCount;

        public override float Progress(Pawn pawn, ObjectiveState state)
            => Resolve() && def.targetCount > 1
                ? Mathf.Clamp01((float)Count(pawn) / def.targetCount) : -1f;

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
            => Resolve() && def.targetCount > 1 ? $"{Count(pawn)} / {def.targetCount}" : null;

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
            => "Purpose_Requirement_Expertise".Translate(def.targetCount.Named("TARGET")).ToString();
    }
}
