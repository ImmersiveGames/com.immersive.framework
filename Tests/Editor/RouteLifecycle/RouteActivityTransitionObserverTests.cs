using InvalidOperationException = System.InvalidOperationException;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Immersive.Framework.ActivityFlow;
using Immersive.Framework.Authoring;
using Immersive.Framework.ContentFlow;
using Immersive.Framework.Identity;
using Immersive.Framework.RuntimeContent;
using Immersive.Framework.SceneLifecycle;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Immersive.Framework.RouteLifecycle.Tests
{
    public sealed class RouteActivityTransitionObserverTests
    {
        private readonly List<Object> _objects = new();

        [TearDown]
        public void TearDown()
        {
            for (int i = _objects.Count - 1; i >= 0; i--)
            {
                if (_objects[i] != null) Object.DestroyImmediate(_objects[i]);
            }
            _objects.Clear();
        }

        [Test]
        public void RouteContentRuntime_DispatchesStableContextInHierarchyOrderIncludingInactiveReceivers()
        {
            RouteAsset route = CreateRoute();
            RouteAsset previousRoute = CreateRoute();
            RouteAsset nextRoute = CreateRoute();
            GameObject root = CreateRouteRoot(route);
            var callbacks = new List<string>();

            RouteContentSequenceRecorder parent = root.AddComponent<RouteContentSequenceRecorder>();
            parent.ReceiverName = "parent";
            parent.Callbacks = callbacks;

            var childObject = new GameObject("inactive-route-content");
            childObject.transform.SetParent(root.transform);
            RouteContentSequenceRecorder child = childObject.AddComponent<RouteContentSequenceRecorder>();
            child.ReceiverName = "child";
            child.Callbacks = callbacks;
            childObject.SetActive(false);

            RouteContentDiscoveryScope scope = CreateScope(route, root);
            var runtime = new RouteContentRuntime();
            runtime.EnterRouteContent(scope, previousRoute, "route-test", "enter");

            CollectionAssert.AreEqual(
                new[] { "parent:Entered:True", "child:Entered:True" },
                callbacks);
            Assert.That(parent.HasRouteContentContext, Is.True);
            Assert.That(parent.IsRouteContentActive, Is.True);
            Assert.That(parent.LastRouteContentContext.Route, Is.SameAs(route));
            Assert.That(parent.LastRouteContentContext.PreviousRoute, Is.SameAs(previousRoute));
            Assert.That(parent.LastRouteContentContext.NextRoute, Is.SameAs(route));
            Assert.That(parent.LastRouteContentContext.ContentRoot, Is.SameAs(root));
            Assert.That(parent.LastRouteContentContext.Source, Is.EqualTo("route-test"));
            Assert.That(parent.LastRouteContentContext.Reason, Is.EqualTo("enter"));

            runtime.ExitRouteContent(scope, nextRoute, "route-test", "exit");

            CollectionAssert.AreEqual(
                new[]
                {
                    "parent:Entered:True",
                    "child:Entered:True",
                    "child:Exited:False",
                    "parent:Exited:False"
                },
                callbacks);
            Assert.That(parent.IsRouteContentActive, Is.False);
            Assert.That(parent.LastRouteContentContext.IsExited, Is.True);
            Assert.That(parent.LastRouteContentContext.PreviousRoute, Is.SameAs(route));
            Assert.That(parent.LastRouteContentContext.NextRoute, Is.SameAs(nextRoute));
        }

        [Test]
        public void RouteContentRuntime_IsolatesReceiverFailureAndContinuesDispatch()
        {
            RouteAsset route = CreateRoute();
            GameObject root = CreateRouteRoot(route);
            root.AddComponent<ThrowingRouteContentReceiver>();
            var callbacks = new List<string>();
            RouteContentSequenceRecorder recorder = root.AddComponent<RouteContentSequenceRecorder>();
            recorder.ReceiverName = "after-failure";
            recorder.Callbacks = callbacks;
            RouteContentDiscoveryScope scope = CreateScope(route, root);

            LogAssert.Expect(LogType.Error, new Regex("Route Content lifecycle receiver failed"));
            RouteContentLifecycleDispatchResult result = new RouteContentRuntime()
                .EnterRouteContent(scope, null, "route-test", "enter");

            Assert.That(result.HasFailures, Is.True);
            Assert.That(result.FailedReceiverCount, Is.EqualTo(1));
            Assert.That(callbacks, Is.EqualTo(new[] { "after-failure:Entered:True" }));
            LogAssert.NoUnexpectedReceived();
        }

        [TestCase("A", "B", "activity-request", "replace")]
        [TestCase("A", null, "route-exit", "clear")]
        [TestCase(null, "A", "route-startup", "startup")]
        public void Dispatch_ReportsCommittedTransitionOnceToRouteScope(
            string previousName,
            string currentName,
            string source,
            string reason)
        {
            RouteAsset route = CreateRoute();
            ActivityAsset previous = previousName != null ? CreateActivity(previousName) : null;
            ActivityAsset current = currentName != null ? CreateActivity(currentName) : null;
            GameObject root = new("route-content-root");
            _objects.Add(root);
            RouteContentContribution contribution = root.AddComponent<RouteContentContribution>();
            SetPrivateField(contribution, "route", route);
            RouteObserver observer = root.AddComponent<RouteObserver>();
            List<RouteActivityTransitionContext> received = observer.Contexts;
            RouteContentDiscoveryScope scope = CreateScope(route, root);

            new RouteActivityTransitionObserverDispatcher().Dispatch(scope, previous, current, source, reason);

            Assert.That(received, Has.Count.EqualTo(1));
            Assert.That(observer.Contexts[0].PreviousActivity, Is.SameAs(previous));
            Assert.That(observer.Contexts[0].CurrentActivity, Is.SameAs(current));
            Assert.That(observer.Contexts[0].Source, Is.EqualTo(source));
            Assert.That(observer.Contexts[0].Reason, Is.EqualTo(reason));
        }

        [Test]
        public void Dispatch_BindingDiscoversObserversWithoutRouteContributionAndStaysWithinScope()
        {
            RouteAsset route = CreateRoute();
            GameObject root = new("route-observer-root");
            _objects.Add(root);
            root.AddComponent<RouteActivityTransitionObserverBinding>();
            RouteObserver observer = root.AddComponent<RouteObserver>();

            GameObject outsideRoot = new("outside-route-root");
            _objects.Add(outsideRoot);
            outsideRoot.AddComponent<RouteActivityTransitionObserverBinding>();
            RouteObserver outsideObserver = outsideRoot.AddComponent<RouteObserver>();

            new RouteActivityTransitionObserverDispatcher().Dispatch(
                CreateScope(route, root), null, CreateActivity("A"), "test", "startup");

            Assert.That(observer.Contexts, Has.Count.EqualTo(1));
            Assert.That(outsideObserver.Contexts, Is.Empty);
        }

        [Test]
        public void Dispatch_OverlappingBindingsAndRouteContribution_NotifyObserverOnlyOnce()
        {
            RouteAsset route = CreateRoute();
            GameObject root = new("route-observer-root");
            _objects.Add(root);
            root.AddComponent<RouteActivityTransitionObserverBinding>();
            RouteContentContribution legacyContribution = root.AddComponent<RouteContentContribution>();
            SetPrivateField(legacyContribution, "route", route);

            var nestedRoot = new GameObject("nested-observer-root");
            nestedRoot.transform.SetParent(root.transform);
            nestedRoot.AddComponent<RouteActivityTransitionObserverBinding>();
            RouteObserver observer = nestedRoot.AddComponent<RouteObserver>();

            new RouteActivityTransitionObserverDispatcher().Dispatch(
                CreateScope(route, root), null, CreateActivity("A"), "test", "startup");

            Assert.That(observer.Contexts, Has.Count.EqualTo(1));
        }

        [Test]
        public void Dispatch_DisabledBindingAndObserverStillDiscoverInactiveDescendant()
        {
            RouteAsset route = CreateRoute();
            GameObject root = CreateObserverRouteRoot();
            RouteActivityTransitionObserverBinding binding = root.GetComponent<RouteActivityTransitionObserverBinding>();
            binding.enabled = false;
            var inactiveChild = new GameObject("inactive-observer");
            inactiveChild.transform.SetParent(root.transform);
            RouteObserver observer = inactiveChild.AddComponent<RouteObserver>();
            observer.enabled = false;
            inactiveChild.SetActive(false);

            new RouteActivityTransitionObserverDispatcher().Dispatch(
                CreateScope(route, root), null, CreateActivity("A"), "test", "startup");

            Assert.That(observer.Contexts, Has.Count.EqualTo(1));
        }

        [Test]
        public void Dispatch_AfterObserverBindingRelease_DoesNotNotifyReleasedObserver()
        {
            RouteAsset route = CreateRoute();
            GameObject root = CreateObserverRouteRoot();
            RouteObserver observer = root.AddComponent<RouteObserver>();
            List<RouteActivityTransitionContext> received = observer.Contexts;
            RouteContentDiscoveryScope scope = CreateScope(route, root);
            var dispatcher = new RouteActivityTransitionObserverDispatcher();
            ActivityAsset activity = CreateActivity("A");

            dispatcher.Dispatch(scope, null, activity, "startup", "route-startup");
            Object.DestroyImmediate(root);
            dispatcher.Dispatch(scope, activity, null, "route-exit", "route-exit");

            Assert.That(received, Has.Count.EqualTo(1));
        }

        [Test]
        public void Dispatch_ObserverFailureDoesNotPreventOtherObservers()
        {
            RouteAsset route = CreateRoute();
            GameObject root = new("route-observer-root");
            _objects.Add(root);
            root.AddComponent<RouteActivityTransitionObserverBinding>();

            var throwingObject = new GameObject("throwing-observer");
            throwingObject.transform.SetParent(root.transform);
            throwingObject.AddComponent<ThrowingRouteObserver>();
            var receivingObject = new GameObject("receiving-observer");
            receivingObject.transform.SetParent(root.transform);
            RouteObserver observer = receivingObject.AddComponent<RouteObserver>();

            LogAssert.Expect(LogType.Error, new Regex("Route Activity transition observer failed.*"));
            new RouteActivityTransitionObserverDispatcher().Dispatch(
                CreateScope(route, root), null, CreateActivity("A"), "test", "startup");

            Assert.That(observer.Contexts, Has.Count.EqualTo(1));
        }

        [Test]
        public void Dispatch_NestedRouteContributions_NotifiesObserverOnlyOnce()
        {
            RouteAsset route = CreateRoute();
            GameObject root = CreateRouteRoot(route);
            var nestedRoot = new GameObject("nested-route-content-root");
            nestedRoot.transform.SetParent(root.transform);
            RouteContentContribution nestedContribution = nestedRoot.AddComponent<RouteContentContribution>();
            SetPrivateField(nestedContribution, "route", route);
            RouteObserver observer = nestedRoot.AddComponent<RouteObserver>();
            RouteContentDiscoveryScope scope = CreateScope(route, root);

            new RouteActivityTransitionObserverDispatcher().Dispatch(
                scope,
                null,
                CreateActivity("A"),
                "test",
                "replace");

            Assert.That(observer.Contexts, Has.Count.EqualTo(1));
        }

        [Test]
        public void Dispatch_AfterRouteContributionRelease_DoesNotNotifyReleasedObserver()
        {
            RouteAsset route = CreateRoute();
            GameObject root = new("route-content-root");
            _objects.Add(root);
            RouteContentContribution contribution = root.AddComponent<RouteContentContribution>();
            SetPrivateField(contribution, "route", route);
            RouteObserver observer = root.AddComponent<RouteObserver>();
            List<RouteActivityTransitionContext> received = observer.Contexts;
            RouteContentDiscoveryScope scope = CreateScope(route, root);
            var dispatcher = new RouteActivityTransitionObserverDispatcher();
            ActivityAsset activity = CreateActivity("A");

            dispatcher.Dispatch(scope, null, activity, "startup", "route-startup");
            Object.DestroyImmediate(root);
            dispatcher.Dispatch(scope, activity, null, "route-exit", "route-exit");

            Assert.That(received, Has.Count.EqualTo(1));
        }

        [Test]
        public async Task ActivityReplacement_NotifiesOnceAfterActivityContentExitAndEnter()
        {
            RouteAsset route = CreateRoute();
            ActivityAsset activityA = CreateActivity("A", "activity-a");
            ActivityAsset activityB = CreateActivity("B", "activity-b");
            SetPrivateField(route, "startupActivity", activityA);
            GameObject root = CreateObserverRouteRoot();
            var callbacks = new List<string>();
            RouteSequenceObserver observer = root.AddComponent<RouteSequenceObserver>();
            observer.Callbacks = callbacks;
            AddActivityContent(root, activityA, callbacks);
            AddActivityContent(root, activityB, callbacks);

            var flow = new ActivityFlowRuntime(new RuntimeContentRuntime(), new SceneLifecycleRuntime());
            flow.SetRouteContentDiscoveryScope(CreateScope(route, root));
            ActivityFlowStartResult startup = await flow.StartStartupActivityAsync(route, "test", "startup");
            Assert.That(startup.Completed, Is.True, startup.Message);
            Assert.That(callbacks, Is.EqualTo(new[] { "Enter:A", "Route:none->A" }));
            callbacks.Clear();

            ActivityFlowStartResult replacement = await flow.StartActivityAsync(activityB, route, "test", "replace");

            Assert.That(replacement.Completed, Is.True, replacement.Message);
            Assert.That(callbacks, Is.EqualTo(new[] { "Exit:A", "Enter:B", "Route:A->B" }));
        }

        [Test]
        public async Task ActivityClear_NotifiesNullAfterExitWhileRouteCompositionIsStillLoaded()
        {
            RouteAsset route = CreateRoute();
            ActivityAsset activityA = CreateActivity("A", "activity-a");
            SetPrivateField(route, "startupActivity", activityA);
            GameObject root = CreateObserverRouteRoot();
            var callbacks = new List<string>();
            RouteSequenceObserver observer = root.AddComponent<RouteSequenceObserver>();
            observer.Callbacks = callbacks;
            AddActivityContent(root, activityA, callbacks);

            var flow = new ActivityFlowRuntime(new RuntimeContentRuntime(), new SceneLifecycleRuntime());
            flow.SetRouteContentDiscoveryScope(CreateScope(route, root));
            ActivityFlowStartResult startup = await flow.StartStartupActivityAsync(route, "test", "startup");
            Assert.That(startup.Completed, Is.True, startup.Message);
            Assert.That(callbacks, Is.EqualTo(new[] { "Enter:A", "Route:none->A" }));
            callbacks.Clear();

            ActivityFlowStartResult clear = await flow.ClearActivityAsync(route, "test", "route-exit");

            Assert.That(clear.Completed, Is.True, clear.Message);
            Assert.That(callbacks, Is.EqualTo(new[] { "Exit:A", "Route:A->none" }));
            Assert.That(root != null, Is.True, "The Route composition root is still loaded at Activity clear notification time.");
        }

        [Test]
        public async Task FailedBeforeCommit_DoesNotNotifyRouteObserver()
        {
            RouteAsset route = CreateRoute();
            ActivityAsset activityA = CreateActivity("A");
            SetPrivateField(route, "startupActivity", activityA);
            GameObject root = CreateObserverRouteRoot();
            var callbacks = new List<string>();
            RouteSequenceObserver observer = root.AddComponent<RouteSequenceObserver>();
            observer.Callbacks = callbacks;
            AddActivityContent(root, activityA, callbacks);

            var flow = new ActivityFlowRuntime(new RuntimeContentRuntime(), new SceneLifecycleRuntime());
            flow.SetRouteContentDiscoveryScope(CreateScope(route, root));
            ActivityFlowStartResult startup = await flow.StartStartupActivityAsync(route, "test", "startup");
            Assert.That(startup.Completed, Is.True, startup.Message);
            callbacks.Clear();

            ActivityAsset invalidTarget = CreateActivity("invalid-target", string.Empty);
            ActivityFlowStartResult failure = await flow.StartActivityAsync(
                invalidTarget,
                route,
                "test",
                "pre-commit-failure");

            Assert.That(failure.ActivityTransitionFailedBeforeCommit, Is.True, failure.Message);
            Assert.That(callbacks, Is.Empty);
        }

        private RouteAsset CreateRoute()
        {
            RouteAsset route = ScriptableObject.CreateInstance<RouteAsset>();
            SetPrivateField(route, "routeId", "route-test-identity");
            _objects.Add(route);
            return route;
        }

        private ActivityAsset CreateActivity(string name) => CreateActivity(name, "activity-" + name.ToLowerInvariant());

        private ActivityAsset CreateActivity(string name, string id)
        {
            ActivityAsset activity = ScriptableObject.CreateInstance<ActivityAsset>();
            activity.name = name;
            SetPrivateField(activity, "activityId", id);
            _objects.Add(activity);
            return activity;
        }

        private GameObject CreateRouteRoot(RouteAsset route)
        {
            GameObject root = new("route-content-root");
            _objects.Add(root);
            RouteContentContribution contribution = root.AddComponent<RouteContentContribution>();
            SetPrivateField(contribution, "route", route);
            return root;
        }

        private GameObject CreateObserverRouteRoot()
        {
            GameObject root = new("route-observer-root");
            _objects.Add(root);
            root.AddComponent<RouteActivityTransitionObserverBinding>();
            return root;
        }

        private static void AddActivityContent(GameObject routeRoot, ActivityAsset activity, List<string> callbacks)
        {
            var child = new GameObject("activity-content-" + activity.name);
            child.transform.SetParent(routeRoot.transform);
            ActivityContentContribution contribution = child.AddComponent<ActivityContentContribution>();
            SetPrivateField(contribution, "activity", activity);
            SetPrivateField(contribution, "localContentId", "activity-local-content.test-" + activity.name.ToLowerInvariant());
            ActivitySequenceRecorder recorder = child.AddComponent<ActivitySequenceRecorder>();
            recorder.Callbacks = callbacks;
        }

        private static RouteContentDiscoveryScope CreateScope(RouteAsset route, GameObject root)
        {
            string sceneName = root.scene.name;
            string scenePath = root.scene.path;
            FrameworkIdentityKey owner = FrameworkIdentityKey.From(FrameworkIdentityDomain.Route, "route-test");
            FrameworkContentIdentity identity = new(owner, FrameworkContentScope.Route, FrameworkContentKind.Scene, new FrameworkContentId("primary"));
            var planEntry = new RouteSceneCompositionPlanEntry(
                identity,
                "primary",
                sceneName,
                scenePath,
                RouteSceneRole.Primary,
                FrameworkContentRequiredness.Required,
                RouteContentOwnership.Owned,
                RouteSceneLoadMode.Single,
                0,
                true);
            RouteSceneCompositionResultEntry resultEntry = RouteSceneCompositionResultEntry.LoadedEntry(planEntry, true, true, "test");
            var scenes = new[] { new RouteContentDiscoveryScene(resultEntry) };
            return new RouteContentDiscoveryScope(route, scenes, new[] { root });
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }

        public sealed class RouteContentSequenceRecorder : RouteContentBehaviour
        {
            public string ReceiverName { get; set; }

            public List<string> Callbacks { get; set; }

            protected override void OnRouteContentEntered(RouteContentLifecycleContext context) =>
                Callbacks.Add(ReceiverName + ":Entered:" + IsRouteContentActive);

            protected override void OnRouteContentExited(RouteContentLifecycleContext context) =>
                Callbacks.Add(ReceiverName + ":Exited:" + IsRouteContentActive);
        }

        public sealed class ThrowingRouteContentReceiver : MonoBehaviour, IRouteContentLifecycleReceiver
        {
            public void OnRouteContentEntered(RouteContentLifecycleContext context) =>
                throw new InvalidOperationException("Expected Route content receiver failure.");

            public void OnRouteContentExited(RouteContentLifecycleContext context)
            {
            }
        }

        public sealed class RouteObserver : MonoBehaviour, IRouteActivityTransitionObserver
        {
            public List<RouteActivityTransitionContext> Contexts { get; } = new();

            public void OnActivityTransitionCommitted(RouteActivityTransitionContext context) => Contexts.Add(context);
        }

        public sealed class ThrowingRouteObserver : MonoBehaviour, IRouteActivityTransitionObserver
        {
            public void OnActivityTransitionCommitted(RouteActivityTransitionContext context) =>
                throw new InvalidOperationException("Expected observer failure.");
        }

        public sealed class RouteSequenceObserver : MonoBehaviour, IRouteActivityTransitionObserver
        {
            public List<string> Callbacks { get; set; }

            public void OnActivityTransitionCommitted(RouteActivityTransitionContext context)
            {
                Callbacks.Add("Route:" + Format(context.PreviousActivity) + "->" + Format(context.CurrentActivity));
            }

            private static string Format(ActivityAsset activity) => activity != null ? activity.name : "none";
        }

        public sealed class ActivitySequenceRecorder : ActivityContentBehaviour
        {
            public List<string> Callbacks { get; set; }

            protected override void OnActivityContentEntered(ActivityContentLifecycleContext context) =>
                Callbacks.Add("Enter:" + context.Activity.name);

            protected override void OnActivityContentExited(ActivityContentLifecycleContext context) =>
                Callbacks.Add("Exit:" + context.Activity.name);
        }
    }
}
