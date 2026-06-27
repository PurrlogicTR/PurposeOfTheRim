using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn atteint def.targetCount dans le domaine choisi (state.skill,
    // pose a l'assignation) ou def.skill. Fallback meilleure passion si aucun domaine.
    public class ObjectiveWorker_SkillLevel : ObjectiveWorker
    {
        public override bool IsComplete(Pawn pawn, ObjectiveState state)
        {
            var s = ResolveSkill(pawn, state);
            return s != null && s.Level >= def.targetCount;
        }

        public override float Progress(Pawn pawn, ObjectiveState state)
        {
            var s = ResolveSkill(pawn, state);
            return s == null ? -1f : Mathf.Clamp01((float)s.Level / def.targetCount);
        }

        public override string ProgressLabel(Pawn pawn, ObjectiveState state)
        {
            var s = ResolveSkill(pawn, state);
            return s == null ? null : $"{s.def.skillLabel} {s.Level} / {def.targetCount}";
        }

        private SkillRecord ResolveSkill(Pawn pawn, ObjectiveState state)
        {
            if (pawn?.skills == null) return null;
            var skillDef = state?.skill ?? def.skill;
            if (skillDef != null) return pawn.skills.GetSkill(skillDef);

            SkillRecord bestPassion = null;
            SkillRecord bestLevel = null;
            foreach (var sr in pawn.skills.skills)
            {
                if (bestLevel == null || sr.Level > bestLevel.Level) bestLevel = sr;
                if (sr.passion == Passion.None) continue;
                if (bestPassion == null || sr.Level > bestPassion.Level) bestPassion = sr;
            }
            return bestPassion ?? bestLevel;
        }
    }
}
