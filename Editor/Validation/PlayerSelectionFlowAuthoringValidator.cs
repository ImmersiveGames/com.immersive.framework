using System;
using System.Collections.Generic;
using Immersive.Framework.Actors;
using Immersive.Framework.Authoring;
using Immersive.Framework.Editor.PlayerParticipation;
using Immersive.Framework.GameFlow;
using Immersive.Framework.PlayerParticipation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Immersive.Framework.Editor.Validation
{
    /// <summary>
    /// Read-only authoring checks for Button-driven Session Actor selection.
    /// </summary>
    internal static class PlayerSelectionFlowAuthoringValidator
    {
        internal static void ValidateOpenScenes(
            FrameworkAuthoringValidationReport report)
        {
            if (report == null)
            {
                return;
            }

            for (int sceneIndex = 0;
                 sceneIndex < SceneManager.sceneCount;
                 sceneIndex++)
            {
                Scene scene = SceneManager.GetSceneAt(sceneIndex);
                if (!scene.IsValid() || !scene.isLoaded)
                {
                    continue;
                }

                report.AddRange(
                    ValidateScene(
                        scene,
                        report.ValidationMode));
            }
        }

        internal static FrameworkAuthoringValidationReport ValidateScene(
            Scene scene,
            FrameworkValidationMode validationMode)
        {
            var report =
                new FrameworkAuthoringValidationReport(validationMode);

            if (!scene.IsValid() || !scene.isLoaded)
            {
                report.AddError(
                    "Player selection flow validation requires a valid, loaded Scene.",
                    null);
                return report;
            }

            List<Button> buttons = CollectButtons(scene);
            Dictionary<Component, HashSet<Button>> triggerReferences =
                CollectTriggerReferences(buttons);
            var validatedTriggers = new HashSet<Component>();

            for (int buttonIndex = 0;
                 buttonIndex < buttons.Count;
                 buttonIndex++)
            {
                Button button = buttons[buttonIndex];
                if (button == null)
                {
                    continue;
                }

                ValidateButton(
                    report,
                    button,
                    triggerReferences,
                    validatedTriggers);
            }

            return report;
        }

        private static List<Button> CollectButtons(Scene scene)
        {
            var buttons = new List<Button>();
            GameObject[] roots = scene.GetRootGameObjects();
            for (int rootIndex = 0;
                 rootIndex < roots.Length;
                 rootIndex++)
            {
                Button[] rootButtons =
                    roots[rootIndex].GetComponentsInChildren<Button>(true);
                buttons.AddRange(rootButtons);
            }

            return buttons;
        }

        private static Dictionary<Component, HashSet<Button>>
            CollectTriggerReferences(IReadOnlyList<Button> buttons)
        {
            var references =
                new Dictionary<Component, HashSet<Button>>();

            for (int buttonIndex = 0;
                 buttonIndex < buttons.Count;
                 buttonIndex++)
            {
                Button button = buttons[buttonIndex];
                if (button == null)
                {
                    continue;
                }

                int listenerCount =
                    button.onClick.GetPersistentEventCount();
                for (int listenerIndex = 0;
                     listenerIndex < listenerCount;
                     listenerIndex++)
                {
                    UnityEngine.Object target =
                        button.onClick.GetPersistentTarget(listenerIndex);
                    string methodName =
                        button.onClick.GetPersistentMethodName(listenerIndex);
                    if (target is not Component component ||
                        component == null ||
                        !TryGetStage(component, methodName, out _))
                    {
                        continue;
                    }

                    if (!references.TryGetValue(
                            component,
                            out HashSet<Button> referencingButtons))
                    {
                        referencingButtons = new HashSet<Button>();
                        references.Add(component, referencingButtons);
                    }

                    referencingButtons.Add(button);
                }
            }

            return references;
        }

        private static void ValidateButton(
            FrameworkAuthoringValidationReport report,
            Button button,
            IReadOnlyDictionary<Component, HashSet<Button>> triggerReferences,
            ISet<Component> validatedTriggers)
        {
            bool hasSelectionIntent =
                HasActorSelectionCommand(button.GetComponents<Component>()) ||
                HasPersistentActorSelectionListener(button);
            if (!hasSelectionIntent)
            {
                return;
            }

            int joinListenerIndex = -1;
            int selectionListenerIndex = -1;
            int activityRequestListenerIndex = -1;

            int listenerCount =
                button.onClick.GetPersistentEventCount();
            for (int listenerIndex = 0;
                 listenerIndex < listenerCount;
                 listenerIndex++)
            {
                UnityEngine.Object target =
                    button.onClick.GetPersistentTarget(listenerIndex);
                string methodName =
                    button.onClick.GetPersistentMethodName(listenerIndex);
                if (target is not Component component ||
                    component == null ||
                    !TryGetStage(component, methodName, out FlowStage stage))
                {
                    continue;
                }

                if (validatedTriggers.Add(component))
                {
                    ValidateTriggerConfiguration(report, component);
                }

                ValidateUnexpectedButtonTarget(
                    report,
                    button,
                    component,
                    triggerReferences);

                switch (stage)
                {
                    case FlowStage.Join:
                        if (joinListenerIndex < 0)
                        {
                            joinListenerIndex = listenerIndex;
                        }
                        break;

                    case FlowStage.ActorSelection:
                        if (selectionListenerIndex < 0)
                        {
                            selectionListenerIndex = listenerIndex;
                        }
                        break;

                    case FlowStage.ActivityRequest:
                        if (activityRequestListenerIndex < 0)
                        {
                            activityRequestListenerIndex = listenerIndex;
                        }
                        break;
                }
            }

            ValidateLocalTriggerListeners(
                report,
                button,
                validatedTriggers);

            if (joinListenerIndex >= 0 &&
                selectionListenerIndex >= 0 &&
                activityRequestListenerIndex < 0)
            {
                report.AddWarning(
                    $"Button '{button.name}' invokes Join and Actor selection but has no Activity Request listener ('ActivityRequestTrigger.RequestActivity'). Add it after selection when this button should advance to the next Activity; a separately authored transition can remain separate.",
                    button);
                return;
            }

            if (selectionListenerIndex >= 0 &&
                activityRequestListenerIndex >= 0 &&
                selectionListenerIndex >= activityRequestListenerIndex)
            {
                report.AddWarning(
                    $"Button '{button.name}' invokes the Activity Request before Actor selection. Reorder On Click listeners so selection comes before ActivityRequestTrigger.RequestActivity.",
                    button);
            }

            if (joinListenerIndex >= 0 &&
                selectionListenerIndex >= 0 &&
                activityRequestListenerIndex >= 0 &&
                joinListenerIndex >= selectionListenerIndex)
            {
                report.AddWarning(
                    $"Button '{button.name}' does not invoke Join → Actor selection → Activity Request in that order. Reorder the On Click listeners so Join is first, selection follows, and ActivityRequestTrigger.RequestActivity is last.",
                    button);
            }
        }

        private static bool HasPersistentActorSelectionListener(
            Button button)
        {
            int listenerCount =
                button.onClick.GetPersistentEventCount();
            for (int listenerIndex = 0;
                 listenerIndex < listenerCount;
                 listenerIndex++)
            {
                UnityEngine.Object target =
                    button.onClick.GetPersistentTarget(listenerIndex);
                string methodName =
                    button.onClick.GetPersistentMethodName(listenerIndex);
                if (target is Component component &&
                    component != null &&
                    TryGetStage(component, methodName, out FlowStage stage) &&
                    stage == FlowStage.ActorSelection)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasActorSelectionCommand(
            IReadOnlyList<Component> components)
        {
            for (int componentIndex = 0;
                 componentIndex < components.Count;
                 componentIndex++)
            {
                if (IsActorSelectionCommand(components[componentIndex]))
                {
                    return true;
                }
            }

            return false;
        }

        private static void ValidateLocalTriggerListeners(
            FrameworkAuthoringValidationReport report,
            Button button,
            ISet<Component> validatedTriggers)
        {
            Component[] components = button.GetComponents<Component>();
            for (int componentIndex = 0;
                 componentIndex < components.Length;
                 componentIndex++)
            {
                Component component = components[componentIndex];
                if (component == null ||
                    !TryGetExpectedMethod(component, out string expectedMethod))
                {
                    continue;
                }

                if (validatedTriggers.Add(component))
                {
                    ValidateTriggerConfiguration(report, component);
                }

                if (!HasPersistentListener(button, component, expectedMethod) &&
                    !(component is PlayerSessionJoinTrigger &&
                      HasPersistentJoinListener(button, component)))
                {
                    report.AddWarning(
                        $"Button '{button.name}' contains {component.GetType().Name}, but its On Click UnityEvent does not invoke the expected '{expectedMethod}' method on that component. Add the listener or remove the unused component.",
                        button);
                }
            }
        }

        private static bool HasPersistentListener(
            Button button,
            Component target,
            string methodName)
        {
            int listenerCount =
                button.onClick.GetPersistentEventCount();
            for (int listenerIndex = 0;
                 listenerIndex < listenerCount;
                 listenerIndex++)
            {
                if (button.onClick.GetPersistentTarget(listenerIndex) == target &&
                    string.Equals(
                        button.onClick.GetPersistentMethodName(listenerIndex),
                        methodName,
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasPersistentJoinListener(
            Button button,
            Component target)
        {
            return HasPersistentListener(
                    button,
                    target,
                    nameof(PlayerSessionJoinTrigger.Invoke)) ||
                HasPersistentListener(
                    button,
                    target,
                    nameof(PlayerSessionJoinTrigger.InvokeFromDevice));
        }

        private static void ValidateTriggerConfiguration(
            FrameworkAuthoringValidationReport report,
            Component component)
        {
            if (component is PlayerSessionJoinTrigger joinTrigger &&
                !joinTrigger.TryValidateBindingScope(out string joinIssue))
            {
                report.AddError(
                    $"Player Session Join trigger '{joinTrigger.name}' is misconfigured. {joinIssue}",
                    joinTrigger);
                return;
            }

            if (component is PlayerSessionCommandTriggerBase selectionCommand)
            {
                if (!selectionCommand.TryValidateConfiguration(out string commandIssue))
                {
                    report.AddError(
                        $"Actor selection command '{selectionCommand.name}' is misconfigured. {commandIssue}",
                        selectionCommand);
                    return;
                }

                ActorProfile selectedProfile =
                    GetSelectedActorProfile(selectionCommand);
                if (selectedProfile != null)
                {
                    report.AddRange(
                        PlayerActorSelectionAuthoringValidator.ValidateActorProfile(
                            selectedProfile,
                            false,
                            report.ValidationMode));
                }

                return;
            }

            if (component is ActivityRequestTrigger activityRequest &&
                activityRequest.TargetActivity == null)
            {
                report.AddError(
                    $"Activity Request trigger '{activityRequest.name}' requires an explicit Target Activity.",
                    activityRequest);
            }
        }

        private static ActorProfile GetSelectedActorProfile(
            PlayerSessionCommandTriggerBase selectionCommand)
        {
            if (selectionCommand is PlayerSessionSelectActorCommandTrigger select)
            {
                return select.ActorProfile;
            }

            if (selectionCommand is PlayerSessionReplaceActorSelectionCommandTrigger replace)
            {
                return replace.ActorProfile;
            }

            return null;
        }

        private static void ValidateUnexpectedButtonTarget(
            FrameworkAuthoringValidationReport report,
            Button button,
            Component target,
            IReadOnlyDictionary<Component, HashSet<Button>> triggerReferences)
        {
            if (button == null || target == null)
            {
                return;
            }

            Button targetButton = target.GetComponent<Button>();
            if (targetButton == null ||
                targetButton == button ||
                button.transform.IsChildOf(target.transform) ||
                target.transform.IsChildOf(button.transform))
            {
                return;
            }

            if (triggerReferences.TryGetValue(
                    target,
                    out HashSet<Button> referencingButtons) &&
                referencingButtons.Count > 1)
            {
                report.AddInfo(
                    $"Button '{button.name}' shares {target.GetType().Name} on another Button ('{targetButton.name}') with {DescribeButtons(referencingButtons)}. Shared triggers can be intentional; confirm the same Activity or Session command is correct for every listed Button. For per-button behavior, use a trigger owned by that Button.",
                    button);
                return;
            }

            report.AddWarning(
                $"Button '{button.name}' targets {target.GetType().Name} on another Button ('{targetButton.name}'). This may be a listener left over from duplicating a control. Bind this Button to its own trigger, or move an intentional shared trigger to a common owner outside the buttons.",
                button);
        }

        private static string DescribeButtons(
            IEnumerable<Button> buttons)
        {
            var names = new List<string>();
            foreach (Button button in buttons)
            {
                if (button != null)
                {
                    names.Add(button.name);
                }
            }

            names.Sort(StringComparer.Ordinal);
            return $"Buttons [{string.Join(", ", names)}]";
        }

        private static bool TryGetExpectedMethod(
            Component component,
            out string methodName)
        {
            if (component is PlayerSessionJoinTrigger)
            {
                methodName = nameof(PlayerSessionJoinTrigger.Invoke);
                return true;
            }

            if (IsActorSelectionCommand(component))
            {
                methodName = nameof(PlayerSessionCommandTriggerBase.Invoke);
                return true;
            }

            if (component is ActivityRequestTrigger)
            {
                methodName = nameof(ActivityRequestTrigger.RequestActivity);
                return true;
            }

            methodName = string.Empty;
            return false;
        }

        private static bool TryGetStage(
            Component target,
            string methodName,
            out FlowStage stage)
        {
            if (target is PlayerSessionJoinTrigger &&
                (string.Equals(
                     methodName,
                     nameof(PlayerSessionJoinTrigger.Invoke),
                     StringComparison.Ordinal) ||
                 string.Equals(
                     methodName,
                     nameof(PlayerSessionJoinTrigger.InvokeFromDevice),
                     StringComparison.Ordinal)))
            {
                stage = FlowStage.Join;
                return true;
            }

            if (IsActorSelectionCommand(target) &&
                string.Equals(
                    methodName,
                    nameof(PlayerSessionCommandTriggerBase.Invoke),
                    StringComparison.Ordinal))
            {
                stage = FlowStage.ActorSelection;
                return true;
            }

            if (target is ActivityRequestTrigger &&
                string.Equals(
                    methodName,
                    nameof(ActivityRequestTrigger.RequestActivity),
                    StringComparison.Ordinal))
            {
                stage = FlowStage.ActivityRequest;
                return true;
            }

            stage = default;
            return false;
        }

        private static bool IsActorSelectionCommand(Component component)
        {
            return component is PlayerSessionSelectActorCommandTrigger ||
                component is PlayerSessionDefaultActorSelectionCommandTrigger ||
                component is PlayerSessionReplaceActorSelectionCommandTrigger ||
                component is PlayerSessionClearActorSelectionCommandTrigger;
        }

        private enum FlowStage
        {
            Join,
            ActorSelection,
            ActivityRequest
        }
    }
}
