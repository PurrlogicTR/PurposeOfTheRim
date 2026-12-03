using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Xunit;

namespace PurposeOfTheRim.Tests
{
    // What the game reads to pick a build: About.xml, LoadFolders.xml and the version folders.
    public class VersionPackagingContractTests
    {
        private static readonly string RepositoryRoot = Path.GetFullPath(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".."));

        private static readonly string[] Versions = { "1.6", "1.7" };

        [Fact]
        public void AboutDeclaresEveryVersionThatLoadFoldersLists()
        {
            var supported = XDocument.Load(Path.Combine(RepositoryRoot, "About", "About.xml"))
                .Root.Element("supportedVersions").Elements("li").Select(li => li.Value.Trim()).ToList();
            var listed = LoadFolders().Elements().Select(element => element.Name.LocalName.TrimStart('v')).ToList();

            Assert.Equal(Versions, supported);
            Assert.Equal(Versions, listed);
        }

        [Theory]
        [InlineData("1.6")]
        [InlineData("1.7")]
        public void EachVersionLoadsTheSharedRootThenItsOwnFolder(string version)
        {
            var folders = LoadFolders().Element("v" + version).Elements("li").Select(li => li.Value.Trim()).ToList();

            Assert.Equal(new[] { "/", version }, folders);
        }

        [Theory]
        [InlineData("1.6")]
        [InlineData("1.7")]
        public void EachVersionFolderShipsOnlyTheModAssembly(string version)
        {
            string assemblies = Path.Combine(RepositoryRoot, version, "Assemblies");

            var files = Directory.GetFiles(assemblies).Select(Path.GetFileName).ToList();

            Assert.Equal(new[] { "PurposeOfTheRim.dll" }, files);
        }

        [Fact]
        public void RootHasNoAssembliesFolderBecauseBothVersionsLoadTheRoot()
        {
            Assert.False(Directory.Exists(Path.Combine(RepositoryRoot, "Assemblies")));
        }

        [Fact]
        public void Assembly16TargetsNetFrameworkAndHarmony2()
        {
            var references = References("1.6");

            Assert.Equal(4, references.Single(name => name.Name == "mscorlib").Version.Major);
            Assert.Equal(2, references.Single(name => name.Name == "0Harmony").Version.Major);
        }

        [Fact]
        public void Assembly17TargetsTheGameRuntimeAndHarmony3WithoutUnityModules()
        {
            var references = References("1.7");

            Assert.Equal(3, references.Single(name => name.Name == "0Harmony").Version.Major);
            Assert.Contains(references, name => name.Name == "Assembly-CSharp");
            Assert.DoesNotContain(references, name => name.Name.StartsWith("UnityEngine", StringComparison.Ordinal));
            Assert.DoesNotContain(references, name => name.Name == "mscorlib" || name.Name == "netstandard");
            Assert.All(references.Where(name => name.Name.StartsWith("System", StringComparison.Ordinal)),
                name => Assert.Equal(10, name.Version.Major));
        }

        private static XElement LoadFolders()
            => XDocument.Load(Path.Combine(RepositoryRoot, "LoadFolders.xml")).Root;

        // Reads the reference table only: the 1.7 assembly cannot be executed on this runtime.
        private static AssemblyName[] References(string version)
            => Assembly.ReflectionOnlyLoadFrom(
                    Path.Combine(RepositoryRoot, version, "Assemblies", "PurposeOfTheRim.dll"))
                .GetReferencedAssemblies();
    }
}
