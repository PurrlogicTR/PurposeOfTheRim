using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace PurposeOfTheRim
{
    // Moteur appele ~ toutes les heures par le GameComponent : assignation paresseuse,
    // revelation des objectifs caches (lettre), accomplissement (trait + memoire + lettre),
    // declenchement des cauchemars (check horaire). Pas de jauge : tout est event-driven.
    public static class PurposeEngine
    {
        private static readonly List<Pawn> purgeBuffer = new List<Pawn>();

        public static void Tick(GameComponent_PurposeTracker comp)
        {
            int now = Find.TickManager.TicksGame;

            // Purge : ne garder que ce qui est a nous (colon / prisonnier) et vivant. Nettoie
            // les entrees residuelles (cryo, ennemis, pawns du monde), y compris celles d'une
            // ancienne sauvegarde. La memoire ne contient donc QUE des colons/prisonniers.
            // Liste de purge reutilisee : aucune allocation quand rien n'est a retirer.
            purgeBuffer.Clear();
            foreach (var kv in comp.All)
                if (PurposeUtil.ShouldForget(kv.Key))
                    purgeBuffer.Add(kv.Key);
            for (int i = 0; i < purgeBuffer.Count; i++)
                comp.Remove(purgeBuffer[i]);
            purgeBuffer.Clear();

            AssignMissingColonists(comp);

            // Traitement : colons LIBRES presents uniquement. Les prisonniers sont assignes
            // (onglet visible une fois captures) mais n'ont ni lettres, ni cauchemars, ni
            // comportements actifs tant qu'ils ne sont pas recrutes. Pas de .ToList() : la
            // boucle ne modifie pas le dictionnaire.
            foreach (var kv in comp.All)
            {
                Pawn pawn = kv.Key;
                PawnPurpose pp = kv.Value;
                if (pawn == null || pawn.Dead || pp == null || !pawn.IsColonist) continue;

                // Le jeu attrape l'exception d'un GameComponentTick mais saute alors tout le
                // reste du passage : un pawn en echec privait les suivants de leur heure.
                try
                {
                    ProcessPawn(pawn, pp, now);
                }
                catch (Exception e)
                {
                    ReportPawnFailure("hourly update", pawn, e);
                }
            }
        }

        private static void ProcessPawn(Pawn pawn, PawnPurpose pp, int now)
        {
            // Bebe assigne par une ancienne sauvegarde : tout attend qu'il soit enfant
            // (cauchemar, cicatrice, comportements), comme pour un bebe jamais assigne.
            if (pawn.DevelopmentalStage.Baby()) return;

            // Vehicle Framework place les occupants dans un ThingOwner et les despawn.
            // On echantillonne uniquement les workers explicitement compatibles, puis
            // on attend le retour sur map pour revelation, accomplissement et lettres.
            if (!pawn.Spawned)
            {
                foreach (var os in pp.objectives)
                    if (!os.completed && os.def?.Worker?.CanSampleUnspawned == true)
                        os.def.Worker.SampleTick(pawn, os);
                return;
            }

            MigrateObjectiveSlots(pawn, pp, now);

            foreach (var os in pp.objectives)
            {
                if (os.def == null) continue;

                if (!os.completed)
                    os.def.Worker?.SampleTick(pawn, os);

                if (!os.revealed && os.def.revealAfterTicks > 0
                    && now - os.assignedTick >= os.def.revealAfterTicks)
                {
                    os.revealed = true;
                    // Les objectifs caches passent par le chemin normal de recompense.
                    if (os.def.Worker != null && os.def.Worker.IsComplete(pawn, os))
                    {
                        os.completed = true;
                        Complete(pawn, os);
                    }
                    else
                    {
                        Reveal(pawn, os.def.label);
                    }
                    continue;
                }

                if (!os.completed && os.revealed && os.def.Worker != null
                    && os.def.Worker.IsComplete(pawn, os))
                {
                    os.completed = true;
                    Complete(pawn, os);
                }
            }

            RefillObjectives(pawn, pp, ObjectiveTier.Medium, now);
            RefillObjectives(pawn, pp, ObjectiveTier.Small, now);

            var nm = pp.nightmare;
            if (nm?.def?.Worker != null && !nm.triggered
                && nm.def.Worker.IsTriggered(pawn, PurposeContext.Tick))
            {
                TriggerNightmare(pawn, pp);
            }

            PurposeBehaviors.TickAll(pawn, pp);
        }

        // Une erreur par pawn et par etape, une seule fois : visible sans inonder le log.
        private static void ReportPawnFailure(string stage, Pawn pawn, Exception e)
            => Log.ErrorOnce($"[Purpose of the Rim] {stage} failed for {pawn.ThingID}: {e}",
                pawn.thingIDNumber ^ stage.GetHashCode());

        // Declenche depuis un evenement externe (ex: mort d'un proche) via le moteur.
        public static void NotifyEvent(PurposeContext ctx)
        {
            var comp = GameComponent_PurposeTracker.Get();
            if (comp == null) return;
            foreach (var kv in comp.All)
            {
                Pawn pawn = kv.Key;
                PawnPurpose pp = kv.Value;
                var nm = pp?.nightmare;
                if (pawn == null || pawn.Dead || !pawn.Spawned || !pawn.IsColonist
                    || nm?.def?.Worker == null || nm.triggered
                    || pawn.DevelopmentalStage.Baby()) continue;
                if (nm.def.Worker.IsTriggered(pawn, ctx)) TriggerNightmare(pawn, pp);
            }
        }

        private static void AssignMissingColonists(GameComponent_PurposeTracker comp)
        {
            foreach (var map in Find.Maps)
            {
                foreach (var p in map.mapPawns.AllPawnsSpawned)
                {
                    if (comp.Has(p) || !PurposeUtil.IsTracked(p) || p.story == null) continue;
                    // Avant le traitement : une generation qui leve bloquait toute la colonie.
                    try
                    {
                        var pp = PurposeGenerator.Generate(p);
                        if (pp != null) comp.Set(p, pp);
                    }
                    catch (Exception e)
                    {
                        ReportPawnFailure("purpose generation", p, e);
                    }
                }
            }
        }

        public static void DebugComplete(Pawn pawn)
        {
            var pp = GameComponent_PurposeTracker.Get()?.Get(pawn);
            var arc = pp?.Arc;
            if (arc == null) return;
            arc.revealed = true;
            if (!arc.completed)
            {
                arc.completed = true;
                Complete(pawn, arc);
            }
        }

        public static void DebugTriggerNightmare(Pawn pawn)
        {
            var pp = GameComponent_PurposeTracker.Get()?.Get(pawn);
            if (pp?.nightmare?.def == null || pp.nightmare.triggered) return;
            TriggerNightmare(pawn, pp);
        }

        // Annonce un grand moment : bandeau maison + lettre archivee en sourdine, ou lettre
        // RimWorld classique selon le reglage. Centralise pour que tous les events aient la
        // meme presentation.
        private static void Announce(TaggedString label, TaggedString text, LetterDef letterDef,
            PurposeToastKind kind, Pawn pawn)
        {
            bool custom = PurposeMod.Settings?.useCustomBanners ?? true;
            if (custom)
            {
                PurposeNotify.Push(label, text, kind, pawn, DriveIcon(pawn));
                if (PurposeMod.Settings?.keepArchivedLetter ?? true)
                    Find.Archive.Add(LetterMaker.MakeLetter(label, text, letterDef, pawn));
            }
            else
            {
                Find.LetterStack.ReceiveLetter(label, text, letterDef, pawn);
            }
        }

        // Icone du drive du pawn pour le bandeau (null si absente : le bandeau s'affiche
        // alors sans icone, juste barre d'accent + texte).
        private static Texture2D DriveIcon(Pawn pawn)
        {
            var d = GameComponent_PurposeTracker.Get()?.Get(pawn)?.drive;
            return d != null ? PurposeIcons.Get(d.iconPath) : null;
        }

        public static void MaybeScar(Pawn pawn, DriveDef drive)
        {
            if (pawn?.story?.traits == null || drive?.failureScar == null) return;
            if (drive.failureChance <= 0f || !Rand.Chance(drive.failureChance)) return;
            ApplyScar(pawn, drive.failureScar);
        }

        // Outil de test (debug) : pose la cicatrice du drive immediatement, sans le tirage.
        public static void DebugForceScar(Pawn pawn)
        {
            var drive = GameComponent_PurposeTracker.Get()?.Get(pawn)?.drive;
            if (drive?.failureScar != null) ApplyScar(pawn, drive.failureScar);
        }

        private static void ApplyScar(Pawn pawn, TraitDef scarDef)
        {
            if (pawn?.story?.traits == null || scarDef == null || pawn.story.traits.HasTrait(scarDef)) return;
            pawn.story.traits.GainTrait(new Trait(scarDef, 0, true));

            string scar = scarDef.degreeDatas != null && scarDef.degreeDatas.Count > 0
                ? scarDef.degreeDatas[0].label
                : scarDef.label;
            Announce(
                "Purpose_Letter_ScarLabel".Translate(),
                "Purpose_Letter_ScarText".Translate(pawn.LabelShortCap.Named("PAWN"), scar.Named("SCAR")),
                LetterDefOf.NegativeEvent, PurposeToastKind.Dread, pawn);
        }

        private static void Reveal(Pawn pawn, string label)
        {
            Announce(
                "Purpose_Letter_RevealLabel".Translate(),
                "Purpose_Letter_RevealText".Translate(pawn.LabelShortCap.Named("PAWN"), label.Named("GOAL")),
                LetterDefOf.NeutralEvent, PurposeToastKind.Reveal, pawn);
        }

        private static void Complete(Pawn pawn, ObjectiveState os)
        {
            var def = os.def;
            if (os.completedTick < 0)
                os.completedTick = Find.TickManager?.TicksGame ?? 0;
            if (def.signatureTrait != null && pawn.story?.traits != null
                && !pawn.story.traits.HasTrait(def.signatureTrait))
            {
                pawn.story.traits.GainTrait(new Trait(def.signatureTrait, 0, true));
            }
            if (def.completionThought != null)
                pawn.needs?.mood?.thoughts?.memories?.TryGainMemory(def.completionThought);

            if (def.tier == ObjectiveTier.Arc)
            {
                TraumaBridge.GrantResilience(pawn);
                Announce(
                    "Purpose_Letter_ArcLabel".Translate(),
                    "Purpose_Letter_ArcText".Translate(pawn.LabelShortCap.Named("PAWN"), def.label.Named("GOAL")),
                    LetterDefOf.PositiveEvent, PurposeToastKind.Triumph, pawn);
            }
            else
            {
                Announce(
                    "Purpose_Letter_GoalLabel".Translate(),
                    "Purpose_Letter_GoalText".Translate(pawn.LabelShortCap.Named("PAWN"), def.label.Named("GOAL")),
                    LetterDefOf.PositiveEvent, PurposeToastKind.Goal, pawn);
            }
        }

        private static void RefillObjectives(Pawn pawn, PawnPurpose purpose, ObjectiveTier tier, int now)
        {
            int missing = ObjectiveLifecyclePolicy.MissingActiveSlots(purpose, tier);
            while (missing > 0 && ObjectiveLifecyclePolicy.HasReplacementCredit(purpose, tier, now))
            {
                int added = PurposeGenerator.AddObjectives(pawn, purpose, tier, 1, now);
                if (added == 0) break;
                if (!ObjectiveLifecyclePolicy.FinalizeSuccessfulReplacement(
                    purpose, tier, now, added > 0)) break;
                ObjectiveLifecyclePolicy.TrimCompletedHistory(purpose);
                missing--;
            }
        }

        private static void MigrateObjectiveSlots(Pawn pawn, PawnPurpose purpose, int now)
        {
            if (!ObjectiveLifecyclePolicy.NeedsSlotMigration(purpose.objectiveSystemVersion)) return;

            bool allActiveObjectivesUsable = PurposeGenerator.RepairInvalidActiveObjectives(
                pawn, purpose, now);

            foreach (ObjectiveTier tier in new[] { ObjectiveTier.Medium, ObjectiveTier.Small })
            {
                int missing = ObjectiveLifecyclePolicy.MissingActiveSlots(purpose, tier);
                PurposeGenerator.AddObjectives(pawn, purpose, tier, missing, now);
            }
            if (allActiveObjectivesUsable
                && ObjectiveLifecyclePolicy.MissingActiveSlots(purpose, ObjectiveTier.Arc) == 0
                && ObjectiveLifecyclePolicy.MissingActiveSlots(purpose, ObjectiveTier.Medium) == 0
                && ObjectiveLifecyclePolicy.MissingActiveSlots(purpose, ObjectiveTier.Small) == 0)
                purpose.objectiveSystemVersion = ObjectiveLifecyclePolicy.CurrentVersion;
        }

        private static void TriggerNightmare(Pawn pawn, PawnPurpose pp)
        {
            var nm = pp.nightmare;
            nm.triggered = true;
            nm.revealed = true;
            if (nm.def.hitThought != null)
                pawn.needs?.mood?.thoughts?.memories?.TryGainMemory(nm.def.hitThought);
            TraumaBridge.FeedStress(pawn, nm.def.traumaStress);
            Announce(
                "Purpose_Letter_NightmareLabel".Translate(),
                "Purpose_Letter_NightmareText".Translate(pawn.LabelShortCap.Named("PAWN"), nm.def.label.Named("FEAR")),
                LetterDefOf.NegativeEvent, PurposeToastKind.Dread, pawn);

            MaybeScar(pawn, pp.drive);
        }
    }
}
