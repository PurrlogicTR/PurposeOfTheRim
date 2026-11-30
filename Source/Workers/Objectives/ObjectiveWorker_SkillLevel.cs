using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Accompli quand le pawn atteint def.targetCount dans le domaine choisi (state.skill,
    // pose a l'assignation) ou def.skill. Fallback meilleure passion si aucun domaine.
    public class ObjectiveWorker_SkillLevel : ObjectiveWorker
    {
        public override bool CanAssign(Pawn pawn)
        {
            if (def.skill != null) return PurposeUtil.CanUseSkill(pawn, def.skill);
            var skills = pawn?.skills?.skills;
            if (skills == null) return false;
            foreach (var skill in skills)
                if (!skill.TotallyDisabled) return true;
            return false;
        }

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

        public override string RequirementLabel(Pawn pawn, ObjectiveState state)
        {
            var s = ResolveSkill(pawn, state);
            return s == null ? base.RequirementLabel(pawn, state) :
                "Purpose_Requirement_Skill".Translate(
                    s.def.skillLabel.Named("SKILL"), def.targetCount.Named("TARGET")).ToString();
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
                if (sr.TotallyDisabled) continue;
                if (bestLevel == null || sr.Level > bestLevel.Level) bestLevel = sr;
                if (sr.passion == Passion.None) continue;
                if (bestPassion == null || sr.Level > bestPassion.Level) bestPassion = sr;
            }
            return bestPassion ?? bestLevel;
        }
    }
}
