using RimWorld;
using Verse;
using Verse.AI;

namespace PurposeOfTheRim
{
    // Couche comportement : le pawn AGIT selon son drive. Chaque categorie est gatee
    // par un toggle de settings (securite compat). Appele par le moteur (tick horaire)
    // sauf le deuil, declenche par l'evenement de mort.
    public static class PurposeBehaviors
    {
        private const int CrowdThreshold = 4;     // colons dans la piece = trop pour un solitaire
        private const int HateThreshold = -40;    // opinion sous laquelle on hait
        private const float MoodLowPct = 0.25f;

        // Gardes de coherence personnalite x pulsion : une vocation sombre ne s'exprime
        // PAS si la personnalite a derive a l'oppose. C'est la cohabitation vivante avec
        // Trauma : un predateur devenu compatissant n'agit plus, sa pulsion se tait.
        private const float PredatorEmpathyCeiling = 0.25f; // au-dela, l'empathie etouffe la pulsion de meurtre
        private const float GloryAmbitionFloor = -0.25f;    // en deca, trop nonchalant pour jalouser
        private const float HealerEmpathyFloor = -0.4f;     // un soigneur devenu brutal ne pleure plus les morts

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

        // ----- T7 reactif : inadequation sociale (repli / deperissement) -----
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

        // Applique une memoire UNE SEULE FOIS : tant qu'elle est presente, on ne re-empile
        // pas. Le malus existe puis decline naturellement sur sa duree, et ne se ravive
        // qu'apres expiration si la condition tient encore. Evite la jauge de fond permanente
        // qu'un TryGainMemory horaire produirait (epinglage au plafond du stack).
        private static void GainOnce(Pawn pawn, ThoughtDef def, Pawn other = null)
        {
            var mem = pawn?.needs?.mood?.thoughts?.memories;
            if (mem == null || def == null) return;
            var list = mem.Memories;
            for (int i = 0; i < list.Count; i++)
                if (list[i].def == def && list[i].otherPawn == other) return;
            mem.TryGainMemory(def, other);
        }

        // ----- T7 reactif : deuil du soigneur, declenche par une mort de colon -----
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
                    // Coherence : un soigneur dont l'empathie s'est eteinte ne pleure plus.
                    if (PersonalityReader.Channel(p, PersonalityChannel.Empathy) < HealerEmpathyFloor) continue;
                    if (PurposeDefOf.Purpose_HealerGrief != null)
                        p.needs?.mood?.thoughts?.memories?.TryGainMemory(PurposeDefOf.Purpose_HealerGrief);
                    // Version ratee : perdre un colon sous sa garde peut briser le soigneur (faible chance).
                    PurposeEngine.MaybeScar(p, pp.drive);
                }
            }
        }

        // ----- T8 actif : le predateur tente le meurtre -----
        private static void TickPredator(Pawn pawn, PawnPurpose pp)
        {
            if (!(PurposeMod.Settings?.behaviorPredatorMurder ?? true)) return;
            if (!pp.drive.behaviors.Contains(DriveBehavior.PredatorMurder)) return;
            if (MurderousRage == null) return;
            if (pawn.InMentalState || pawn.Downed || pawn.needs?.mood == null) return;
            if (pawn.needs.mood.CurLevelPercentage > MoodLowPct) return;
            // Coherence : un predateur dont l'empathie a derive haut ne passe pas a l'acte.
            if (PersonalityReader.Channel(pawn, PersonalityChannel.Empathy) > PredatorEmpathyCeiling) return;
            if (!Rand.MTBEventOccurs(2f, 60000f, 2500f)) return; // rare : MTB ~2 jours

            var target = FindHatedTarget(pawn);
            if (target == null) return;

            pawn.mindState.mentalStateHandler.TryStartMentalState(
                MurderousRage, "Purpose: a predator's hatred boiled over",
                forceWake: false, causedByMood: true, transitionSilently: false, otherPawn: target);
        }

        // ----- T8 actif : la gloire jalouse son rival -----
        private static void TickGlory(Pawn pawn, PawnPurpose pp)
        {
            if (!(PurposeMod.Settings?.behaviorGloryRivalry ?? true)) return;
            if (!pp.drive.behaviors.Contains(DriveBehavior.GloryRivalry)) return;
            if (PurposeDefOf.Purpose_Envy == null) return;
            // Coherence : un nonchalant ne jalouse pas, meme avec une vocation de gloire.
            if (PersonalityReader.Channel(pawn, PersonalityChannel.Ambition) < GloryAmbitionFloor) return;

            var rival = FindRival(pawn);
            if (rival != null)
                GainOnce(pawn, PurposeDefOf.Purpose_Envy, rival);
        }

        // ----- helpers -----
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
            if (colonists < 2) return false; // seul dans la colonie : pas un manque, c'est le contexte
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
            int worstOpinion = HateThreshold;   // -40 : seuil exclusif (on hait STRICTEMENT en dessous)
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
                // ne jalouse que quelqu'un qui le surclasse vraiment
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
