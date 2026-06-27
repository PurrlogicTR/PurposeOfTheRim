using System.Text;
using LudeonTK;
using RimWorld;
using Verse;

namespace PurposeOfTheRim
{
    // Outils de test in-game (menu dev > Debug actions > "Purpose of the Rim").
    // Agissent sur le pawn actuellement selectionne. Permet de tester toute la boucle
    // sans attendre.
    public static class PurposeDebugActions
    {
        private const string Category = "Purpose of the Rim";

        private static Pawn Selected() => Find.Selector.SingleSelectedThing as Pawn;

        private static void Msg(string text, Pawn p = null)
            => Messages.Message(text, p, MessageTypeDefOf.NeutralEvent, false);

        [DebugAction(Category, "Log purpose (selected)", actionType = DebugActionType.Action,
            allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void LogPurpose()
        {
            Pawn p = Selected();
            var pp = GameComponent_PurposeTracker.Get()?.Get(p);
            if (pp == null) { Msg("[Purpose] no purpose on selected pawn"); return; }

            var sb = new StringBuilder();
            sb.AppendLine($"[Purpose] {p.LabelShortCap}");
            sb.AppendLine($"  drive: {pp.drive?.defName}");
            foreach (var os in pp.objectives)
                sb.AppendLine($"  goal: {os.def?.defName} tier={os.def?.tier} revealed={os.revealed} done={os.completed}");
            sb.AppendLine($"  nightmare: {pp.nightmare?.def?.defName} revealed={pp.nightmare?.revealed} triggered={pp.nightmare?.triggered}");
            Log.Message(sb.ToString());
            Msg("[Purpose] logged to dev console", p);
        }

        [DebugAction(Category, "Reveal all goals (selected)", actionType = DebugActionType.Action,
            allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void RevealAll()
        {
            Pawn p = Selected();
            var pp = GameComponent_PurposeTracker.Get()?.Get(p);
            if (pp == null) { Msg("[Purpose] no purpose on selected pawn"); return; }
            foreach (var os in pp.objectives) os.revealed = true;
            if (pp.nightmare != null) pp.nightmare.revealed = true;
            Msg("[Purpose] all goals revealed", p);
        }

        [DebugAction(Category, "Fulfill arc (selected)", actionType = DebugActionType.Action,
            allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void FulfillArc()
        {
            Pawn p = Selected();
            if (GameComponent_PurposeTracker.Get()?.Get(p) == null) { Msg("[Purpose] no purpose on selected pawn"); return; }
            PurposeEngine.DebugComplete(p);
            Msg("[Purpose] arc fulfilled", p);
        }

        [DebugAction(Category, "Reassign purpose (selected)", actionType = DebugActionType.Action,
            allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void Reassign()
        {
            Pawn p = Selected();
            if (p == null) { Msg("[Purpose] select a pawn first"); return; }
            var comp = GameComponent_PurposeTracker.Get();
            var pp = PurposeGenerator.Generate(p);
            if (pp != null) { comp.Set(p, pp); Msg("[Purpose] reassigned", p); }
        }

        [DebugAction(Category, "Trigger nightmare (selected)", actionType = DebugActionType.Action,
            allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void TriggerNightmare()
        {
            Pawn p = Selected();
            var pp = GameComponent_PurposeTracker.Get()?.Get(p);
            if (pp?.nightmare?.def == null) { Msg("[Purpose] no nightmare on selected pawn"); return; }
            PurposeEngine.DebugTriggerNightmare(p);
            Msg("[Purpose] nightmare triggered", p);
        }

        [DebugAction(Category, "Force failure scar (selected)", actionType = DebugActionType.Action,
            allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void ForceScar()
        {
            Pawn p = Selected();
            var pp = GameComponent_PurposeTracker.Get()?.Get(p);
            if (pp?.drive?.failureScar == null) { Msg("[Purpose] no drive/scar on selected pawn"); return; }
            PurposeEngine.DebugForceScar(p);
            Msg("[Purpose] failure scar applied", p);
        }

        [DebugAction(Category, "Fire sample banners", actionType = DebugActionType.Action,
            allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void SampleBanners()
        {
            Pawn p = Selected();
            string who = p?.LabelShortCap ?? "Someone";
            PurposeNotify.Push("A purpose stirs", $"{who} feels a long-buried calling surface.", PurposeToastKind.Reveal, p);
            PurposeNotify.Push("A minor goal met", $"{who} ticked off a small life ambition.", PurposeToastKind.Goal, p);
            PurposeNotify.Push("A life's work fulfilled", $"{who} achieved what they were born to do.", PurposeToastKind.Triumph, p);
            PurposeNotify.Push("Their nightmare came true", $"{who}'s deepest dread just happened.", PurposeToastKind.Dread, p);
        }
    }
}
