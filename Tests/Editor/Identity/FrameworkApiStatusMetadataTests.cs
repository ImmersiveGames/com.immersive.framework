using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Immersive.Framework.Actors;
using Immersive.Framework.ApiStatus;
using Immersive.Framework.Authoring;
using Immersive.Framework.ActivityFlow;
using Immersive.Framework.ContentFlow;
using Immersive.Framework.Identity;
using Immersive.Framework.LocalContribution;
using Immersive.Framework.Loading;
using Immersive.Framework.ObjectEntry;
using Immersive.Framework.Performance;
using Immersive.Framework.PlayerSlots;
using Immersive.Framework.RouteLifecycle;
using NUnit.Framework;
using UnityEditor.PackageManager;

namespace Immersive.Framework.Identity.Tests
{
    public sealed class FrameworkApiStatusMetadataTests
    {
        [Test]
        public void FrameworkApiStatus_ContainsExactlyTheGovernedCategoriesAndValues()
        {
            CollectionAssert.AreEqual(
                new[]
                {
                    "Stable",
                    "Experimental",
                    "Internal",
                    "Deferred",
                    "DevelopmentTooling",
                    "Removed"
                },
                Enum.GetNames(typeof(FrameworkApiStatus)));
            CollectionAssert.AreEqual(
                new[]
                {
                    FrameworkApiStatus.Stable,
                    FrameworkApiStatus.Experimental,
                    FrameworkApiStatus.Internal,
                    FrameworkApiStatus.Deferred,
                    FrameworkApiStatus.DevelopmentTooling,
                    FrameworkApiStatus.Removed
                },
                (FrameworkApiStatus[])Enum.GetValues(typeof(FrameworkApiStatus)));
            CollectionAssert.AreEqual(
                new[] { 0, 1, 2, 3, 4, 5 },
                Array.ConvertAll(
                    (FrameworkApiStatus[])Enum.GetValues(typeof(FrameworkApiStatus)),
                    status => (int)status));
        }

        [Test]
        public void FrameworkApiStatusAttribute_HasStableNonInheritedSingleUseTypeMetadata()
        {
            AttributeUsageAttribute usage = typeof(FrameworkApiStatusAttribute)
                .GetCustomAttribute<AttributeUsageAttribute>();

            Assert.That(usage, Is.Not.Null);
            Assert.That(
                usage.ValidOn,
                Is.EqualTo(
                    AttributeTargets.Class |
                    AttributeTargets.Struct |
                    AttributeTargets.Interface |
                    AttributeTargets.Enum |
                    AttributeTargets.Delegate));
            Assert.That(usage.AllowMultiple, Is.False);
            Assert.That(usage.Inherited, Is.False);
            AssertStable(typeof(FrameworkApiStatusAttribute));
        }

