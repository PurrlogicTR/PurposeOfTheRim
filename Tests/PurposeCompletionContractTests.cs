using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using System.Collections.Generic;
using Xunit;

namespace PurposeOfTheRim.Tests
{
    public class PurposeCompletionContractTests
    {
        private static readonly string RepositoryRoot = Path.GetFullPath(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".."));

        [Fact]
        public void ContentDefinesAtLeastTwelveMediumObjectives()
        {
            var objectives = LoadDefs("ObjectiveDefs.xml");

            int count = objectives.Elements()
                .Count(element => (string)element.Element("tier") == "Medium");

            Assert.True(count >= 12, $"Expected at least 12 Medium objectives, found {count}.");
        }

        [Fact]
        public void EveryDriveHasAUsableArcAndFallsBackToDeepGlobalPools()
        {
            var objectives = LoadDefs("ObjectiveDefs.xml").Elements().ToList();
            int mediumPool = objectives.Count(element => (string)element.Element("tier") == "Medium");
            int smallPool = objectives.Count(element => (string)element.Element("tier") == "Small");
            int nightmarePool = LoadDefs("NightmareDefs.xml").Elements().Count();
            var drives = LoadDefs("DriveDefs.xml").Elements().ToList();

            foreach (var drive in drives)
            {
                string defName = (string)drive.Element("defName") ?? "<unknown>";
                Assert.True(CountList(drive, "arcObjectives") >= 1, $"{defName} has no Arc candidate.");
                Assert.True(Math.Max(CountList(drive, "mediumObjectives"), mediumPool) >= 12,
                    $"{defName} cannot reach the Medium fallback pool.");
                Assert.True(Math.Max(CountList(drive, "minorObjectives"), smallPool) >= 12,
                    $"{defName} cannot reach the Small fallback pool.");
                Assert.True(CountList(drive, "nightmares") >= 1, $"{defName} has no signature nightmare.");
                Assert.True(nightmarePool >= 10, $"{defName} cannot reach the global nightmare pool.");
            }
        }

        [Fact]
        public void NightmarePoolContainsAtLeastTenDistinctFears()
        {
            var nightmares = LoadDefs("NightmareDefs.xml").Elements();

            Assert.True(nightmares.Count() >= 10,
                $"Expected at least 10 nightmares, found {nightmares.Count()}.");
        }

        [Fact]
        public void EveryNightmareWorkerDeclaredInXmlExists()
        {
            Assembly assembly = typeof(NightmareDef).Assembly;
            var workerNames = LoadDefs("NightmareDefs.xml").Elements()
                .Select(element => (string)element.Element("workerClass"));

            foreach (string workerName in workerNames)
                Assert.NotNull(assembly.GetType(workerName));
        }

        [Fact]
        public void EveryObjectiveWorkerDeclaredInXmlExists()
        {
            Assembly assembly = typeof(ObjectiveDef).Assembly;
            var workerNames = LoadDefs("ObjectiveDefs.xml").Elements()
                .Select(element => (string)element.Element("workerClass"));

            foreach (string workerName in workerNames)
                Assert.NotNull(assembly.GetType(workerName));
        }

