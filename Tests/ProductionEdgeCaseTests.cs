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

        private static string LoadSource(params string[] parts)
            => File.ReadAllText(parts.Aggregate(
                Path.Combine(RepositoryRoot, "Source"), Path.Combine));
    }
}
