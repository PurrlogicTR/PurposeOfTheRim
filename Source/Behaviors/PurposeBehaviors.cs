using RimWorld;
using Verse;
using Verse.AI;

namespace PurposeOfTheRim
{
    // Comportements horaires, sauf le deuil declenche par une mort.
    public static class PurposeBehaviors
    {
        private const int CrowdThreshold = 4;
        private const int HateThreshold = -40;
        private const float MoodLowPct = 0.25f;

        private const float PredatorEmpathyCeiling = 0.25f;
        private const float GloryAmbitionFloor = -0.25f;
        private const float HealerEmpathyFloor = -0.4f;

        private static MentalStateDef murderousRageInt;
        private static MentalStateDef MurderousRage
            => murderousRageInt ?? (murderousRageInt = DefDatabase<MentalStateDef>.GetNamedSilentFail("MurderousRage"));

        public static void TickAll(Pawn pawn, PawnPurpose pp)
        {
            if (pawn == null || pp?.drive?.behaviors == null || pp.drive.behaviors.Count == 0) return;
            if (!pawn.Spawned || pawn.Dead) return;

            TickSocial(pawn, pp);
            TickPredator(pawn, pp);
            TickGlory(pawn, pp);
        }

        private static void TickSocial(Pawn pawn, PawnPurpose pp)
        {
            if (!(PurposeMod.Settings?.behaviorSocialWithdrawal ?? true)) return;

            bool withdraw = false;
            if (pp.drive.behaviors.Contains(DriveBehavior.SocialWithdrawalCrowded) && InCrowdedQuarters(pawn))
                withdraw = true;
            else if (pp.drive.behaviors.Contains(DriveBehavior.SocialWithdrawalIsolated) && IsIsolated(pawn))
                withdraw = true;

            if (withdraw)
                GainOnce(pawn, PurposeDefOf.Purpose_Withdrawn);
        }

        // Ne rafraichit pas la memoire avant son expiration.
        private static void GainOnce(Pawn pawn, ThoughtDef def, Pawn other = null)
        {
            var mem = pawn?.needs?.mood?.thoughts?.memories;
            if (mem == null || def == null) return;
            var list = mem.Memories;
            for (int i = 0; i < list.Count; i++)
                if (list[i].def == def && list[i].otherPawn == other) return;
            mem.TryGainMemory(def, other);
        }

        public static void OnColonistDeath(Pawn dead)
        {
            if (!(PurposeMod.Settings?.behaviorHealerGrief ?? true)) return;
            if (dead?.Faction == null || !dead.Faction.IsPlayer || !dead.RaceProps.Humanlike) return;

            var comp = GameComponent_PurposeTracker.Get();
            if (comp == null) return;

            foreach (var map in Find.Maps)
            {
                foreach (var p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p == dead || p.Dead) continue;
                    var pp = comp.Get(p);
                    if (pp?.drive == null || !pp.drive.behaviors.Contains(DriveBehavior.HealerGrief)) continue;
                    if (PersonalityReader.Channel(p, PersonalityChannel.Empathy) < HealerEmpathyFloor) continue;
                    if (PurposeDefOf.Purpose_HealerGrief != null)
                        p.needs?.mood?.thoughts?.memories?.TryGainMemory(PurposeDefOf.Purpose_HealerGrief);
                    PurposeEngine.MaybeScar(p, pp.drive);
                }
            }
        }

        private static void TickPredator(Pawn pawn, PawnPurpose pp)
        {
            if (!(PurposeMod.Settings?.behaviorPredatorMurder ?? true)) return;
            if (!pp.drive.behaviors.Contains(DriveBehavior.PredatorMurder)) return;
            if (MurderousRage == null) return;
            if (pawn.InMentalState || pawn.Downed || pawn.needs?.mood == null) return;
            if (pawn.needs.mood.CurLevelPercentage > MoodLowPct) return;
            if (PersonalityReader.Channel(pawn, PersonalityChannel.Empathy) > PredatorEmpathyCeiling) return;
            if (!Rand.MTBEventOccurs(2f, 60000f, 2500f)) return;

            var target = FindHatedTarget(pawn);
            if (target == null) return;

            pawn.mindState.mentalStateHandler.TryStartMentalState(
                MurderousRage, "Purpose: a predator's hatred boiled over",
                forceWake: false, causedByMood: true, transitionSilently: false, otherPawn: target);
        }

        private static void TickGlory(Pawn pawn, PawnPurpose pp)
        {
            if (!(PurposeMod.Settings?.behaviorGloryRivalry ?? true)) return;
            if (!pp.drive.behaviors.Contains(DriveBehavior.GloryRivalry)) return;
            if (PurposeDefOf.Purpose_Envy == null) return;
            if (PersonalityReader.Channel(pawn, PersonalityChannel.Ambition) < GloryAmbitionFloor) return;

            var rival = FindRival(pawn);
            if (rival != null)
                GainOnce(pawn, PurposeDefOf.Purpose_Envy, rival);
        }

        private static bool InCrowdedQuarters(Pawn pawn)
        {
            var bed = pawn?.ownership?.OwnedBed;
            var room = bed?.GetRoom();
            if (room == null) return false;
            int colonists = 0;
            foreach (var t in room.ContainedAndAdjacentThings)
                if (t is Pawn p && p.IsColonist) colonists++;
            return room.Role == RoomRoleDefOf.Barracks || colonists >= CrowdThreshold;
        }

        private static bool IsIsolated(Pawn pawn)
        {
            var map = pawn?.MapHeld;
            if (map == null || pawn.relations == null) return false;
            int colonists = map.mapPawns.FreeColonistsCount;
            if (colonists < 2) return false;
            foreach (var other in map.mapPawns.FreeColonists)
            {
                if (other == pawn) continue;
                if (pawn.relations.OpinionOf(other) >= 20) return false;
            }
            return true;
        }

        private static Pawn FindHatedTarget(Pawn pawn)
        {
            var map = pawn?.MapHeld;
            if (map == null || pawn.relations == null) return null;
            Pawn worst = null;
            int worstOpinion = HateThreshold;
            foreach (var other in map.mapPawns.AllPawnsSpawned)
            {
                if (other == pawn || other.Dead || !other.RaceProps.Humanlike) continue;
                if (!other.IsColonist && !other.IsPrisonerOfColony) continue;
                int op = pawn.relations.OpinionOf(other);
                if (op < worstOpinion) { worstOpinion = op; worst = other; }
            }
            return worst;
        }

        private static Pawn FindRival(Pawn pawn)
        {
            var map = pawn?.MapHeld;
            if (map == null) return null;

            int mySeniority = TitleSeniority(pawn);
            int mySocial = pawn.skills?.GetSkill(SkillDefOf.Social)?.Level ?? 0;

            Pawn rival = null;
            int bestScore = 0;
            foreach (var other in map.mapPawns.FreeColonists)
            {
                if (other == pawn) continue;
                int otherSeniority = TitleSeniority(other);
                int otherSocial = other.skills?.GetSkill(SkillDefOf.Social)?.Level ?? 0;
                bool outranks = otherSeniority > mySeniority
                    || (otherSeniority == mySeniority && otherSocial >= mySocial + 4);
                if (!outranks) continue;
                int score = otherSeniority * 100 + otherSocial;
                if (score > bestScore) { bestScore = score; rival = other; }
            }
            return rival;
        }

        private static int TitleSeniority(Pawn pawn)
        {
            if (!ModsConfig.RoyaltyActive) return 0;
            return pawn?.royalty?.MostSeniorTitle?.def?.seniority ?? 0;
        }
    }
}
