using System;
using System.IO;
using System.Linq;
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

        private static string LoadSource(params string[] parts)
            => File.ReadAllText(parts.Aggregate(
                Path.Combine(RepositoryRoot, "Source"), Path.Combine));
    }
}
