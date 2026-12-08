using System;
using System.Collections.Generic;
using Immersive.Framework.ActivityFlow;
using Immersive.Framework.Authoring;
using Immersive.Framework.ContentFlow;
using Immersive.Framework.Identity;
using Immersive.Framework.RuntimeContent;
using Immersive.Framework.RouteLifecycle;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Immersive.Framework.RouteLifecycle.Tests
{
    public sealed class ActivityVisibilityRuleTests
    {
        private readonly List<ActivityAsset> _activities = new List<ActivityAsset>();
        private GameObject _ruleObject;
        private ActivityVisibilityRule _rule;
        private ActivityAsset _listedActivity;
        private ActivityAsset _otherActivity;

        [SetUp]
        public void SetUp()
        {
            _listedActivity = CreateActivity("visibility.listed");
            _otherActivity = CreateActivity("visibility.other");
            _ruleObject = new GameObject("Activity Visibility Rule Test");
            _rule = _ruleObject.AddComponent<ActivityVisibilityRule>();
            SetActivities(_rule, _listedActivity);
        }

        [TearDown]
        public void TearDown()
        {
            if (_ruleObject != null)
            {
                UnityEngine.Object.DestroyImmediate(_ruleObject);
            }

for (int index = 0; index < _activities.Count; index++)
            {
                if (_activities[index] != null)
                {
                    UnityEngine.Object.DestroyImmediate(_activities[index]);
                }
            }

            _activities.Clear();
        }

        [Test]
        public void VisibleWhenAnyListedActivityIsActive_ReportsMatchAndNonMatch()
        {
            ActivityVisibilityEvaluation matched = _rule.EvaluateVisibility(_listedActivity);
            ActivityVisibilityEvaluation unmatched = _rule.EvaluateVisibility(_otherActivity);

            Assert.That(matched.IsValid, Is.True);
            Assert.That(matched.HasMatch, Is.True);
            Assert.That(matched.MatchedActivity, Is.SameAs(_listedActivity));
            Assert.That(matched.DesiredVisibility, Is.True);
            Assert.That(matched.IsActivityVisible, Is.True);
            Assert.That(unmatched.IsValid, Is.True);
            Assert.That(unmatched.HasMatch, Is.False);
            Assert.That(unmatched.DesiredVisibility, Is.False);
            Assert.That(unmatched.IsActivityVisible, Is.False);
        }

        [Test]
        public void HiddenWhenAnyListedActivityIsActive_InvertsMatchVisibility()
        {
            SetEnumValue(_rule, "matchMode", (int)ActivityVisibilityMatchMode.HiddenWhenAnyListedActivityIsActive);

            ActivityVisibilityEvaluation matched = _rule.EvaluateVisibility(_listedActivity);
            ActivityVisibilityEvaluation unmatched = _rule.EvaluateVisibility(_otherActivity);

            Assert.That(matched.IsValid, Is.True);
            Assert.That(matched.HasMatch, Is.True);
            Assert.That(matched.DesiredVisibility, Is.False);
            Assert.That(unmatched.IsValid, Is.True);
            Assert.That(unmatched.HasMatch, Is.False);
            Assert.That(unmatched.DesiredVisibility, Is.True);
        }

        [TestCase((int)ActivityVisibilityNoActivePolicy.Hidden, false)]
        [TestCase((int)ActivityVisibilityNoActivePolicy.Visible, true)]
        public void NoActiveActivity_UsesConfiguredPolicy(int policy, bool expectedVisibility)
        {
            SetEnumValue(_rule, "noActiveActivityPolicy", policy);

            ActivityVisibilityEvaluation evaluation = _rule.EvaluateVisibility(null);

            Assert.That(evaluation.IsValid, Is.True);
            Assert.That(evaluation.HasActiveActivity, Is.False);
            Assert.That(evaluation.DesiredVisibility, Is.EqualTo(expectedVisibility));
            Assert.That(evaluation.IsActivityVisible, Is.False);
        }

        [TestCase((int)ActivityVisibilityNoActivePolicy.Hidden, false)]
        [TestCase((int)ActivityVisibilityNoActivePolicy.Visible, true)]
        public void RuntimeAppliesNoActivePolicyWhenActivityClears(int policy, bool expectedVisibility)
        {
            SetEnumValue(_rule, "noActiveActivityPolicy", policy);
            _ruleObject.SetActive(!expectedVisibility);
            ActivityContentRuntime runtime = CreateRuntimeForRouteRoot(_ruleObject);

            ActivityContentApplyResult result = ApplyActivityTransition(runtime, null);

            Assert.That(_ruleObject.activeSelf, Is.EqualTo(expectedVisibility));
            Assert.That(result.InvalidBindingCount, Is.Zero);
        }

        [Test]
        public void EmptyActivityList_IsInvalid()
        {
            SetActivities(_rule);

            ActivityVisibilityEvaluation evaluation = _rule.EvaluateVisibility(_listedActivity);

            AssertInvalid(evaluation, "CurrentActivitiesEmpty");
        }

        [Test]
        public void NullActivityEntry_IsInvalid()
        {
            SetActivities(_rule, (ActivityAsset)null);

            ActivityVisibilityEvaluation evaluation = _rule.EvaluateVisibility(_listedActivity);

            AssertInvalid(evaluation, "CurrentActivityNullAtIndex0");
        }

        [Test]
        public void ActivityWithInvalidIdentity_IsInvalid()
        {
            ActivityAsset invalidActivity = CreateActivity(string.Empty);
            SetActivities(_rule, invalidActivity);

            ActivityVisibilityEvaluation evaluation = _rule.EvaluateVisibility(_listedActivity);

            AssertInvalid(evaluation, "CurrentActivityIdentityInvalidAtIndex0");
        }

        [Test]
        public void DuplicateActivityReference_IsInvalid()
        {
            SetActivities(_rule, _listedActivity, _listedActivity);

            ActivityVisibilityEvaluation evaluation = _rule.EvaluateVisibility(_listedActivity);

            AssertInvalid(evaluation, "CurrentActivityDuplicateAtIndex1");
        }

        [Test]
        public void DistinctActivitiesWithSameStableId_AreInvalid()
        {
            ActivityAsset collidingActivity = CreateActivity("visibility.listed");
            SetActivities(_rule, _listedActivity, collidingActivity);

            ActivityVisibilityEvaluation evaluation = _rule.EvaluateVisibility(_otherActivity);

            AssertInvalid(evaluation, "CurrentActivityStableIdCollisionAtIndex1");
        }

        [Test]
        public void UnsupportedMatchMode_IsInvalid()
        {
            SetEnumValue(_rule, "matchMode", 999);

            ActivityVisibilityEvaluation evaluation = _rule.EvaluateVisibility(_listedActivity);

            AssertInvalid(evaluation, "UnsupportedMatchMode");
        }

        [Test]
        public void UnsupportedNoActivePolicy_IsInvalid()
        {
            SetEnumValue(_rule, "noActiveActivityPolicy", 999);

            ActivityVisibilityEvaluation evaluation = _rule.EvaluateVisibility(_listedActivity);

            AssertInvalid(evaluation, "UnsupportedNoActiveActivityPolicy");
        }

        [Test]
        public void SerializedRuleRetainsEstablishedFieldNamesAndEnumValues()
        {
            var serialized = new SerializedObject(_rule);

            Assert.That(serialized.FindProperty("activities"), Is.Not.Null);
            Assert.That(serialized.FindProperty("matchMode"), Is.Not.Null);
            Assert.That(serialized.FindProperty("noActiveActivityPolicy"), Is.Not.Null);
            Assert.That((int)ActivityVisibilityMatchMode.VisibleWhenAnyListedActivityIsActive, Is.EqualTo(0));
            Assert.That((int)ActivityVisibilityMatchMode.HiddenWhenAnyListedActivityIsActive, Is.EqualTo(1));
            Assert.That((int)ActivityVisibilityNoActivePolicy.Hidden, Is.EqualTo(0));
            Assert.That((int)ActivityVisibilityNoActivePolicy.Visible, Is.EqualTo(1));
        }

        [Test]
        public void ActivitiesView_DoesNotExposeMutableSerializedArray()
        {
            IReadOnlyList<ActivityAsset> activities = _rule.Activities;

            Assert.That(activities, Is.Not.InstanceOf<ActivityAsset[]>());
            Assert.That(activities, Is.InstanceOf<IList<ActivityAsset>>());
            IList<ActivityAsset> mutableInterface = (IList<ActivityAsset>)activities;
            Assert.That(mutableInterface.IsReadOnly, Is.True);
            Assert.Throws<NotSupportedException>(() => mutableInterface[0] = _otherActivity);
            Assert.That(activities[0], Is.SameAs(_listedActivity));
        }

        [Test]
        public void RuntimeRediscoversAndReevaluatesRuleOnInactiveObject()
        {
            Assert.That(_rule.IsSceneBinding, Is.True, $"Scene validity: valid={_ruleObject.scene.IsValid()}, loaded={_ruleObject.scene.isLoaded}, name={_ruleObject.scene.name}");
            _ruleObject.SetActive(false);
            ActivityContentRuntime runtime = CreateRuntimeForRouteRoot(_ruleObject);

            ApplyActivityTransition(runtime, _listedActivity);
            Assert.That(_ruleObject.activeSelf, Is.True, "Listed Activity should reveal the inactive rule object.");

            ApplyActivityTransition(runtime, _otherActivity);
            Assert.That(_ruleObject.activeSelf, Is.False, "Unlisted Activity should hide the rule object.");

            ApplyActivityTransition(runtime, _listedActivity);
            Assert.That(_ruleObject.activeSelf, Is.True, "The hidden object should be found and revealed again.");
        }

        [Test]
        public void InvalidRule_IsNonMutatingAndDoesNotBecomeRequiredContent()
        {
            SetActivities(_rule, (ActivityAsset)null);
            _ruleObject.SetActive(true);
            ActivityContentRuntime runtime = CreateRuntimeForRouteRoot(_ruleObject);

            ActivityContentApplyResult result = ApplyActivityTransition(runtime, _listedActivity);

            Assert.That(_ruleObject.activeSelf, Is.True);
            Assert.That(result.InvalidBindingCount, Is.EqualTo(1));
            Assert.That(result.RequiredInvalidBindingCount, Is.Zero);
            Assert.That(result.HasRequiredInvalidBindings, Is.False);
            Assert.That(result.HasWarningMessage, Is.True);
        }

        [Test]
        public void ActivitiesView_RefreshesAfterSerializedArrayReplacement()
        {
            IReadOnlyList<ActivityAsset> previousView = _rule.Activities;
            SetActivities(_rule, _otherActivity);

            IReadOnlyList<ActivityAsset> currentView = _rule.Activities;

            Assert.That(currentView[0], Is.SameAs(_otherActivity));
            Assert.That(previousView.Count, Is.EqualTo(1));
        }

        private ActivityAsset CreateActivity(string id)
        {
            ActivityAsset activity = ScriptableObject.CreateInstance<ActivityAsset>();
            _activities.Add(activity);
            SetString(activity, "activityId", id);
            return activity;
        }

        private static ActivityContentApplyResult ApplyActivityTransition(
            ActivityContentRuntime runtime,
            ActivityAsset activeActivity)
        {
            var context = runtime.PrepareActivityContentTransition(
                null,
                activeActivity,
                "Unknown",
                "None");
            runtime.ExitPreviousActivityContent(context);
            runtime.EnterTargetActivityContent(context);
            return runtime.CompleteActivityContentTransition(context);
        }

        private static ActivityContentRuntime CreateRuntimeForRouteRoot(GameObject routeRoot)
        {
            FrameworkIdentityKey owner = FrameworkIdentityKey.From(
                FrameworkIdentityDomain.Route,
                "visibility.test-route");
            FrameworkContentIdentity identity = new FrameworkContentIdentity(
                owner,
                FrameworkContentScope.Route,
                FrameworkContentKind.Scene,
                new FrameworkContentId("primary"));
            var planEntry = new RouteSceneCompositionPlanEntry(
                identity,
                "primary",
                routeRoot.scene.name,
                routeRoot.scene.path,
                RouteSceneRole.Primary,
                FrameworkContentRequiredness.Required,
                RouteContentOwnership.Owned,
                RouteSceneLoadMode.Single,
                0,
                true);
            RouteSceneCompositionResultEntry resultEntry =
                RouteSceneCompositionResultEntry.LoadedEntry(planEntry, true, true, "test");
            var scenes = new[] { new RouteContentDiscoveryScene(resultEntry) };
            var routeScope = new RouteContentDiscoveryScope(null, scenes, new[] { routeRoot });
            var runtime = new ActivityContentRuntime();
            runtime.SetDiscoveryScope(new ActivityContentDiscoveryScope(
                routeScope,
                Array.Empty<ActivityContentDiscoveryScene>()));
            return runtime;
        }

        private static void SetActivities(ActivityVisibilityRule rule, params ActivityAsset[] activities)
        {
            var serialized = new SerializedObject(rule);
            SerializedProperty property = serialized.FindProperty("activities");
            Assert.That(property, Is.Not.Null);
            property.arraySize = activities.Length;
            for (int index = 0; index < activities.Length; index++)
            {
                property.GetArrayElementAtIndex(index).objectReferenceValue = activities[index];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetEnumValue(UnityEngine.Object target, string propertyName, int value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            Assert.That(property, Is.Not.Null, "Missing serialized field '" + propertyName + "'.");
            property.intValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetString(UnityEngine.Object target, string propertyName, string value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            Assert.That(property, Is.Not.Null, "Missing serialized field '" + propertyName + "'.");
            property.stringValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssertInvalid(ActivityVisibilityEvaluation evaluation, string expectedReason)
        {
            Assert.That(evaluation.IsValid, Is.False);
            Assert.That(evaluation.DiagnosticReason, Is.EqualTo(expectedReason));
            Assert.That(evaluation.HasMatch, Is.False);
            Assert.That(evaluation.DesiredVisibility, Is.False);
        }
    }
}