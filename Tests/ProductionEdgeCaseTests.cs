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

        private static string LoadSource(params string[] parts)
            => File.ReadAllText(parts.Aggregate(
                Path.Combine(RepositoryRoot, "Source"), Path.Combine));
    }
}
