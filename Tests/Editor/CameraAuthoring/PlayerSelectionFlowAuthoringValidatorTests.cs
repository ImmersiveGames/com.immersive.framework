using System;
using System.Linq;
using Immersive.Framework.Actors;
using Immersive.Framework.Authoring;
using Immersive.Framework.Editor.Validation;
using Immersive.Framework.GameFlow;
using Immersive.Framework.PlayerParticipation;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Immersive.Framework.Authoring.Editor.Tests
{
    public sealed class PlayerSelectionFlowAuthoringValidatorTests
    {
        private Scene _scene;
        private PlayerSlotProfile _slotProfile;
        private ActorProfile _actorProfile;
        private ActivityAsset _activity;

        [SetUp]
        public void SetUp()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            _slotProfile = ScriptableObject.CreateInstance<PlayerSlotProfile>();
            _actorProfile = ScriptableObject.CreateInstance<ActorProfile>();
            _activity = ScriptableObject.CreateInstance<ActivityAsset>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_scene.IsValid() && _scene.isLoaded)
            {
                EditorSceneManager.ClosePreviewScene(_scene);
            }

            DestroyIfAlive(_activity);
            DestroyIfAlive(_actorProfile);
            DestroyIfAlive(_slotProfile);
        }

        [Test]
        public void ValidateScene_OrderedJoinSelectionActivityFlow_IsValid()
        {
            FlowButton flow = CreateFlowButton("Petra");
            AddListeners(flow, flow.ActivityRequest);

            FrameworkAuthoringValidationReport report = ValidateScene();

            Assert.That(report.ErrorCount, Is.Zero);
            Assert.That(report.WarningCount, Is.Zero);
        }

        [Test]
        public void ValidateScene_ActorSelectionComponentWithoutButtonListener_ReportsMissingListener()
        {
            FlowButton flow = CreateFlowButton("Petra");

            FrameworkAuthoringValidationReport report = ValidateScene();

            Assert.That(report.WarningCount, Is.GreaterThan(0));
            Assert.That(
                report.Issues.Any(issue =>
                    issue.Context == flow.Button &&
                    issue.Message.Contains("UnityEvent")),
                Is.True);
        }

        [Test]
        public void ValidateScene_JoinAndSelectionWithoutActivityRequest_ReportsIncompleteSequence()
        {
            FlowButton flow = CreateFlowButton("Petra", addActivityRequest: false);
            UnityEventTools.AddPersistentListener(flow.Button.onClick, flow.Join.Invoke);
            UnityEventTools.AddPersistentListener(flow.Button.onClick, flow.Selection.Invoke);

            FrameworkAuthoringValidationReport report = ValidateScene();

            Assert.That(report.WarningCount, Is.GreaterThan(0));
            Assert.That(
                report.Issues.Any(issue =>
                    issue.Context == flow.Button &&
                    issue.Message.Contains("Activity Request")),
                Is.True);
        }

        [Test]
        public void ValidateScene_ActivityRequestOnAnotherButtonsObject_ReportsUnexpectedTarget()
        {
            GameObject otherButtonObject = CreateGameObject("ExistingCharacterButton");
            otherButtonObject.AddComponent<Button>();
            ActivityRequestTrigger otherButtonRequest =
                otherButtonObject.AddComponent<ActivityRequestTrigger>();
            otherButtonRequest.TargetActivity = _activity;

            FlowButton flow = CreateFlowButton("Rick", addActivityRequest: false);
            AddListeners(flow, otherButtonRequest);

            FrameworkAuthoringValidationReport report = ValidateScene();

            Assert.That(report.WarningCount, Is.GreaterThan(0));
            Assert.That(
                report.Issues.Any(issue =>
                    issue.Context == flow.Button &&
                    issue.Message.Contains("another Button")),
                Is.True);
        }

        [Test]
        public void ValidateScene_StandaloneActivityRequestButton_IsOutsideSelectionValidation()
        {
            GameObject gameObject = CreateGameObject("ContinueButton");
            Button button = gameObject.AddComponent<Button>();
            ActivityRequestTrigger activityRequest =
                gameObject.AddComponent<ActivityRequestTrigger>();
            UnityEventTools.AddPersistentListener(
                button.onClick,
                activityRequest.RequestActivity);

            FrameworkAuthoringValidationReport report = ValidateScene();

            Assert.That(report.ErrorCount, Is.Zero);
            Assert.That(report.WarningCount, Is.Zero);
        }

        [Test]
        public void ValidateScene_SharedActivityRequestTargetAcrossButtons_RemainsValid()
        {
            FlowButton first = CreateFlowButton("Petra");
            FlowButton second = CreateFlowButton("Rick", addActivityRequest: false);
            AddListeners(first, first.ActivityRequest);
            AddListeners(second, first.ActivityRequest);

            FrameworkAuthoringValidationReport report = ValidateScene();

            Assert.That(report.ErrorCount, Is.Zero);
            Assert.That(report.WarningCount, Is.Zero);
            Assert.That(
                report.Issues.Any(issue =>
                    issue.Message.IndexOf(
                        "shared",
                        StringComparison.OrdinalIgnoreCase) >= 0),
                Is.True);
        }

        [Test]
        public void ValidateScene_SelectionCommandWithoutActorProfile_ReportsConfigurationError()
        {
            FlowButton flow = CreateFlowButton("Rick", missingActorProfile: true);
            AddListeners(flow, flow.ActivityRequest);

            FrameworkAuthoringValidationReport report = ValidateScene();

            Assert.That(report.ErrorCount, Is.GreaterThan(0));
            Assert.That(
                report.Issues.Any(issue =>
                    issue.Context == flow.Selection &&
                    issue.Message.Contains("Actor Profile")),
                Is.True);
        }

        [Test]
        public void ValidateScene_SelectionBeforeJoin_ReportsListenerOrder()
        {
            FlowButton flow = CreateFlowButton("Petra");
            UnityEventTools.AddPersistentListener(flow.Button.onClick, flow.Selection.Invoke);
            UnityEventTools.AddPersistentListener(flow.Button.onClick, flow.Join.Invoke);
            UnityEventTools.AddPersistentListener(
                flow.Button.onClick,
                flow.ActivityRequest.RequestActivity);

            FrameworkAuthoringValidationReport report = ValidateScene();

            Assert.That(report.WarningCount, Is.GreaterThan(0));
            Assert.That(
                report.Issues.Any(issue =>
                    issue.Context == flow.Button &&
                    issue.Message.Contains("order")),
                Is.True);
        }

        private FrameworkAuthoringValidationReport ValidateScene() =>
            PlayerSelectionFlowAuthoringValidator.ValidateScene(
                _scene,
                FrameworkValidationMode.Standard);

        private FlowButton CreateFlowButton(
            string name,
            ActorProfile actorProfile = null,
            bool addActivityRequest = true,
            bool missingActorProfile = false)
        {
            GameObject gameObject = CreateGameObject(name);
            Button button = gameObject.AddComponent<Button>();
            PlayerSessionJoinTrigger join =
                gameObject.AddComponent<PlayerSessionJoinTrigger>();
            PlayerSessionSelectActorCommandTrigger selection =
                gameObject.AddComponent<PlayerSessionSelectActorCommandTrigger>();
            ActivityRequestTrigger activityRequest = addActivityRequest
                ? gameObject.AddComponent<ActivityRequestTrigger>()
                : null;

            SetSerializedReference(join, "scope", LocalPlayerProvisioningConsumerScope.Activity);
            SetSerializedReference(selection, "scope", LocalPlayerProvisioningConsumerScope.Activity);
            SetSerializedReference(selection, "playerSlot", _slotProfile);
            SetSerializedReference(
                selection,
                "actorProfile",
                missingActorProfile ? null : actorProfile ?? _actorProfile);
            if (activityRequest != null)
            {
                activityRequest.TargetActivity = _activity;
            }

            return new FlowButton(button, join, selection, activityRequest);
        }

        private GameObject CreateGameObject(string name)
        {
            var gameObject = new GameObject(name);
            SceneManager.MoveGameObjectToScene(gameObject, _scene);
            return gameObject;
        }

        private static void AddListeners(
            FlowButton flow,
            ActivityRequestTrigger activityRequest)
        {
            UnityEventTools.AddPersistentListener(flow.Button.onClick, flow.Join.Invoke);
            UnityEventTools.AddPersistentListener(flow.Button.onClick, flow.Selection.Invoke);
            UnityEventTools.AddPersistentListener(
                flow.Button.onClick,
                activityRequest.RequestActivity);
        }

        private static void SetSerializedReference(
            UnityEngine.Object target,
            string propertyName,
            UnityEngine.Object reference)
        {
            var serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            Assert.That(property, Is.Not.Null, $"Serialized property '{propertyName}' was not found.");
            property.objectReferenceValue = reference;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedReference(
            UnityEngine.Object target,
            string propertyName,
            LocalPlayerProvisioningConsumerScope scope)
        {
            var serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            Assert.That(property, Is.Not.Null, $"Serialized property '{propertyName}' was not found.");
            property.enumValueIndex = Array.IndexOf(
                Enum.GetNames(typeof(LocalPlayerProvisioningConsumerScope)),
                scope.ToString());
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void DestroyIfAlive(UnityEngine.Object target)
        {
            if (target != null)
            {
                UnityEngine.Object.DestroyImmediate(target);
            }
        }

        private sealed class FlowButton
        {
            internal FlowButton(
                Button button,
                PlayerSessionJoinTrigger join,
                PlayerSessionSelectActorCommandTrigger selection,
                ActivityRequestTrigger activityRequest)
            {
                Button = button;
                Join = join;
                Selection = selection;
                ActivityRequest = activityRequest;
            }

            internal Button Button { get; }
            internal PlayerSessionJoinTrigger Join { get; }
            internal PlayerSessionSelectActorCommandTrigger Selection { get; }
            internal ActivityRequestTrigger ActivityRequest { get; }
        }
    }
}
