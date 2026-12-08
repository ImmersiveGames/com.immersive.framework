using System;
using Immersive.Framework.ActivityFlow;
using Immersive.Framework.Authoring;
using Immersive.Framework.ContentFlow;
using Immersive.Framework.SceneLifecycle;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Immersive.Framework.RouteLifecycle.Tests
{
    public sealed class ActivityContentSceneActivationTests
    {
        private Scene _scene;
        private GameObject _root;
        private ActivityContentActivationCallbackProbe _callbackProbe;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            _root = new GameObject("staged-activity-root");
            SceneManager.MoveGameObjectToScene(_root, _scene);
            _root.AddComponent<ActivityContentActivationRoot>();
            _root.SetActive(false);
            _callbackProbe = _root.AddComponent<ActivityContentActivationCallbackProbe>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_scene.IsValid() && EditorSceneManager.IsPreviewScene(_scene))
            {
                EditorSceneManager.ClosePreviewScene(_scene);
            }
            else if (_scene.IsValid() && _scene.isLoaded)
            {
                EditorSceneManager.CloseScene(_scene, true);
            }
        }

        [Test]
        public void StagedScene_DefersFrameworkAndUnityContentUntilActivation()
        {
            var participant = new SceneParticipant(_root, rejectAvailability: false);
            var sceneLifecycle = new SceneLifecycleRuntime(participant);

            Assert.That(participant.AvailableCount, Is.Zero);
            Assert.That(_root.activeSelf, Is.False);
            Assert.That(_callbackProbe.AwakeCount, Is.Zero);
            Assert.That(_callbackProbe.OnEnableCount, Is.Zero);
            Assert.That(
                sceneLifecycle.ValidateStagedActivityScene(_scene, out string validationIssue),
                Is.True,
                validationIssue);
            Assert.That(sceneLifecycle.IsSceneAvailable(_scene), Is.False);

            SceneCompositionResult result =
                sceneLifecycle.ActivateStagedActivityScene(_scene);

            Assert.That(result.Succeeded, Is.True, result.Diagnostic);
            Assert.That(participant.AvailableCount, Is.EqualTo(1));
            Assert.That(participant.RootWasInactiveWhenAvailable, Is.True);
            Assert.That(_root.activeSelf, Is.True);
            Assert.That(_callbackProbe.AwakeCount, Is.EqualTo(1));
            Assert.That(_callbackProbe.OnEnableCount, Is.EqualTo(1));
            Assert.That(sceneLifecycle.IsSceneAvailable(_scene), Is.True);
        }

        [Test]
        public void StagedScene_WhenFrameworkAvailabilityRejects_RemainsInactiveAndUnavailable()
        {
            var participant = new SceneParticipant(_root, rejectAvailability: true);
            var sceneLifecycle = new SceneLifecycleRuntime(participant);

            SceneCompositionResult result =
                sceneLifecycle.ActivateStagedActivityScene(_scene);

            Assert.That(result.Succeeded, Is.False);
            Assert.That(participant.AvailableCount, Is.EqualTo(1));
            Assert.That(participant.ReleaseCount, Is.Zero);
            Assert.That(_root.activeSelf, Is.False);
            Assert.That(_callbackProbe.AwakeCount, Is.Zero);
            Assert.That(_callbackProbe.OnEnableCount, Is.Zero);
            Assert.That(sceneLifecycle.IsSceneAvailable(_scene), Is.False);
        }

        [Test]
        public void PreCommitOcclusion_IsRequiredOnlyForNewImmediateLoads()
        {
            ActivityOperationPlanSceneEntry immediateLoad = CreatePlanEntry(
                ActivityOperationSceneAction.Load,
                isAlreadyLoaded: false,
                activationPolicy: ActivityContentSceneActivationPolicy.ActivateOnLoad);
            ActivityOperationPlanSceneEntry stagedLoad = CreatePlanEntry(
                ActivityOperationSceneAction.Load,
                isAlreadyLoaded: false,
                activationPolicy: ActivityContentSceneActivationPolicy.ActivateAfterActivityCommit);
            ActivityOperationPlanSceneEntry alreadyLoaded = CreatePlanEntry(
                ActivityOperationSceneAction.Load,
                isAlreadyLoaded: true,
                activationPolicy: ActivityContentSceneActivationPolicy.ActivateOnLoad);
            ActivityOperationPlanSceneEntry release = CreatePlanEntry(
                ActivityOperationSceneAction.Release,
                isAlreadyLoaded: false,
                activationPolicy: ActivityContentSceneActivationPolicy.ActivateOnLoad);

            ActivityAsset activity = ScriptableObject.CreateInstance<ActivityAsset>();
            try
            {
                ActivityOperationPlan immediatePlan = CreateOperationPlan(
                    ActivityOperationKind.Start,
                    null,
                    activity,
                    immediateLoad);
                ActivityOperationPlan stagedPlan = CreateOperationPlan(
                    ActivityOperationKind.Start,
                    null,
                    activity,
                    stagedLoad);
                ActivityOperationPlan alreadyLoadedPlan = CreateOperationPlan(
                    ActivityOperationKind.Start,
                    null,
                    activity,
                    alreadyLoaded);
                ActivityOperationPlan releasePlan = CreateOperationPlan(
                    ActivityOperationKind.RouteExitCleanup,
                    activity,
                    null,
                    release);

                Assert.That(immediatePlan.HasUnstagedPreCommitSceneLoads, Is.True);
                Assert.That(stagedPlan.HasUnstagedPreCommitSceneLoads, Is.False);
                Assert.That(alreadyLoadedPlan.HasUnstagedPreCommitSceneLoads, Is.False);
                Assert.That(releasePlan.HasUnstagedPreCommitSceneLoads, Is.False);
                Assert.That(
                    ActivityOperationResult.FromPlan(immediatePlan)
                        .HasUnstagedPreCommitSceneLoads,
                    Is.True);
                Assert.That(
                    ActivityOperationResult.FromPlan(stagedPlan)
                        .HasUnstagedPreCommitSceneLoads,
                    Is.False);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(activity);
            }
        }

        private static ActivityOperationPlan CreateOperationPlan(
            ActivityOperationKind operationKind,
            ActivityAsset previousActivity,
            ActivityAsset targetActivity,
            ActivityOperationPlanSceneEntry scene)
        {
            return new ActivityOperationPlan(
                operationKind,
                previousActivity,
                targetActivity,
                ActivityVisualTransitionMode.Seamless,
                new[] { scene },
                Array.Empty<ActivityOperationIssue>(),
                "test",
                "activation-staging-test");
        }

        private static ActivityOperationPlanSceneEntry CreatePlanEntry(
            ActivityOperationSceneAction action,
            bool isAlreadyLoaded,
            ActivityContentSceneActivationPolicy activationPolicy)
        {
            FrameworkContentIdentity identity = FrameworkContentIdentity.FromOwnerValue(
                FrameworkContentScope.Activity,
                FrameworkContentKind.Scene,
                "activation-test-owner",
                "activation-test");
            return new ActivityOperationPlanSceneEntry(
                identity,
                "activation-test",
                "activation-test-scene",
                "Assets/activation-test-scene.unity",
                FrameworkContentRequiredness.Required,
                ActivityContentSceneLoadMode.Additive,
                ActivityContentReleasePolicy.ReleaseOnActivityChange,
                action,
                0,
                isAlreadyLoaded,
                activationPolicy);
        }

        private sealed class SceneParticipant : ISceneLifecycleParticipant
        {
            private readonly GameObject _root;
            private readonly bool _rejectAvailability;

            internal SceneParticipant(GameObject root, bool rejectAvailability)
            {
                _root = root;
                _rejectAvailability = rejectAvailability;
            }

            internal int AvailableCount { get; private set; }
            internal int ReleaseCount { get; private set; }
            internal bool RootWasInactiveWhenAvailable { get; private set; }

            public SceneCompositionResult OnSceneAvailable(
                SceneCompositionScope scope,
                System.Collections.Generic.IReadOnlyList<GameObject> roots)
            {
                AvailableCount++;
                RootWasInactiveWhenAvailable = !_root.activeSelf;
                return _rejectAvailability
                    ? SceneCompositionResult.Rejected(
                        scope,
                        SceneCompositionOperation.Available,
                        "test rejection")
                    : SceneCompositionResult.Completed(
                        scope,
                        SceneCompositionOperation.Available,
                        "test available");
            }

            public SceneCompositionResult OnSceneReleasing(
                SceneCompositionScope scope,
                System.Collections.Generic.IReadOnlyList<GameObject> roots,
                string reason)
            {
                ReleaseCount++;
                return SceneCompositionResult.Completed(
                    scope,
                    SceneCompositionOperation.Releasing,
                    "test released");
            }
        }
    }

    [ExecuteAlways]
    internal sealed class ActivityContentActivationCallbackProbe : MonoBehaviour
    {
        internal int AwakeCount { get; private set; }
        internal int OnEnableCount { get; private set; }

        private void Awake()
        {
            AwakeCount++;
        }

        private void OnEnable()
        {
            OnEnableCount++;
        }
    }
}
