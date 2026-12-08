using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Immersive.Framework.Authoring;
using Immersive.Framework.Editor.Validation;
using Immersive.Framework.RouteLifecycle;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Immersive.Framework.RouteLifecycle.Tests
{
    public sealed class RouteContentContributionCompositionTests
    {
        private const string TestFolder = "Assets/__RouteContentContributionCompositionTests";

        private readonly List<Object> _objects = new();
        private readonly List<Scene> _scenes = new();
        private readonly List<string> _scenePaths = new();
        private bool _createdFolder;

        [SetUp]
        public void SetUp()
        {
            if (!AssetDatabase.IsValidFolder(TestFolder))
            {
                AssetDatabase.CreateFolder("Assets", "__RouteContentContributionCompositionTests");
                _createdFolder = true;
            }

            Scene activeScene = SceneManager.GetActiveScene();
            if (!activeScene.IsValid() ||
                !activeScene.isLoaded ||
                string.IsNullOrWhiteSpace(activeScene.path))
            {
                Scene testHostScene = EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);
                _scenes.Add(testHostScene);

                string testHostScenePath = AssetDatabase.GenerateUniqueAssetPath(
                    $"{TestFolder}/TestHost.unity");
                Assert.That(
                    EditorSceneManager.SaveScene(testHostScene, testHostScenePath),
                    Is.True,
                    "Could not save the host scene required for additive test scenes.");
                _scenePaths.Add(testHostScenePath);
            }
        }

        [Test]
        public void AttachedContribution_UsesTheFrameworkOwnedInspectorTitle()
        {
            var owner = new GameObject("Route content binding title probe");
            _objects.Add(owner);
            RouteContentContribution contribution = owner.AddComponent<RouteContentContribution>();

            Assert.That(
                ObjectNames.GetInspectorTitle(contribution),
                Is.EqualTo("Immersive Framework Route Lifecycle Binding"));
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = _objects.Count - 1; i >= 0; i--)
            {
                if (_objects[i] != null)
                {
                    Object.DestroyImmediate(_objects[i]);
                }
            }

            _objects.Clear();

            for (int i = _scenes.Count - 1; i >= 0; i--)
            {
                Scene scene = _scenes[i];
                if (scene.IsValid() && scene.isLoaded)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }

            _scenes.Clear();

            for (int i = _scenePaths.Count - 1; i >= 0; i--)
            {
                AssetDatabase.DeleteAsset(_scenePaths[i]);
            }

            _scenePaths.Clear();

            if (_createdFolder)
            {
                AssetDatabase.DeleteAsset(TestFolder);
                _createdFolder = false;
            }

            AssetDatabase.Refresh();
        }

        [Test]
        public void AuthoringValidator_AcceptsContributionInExecutionReadyAdditionalRouteScene()
        {
            Scene additionalScene = CreateLoadedScene("route-additional");
            RouteAsset route = CreateRoute(additionalScene.path, "route-content.additional");
            RouteContentContribution contribution = CreateContribution(additionalScene, route, "mission.runtime");

            FrameworkAuthoringValidationReport report =
                FrameworkAuthoringValidator.ValidateRouteContentContribution(contribution);

            Assert.That(report.Issues.Any(issue => issue.Severity == FrameworkAuthoringValidationSeverity.Warning), Is.False,
                Describe(report));
        }

        [Test]
        public void AuthoringValidator_RejectsContributionInLoadedSceneOutsideRouteComposition()
        {
            Scene unrelatedScene = CreateLoadedScene("unrelated-loaded");
            RouteAsset route = CreateRoute("Assets/RouteContentComposition/DeclaredAdditional.unity", "route-content.unrelated");
            RouteContentContribution contribution = CreateContribution(unrelatedScene, route, "mission.runtime");

            FrameworkAuthoringValidationReport report =
                FrameworkAuthoringValidator.ValidateRouteContentContribution(contribution);

            Assert.That(
                report.Issues.Any(issue =>
                    issue.Severity == FrameworkAuthoringValidationSeverity.Warning &&
                    issue.Message.Contains("not part of the Route composition")),
                Is.True,
                Describe(report));
        }

        [Test]
        public void RouteContentRuntime_UsesAdditionalCompositionSceneAndFiltersUnlinkedSceneAndOtherRoute()
        {
            Scene additionalScene = CreateLoadedScene("route-owned-additional");
            Scene unrelatedScene = CreateLoadedScene("unrelated-loaded");
            RouteAsset route = CreateRoute(additionalScene.path, "route-content.runtime");
            RouteAsset otherRoute = CreateRoute("Assets/RouteContentComposition/Other.unity", "route-content.other");
            var routeCalls = new List<string>();
            var otherRouteCalls = new List<string>();
            var unrelatedCalls = new List<string>();

            GameObject additionalRoot = CreateContributionRoot(
                additionalScene,
                route,
                "route-owned-additional-content",
                "additional.content",
                routeCalls);
            GameObject otherRouteRoot = CreateContributionRoot(
                additionalScene,
                otherRoute,
                "wrong-route-content",
                "wrong.route.content",
                otherRouteCalls);
            GameObject unrelatedRoot = CreateContributionRoot(
                unrelatedScene,
                route,
                "unrelated-route-content",
                "unlinked.content",
                unrelatedCalls);

            RouteContentDiscoveryScope scope = CreateAdditionalSceneScope(
                route,
                additionalRoot,
                otherRouteRoot,
                unrelatedRoot);

            RouteContentLifecycleDispatchResult result = new RouteContentRuntime()
                .EnterRouteContent(scope, null, "test", "route-entry");

            Assert.That(result.BindingCount, Is.EqualTo(1));
            CollectionAssert.AreEqual(new[] { "Entered" }, routeCalls);
            Assert.That(otherRouteCalls, Is.Empty, "The contribution must reference the exact Route asset in the composition scope.");
            Assert.That(unrelatedCalls, Is.Empty, "A loaded scene without a Route composition result must stay undiscovered.");
        }

        private RouteAsset CreateRoute(string additionalScenePath, string routeId)
        {
            var route = ScriptableObject.CreateInstance<RouteAsset>();
            route.name = "Route";
            SetPrivateField(route, "routeId", routeId);
            SetPrivateField(route, "primaryScenePath", "Assets/RouteContentComposition/Primary.unity");

            var profile = ScriptableObject.CreateInstance<RouteContentProfileAsset>();
            profile.name = "Route Content Profile";
            var entry = new RouteContentSceneEntry();
            SetPrivateField(entry, "contentId", "additional.content");
            SetPrivateField(entry, "scenePath", additionalScenePath);
            SetPrivateField(profile, "additionalScenes", new[] { entry });
            SetPrivateField(route, "routeContentProfile", profile);

            _objects.Add(route);
            _objects.Add(profile);
            return route;
        }

        private RouteContentContribution CreateContribution(Scene scene, RouteAsset route, string localContentId)
        {
            GameObject root = CreateContributionRoot(
                scene,
                route,
                "route-content-contribution",
                localContentId,
                new List<string>());
            return root.GetComponent<RouteContentContribution>();
        }

        private GameObject CreateContributionRoot(
            Scene scene,
            RouteAsset route,
            string objectName,
            string localContentId,
            List<string> callbacks)
        {
            var root = new GameObject(objectName);
            SceneManager.MoveGameObjectToScene(root, scene);
            _objects.Add(root);

            RouteContentContribution contribution = root.AddComponent<RouteContentContribution>();
            SetPrivateField(contribution, "route", route);
            SetPrivateField(contribution, "localContentId", localContentId);

            var receiver = root.AddComponent<RecordingRouteContentReceiver>();
            receiver.Callbacks = callbacks;
            return root;
        }

        private static RouteContentDiscoveryScope CreateAdditionalSceneScope(
            RouteAsset route,
            params GameObject[] candidateRoots)
        {
            RouteSceneCompositionPlan plan = RouteSceneCompositionPlan.FromRoute(
                route,
                "test",
                "additional-scene-callbacks");
            RouteSceneCompositionResultEntry resultEntry = RouteSceneCompositionResultEntry.LoadedEntry(
                plan.AdditionalScenes[0],
                true,
                false,
                "test additional scene");
            RouteSceneCompositionResult result = RouteSceneCompositionResult.ExecutedResult(
                plan,
                new[] { resultEntry },
                default,
                "test",
                "additional-scene-callbacks");

            return RouteContentDiscoveryScope.FromCompositionResult(result, candidateRoots);
        }

        private Scene CreateLoadedScene(string name)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            _scenes.Add(scene);

            string path = $"{TestFolder}/{name}.unity";
            Assert.That(EditorSceneManager.SaveScene(scene, path), Is.True, $"Could not save test scene '{path}'.");
            _scenePaths.Add(path);
            return scene;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }

        private static string Describe(FrameworkAuthoringValidationReport report)
        {
            return string.Join("\n", report.Issues.Select(issue => $"{issue.Severity}: {issue.Message}"));
        }

        public sealed class RecordingRouteContentReceiver : MonoBehaviour, IRouteContentLifecycleReceiver
        {
            public List<string> Callbacks { get; set; }

            public void OnRouteContentEntered(RouteContentLifecycleContext context) => Callbacks.Add("Entered");

            public void OnRouteContentExited(RouteContentLifecycleContext context) => Callbacks.Add("Exited");
        }
    }
}