        [Theory]
        [InlineData("Arc", 1)]
        [InlineData("Medium", 1)]
        [InlineData("Small", 2)]
        public void LifecyclePolicyDefinesTheDesiredActiveSlots(string tierName, int expected)
        {
            Assembly assembly = typeof(ObjectiveDef).Assembly;
            Type policyType = assembly.GetType("PurposeOfTheRim.ObjectiveLifecyclePolicy");
            Assert.NotNull(policyType);

            MethodInfo method = policyType.GetMethod("DesiredActiveSlots", BindingFlags.Public | BindingFlags.Static);
            Assert.NotNull(method);

            object tier = Enum.Parse(typeof(ObjectiveTier), tierName);
            int actual = (int)method.Invoke(null, new[] { tier });
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(true, false, 100, 60100, true)]
        [InlineData(true, false, 100, 60099, false)]
        [InlineData(true, true, 100, 120000, false)]
        [InlineData(false, false, 100, 120000, false)]
        public void LifecyclePolicyDelaysAndConsumesReplacementCredits(
            bool completed, bool replacementConsumed, int completedTick, int now, bool expected)
        {
            Assembly assembly = typeof(ObjectiveDef).Assembly;
            Type policyType = assembly.GetType("PurposeOfTheRim.ObjectiveLifecyclePolicy");
            Assert.NotNull(policyType);

            MethodInfo method = policyType.GetMethod("ReadyForReplacement", BindingFlags.Public | BindingFlags.Static);
            Assert.NotNull(method);

            bool actual = (bool)method.Invoke(null,
                new object[] { completed, replacementConsumed, completedTick, now });
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void LifecyclePolicyCountsOnlyUncompletedObjectivesAsActive()
        {
            var purpose = new PawnPurpose
            {
                objectives = new List<ObjectiveState>
                {
                    State(ObjectiveTier.Small, completed: false),
                    State(ObjectiveTier.Small, completed: true),
                },
            };
            MethodInfo method = PolicyMethod("MissingActiveSlots");

            int missing = (int)method.Invoke(null, new object[] { purpose, ObjectiveTier.Small });

            Assert.Equal(1, missing);
        }

        [Fact]
        public void LifecyclePolicyConsumesOneDueReplacementCredit()
        {
            var completed = State(ObjectiveTier.Medium, completed: true);
            completed.completedTick = 100;
            var purpose = new PawnPurpose { objectives = new List<ObjectiveState> { completed } };
            MethodInfo method = PolicyMethod("ConsumeReplacementCredit");

            bool consumed = (bool)method.Invoke(null, new object[] { purpose, ObjectiveTier.Medium, 60100 });

            Assert.True(consumed);
            Assert.True(completed.replacementConsumed);
        }

        [Fact]
        public void InspectingAReplacementCreditDoesNotConsumeIt()
        {
            var completed = State(ObjectiveTier.Small, completed: true);
            completed.completedTick = 100;
            var purpose = new PawnPurpose { objectives = new List<ObjectiveState> { completed } };
            MethodInfo method = PolicyMethod("HasReplacementCredit");

            bool available = (bool)method.Invoke(null,
                new object[] { purpose, ObjectiveTier.Small, 60100 });

            Assert.True(available);
            Assert.False(completed.replacementConsumed);
        }

        [Fact]
        public void FailedReplacementDoesNotConsumeCreditButSuccessfulReplacementDoes()
        {
            var completed = State(ObjectiveTier.Medium, completed: true);
            completed.completedTick = 100;
            var purpose = new PawnPurpose { objectives = new List<ObjectiveState> { completed } };
            MethodInfo method = PolicyMethod("FinalizeSuccessfulReplacement");

            bool failed = (bool)method.Invoke(null,
                new object[] { purpose, ObjectiveTier.Medium, 60100, false });
            Assert.False(failed);
            Assert.False(completed.replacementConsumed);

            bool succeeded = (bool)method.Invoke(null,
                new object[] { purpose, ObjectiveTier.Medium, 60100, true });
            Assert.True(succeeded);
            Assert.True(completed.replacementConsumed);
        }

        [Theory]
        [InlineData(ObjectiveTier.Arc, 42f, 0f)]
        [InlineData(ObjectiveTier.Medium, 42f, 42f)]
        [InlineData(ObjectiveTier.Small, 42f, 42f)]
        public void RenewableTiersCaptureProgressBaseline(
            ObjectiveTier tier, float current, float expected)
        {
            float actual = (float)PolicyMethod("ProgressBaseline")
                .Invoke(null, new object[] { tier, current });

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CompletedHistoryIsBoundedWithoutRemovingArcOrActiveGoals()
        {
            var arc = State(ObjectiveTier.Arc, completed: true);
            arc.replacementConsumed = true;
            var active = State(ObjectiveTier.Small, completed: false);
            var pendingCredit = State(ObjectiveTier.Small, completed: true);
            pendingCredit.completedTick = -10;
            var purpose = new PawnPurpose
            {
                objectives = new List<ObjectiveState> { arc, active, pendingCredit },
            };
            for (int tick = 0; tick < 30; tick++)
            {
                var state = State(ObjectiveTier.Small, completed: true);
                state.completedTick = tick;
                state.replacementConsumed = true;
                purpose.objectives.Add(state);
            }

            PolicyMethod("TrimCompletedHistory").Invoke(null, new object[] { purpose });

            Assert.Equal(24, purpose.objectives.Count(state => state.completed
                && state.def.tier != ObjectiveTier.Arc));
            Assert.Contains(arc, purpose.objectives);
            Assert.Contains(active, purpose.objectives);
            Assert.Contains(pendingCredit, purpose.objectives);
            Assert.False(pendingCredit.replacementConsumed);
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(1, true)]
        [InlineData(2, false)]
        public void LifecyclePolicyIdentifiesLegacySlotLayouts(int version, bool expected)
        {
            MethodInfo method = PolicyMethod("NeedsSlotMigration");

            bool actual = (bool)method.Invoke(null, new object[] { version });

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ObjectiveWorkersExposeAConcreteRequirementLabel()
        {
            FieldInfo hintField = typeof(ObjectiveDef).GetField("completionHint");
            Assert.NotNull(hintField);

            MethodInfo method = typeof(ObjectiveWorker).GetMethod(
                "RequirementLabel", BindingFlags.Public | BindingFlags.Instance);
            Assert.NotNull(method);

            var worker = new TestObjectiveWorker
            {
                def = new ObjectiveDef(),
            };
            hintField.SetValue(worker.def, "Perform the concrete action.");

            string label = (string)method.Invoke(worker, new object[] { null, new ObjectiveState() });
            Assert.Equal("Perform the concrete action.", label);
        }

        [Fact]
        public void ObjectiveCardsReserveReadableSpaceForConditionAndProgressText()
        {
            Type tabType = typeof(ITab_Pawn_Purpose);

            Assert.True(Constant(tabType, "ConditionHeaderHeight") >= 18f);
            Assert.True(Constant(tabType, "ProgressBarHeight") >= 18f);
            Assert.True(Constant(tabType, "ProgressGap") >= 8f);
        }

        [Theory]
        [InlineData(20f, 0f, 18f, 62f)]
        [InlineData(20f, 16f, 18f, 104f)]
        public void ObjectiveCardHeightMatchesOptionalConditionLayout(
            float labelHeight, float requirementHeight, float belowHeight, float expected)
        {
            MethodInfo method = typeof(ITab_Pawn_Purpose).GetMethod(
                "ObjectiveContentHeight", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(method);

            float actual = (float)method.Invoke(null,
                new object[] { labelHeight, requirementHeight, belowHeight });

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("Purpose_Medium_Hunt")]
        [InlineData("Purpose_Minor_Aurora")]
        [InlineData("Purpose_Minor_Fishing")]
        public void ScreenshotGoalsHavePlainLanguageCompletionHints(string defName)
        {
            XElement objective = LoadDefs("ObjectiveDefs.xml").Elements()
                .Single(element => (string)element.Element("defName") == defName);

            string hint = (string)objective.Element("completionHint");

            Assert.False(string.IsNullOrWhiteSpace(hint));
        }

        [Fact]
        public void EveryObjectiveHasConcreteCompletionGuidance()
        {
            foreach (XElement objective in LoadDefs("ObjectiveDefs.xml").Elements())
            {
                string hint = (string)objective.Element("completionHint");
                if (!string.IsNullOrWhiteSpace(hint)) continue;

                string workerName = ((string)objective.Element("workerClass"))?.Split('.').Last();
                Assert.False(string.IsNullOrWhiteSpace(workerName));
                string source = LoadSource("Workers", "Objectives", workerName + ".cs");
                Assert.Contains("override string RequirementLabel", source);
            }
        }

        [Fact]
        public void SpecializedWorkersPreferPlainLanguageCompletionHints()
        {
            Type[] workerTypes =
            {
                typeof(ObjectiveWorker_Record),
                typeof(ObjectiveWorker_HasThought),
                typeof(ObjectiveWorker_TimeInJob),
            };

            foreach (Type workerType in workerTypes)
            {
                var worker = (ObjectiveWorker)Activator.CreateInstance(workerType);
                worker.def = new ObjectiveDef { completionHint = "Plain-language action." };

                Assert.Equal("Plain-language action.",
                    worker.RequirementLabel(null, new ObjectiveState()));
            }
        }

        [Fact]
        public void EveryTranslationProvidesTheScreenshotCompletionHints()
        {
            string[] fieldNames =
            {
                "Purpose_Arc_Cannibal.completionHint",
                "Purpose_Medium_Hunt.completionHint",
                "Purpose_Minor_Aurora.completionHint",
                "Purpose_Minor_Fishing.completionHint",
            };

            foreach (string languageDirectory in Directory.GetDirectories(
                Path.Combine(RepositoryRoot, "Languages")))
            {
                if (Path.GetFileName(languageDirectory) == "English") continue;
                string path = Path.Combine(languageDirectory, "DefInjected",
                    "PurposeOfTheRim.ObjectiveDef", "ObjectiveDefs.xml");
                var translatedFields = XDocument.Load(path).Root.Elements()
                    .Select(element => element.Name.LocalName).ToHashSet();
                foreach (string fieldName in fieldNames)
                    Assert.Contains(fieldName, translatedFields);
            }
        }

        [Fact]
        public void EveryLanguageContainsTheObjectiveGuidanceKeys()
        {
            string[] requiredKeys =
            {
                "Purpose_ActiveGoals", "Purpose_CompletedHistory", "Purpose_Condition",
                "Purpose_Tier_Arc", "Purpose_Tier_Medium", "Purpose_Tier_Small",
                "Purpose_Requirement_Age", "Purpose_Requirement_AnimalBonds",
                "Purpose_Requirement_Apparel", "Purpose_Requirement_Bedroom",
                "Purpose_Requirement_Bionics", "Purpose_Requirement_Certainty",
                "Purpose_Requirement_Children", "Purpose_Requirement_Driving",
                "Purpose_Requirement_Expertise", "Purpose_Requirement_Friends",
                "Purpose_Requirement_Hediff", "Purpose_Requirement_IdeoLeader",
                "Purpose_Requirement_JobHours", "Purpose_Requirement_Kills",
                "Purpose_Requirement_NewKills",
                "Purpose_Requirement_LovePartner", "Purpose_Requirement_Mechlink",
                "Purpose_Requirement_Mechs", "Purpose_Requirement_Psycast",
                "Purpose_Requirement_Psylink", "Purpose_Requirement_RaiseChild",
                "Purpose_Requirement_Record", "Purpose_Requirement_RecordTotal",
                "Purpose_Requirement_Role",
                "Purpose_Requirement_Skill", "Purpose_Requirement_Thought",
                "Purpose_Requirement_Title", "Purpose_Requirement_Wealth",
                "Purpose_Requirement_Xenogenes",
            };

            foreach (string languageDirectory in Directory.GetDirectories(
                Path.Combine(RepositoryRoot, "Languages")))
            {
                var keys = XDocument.Load(Path.Combine(languageDirectory, "Keyed", "Keys.xml"))
                    .Root.Elements().Select(element => element.Name.LocalName).ToHashSet();
                foreach (string requiredKey in requiredKeys)
                    Assert.Contains(requiredKey, keys);
            }
        }

        [Fact]
        public void BrokenObjectiveContractsAreReplacedWithReachableOnes()
        {
            var objectives = LoadDefs("ObjectiveDefs.xml").Elements().ToList();

            XElement consul = Objective(objectives, "Purpose_Arc_Consul");
            Assert.Equal("600", (string)consul.Element("targetCount"));

            XElement vacskin = Objective(objectives, "Purpose_Minor_Vacskin");
            Assert.Equal("Ludeon.RimWorld.Odyssey&Ludeon.RimWorld.Royalty",
                (string)vacskin.Element("requiredMod"));

            XElement cannibal = Objective(objectives, "Purpose_Arc_Cannibal");
            Assert.Equal("PurposeOfTheRim.ObjectiveWorker_Cannibal",
                (string)cannibal.Element("workerClass"));

            XElement trueLove = Objective(objectives, "Purpose_Minor_TrueLove");
            Assert.Contains("Asexual",
                trueLove.Element("excludeTraits").Elements("li").Select(element => (string)element));
        }

        [Fact]
        public void ObjectiveWorkersExposeAssignmentAndUnspawnedSamplingContracts()
        {
            MethodInfo canAssign = typeof(ObjectiveWorker).GetMethod(
                "CanAssign", BindingFlags.Public | BindingFlags.Instance);
            PropertyInfo canSampleUnspawned = typeof(ObjectiveWorker).GetProperty(
                "CanSampleUnspawned", BindingFlags.Public | BindingFlags.Instance);

            Assert.NotNull(canAssign);
            Assert.NotNull(canSampleUnspawned);
            Assert.False((bool)canSampleUnspawned.GetValue(new TestObjectiveWorker()));
            Assert.True((bool)canSampleUnspawned.GetValue(new ObjectiveWorker_TimeDriving()));
        }

        [Fact]
        public void OptionalSensorWorkersFailClosedWhenTheirSignalCannotResolve()
        {
            ObjectiveWorker[] workers =
            {
                new ObjectiveWorker_Record(),
                new ObjectiveWorker_TimeInJob(),
                new ObjectiveWorker_TimeDriving(),
                new ObjectiveWorker_HasHediff(),
                new ObjectiveWorker_HasThought(),
                new ObjectiveWorker_Expertise(),
                new ObjectiveWorker_PsycastLevel(),
                new ObjectiveWorker_WornApparelType(),
                new ObjectiveWorker_Cannibal(),
            };

            foreach (ObjectiveWorker worker in workers)
            {
                worker.def = new ObjectiveDef();
                Assert.False(worker.CanAssign(null), worker.GetType().Name);
            }
        }

        [Theory]
        [InlineData(false, false, false, false)]
        [InlineData(false, true, true, true)]
        [InlineData(true, false, false, true)]
        [InlineData(true, true, false, true)]
        public void CannibalConsumptionSignalLatchesAfterTheKillThreshold(
            bool alreadyLatched, bool thresholdReached, bool ateHumanMeat, bool expected)
        {
            MethodInfo method = typeof(ObjectiveWorker_Cannibal).GetMethod(
                "ShouldLatchConsumption", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(method);

            bool actual = (bool)method.Invoke(null,
                new object[] { alreadyLatched, thresholdReached, ateHumanMeat });

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(Verse.DevelopmentalStage.Newborn, false)]
        [InlineData(Verse.DevelopmentalStage.Baby, false)]
        [InlineData(Verse.DevelopmentalStage.Child, false)]
        [InlineData(Verse.DevelopmentalStage.Adult, true)]
        public void RaiseChildOnlyAcceptsTheGamesAdultDevelopmentalStage(
            Verse.DevelopmentalStage stage, bool expected)
        {
            MethodInfo method = typeof(ObjectiveWorker_RaiseChild).GetMethod(
                "IsAdultStage", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(method);

            bool actual = (bool)method.Invoke(null, new object[] { stage });

            Assert.Equal(expected, actual);

            string source = LoadSource("Workers", "Objectives", "ObjectiveWorker_RaiseChild.cs");
            Assert.Contains("IsAdultStage(c.DevelopmentalStage)", source);
            Assert.DoesNotContain("AgeBiologicalYears", source);
        }

        [Fact]
        public void ModRequirementExpressionsSupportRequiredAllTerms()
        {
            MethodInfo evaluate = typeof(PurposeGenerator).GetMethod(
                "EvaluateModRequirement", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(evaluate);

            Func<string, bool> onlyOdyssey = id => id == "Odyssey";
            Func<string, bool> both = id => id == "Odyssey" || id == "Royalty";

            Assert.False((bool)evaluate.Invoke(null,
                new object[] { "Odyssey&Royalty", onlyOdyssey }));
            Assert.True((bool)evaluate.Invoke(null,
                new object[] { "Odyssey&Royalty", both }));
            Assert.True((bool)evaluate.Invoke(null,
                new object[] { "Odyssey,VCEF", onlyOdyssey }));
        }

        [Fact]
        public void RuntimeWorkersUseTheCorrectRelationshipAndThoughtSignals()
        {
            string bond = LoadSource("Workers", "Objectives", "ObjectiveWorker_BondCount.cs");
            string animalBond = LoadSource("Workers", "Objectives", "ObjectiveWorker_AnimalBond.cs");
            string love = LoadSource("Workers", "Objectives", "ObjectiveWorker_LovePartner.cs");
            string thought = LoadSource("Workers", "Objectives", "ObjectiveWorker_HasThought.cs");
            string engine = LoadSource("Core", "PurposeEngine.cs");

            Assert.Contains("other.relations.OpinionOf(pawn)", bond);
            Assert.Contains("!r.otherPawn.Dead", animalBond);
            Assert.Contains("HasAnyLovePartner(pawn, allowDead: false)", love);
            Assert.Contains("Thought.Worker?.CurrentState(pawn).Active", thought);
            Assert.Contains("CanSampleUnspawned", engine);
        }

        [Fact]
        public void ExistingSavesRepairInvalidActiveObjectivesDuringMigration()
        {
            string generator = LoadSource("Core", "PurposeGenerator.cs");
            string engine = LoadSource("Core", "PurposeEngine.cs");

            Assert.Contains("RepairInvalidActiveObjectives", generator);
            Assert.Contains("TryReplaceDriveAndArc", generator);
            Assert.Contains("PurposeGenerator.RepairInvalidActiveObjectives", engine);
            Assert.Contains("ObjectiveTier.Arc", generator);
        }

        [Theory]
        [InlineData("TraitDefs_Signature.xml")]
        [InlineData("TraitDefs_Scars.xml")]
        public void EarnedTraitsNeverSpawnAtPawnGeneration(string fileName)
        {
            // PawnGenerator only reads TraitDef.commonality; a commonality inside degreeDatas is ignored.
            var traits = LoadDefs(fileName).Elements("TraitDef").ToList();
            Assert.NotEmpty(traits);
            foreach (XElement trait in traits)
                Assert.Equal("0", (string)trait.Element("commonality"));
        }

        private static XElement LoadDefs(string fileName)
            => XDocument.Load(Path.Combine(RepositoryRoot, "Defs", fileName)).Root;

        private static XElement Objective(IEnumerable<XElement> objectives, string defName)
            => objectives.Single(element => (string)element.Element("defName") == defName);

        private static string LoadSource(params string[] parts)
            => File.ReadAllText(parts.Aggregate(
                Path.Combine(RepositoryRoot, "Source"), Path.Combine));

        private static int CountList(XElement drive, string listName)
            => drive.Element(listName)?.Elements("li").Count() ?? 0;

        private static ObjectiveState State(ObjectiveTier tier, bool completed)
            => new ObjectiveState
            {
                def = new ObjectiveDef { tier = tier },
                completed = completed,
            };

        private static MethodInfo PolicyMethod(string name)
        {
            Type policyType = typeof(ObjectiveDef).Assembly.GetType("PurposeOfTheRim.ObjectiveLifecyclePolicy");
            Assert.NotNull(policyType);
            MethodInfo method = policyType.GetMethod(name, BindingFlags.Public | BindingFlags.Static);
            Assert.NotNull(method);
            return method;
        }

        private static float Constant(Type type, string name)
        {
            FieldInfo field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(field);
            return (float)field.GetRawConstantValue();
        }

        private sealed class TestObjectiveWorker : ObjectiveWorker
        {
            public override bool IsComplete(Verse.Pawn pawn, ObjectiveState state) => false;
        }
    }
}
