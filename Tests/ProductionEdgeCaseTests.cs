using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace PurposeOfTheRim.Tests
{
    // Cas de production que le jeu ne laisse pas reproduire sans partie chargee :
    // contrats de source, comme PurposeCompletionContractTests.
    public class ProductionEdgeCaseTests
    {
        private static readonly string RepositoryRoot = Path.GetFullPath(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".."));

        [Fact]
        public void SlaveInAMentalStateIsNotPurged()
        {
            // Pawn.IsColonist est faux pour un esclave en crise, en revolte ou en fuite
            // (guest.SlaveIsSecure) : la purge horaire effacait alors toute sa vie interieure.
            string util = LoadSource("Core", "PurposeUtil.cs");

            Assert.Contains("IsSlaveOfColony(p)", util);
            Assert.Contains("p.IsSlave && p.Faction != null && p.Faction.IsPlayer", util);
        }

        [Fact]
        public void HourlyPurgeAndSaveShareTheForgetRule()
        {
            string util = LoadSource("Core", "PurposeUtil.cs");
            string engine = LoadSource("Core", "PurposeEngine.cs");
            string tracker = LoadSource("GameComponent_PurposeTracker.cs");

            Assert.Contains("public static bool ShouldForget(Pawn p) => p == null || p.Destroyed || !IsOurs(p);", util);
            Assert.Contains("PurposeUtil.ShouldForget(kv.Key)", engine);
            // Un pawn detruit entre deux purges ne doit pas finir en cle nulle au chargement.
            int saving = tracker.IndexOf("Scribe.mode == LoadSaveMode.Saving", StringComparison.Ordinal);
            int look = tracker.IndexOf("Scribe_Collections.Look(ref data", StringComparison.Ordinal);
            Assert.True(saving >= 0 && look > saving, "the save-time purge must run before the dictionary is written");
            Assert.Contains("PurposeUtil.ShouldForget(kv.Key)", tracker.Substring(saving, look - saving));
        }

        [Fact]
        public void ToastQueueIsClearedWhenAGameStartsOrLoads()
        {
            string tracker = LoadSource("GameComponent_PurposeTracker.cs");

            Assert.Contains("public override void FinalizeInit()", tracker);
            Assert.Contains("PurposeNotify.Clear();", tracker);
        }

        [Theory]
        [InlineData("ObjectiveWorker_Expertise.cs", "expertiseOf.Invoke")]
        [InlineData("ObjectiveWorker_TimeDriving.cs", "prop.GetValue(holder)")]
        public void ReflectionReadsOfOptionalModsFailClosed(string file, string reflectionCall)
        {
            string source = LoadSource("Workers", "Objectives", file);
            int call = source.IndexOf(reflectionCall, StringComparison.Ordinal);
            Assert.True(call >= 0, reflectionCall);

            int tryBlock = source.LastIndexOf("try", call, StringComparison.Ordinal);
            int catchBlock = source.IndexOf("catch (Exception", call, StringComparison.Ordinal);
            Assert.True(tryBlock >= 0 && catchBlock > call, file + ": the reflection call must sit in a try/catch");
        }

        [Fact]
        public void FertilityIsReadOnlyWhenBiotechDefinesIt()
        {
            // StatDefOf.Fertility porte [MayRequireBiotech] : nul sans Biotech.
            string source = LoadSource("Workers", "Objectives", "ObjectiveWorker_ChildrenCount.cs");

            Assert.Contains("StatDefOf.Fertility != null", source);
        }

        [Fact]
        public void AspirationTabDoesNotAllocateListsOrBuildLabelsEveryFrame()
        {
            // FillTab tourne a chaque frame tant que l'onglet est ouvert.
            string tab = LoadSource("UI", "ITab_Pawn_Purpose.cs");
            string fillTab = Between(tab, "protected override void FillTab()", "private void RefreshLayout(");
            string draw = Between(tab, "private void DrawDriveCard(", "private void DrawBadge(");

            Assert.DoesNotContain("new List<", fillTab);
            Assert.Contains("RefreshLayout(pawn, pp, width);", fillTab);
            Assert.DoesNotContain("\"Purpose_Tier_\" +", draw);
            Assert.DoesNotContain("rarity.Label()", draw);
            Assert.DoesNotContain(".Translate().CapitalizeFirst()", draw);
        }

        [Fact]
        public void OnePawnFailureDoesNotSkipTheRestOfTheHourlyPass()
        {
            // GameComponentUtility attrape l'exception mais saute tout le reste du passage.
            string engine = LoadSource("Core", "PurposeEngine.cs");
            string tick = Between(engine, "public static void Tick(", "private static void ProcessPawn(");
            string assign = Between(engine, "private static void AssignMissingColonists(", "private static void Announce(");

            Assert.Contains("ProcessPawn(pawn, pp, now);", tick);
            Assert.Contains("catch (Exception e)", tick);
            Assert.Contains("catch (Exception e)", assign);
        }

        [Fact]
        public void DeathHookNeverThrowsIntoPawnKill()
        {
            string patch = LoadSource("HarmonyPatches", "Patch_PawnKill.cs");
            int tryAt = Regex.Match(patch, @"\btry\b").Index;
            int notify = patch.IndexOf("PurposeEngine.NotifyEvent", StringComparison.Ordinal);
            int grief = patch.IndexOf("PurposeBehaviors.OnColonistDeath", StringComparison.Ordinal);
            int catchAt = patch.IndexOf("catch (Exception", StringComparison.Ordinal);

            Assert.True(tryAt > 0 && tryAt < notify && notify < grief && grief < catchAt,
                "the death hook must run inside a try/catch");
        }

        [Fact]
        public void BabiesGetNoPurposeUntilTheyAreChildren()
        {
            // Un bebe affame ou a terre declenchait son cauchemar (lettre, malus, cicatrice).
            string generator = LoadSource("Core", "PurposeGenerator.cs");
            string generate = Between(generator, "public static PawnPurpose Generate(Pawn pawn)", "var drives =");

            Assert.Contains("pawn.DevelopmentalStage.Baby()) return null;", generate);
        }

        private static string Between(string text, string start, string end)
        {
            int from = text.IndexOf(start, StringComparison.Ordinal);
            int to = text.IndexOf(end, from + 1, StringComparison.Ordinal);
            Assert.True(from >= 0 && to > from, start + " .. " + end);
            return text.Substring(from, to - from);
        }

        private static string LoadSource(params string[] parts)
            => File.ReadAllText(parts.Aggregate(
                Path.Combine(RepositoryRoot, "Source"), Path.Combine));
    }
}