        [Test]
        public void FrameworkApiStatusAttribute_StoresReadonlyNormalizedMetadata()
        {
            var metadata = new FrameworkApiStatusAttribute(
                FrameworkApiStatus.Experimental,
                "  controlled development surface  ");

            Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Experimental));
            Assert.That(metadata.Note, Is.EqualTo("controlled development surface"));
            Assert.That(typeof(FrameworkApiStatusAttribute).GetProperty(nameof(metadata.Status)).SetMethod, Is.Null);
            Assert.That(typeof(FrameworkApiStatusAttribute).GetProperty(nameof(metadata.Note)).SetMethod, Is.Null);
        }

        [Test]
        public void IdentityAndMaturityGovernanceContracts_AreStableAndListedInPublicApi()
        {
            Type[] stableContracts =
            {
                typeof(IFrameworkIdentity),
                typeof(FrameworkIdentityDomain),
                typeof(FrameworkIdentityKey),
                typeof(FrameworkIdentityValue),
                typeof(RouteId),
                typeof(ActivityId),
                typeof(PlayerSlotId),
                typeof(FrameworkApiStatus),
                typeof(FrameworkApiStatusAttribute)
            };

            foreach (Type contract in stableContracts)
            {
                AssertStable(contract);
            }

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            string governance = File.ReadAllText(Path.Combine(
                packageRoot,
                "Documentation~",
                "Architecture",
                "Governance",
                "IF-GOV-001-API-MATURITY-AND-VALIDATION-GOVERNANCE.md"));

            string identityRow = publicApi
                .Replace("\r", string.Empty)
                .Split('\n')
                .Single(line => line.Contains("`IFrameworkIdentity`"));
            StringAssert.Contains("Stable", identityRow);
            foreach (Type contract in stableContracts.Take(7))
            {
                StringAssert.Contains("`" + contract.Name + "`", identityRow);
            }

            string[] governedNames =
            {
                "Stable",
                "Experimental",
                "Internal",
                "Deferred",
                "DevelopmentTooling",
                "Removed"
            };
            foreach (string name in governedNames)
            {
                StringAssert.Contains("| `" + name + "` |", governance);
            }
        }

        [Test]
        public void StableLifecycleDependencyContracts_MatchPublicApiAndKeepBridgesExperimental()
        {
            Type[] stableContracts =
            {
                typeof(RouteActivityTransitionObserverBinding),
                typeof(RouteActivityTransitionContext),
                typeof(IRouteActivityTransitionObserver),
                typeof(ActivityContentContribution),
                typeof(ActivityContentBehaviour),
                typeof(ActivityContentLifecycleContext),
                typeof(ActivityContentLifecyclePhase),
                typeof(IActivityContentLifecycleReceiver),
                typeof(RouteContentContribution),
                typeof(RouteContentBehaviour),
                typeof(RouteContentLifecycleContext),
                typeof(RouteContentLifecyclePhase),
                typeof(IRouteContentLifecycleReceiver),
                typeof(LocalContentId),
                typeof(LocalContentScopeKind),
                typeof(FrameworkContentRequiredness)
            };

            Type[] experimentalBoundaries =
            {
                typeof(ActivityContentLifecycleEvents),
                typeof(RouteContentLifecycleEvents),
                typeof(LocalContentIdentity)
            };

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            string[] apiRows = publicApi.Replace("\r", string.Empty).Split('\n');
            AssertApiStatuses(stableContracts, FrameworkApiStatus.Stable, apiRows);
            AssertApiStatuses(experimentalBoundaries, FrameworkApiStatus.Experimental, apiRows);
        }

        [Test]
        public void ActivityVisibilityContracts_AreStableAndListedInPublicApi()
        {
            Type[] contracts =
            {
                typeof(ActivityVisibilityRule),
                typeof(ActivityVisibilityEvaluation),
                typeof(ActivityVisibilityMatchMode),
                typeof(ActivityVisibilityNoActivePolicy)
            };

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            string[] apiRows = publicApi.Replace("\r", string.Empty).Split('\n');
            AssertApiStatuses(contracts, FrameworkApiStatus.Stable, apiRows);
        }

        [Test]
        public void LoadingProgressContract_IsStableAndListedInPublicApi()
        {
            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            string[] apiRows = publicApi.Replace("\r", string.Empty).Split('\n');
            AssertApiStatuses(new[] { typeof(LoadingProgress) }, FrameworkApiStatus.Stable, apiRows);
        }

        private static void AssertApiStatuses(Type[] contracts, FrameworkApiStatus expectedStatus, string[] apiRows)
        {
            foreach (Type contract in contracts)
            {
                FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
                Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
                Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
                Assert.That(metadata.Status, Is.EqualTo(expectedStatus), contract.FullName);

                string apiEntry = apiRows.Single(line =>
                {
                    string[] columns = line.Split('|');
                    return columns.Length > 2 && columns[1].Contains("`" + contract.Name + "`");
                });
                StringAssert.Contains(expectedStatus.ToString(), apiEntry, contract.Name);
            }
        }

        [Test]
        public void FrameworkApiStatusInventory_RejectsUndefinedStatusValues()
        {
            var invalidDeclarations = new List<string>();
            int scannedAssemblyCount = 0;
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                string assemblyName = assembly.GetName().Name;
                if (string.IsNullOrEmpty(assemblyName) ||
                    !assemblyName.StartsWith("Immersive.Framework.", StringComparison.Ordinal) ||
                    assemblyName.Contains(".Tests", StringComparison.Ordinal))
                {
                    continue;
                }

                scannedAssemblyCount++;

                foreach (Type type in assembly.GetTypes())
                {
                    CustomAttributeData metadata = type.CustomAttributes.FirstOrDefault(attribute =>
                        attribute.AttributeType == typeof(FrameworkApiStatusAttribute));
                    if (metadata == null || metadata.ConstructorArguments.Count == 0)
                    {
                        continue;
                    }

                    FrameworkApiStatus status = (FrameworkApiStatus)Enum.ToObject(
                        typeof(FrameworkApiStatus),
                        metadata.ConstructorArguments[0].Value);
                    if (!Enum.IsDefined(typeof(FrameworkApiStatus), status))
                    {
                        invalidDeclarations.Add(assemblyName + ":" + type.FullName + "=" + (int)status);
                    }
                }
            }

            Assert.That(scannedAssemblyCount, Is.GreaterThan(0), "No Framework production assembly was inventoried.");
            Assert.That(invalidDeclarations, Is.Empty, string.Join(Environment.NewLine, invalidDeclarations));
        }

        [Test]
        public void ActorGroupIdentityAndAuthoringContracts_AreExperimentalAndListedInPublicApi()
        {
            Type[] contracts =
            {
                typeof(GroupId),
                typeof(GroupProfile)
            };

            foreach (Type contract in contracts)
            {
                FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
                Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
                Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Experimental), contract.FullName);
                Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
            }

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            foreach (Type contract in contracts)
            {
                string apiEntry = publicApi
                    .Replace("\r", string.Empty)
                    .Split('\n')
                    .Single(line =>
                    {
                        string[] columns = line.Split('|');
                        return columns.Length > 2 && columns[1].Contains("`" + contract.Name + "`");
                    });
                StringAssert.Contains("Experimental", apiEntry, contract.Name);
            }
        }

        [Test]
        public void ActorOccurrenceQueryContracts_AreExperimentalAndListedInPublicApi()
        {
            Type[] contracts =
            {
                typeof(IActorOccurrenceQuery),
                typeof(ActorOccurrenceQueryBinding)
            };

            foreach (Type contract in contracts)
            {
                FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
                Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
                Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Experimental), contract.FullName);
                Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
            }

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            foreach (Type contract in contracts)
            {
                string apiEntry = publicApi
                    .Replace("\r", string.Empty)
                    .Split('\n')
                    .Single(line =>
                    {
                        string[] columns = line.Split('|');
                        return columns.Length > 2 && columns[1].Contains("`" + contract.Name + "`");
                    });
                StringAssert.Contains("Experimental", apiEntry, contract.Name);
            }
        }

        [Test]
        public void ActorOccurrenceRecognitionContracts_AreExperimentalAndListedInPublicApi()
        {
            Type[] contracts =
            {
                typeof(IActorOccurrenceRecognitionQuery),
                typeof(ActorOccurrenceRecognitionResult),
                typeof(ActorOccurrenceRecognitionStatus)
            };

            foreach (Type contract in contracts)
            {
                FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
                Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
                Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Experimental), contract.FullName);
                Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
            }

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            foreach (Type contract in contracts)
            {
                string apiEntry = publicApi
                    .Replace("\r", string.Empty)
                    .Split('\n')
                    .Single(line =>
                    {
                        string[] columns = line.Split('|');
                        return columns.Length > 2 && columns[1].Contains("`" + contract.Name + "`");
                    });
                StringAssert.Contains("Experimental", apiEntry, contract.Name);
            }
        }

        [Test]
        public void ObjectEntryOccurrenceQueryContracts_AreExperimentalAndListedInPublicApi()
        {
            Type[] contracts =
            {
                typeof(IObjectEntryOccurrenceQuery),
                typeof(ObjectEntryOccurrenceQueryBinding),
                typeof(ObjectEntryOccurrenceResolution),
                typeof(ObjectEntryOccurrenceResolutionStatus)
            };

            foreach (Type contract in contracts)
            {
                FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
                Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
                Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Experimental), contract.FullName);
                Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
            }

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            foreach (Type contract in contracts)
            {
                string apiEntry = publicApi
                    .Replace("\r", string.Empty)
                    .Split('\n')
                    .Single(line =>
                    {
                        string[] columns = line.Split('|');
                        return columns.Length > 2 && columns[1].Contains("`" + contract.Name + "`");
                    });
                StringAssert.Contains("Experimental", apiEntry, contract.Name);
            }
        }

        [Test]
        public void ObjectEntryRecognitionContracts_AreExperimentalAndListedInPublicApi()
        {
            Type[] contracts =
            {
                typeof(IObjectEntryRecognitionQuery),
                typeof(ObjectEntryRecognitionResult),
                typeof(ObjectEntryRecognitionStatus)
            };

            foreach (Type contract in contracts)
            {
                FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
                Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
                Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Experimental), contract.FullName);
                Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
            }

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            foreach (Type contract in contracts)
            {
                string apiEntry = publicApi
                    .Replace("\r", string.Empty)
                    .Split('\n')
                    .Single(line =>
                    {
                        string[] columns = line.Split('|');
                        return columns.Length > 2 && columns[1].Contains("`" + contract.Name + "`");
                    });
                StringAssert.Contains("Experimental", apiEntry, contract.Name);
            }
        }

        [Test]
        public void ObjectEntryCompositionMutationContracts_AreExperimentalAndListedInPublicApi()
        {
            Type[] contracts =
            {
                typeof(ObjectEntryCompositionPartDefinition),
                typeof(ObjectEntryCompositionOperationStatus),
                typeof(ObjectEntryCompositionOperationResult)
            };

            foreach (Type contract in contracts)
            {
                FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
                Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
                Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Experimental), contract.FullName);
                Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
            }

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));
            foreach (Type contract in contracts)
            {
                string apiEntry = publicApi
                    .Replace("\r", string.Empty)
                    .Split('\n')
                    .Single(line =>
                    {
                        string[] columns = line.Split('|');
                        return columns.Length > 2 && columns[1].Contains("`" + contract.Name + "`");
                    });
                StringAssert.Contains("Experimental", apiEntry, contract.Name);
            }
        }

        [Test]
        public void ProjectFrameRateAuthoringContracts_AreStableWhileDiagnosticsRemainExperimentalAndListedInPublicApi()
        {
            Type[] stableContracts =
            {
                typeof(ApplicationFrameRatePolicy),
                typeof(ApplicationFrameRateMode)
            };

            foreach (Type contract in stableContracts)
            {
                AssertStable(contract);
            }

            Type[] experimentalDiagnostics =
            {
                typeof(ApplicationFrameRateApplicationResult),
                typeof(ApplicationFrameRateApplicationStatus)
            };

            foreach (Type contract in experimentalDiagnostics)
            {
                FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
                Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
                Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Experimental), contract.FullName);
                Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
            }

            string packageRoot = PackageInfo.FindForAssembly(typeof(FrameworkIdentityKey).Assembly).resolvedPath;
            string publicApi = File.ReadAllText(Path.Combine(packageRoot, "Documentation~", "API", "Public-API.md"));

            foreach (Type contract in stableContracts)
            {
                string apiEntry = publicApi
                    .Replace("\r", string.Empty)
                    .Split('\n')
                    .Single(line =>
                    {
                        string[] columns = line.Split('|');
                        return columns.Length > 2 && columns[1].Contains(((char)96).ToString() + contract.Name + ((char)96));
                    });
                StringAssert.Contains("Stable", apiEntry, contract.Name);
            }

            foreach (Type contract in experimentalDiagnostics)
            {
                string apiEntry = publicApi
                    .Replace("\r", string.Empty)
                    .Split('\n')
                    .Single(line =>
                    {
                        string[] columns = line.Split('|');
                        return columns.Length > 2 && columns[1].Contains(((char)96).ToString() + contract.Name + ((char)96));
                    });
                StringAssert.Contains("Experimental", apiEntry, contract.Name);
            }
        }

        private static void AssertStable(Type contract)
        {
            FrameworkApiStatusAttribute metadata = contract.GetCustomAttribute<FrameworkApiStatusAttribute>(false);
            Assert.That(metadata, Is.Not.Null, contract.FullName + " is missing its maturity attribute.");
            Assert.That(metadata.Status, Is.EqualTo(FrameworkApiStatus.Stable), contract.FullName);
            Assert.That(metadata.Note, Is.Not.Empty, contract.FullName);
        }
    }
}
