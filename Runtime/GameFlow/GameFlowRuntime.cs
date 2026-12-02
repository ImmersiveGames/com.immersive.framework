using System.Threading.Tasks;
using Immersive.Foundation.Events;
using Immersive.Framework.Authoring;
using Immersive.Framework.ActivityFlow;
using Immersive.Framework.ActivityRestart;
using System;
using Immersive.Framework.RouteLifecycle;
using Immersive.Framework.ApiStatus;
using Immersive.Framework.RuntimeContent;
using Immersive.Framework.CycleReset;
using Immersive.Framework.Gate;
using Immersive.Framework.Transition;
using Immersive.Framework.TransitionEffects;
using Immersive.Framework.Loading;
using Immersive.Framework.Common;
using Immersive.Framework.PlayerParticipation;
using Immersive.Framework.GameFlow.Diagnostics;
using Immersive.Framework.Pause;
using Immersive.Framework.SceneLifecycle;
using UnityEngine;

namespace Immersive.Framework.GameFlow
{
    /// <summary>
    /// Minimal owner for the game-flow route handoff.
    /// It accepts route and activity requests and delegates route startup to Route Lifecycle.
    /// </summary>
    [FrameworkApiStatus(FrameworkApiStatus.Internal, "Runtime implementation detail; not game-facing API.")]
    internal sealed partial class GameFlowRuntime
    {
        private readonly RouteLifecycleRuntime _routeLifecycleRuntime;
        private readonly EventBus<ActivityReadinessUpdate> _activityReadinessUpdates = new EventBus<ActivityReadinessUpdate>();
        private RouteLifecycleStartResult _currentRouteLifecycleResult;
        private bool _hasCurrentFlowContext;
        private readonly ITransitionOrchestrator _transitionOrchestrator;
        private int _transitionRequestSequence;
        private bool _routeRequestInFlight;
        private bool _activityRequestInFlight;
        private bool _cycleResetRequestInFlight;
        private GateSnapshot _transitionGateSnapshot;
        private TransitionGateMode _transitionGateMode;

        internal bool HasLifecycleRequestInFlight => _routeRequestInFlight
            || _activityRequestInFlight
            || _cycleResetRequestInFlight;

        /// <summary>
        /// Canonical Transition Gate residual state only.
        /// Does not include Activity Entry Readiness Recovery / reveal recovery blockers.
        /// </summary>
        internal GateSnapshot CurrentTransitionGateSnapshot =>
            _transitionGateSnapshot;

        internal TransitionGateMode CurrentTransitionGateMode => _transitionGateMode;

        internal RouteLifecycleRuntime CurrentRouteLifecycleRuntime =>
            _hasCurrentFlowContext ? _routeLifecycleRuntime : null;

        internal RouteAsset CurrentRoute =>
            _hasCurrentFlowContext ? _routeLifecycleRuntime.CurrentRoute : null;

        internal ActivityAsset CurrentActivity =>
            _hasCurrentFlowContext ? _routeLifecycleRuntime.CurrentActivity : null;

        internal ActivityReadinessOccurrence CurrentOccurrence =>
            _hasCurrentFlowContext ? _routeLifecycleRuntime.CurrentOccurrence : default;

        internal bool TryGetCurrentRouteLifecycleResult(out RouteLifecycleStartResult result)
        {
            result = _currentRouteLifecycleResult;
            return _hasCurrentFlowContext;
        }

        internal async Task<RouteExitResult> ExitRouteForControlledStopAsync(
            string source,
            string reason)
        {
            RouteExitResult result = await _routeLifecycleRuntime
                .ExitCurrentRouteForControlledStopAsync(source, reason);
            if (result.Completed || !result.HasRoute)
            {
                _currentRouteLifecycleResult = default;
                _hasCurrentFlowContext = false;
            }

            return result;
        }

        internal IEventBinding SubscribeActivityReadinessUpdates(Action<ActivityReadinessUpdate> handler)
        {
            return _activityReadinessUpdates.Subscribe(handler);
        }

        private void HandleActivityReadinessUpdate(ActivityReadinessUpdate update)
        {
            if (!_hasCurrentFlowContext || !update.IsValid || !ReferenceEquals(update.Activity, CurrentActivity) ||
                !CurrentOccurrence.Matches(update.Activity, update.Occurrence.TransitionSequence) ||
                !_routeLifecycleRuntime.TryGetCurrentRouteResult(out RouteLifecycleStartResult current)) return;
            SetCurrentFlowContext(current);
            _activityReadinessUpdates.Publish(update);
        }

        internal GameFlowRuntime(
            RuntimeContentRuntime runtimeContentRuntime,
            IRouteRuntimePort routeRuntime,
            IActivityRuntimePort activityRuntime,
            IRouteCycleResetRuntimePort routeCycleResetRuntime,
            IActivityCycleResetRuntimePort activityCycleResetRuntime,
            IActivityRestartRuntimePort activityRestartRuntime,
            SceneLifecycleRuntime sceneLifecycleRuntime = null)
            : this(
                runtimeContentRuntime,
                NoOpTransitionOrchestrator.Instance,
                routeRuntime,
                activityRuntime,
                routeCycleResetRuntime,
                activityCycleResetRuntime,
                activityRestartRuntime,
                sceneLifecycleRuntime)
        {
        }

        internal GameFlowRuntime(
            RuntimeContentRuntime runtimeContentRuntime,
            ITransitionOrchestrator transitionOrchestrator,
            IRouteRuntimePort routeRuntime,
            IActivityRuntimePort activityRuntime,
            IRouteCycleResetRuntimePort routeCycleResetRuntime,
            IActivityCycleResetRuntimePort activityCycleResetRuntime,
            IActivityRestartRuntimePort activityRestartRuntime,
            SceneLifecycleRuntime sceneLifecycleRuntime = null)
        {
            _transitionOrchestrator = transitionOrchestrator ?? throw new ArgumentNullException(nameof(transitionOrchestrator));
            _routeLifecycleRuntime = new RouteLifecycleRuntime(
                runtimeContentRuntime ?? throw new ArgumentNullException(nameof(runtimeContentRuntime)),
                sceneLifecycleRuntime);
            _routeLifecycleRuntime.SubscribeActivityReadinessUpdates(HandleActivityReadinessUpdate);
        }

        internal void SetActivityContentExecutionParticipantSource(IActivityContentExecutionParticipantSource participantSource)
        {
            _routeLifecycleRuntime.SetActivityContentExecutionParticipantSource(participantSource);
        }

        internal void AttachActivityEntryCompletionReceiver(
            IActivityContentEntryCompletionReceiver receiver)
        {
            _routeLifecycleRuntime.AttachActivityEntryCompletionReceiver(receiver);
        }

        internal bool SetRoutePlayerSpatialEntryParticipant(
            IRoutePlayerSpatialEntryLifecycleParticipant participant,
            out string issue)
        {
            return _routeLifecycleRuntime.SetPlayerSpatialEntryParticipant(
                participant,
                out issue);
        }

        internal void SetPauseActivityBindingLifecycle(
            PauseActivityBindingRuntimeHostModule lifecycle)
        {
            _routeLifecycleRuntime.SetPauseActivityBindingLifecycle(lifecycle);
        }

        internal void SetPauseActivityLifecyclePort(
            IPauseActivityLifecyclePort port)
        {
            _routeLifecycleRuntime.SetPauseActivityLifecyclePort(port);
        }

        internal void SetCycleResetParticipantSource(ICycleResetParticipantSource participantSource)
        {
            _routeLifecycleRuntime.SetCycleResetParticipantSource(participantSource);
        }

        internal ActivityOperationResult PreviewActivityOperation(
            ActivityOperationKind operationKind,
            ActivityAsset previousActivity,
            ActivityAsset targetActivity,
            ActivityVisualTransitionMode visualMode,
            string source,
            string reason)
        {
            return _routeLifecycleRuntime.PreviewActivityOperation(
                operationKind,
                previousActivity,
                targetActivity,
                visualMode,
                source.NormalizeTextOrFallback("Unknown"),
                reason.NormalizeTextOrFallback("None"));
        }

        internal async Task<FrameworkGameFlowStartResult> StartAsync(GameApplicationAsset gameApplication)
        {
            if (gameApplication == null)
            {
                return FrameworkGameFlowStartResult.Failed("Game Application is missing.");
            }

            var startupRoute = gameApplication.StartupRoute;
            if (startupRoute == null)
            {
                return FrameworkGameFlowStartResult.Failed("Startup Route is missing.");
            }

            if (!startupRoute.HasPrimaryScene)
            {
                return FrameworkGameFlowStartResult.Failed("Startup Route Primary Scene is missing.");
            }

            if (startupRoute.HasStartupActivity &&
                !TryValidateActivityEntryReadinessConfiguration(
                    startupRoute.StartupActivity,
                    ResolveRouteTransitionGateMode(startupRoute),
                    hasVisualCover: true,
                    out string startupReadinessIssue))
            {
                return FrameworkGameFlowStartResult.Failed(
                    "Startup Route Activity readiness configuration is invalid. " + startupReadinessIssue);
            }

            if (!startupRoute.HasStartupActivity ||
                startupRoute.StartupActivity.EntryReadinessPolicy ==
                ActivityEntryReadinessPolicy.ObserveOnly)
            {
                var observedRouteLifecycleResult = startupRoute.HasStartupActivity
                    ? await StartRouteCoreAsync(
                        startupRoute,
                        "GameApplication",
                        "startup",
                        NoOpFrameworkLoadingProgressReporter.Instance,
                        () => ConfigureActivityPlayerRelocation(
                            "GameApplication",
                            "startup"))
                    : await StartRouteCoreAsync(
                        startupRoute,
                        "GameApplication",
                        "startup");
                if (!observedRouteLifecycleResult.Started)
                {
                    return FrameworkGameFlowStartResult.Failed(observedRouteLifecycleResult.Message);
                }

                SetCurrentFlowContext(observedRouteLifecycleResult);
                ReleaseActivityEntryReadinessRecoveryGate();
                if (observedRouteLifecycleResult.HasPostCommitCompositionFailure ||
                    observedRouteLifecycleResult.ActivityFlowResult.HasPostCommitCompositionFailure)
                {
                    return FrameworkGameFlowStartResult.FailedCommittedDestination(
                        "Startup Route committed, but its Object Entry composition lifecycle did not complete. " +
                        observedRouteLifecycleResult.Message,
                        startupRoute,
                        observedRouteLifecycleResult,
                        ActivityEntryReadinessExecutionStatus.Unknown);
                }
                return FrameworkGameFlowStartResult.StartedWith(
                    startupRoute,
                    observedRouteLifecycleResult);
            }

            _routeRequestInFlight = true;
            TransitionOperationId operationId = default;
            try
            {
                operationId = CreateTransitionOperationId(TransitionScope.Startup);
                var transitionGateMode = ResolveRouteTransitionGateMode(startupRoute);
                var transitionGateSnapshot = ApplyTransitionGate(
                    operationId,
                    TransitionKind.RouteStartup,
                    transitionGateMode,
                    "GameApplication",
                    "startup");
                var transitionBefore = await ExecuteTransitionAsync(
                    TransitionRequest.Before(
                        operationId,
                        TransitionScope.Startup,
                        "GameApplication",
                        "startup",
                        null,
                        startupRoute,
                        null,
                        startupRoute.StartupActivity));
                if (!TryAcceptTransitionPhase(
                        transitionBefore,
                        "Before",
                        out string startupBeforeIssue))
                {
                    ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                    return CreatePreCommitStartupTransitionFailure(
                        startupBeforeIssue,
                        startupRoute,
                        transitionBefore);
                }

                var routeLifecycleResult = await StartRouteCoreAsync(
                    startupRoute,
                    "GameApplication",
                    "startup",
                    NoOpFrameworkLoadingProgressReporter.Instance,
                    () => ConfigureActivityPlayerRelocation(
                        "GameApplication",
                        "startup"));
                if (!routeLifecycleResult.Started)
                {
                    await ExecuteTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Startup,
                            "GameApplication",
                            "startup",
                            null,
                            startupRoute,
                            null,
                            routeLifecycleResult.ActivityFlowResult.Activity));
                    ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                    return FrameworkGameFlowStartResult.Failed(routeLifecycleResult.Message);
                }

                if (!TryPrepareActivityEntryReadinessExecution(
                        startupRoute.StartupActivity,
                        routeLifecycleResult.ActivityFlowResult,
                        transitionGateMode,
                        requiresVisualCover: true,
                        out ActivityEntryReadinessExecutionResult readinessExecution))
                {
                    ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                    return FrameworkGameFlowStartResult.Failed(readinessExecution.Reason);
                }

                TransitionResult transitionAfter;
                if (readinessExecution.Policy == ActivityEntryReadinessPolicy.WaitVisible)
                {
                    transitionAfter = await ExecuteTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Startup,
                            "GameApplication",
                            "startup",
                            null,
                            startupRoute,
                            null,
                            routeLifecycleResult.ActivityFlowResult.Activity));
                    if (!TryAcceptTransitionPhase(
                            transitionAfter,
                            "After",
                            out string startupAfterVisibleIssue))
                    {
                        if (_routeLifecycleRuntime.TryGetCurrentRouteResult(
                                out RouteLifecycleStartResult committedVisibleRoute) &&
                            committedVisibleRoute.Started &&
                            ReferenceEquals(committedVisibleRoute.Route, startupRoute))
                        {
                            routeLifecycleResult = committedVisibleRoute;
                        }

                        ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                        readinessExecution = readinessExecution.WithPresentation(
                            revealOccurred: false,
                            loadingReleased: false,
                            transitionGateReleased: true,
                            recoveryGateApplied: true);
                        return CreateCommittedStartupRevealFailure(
                            startupAfterVisibleIssue,
                            startupRoute,
                            routeLifecycleResult,
                            transitionAfter,
                            readinessExecution);
                    }

                    readinessExecution = await WaitForPreparedActivityEntryReadinessAsync(
                        readinessExecution,
                        operationId,
                        startupRoute);
                }
                else
                {
                    readinessExecution = await WaitForPreparedActivityEntryReadinessAsync(
                        readinessExecution,
                        operationId,
                        startupRoute);
                    transitionAfter = readinessExecution.IsReady
                        ? await ExecuteTransitionAsync(
                            TransitionRequest.After(
                                operationId,
                                TransitionScope.Startup,
                                "GameApplication",
                                "startup",
                                null,
                                startupRoute,
                                null,
                                readinessExecution.ActivityFlowResult.Activity))
                        : default;
                    if (transitionAfter.IsValid &&
                        !TryAcceptTransitionPhase(
                            transitionAfter,
                            "After",
                            out string startupAfterCoveredIssue))
                    {
                        if (_routeLifecycleRuntime.TryGetCurrentRouteResult(
                                out RouteLifecycleStartResult committedCoveredRoute) &&
                            committedCoveredRoute.Started &&
                            ReferenceEquals(committedCoveredRoute.Route, startupRoute))
                        {
                            routeLifecycleResult = committedCoveredRoute;
                        }

                        ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                        readinessExecution = readinessExecution.WithPresentation(
                            revealOccurred: false,
                            loadingReleased: false,
                            transitionGateReleased: true,
                            recoveryGateApplied: true);
                        return CreateCommittedStartupRevealFailure(
                            startupAfterCoveredIssue,
                            startupRoute,
                            routeLifecycleResult,
                            transitionAfter,
                            readinessExecution);
                    }
                }

                if (_routeLifecycleRuntime.TryGetCurrentRouteResult(
                        out RouteLifecycleStartResult currentRouteResult) &&
                    currentRouteResult.Started &&
                    ReferenceEquals(currentRouteResult.Route, startupRoute))
                {
                    routeLifecycleResult = currentRouteResult;
                }

                ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                readinessExecution = readinessExecution.WithPresentation(
                    readinessExecution.Policy != ActivityEntryReadinessPolicy.WaitCovered ||
                    readinessExecution.IsReady,
                    loadingReleased: false,
                    transitionGateReleased: true,
                    recoveryGateApplied: readinessExecution.IsFailure);
                if (readinessExecution.IsFailure)
                {
                    ApplyActivityEntryReadinessRecoveryGate(
                        readinessExecution,
                        "GameApplication",
                        "startup");
                    return FrameworkGameFlowStartResult.FailedCommittedDestination(
                        "Game Flow Startup committed the Startup Route but Startup Activity entry readiness did not complete. " +
                        readinessExecution.ToDiagnosticString() +
                        (routeLifecycleResult.HasPostCommitCompositionFailure
                            ? " " + routeLifecycleResult.Message
                            : string.Empty),
                        startupRoute,
                        routeLifecycleResult,
                        readinessExecution.Status);
                }

                ReleaseActivityEntryReadinessRecoveryGate();
                SetCurrentFlowContext(routeLifecycleResult);
                if (routeLifecycleResult.HasPostCommitCompositionFailure)
                {
                    return FrameworkGameFlowStartResult.FailedCommittedDestination(
                        "Startup Route committed, but its Object Entry composition lifecycle did not complete. " +
                        routeLifecycleResult.Message,
                        startupRoute,
                        routeLifecycleResult,
                        readinessExecution.Status);
                }
                return FrameworkGameFlowStartResult.StartedWith(startupRoute, routeLifecycleResult);
            }
            finally
            {
                ReleaseTransitionGateIfStillActive();
                _routeRequestInFlight = false;
                CompleteActivityEntryReadinessActiveOperation(operationId);
            }
        }

        internal async Task<FrameworkRouteRequestResult> RequestRouteAsync(
            RouteAsset targetRoute,
            string source,
            string reason)
        {
            return await RequestRouteAsync(
                targetRoute,
                source,
                reason,
                beforeRouteLifecycle: null,
                afterRouteLifecycle: null);
        }

        internal Task<FrameworkRouteRequestResult> RequestRouteAsync(
            RouteAsset targetRoute,
            string source,
            string reason,
            Func<Awaitable> beforeRouteLifecycle,
            Func<Awaitable> afterRouteLifecycle)
        {
            return RequestRouteAsync(
                targetRoute,
                source,
                reason,
                beforeRouteLifecycle,
                afterRouteLifecycle,
                NoOpFrameworkLoadingProgressReporter.Instance);
        }

        internal async Task<FrameworkRouteRequestResult> RequestRouteAsync(
            RouteAsset targetRoute,
            string source,
            string reason,
            Func<Awaitable> beforeRouteLifecycle,
            Func<Awaitable> afterRouteLifecycle,
            IFrameworkLoadingProgressReporter progressReporter)
        {
            string resolvedSource = source.NormalizeTextOrFallback("Unknown");
            string resolvedReason = reason.NormalizeTextOrFallback("None");

            if (targetRoute == null)
            {
                return FrameworkRouteRequestResult.FailedInvalidConfig(
                    "Route Request failed. Target Route is missing.",
                    null,
                    resolvedSource,
                    resolvedReason);
            }

            if (!targetRoute.HasPrimaryScene)
            {
                return FrameworkRouteRequestResult.FailedInvalidConfig(
                    $"Route Request failed. Target Route '{targetRoute.RouteName}' has no Primary Scene.",
                    targetRoute,
                    resolvedSource,
                    resolvedReason);
            }

            await InterruptActiveActivityEntryReadinessForRouteReplacementAsync(targetRoute);

            var gateEvaluation = EvaluateLifecycleRequestAdmission("RouteRequest", resolvedSource, resolvedReason);
            if (!gateEvaluation.IsAllowed)
            {
                return FrameworkRouteRequestResult.IgnoredBlockedByGate(
                    targetRoute,
                    resolvedSource,
                    resolvedReason,
                    gateEvaluation,
                    CreateBlockedTransitionGateDiagnostics(gateEvaluation));
            }

            if (_routeLifecycleRuntime.IsRouteActive(targetRoute))
            {
                return FrameworkRouteRequestResult.IgnoredAlreadyActive(targetRoute, resolvedSource, resolvedReason);
            }

            if (targetRoute.HasStartupActivity &&
                !TryValidateActivityEntryReadinessConfiguration(
                    targetRoute.StartupActivity,
                    ResolveRouteTransitionGateMode(targetRoute),
                    hasVisualCover: true,
                    out string startupReadinessIssue))
            {
                return FrameworkRouteRequestResult.FailedInvalidConfig(
                    "Route Startup Activity readiness configuration is invalid. " + startupReadinessIssue,
                    targetRoute,
                    resolvedSource,
                    resolvedReason);
            }

            var previousRoute = _routeLifecycleRuntime.CurrentRoute;
            var previousActivity = _routeLifecycleRuntime.CurrentActivity;
            ActivityPlayerLifecycleAdmissionResult
                routeStartupPlayerAdmissionPreparation =
                    PrepareRouteStartupPlayerLifecycleAdmission(
                        previousRoute,
                        targetRoute,
                        previousActivity,
                        resolvedSource,
                        resolvedReason);
            if (routeStartupPlayerAdmissionPreparation == null ||
                !routeStartupPlayerAdmissionPreparation.ReadyForTransition)
            {
                return FrameworkRouteRequestResult.FailedInvalidConfig(
                    routeStartupPlayerAdmissionPreparation != null
                        ? routeStartupPlayerAdmissionPreparation.ToDiagnosticString()
                        : "Route Startup Activity Player lifecycle admission returned no preparation result.",
                    targetRoute,
                    resolvedSource,
                    resolvedReason);
            }

            ActivityPlayerLifecycleAdmissionResult
                routeStartupPlayerAdmissionAuthorization = null;
            _routeRequestInFlight = true;
            TransitionOperationId operationId = default;
            TransitionGateDiagnostics transitionGateDiagnostics = default;
            try
            {
                operationId = CreateTransitionOperationId(TransitionScope.Route);
                var transitionGateMode = ResolveRouteTransitionGateMode(targetRoute);
                var transitionGateSnapshot = ApplyTransitionGate(
                    operationId,
                    TransitionKind.RouteSwitch,
                    transitionGateMode,
                    resolvedSource,
                    resolvedReason);
                if (targetRoute.HasStartupActivity)
                {
                    routeStartupPlayerAdmissionAuthorization =
                        AuthorizeActivityPlayerTransition(
                            routeStartupPlayerAdmissionPreparation,
                            resolvedSource,
                            resolvedReason);
                    if (routeStartupPlayerAdmissionAuthorization == null ||
                        !routeStartupPlayerAdmissionAuthorization.ReadyForTransition)
                    {
                        return FrameworkRouteRequestResult.FailedInvalidConfig(
                            routeStartupPlayerAdmissionAuthorization != null
                                ? routeStartupPlayerAdmissionAuthorization.ToDiagnosticString()
                                : "Route Startup Activity Player transition authorization returned no result.",
                            targetRoute,
                            resolvedSource,
                            resolvedReason);
                    }
                }

                var transitionBefore = await ExecuteTransitionAsync(
                    TransitionRequest.Before(
                        operationId,
                        TransitionScope.Route,
                        resolvedSource,
                        resolvedReason,
                        previousRoute,
                        targetRoute,
                        previousActivity,
                        previousActivity));
                if (!TryAcceptTransitionPhase(
                        transitionBefore,
                        "Before",
                        out string routeBeforeIssue))
                {
                    transitionGateDiagnostics = ReleaseTransitionGate(
                        transitionGateMode,
                        transitionGateSnapshot);
                    return CreatePreCommitRouteTransitionFailure(
                        routeBeforeIssue,
                        targetRoute,
                        resolvedSource,
                        resolvedReason,
                        transitionBefore,
                        transitionGateDiagnostics);
                }

                if (beforeRouteLifecycle != null)
                {
                    await beforeRouteLifecycle();
                }

                var routeLifecycleResult =
                    routeStartupPlayerAdmissionAuthorization != null
                        ? await StartRouteCoreAsync(
                            targetRoute,
                            resolvedSource,
                            resolvedReason,
                            progressReporter,
                            () => CommitActivityPlayerLifecycleAdmission(
                                routeStartupPlayerAdmissionAuthorization,
                                resolvedSource,
                                resolvedReason))
                        : await StartRouteCoreAsync(
                            targetRoute,
                            resolvedSource,
                            resolvedReason,
                            progressReporter);

                if (!routeLifecycleResult.Started)
                {
                    RefreshCurrentFlowContext();
                    if (afterRouteLifecycle != null)
                    {
                        await afterRouteLifecycle();
                    }

                    await ExecuteTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Route,
                            resolvedSource,
                            resolvedReason,
                            previousRoute,
                            targetRoute,
                            previousActivity,
                            routeLifecycleResult.ActivityFlowResult.Activity));
                    transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                    return FrameworkRouteRequestResult.FailedInvalidConfig(
                        routeLifecycleResult.Message,
                        targetRoute,
                        resolvedSource,
                        resolvedReason,
                        transitionGateDiagnostics);
                }

                if (!TryPrepareActivityEntryReadinessExecution(
                        targetRoute.StartupActivity,
                        routeLifecycleResult.ActivityFlowResult,
                        transitionGateMode,
                        requiresVisualCover: true,
                        out ActivityEntryReadinessExecutionResult readinessExecution))
                {
                    transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                    return FrameworkRouteRequestResult.FailedInvalidConfig(
                        readinessExecution.Reason,
                        targetRoute,
                        resolvedSource,
                        resolvedReason,
                        transitionGateDiagnostics);
                }

                TransitionResult transitionAfter;
                if (readinessExecution.Policy == ActivityEntryReadinessPolicy.WaitVisible)
                {
                    if (afterRouteLifecycle != null)
                    {
                        await afterRouteLifecycle();
                    }

                    transitionAfter = await ExecuteTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Route,
                            resolvedSource,
                            resolvedReason,
                            previousRoute,
                            targetRoute,
                            previousActivity,
                            routeLifecycleResult.ActivityFlowResult.Activity));
                    if (!TryAcceptTransitionPhase(
                            transitionAfter,
                            "After",
                            out string routeAfterVisibleIssue))
                    {
                        if (_routeLifecycleRuntime.TryGetCurrentRouteResult(
                                out RouteLifecycleStartResult committedVisibleRoute) &&
                            committedVisibleRoute.Started &&
                            ReferenceEquals(committedVisibleRoute.Route, targetRoute))
                        {
                            routeLifecycleResult = committedVisibleRoute;
                        }

                        transitionGateDiagnostics = ReleaseTransitionGate(
                            transitionGateMode,
                            transitionGateSnapshot);
                        readinessExecution = readinessExecution.WithPresentation(
                            revealOccurred: false,
                            loadingReleased: afterRouteLifecycle != null,
                            transitionGateReleased: true,
                            recoveryGateApplied: true);
                        return CreateCommittedRouteRevealFailure(
                            routeAfterVisibleIssue,
                            targetRoute,
                            resolvedSource,
                            resolvedReason,
                            routeLifecycleResult,
                            transitionBefore,
                            transitionAfter,
                            transitionGateDiagnostics,
                            readinessExecution);
                    }

                    readinessExecution = await WaitForPreparedActivityEntryReadinessAsync(
                        readinessExecution,
                        operationId,
                        targetRoute);
                }
                else if (readinessExecution.Policy == ActivityEntryReadinessPolicy.WaitCovered)
                {
                    readinessExecution = await WaitForPreparedActivityEntryReadinessAsync(
                        readinessExecution,
                        operationId,
                        targetRoute);
                    if (readinessExecution.IsReady)
                    {
                        if (afterRouteLifecycle != null)
                        {
                            await afterRouteLifecycle();
                        }

                        transitionAfter = await ExecuteTransitionAsync(
                            TransitionRequest.After(
                                operationId,
                                TransitionScope.Route,
                                resolvedSource,
                                resolvedReason,
                                previousRoute,
                                targetRoute,
                                previousActivity,
                                readinessExecution.ActivityFlowResult.Activity));
                        if (!TryAcceptTransitionPhase(
                                transitionAfter,
                                "After",
                                out string routeAfterCoveredIssue))
                        {
                            if (_routeLifecycleRuntime.TryGetCurrentRouteResult(
                                    out RouteLifecycleStartResult committedCoveredRoute) &&
                                committedCoveredRoute.Started &&
                                ReferenceEquals(committedCoveredRoute.Route, targetRoute))
                            {
                                routeLifecycleResult = committedCoveredRoute;
                            }

                            transitionGateDiagnostics = ReleaseTransitionGate(
                                transitionGateMode,
                                transitionGateSnapshot);
                            readinessExecution = readinessExecution.WithPresentation(
                                revealOccurred: false,
                                loadingReleased: afterRouteLifecycle != null,
                                transitionGateReleased: true,
                                recoveryGateApplied: true);
                            return CreateCommittedRouteRevealFailure(
                                routeAfterCoveredIssue,
                                targetRoute,
                                resolvedSource,
                                resolvedReason,
                                routeLifecycleResult,
                                transitionBefore,
                                transitionAfter,
                                transitionGateDiagnostics,
                                readinessExecution);
                        }
                    }
                    else
                    {
                        transitionAfter = default;
                    }
                }
                else
                {
                    if (afterRouteLifecycle != null)
                    {
                        await afterRouteLifecycle();
                    }

                    transitionAfter = await ExecuteTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Route,
                            resolvedSource,
                            resolvedReason,
                            previousRoute,
                            targetRoute,
                            previousActivity,
                            routeLifecycleResult.ActivityFlowResult.Activity));
                    if (!TryAcceptTransitionPhase(
                            transitionAfter,
                            "After",
                            out string routeAfterObserveIssue))
                    {
                        if (_routeLifecycleRuntime.TryGetCurrentRouteResult(
                                out RouteLifecycleStartResult committedObserveRoute) &&
                            committedObserveRoute.Started &&
                            ReferenceEquals(committedObserveRoute.Route, targetRoute))
                        {
                            routeLifecycleResult = committedObserveRoute;
                        }

                        transitionGateDiagnostics = ReleaseTransitionGate(
                            transitionGateMode,
                            transitionGateSnapshot);
                        readinessExecution = readinessExecution.WithPresentation(
                            revealOccurred: false,
                            loadingReleased: afterRouteLifecycle != null,
                            transitionGateReleased: true,
                            recoveryGateApplied: true);
                        return CreateCommittedRouteRevealFailure(
                            routeAfterObserveIssue,
                            targetRoute,
                            resolvedSource,
                            resolvedReason,
                            routeLifecycleResult,
                            transitionBefore,
                            transitionAfter,
                            transitionGateDiagnostics,
                            readinessExecution);
                    }
                }

                if (_routeLifecycleRuntime.TryGetCurrentRouteResult(
                        out RouteLifecycleStartResult currentRouteResult) &&
                    currentRouteResult.Started &&
                    ReferenceEquals(currentRouteResult.Route, targetRoute))
                {
                    routeLifecycleResult = currentRouteResult;
                }

                var transitionDiagnostics = FrameworkTransitionDiagnostics.Completed(
                    TransitionScope.Route,
                    transitionBefore,
                    transitionAfter);
                transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                readinessExecution = readinessExecution.WithPresentation(
                    readinessExecution.Policy != ActivityEntryReadinessPolicy.WaitCovered ||
                    readinessExecution.IsReady,
                    afterRouteLifecycle != null &&
                    (readinessExecution.Policy != ActivityEntryReadinessPolicy.WaitCovered ||
                     readinessExecution.IsReady),
                    transitionGateReleased: true,
                    recoveryGateApplied: readinessExecution.IsFailure);

                if (readinessExecution.IsSuperseded)
                {
                    if (readinessExecution.Policy ==
                        ActivityEntryReadinessPolicy.WaitCovered &&
                        afterRouteLifecycle != null)
                    {
                        await afterRouteLifecycle();
                        readinessExecution = readinessExecution.WithPresentation(
                            readinessExecution.RevealOccurred,
                            loadingReleased: true,
                            transitionGateReleased:
                                readinessExecution.TransitionGateReleased,
                            recoveryGateApplied: false);
                    }

                    ReleaseActivityEntryReadinessRecoveryGate();
                    return CreateCommittedRouteReadinessResult(
                        readinessExecution,
                        targetRoute,
                        resolvedSource,
                        resolvedReason,
                        routeLifecycleResult,
                        transitionDiagnostics,
                        transitionGateDiagnostics);
                }

                if (readinessExecution.IsFailure)
                {
                    ApplyActivityEntryReadinessRecoveryGate(
                        readinessExecution,
                        resolvedSource,
                        resolvedReason);
                    return CreateCommittedRouteReadinessResult(
                        readinessExecution,
                        targetRoute,
                        resolvedSource,
                        resolvedReason,
                        routeLifecycleResult,
                        transitionDiagnostics,
                        transitionGateDiagnostics);
                }

                ReleaseActivityEntryReadinessRecoveryGate();

                if (!routeStartupPlayerAdmissionPreparation.NotRequired &&
                    !IsRouteStartupPlayerLifecycleCompleted(
                        routeStartupPlayerAdmissionPreparation,
                        out string routeStartupLifecycleIssue))
                {
                    return FrameworkRouteRequestResult.FailedInvalidConfig(
                        "Route Startup Activity Player lifecycle admission did not complete. " +
                        routeStartupLifecycleIssue,
                        targetRoute,
                        resolvedSource,
                        resolvedReason,
                        transitionGateDiagnostics);
                }

                SetCurrentFlowContext(routeLifecycleResult);
                if (routeLifecycleResult.HasPostCommitCompositionFailure)
                {
                    return FrameworkRouteRequestResult.FailedCommittedComposition(
                        routeLifecycleResult.Message,
                        targetRoute,
                        resolvedSource,
                        resolvedReason,
                        routeLifecycleResult,
                        transitionDiagnostics,
                        transitionGateDiagnostics);
                }
                return FrameworkRouteRequestResult.SucceededWith(
                    targetRoute,
                    resolvedSource,
                    resolvedReason,
                    routeLifecycleResult,
                    transitionDiagnostics,
                    transitionGateDiagnostics);
            }
            finally
            {
                RollbackPendingActivityPlayerLifecycleAdmission(
                    routeStartupPlayerAdmissionAuthorization ??
                        routeStartupPlayerAdmissionPreparation,
                    resolvedSource,
                    "route-request-finalization");
                ReleaseTransitionGateIfStillActive();
                _routeRequestInFlight = false;
                CompleteActivityEntryReadinessActiveOperation(operationId);
            }
        }

        internal async Task<FrameworkActivityRequestResult> RequestActivityAsync(
            ActivityAsset targetActivity,
            string source,
            string reason)
        {
            return await RequestActivityAsync(
                targetActivity,
                source,
                reason,
                beforeActivityLifecycle: null,
                afterActivityLifecycle: null);
        }

        internal Task<FrameworkActivityRequestResult> RequestActivityAsync(
            ActivityAsset targetActivity,
            string source,
            string reason,
            Func<Awaitable> beforeActivityLifecycle,
            Func<Awaitable> afterActivityLifecycle)
        {
            return RequestActivityAsync(
                targetActivity,
                source,
                reason,
                beforeActivityLifecycle,
                afterActivityLifecycle,
                NoOpFrameworkLoadingProgressReporter.Instance);
        }

        internal async Task<FrameworkActivityRequestResult> RequestActivityAsync(
            ActivityAsset targetActivity,
            string source,
            string reason,
            Func<Awaitable> beforeActivityLifecycle,
            Func<Awaitable> afterActivityLifecycle,
            IFrameworkLoadingProgressReporter progressReporter)
        {
            string resolvedSource = source.NormalizeTextOrFallback("Unknown");
            string resolvedReason = reason.NormalizeTextOrFallback("None");

            if (targetActivity == null)
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Request failed. Target Activity is missing.",
                    null,
                    resolvedSource,
                    resolvedReason);
            }

            if (!targetActivity.HasValidActivityId)
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Request failed. Target Activity ID is missing or invalid.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason);
            }

            if (!_routeLifecycleRuntime.HasActiveRoute)
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Request failed. No active Route is available.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason);
            }

            await InterruptActiveActivityEntryReadinessForActivityReplacementAsync(targetActivity);

            var gateEvaluation = EvaluateLifecycleRequestAdmission("ActivityRequest", resolvedSource, resolvedReason);
            if (!gateEvaluation.IsAllowed)
            {
                return FrameworkActivityRequestResult.IgnoredBlockedByGate(
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    gateEvaluation,
                    CreateBlockedTransitionGateDiagnostics(gateEvaluation));
            }

            if (_routeLifecycleRuntime.IsActivityActive(targetActivity))
            {
                return FrameworkActivityRequestResult.IgnoredAlreadyActive(targetActivity, resolvedSource, resolvedReason);
            }

            var currentRoute = _routeLifecycleRuntime.CurrentRoute;
            var previousActivity = _routeLifecycleRuntime.CurrentActivity;
            var activityTransitionMode = ResolveActivityTransitionMode(targetActivity);
            var operationKind = ResolveActivityOperationKind(previousActivity, targetActivity);
            var operationPreview = PreviewActivityOperation(
                operationKind,
                previousActivity,
                targetActivity,
                activityTransitionMode,
                resolvedSource,
                resolvedReason);
            if (operationPreview.IsBlocked)
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Request blocked by ActivityOperationPlan. " + operationPreview.ToDiagnosticString(),
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode);
            }

            if (RequiresGameplayReady(targetActivity) &&
                operationPreview.HasUnstagedPreCommitSceneLoads &&
                !operationPreview.RequiresVisualOcclusion)
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    "GameplayReady Activity switches that load scenes active before commit require explicit visual occlusion. Opt staged Activity scenes into activation after Activity commit to use Seamless presentation.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode);
            }

            if (TryConsumeDiagnosticFault(
                    Diagnostics.GameFlowDiagnosticFaultCheckpoint.BeforeLoadingPresentation,
                    "RequestActivity", string.Empty, string.Empty,
                    out string loadingDiagnostic))
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    loadingDiagnostic,
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode);
            }

            if (!TryValidateActivityEntryReadinessConfiguration(
                    targetActivity,
                    ResolveActivityTransitionGateMode(targetActivity),
                    ShouldExecuteActivityTransition(activityTransitionMode),
                    out string activityReadinessIssue))
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Entry Readiness configuration is invalid. " + activityReadinessIssue,
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode);
            }

            ActivityPlayerLifecycleAdmissionResult playerAdmissionPreparation =
                PrepareActivityPlayerLifecycleAdmission(
                    previousActivity,
                    targetActivity,
                    resolvedSource,
                    resolvedReason);
            if (playerAdmissionPreparation == null ||
                !playerAdmissionPreparation.ReadyForTransition)
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    playerAdmissionPreparation != null
                        ? playerAdmissionPreparation.ToDiagnosticString()
                        : "Activity Player lifecycle admission preparation returned no result.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode);
            }

            ActivityPlayerLifecycleAdmissionResult playerAdmissionAuthorization = null;
            _activityRequestInFlight = true;
            TransitionOperationId operationId = default;
            TransitionGateDiagnostics transitionGateDiagnostics = default;
            try
            {
                operationId = CreateTransitionOperationId(TransitionScope.Activity);
                var transitionGateMode = ResolveActivityTransitionGateMode(targetActivity);
                var transitionGateSnapshot = ApplyTransitionGate(
                    operationId,
                    TransitionKind.ActivitySwitch,
                    transitionGateMode,
                    resolvedSource,
                    resolvedReason);
                playerAdmissionAuthorization =
                    AuthorizeActivityPlayerTransition(
                        playerAdmissionPreparation,
                        resolvedSource,
                        resolvedReason);
                if (playerAdmissionAuthorization == null ||
                    !playerAdmissionAuthorization.ReadyForTransition)
                {
                    return FrameworkActivityRequestResult.FailedInvalidConfig(
                        playerAdmissionAuthorization != null
                            ? playerAdmissionAuthorization.ToDiagnosticString()
                            : "Activity Player transition authorization returned no result.",
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        activityTransitionMode);
                }

                var transitionBefore = await ExecuteActivityTransitionAsync(
                    TransitionRequest.Before(
                        operationId,
                        TransitionScope.Activity,
                        resolvedSource,
                        resolvedReason,
                        currentRoute,
                        currentRoute,
                        previousActivity,
                        targetActivity),
                    activityTransitionMode);
                if (!TryAcceptTransitionPhase(
                        transitionBefore,
                        "Before",
                        out string activityBeforeIssue))
                {
                    transitionGateDiagnostics = ReleaseTransitionGate(
                        transitionGateMode,
                        transitionGateSnapshot);
                    return CreatePreCommitActivityTransitionFailure(
                        activityBeforeIssue,
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        transitionBefore,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                }

                if (beforeActivityLifecycle != null)
                {
                    await beforeActivityLifecycle();
                }

                var activityFlowResult = await _routeLifecycleRuntime
                    .StartActivityWithActivationGateAsync(
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        progressReporter,
                        () => CommitActivityPlayerLifecycleAdmission(
                            playerAdmissionAuthorization,
                            resolvedSource,
                            resolvedReason));

                if (CanConsumeCommittedTargetNotReadyFault(
                        targetActivity,
                        activityFlowResult,
                        playerAdmissionAuthorization,
                        out string committedFaultIssue) &&
                    TryConsumeDiagnosticFault(
                        GameFlowDiagnosticFaultCheckpoint.AfterCommitBeforeTargetReadiness,
                        "RequestActivity",
                        playerAdmissionAuthorization.CurrentSnapshot.Token.IsValid
                            ? playerAdmissionAuthorization.CurrentSnapshot.Token.ToString()
                            : string.Empty,
                        string.Empty,
                        out string committedFaultDiagnostic))
                {
                    transitionGateDiagnostics = ReleaseTransitionGate(
                        transitionGateMode, transitionGateSnapshot);
                    var committedTransitionDiagnostics =
                        new FrameworkTransitionDiagnostics(
                            TransitionScope.Activity,
                            transitionBefore,
                            default);
                    string diagnostic =
                        committedFaultDiagnostic.NormalizeTextOrFallback(
                            committedFaultIssue);

                    ApplyActivityEntryReadinessRecoveryGate(
                        new ActivityEntryReadinessExecutionResult(
                            targetActivity.EntryReadinessPolicy,
                            ActivityEntryReadinessExecutionStatus.Failed,
                            ActivityEntryReadinessWaitResult.Failure(
                                CurrentOccurrence,
                                activityFlowResult.ActivityReadinessState,
                                diagnostic,
                                1),
                            activityFlowResult,
                            diagnostic,
                            true),
                        resolvedSource,
                        resolvedReason);

                    return FrameworkActivityRequestResult
                        .FailedCommittedTargetNotReady(
                            diagnostic,
                            targetActivity,
                            resolvedSource,
                            resolvedReason,
                            activityFlowResult,
                            committedTransitionDiagnostics,
                            transitionGateDiagnostics,
                            activityTransitionMode);
                }

                if (!activityFlowResult.Completed)
                {
                    if (afterActivityLifecycle != null)
                    {
                        await afterActivityLifecycle();
                    }

                    TransitionResult failedTransitionAfter = await ExecuteActivityTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Activity,
                            resolvedSource,
                            resolvedReason,
                            currentRoute,
                            currentRoute,
                            previousActivity,
                            activityFlowResult.Activity),
                        activityTransitionMode);
                    transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                    FrameworkTransitionDiagnostics failedTransitionDiagnostics =
                        FrameworkTransitionDiagnostics.Completed(
                            TransitionScope.Activity,
                            transitionBefore,
                            failedTransitionAfter);
                    return FrameworkActivityRequestResult.FailedInvalidConfig(
                        activityFlowResult.Message,
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        activityFlowResult,
                        failedTransitionDiagnostics,
                        transitionGateDiagnostics,
                        activityTransitionMode,
                        GameFlowRequestOperationKind.Activity);
                }

                if (!TryPrepareActivityEntryReadinessExecution(
                        targetActivity,
                        activityFlowResult,
                        transitionGateMode,
                        ShouldExecuteActivityTransition(activityTransitionMode),
                        out ActivityEntryReadinessExecutionResult readinessExecution))
                {
                    transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                    return FrameworkActivityRequestResult.FailedInvalidConfig(
                        readinessExecution.Reason,
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        activityTransitionMode,
                        GameFlowRequestOperationKind.Activity,
                        transitionGateDiagnostics);
                }

                TransitionResult transitionAfter;
                if (readinessExecution.Policy == ActivityEntryReadinessPolicy.WaitVisible)
                {
                    if (afterActivityLifecycle != null)
                    {
                        await afterActivityLifecycle();
                    }

                    transitionAfter = await ExecuteActivityTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Activity,
                            resolvedSource,
                            resolvedReason,
                            currentRoute,
                            currentRoute,
                            previousActivity,
                            activityFlowResult.Activity),
                        activityTransitionMode);
                    if (!TryAcceptTransitionPhase(
                            transitionAfter,
                            "After",
                            out string activityAfterVisibleIssue))
                    {
                        transitionGateDiagnostics = ReleaseTransitionGate(
                            transitionGateMode,
                            transitionGateSnapshot);
                        readinessExecution = readinessExecution.WithPresentation(
                            revealOccurred: false,
                            loadingReleased: afterActivityLifecycle != null,
                            transitionGateReleased: true,
                            recoveryGateApplied: true);
                        return CreateCommittedActivityRevealFailure(
                            activityAfterVisibleIssue,
                            targetActivity,
                            resolvedSource,
                            resolvedReason,
                            activityFlowResult,
                            transitionBefore,
                            transitionAfter,
                            transitionGateDiagnostics,
                            activityTransitionMode,
                            readinessExecution);
                    }

                    readinessExecution = await WaitForPreparedActivityEntryReadinessAsync(
                        readinessExecution,
                        operationId,
                        currentRoute);
                }
                else if (readinessExecution.Policy == ActivityEntryReadinessPolicy.WaitCovered)
                {
                    readinessExecution = await WaitForPreparedActivityEntryReadinessAsync(
                        readinessExecution,
                        operationId,
                        currentRoute);
                    if (readinessExecution.IsReady)
                    {
                        if (afterActivityLifecycle != null)
                        {
                            await afterActivityLifecycle();
                        }

                        transitionAfter = await ExecuteActivityTransitionAsync(
                            TransitionRequest.After(
                                operationId,
                                TransitionScope.Activity,
                                resolvedSource,
                                resolvedReason,
                                currentRoute,
                                currentRoute,
                                previousActivity,
                                readinessExecution.ActivityFlowResult.Activity),
                            activityTransitionMode);
                        if (!TryAcceptTransitionPhase(
                                transitionAfter,
                                "After",
                                out string activityAfterCoveredIssue))
                        {
                            transitionGateDiagnostics = ReleaseTransitionGate(
                                transitionGateMode,
                                transitionGateSnapshot);
                            readinessExecution = readinessExecution.WithPresentation(
                                revealOccurred: false,
                                loadingReleased: afterActivityLifecycle != null,
                                transitionGateReleased: true,
                                recoveryGateApplied: true);
                            return CreateCommittedActivityRevealFailure(
                                activityAfterCoveredIssue,
                                targetActivity,
                                resolvedSource,
                                resolvedReason,
                                readinessExecution.ActivityFlowResult,
                                transitionBefore,
                                transitionAfter,
                                transitionGateDiagnostics,
                                activityTransitionMode,
                                readinessExecution);
                        }
                    }
                    else
                    {
                        transitionAfter = default;
                    }
                }
                else
                {
                    if (afterActivityLifecycle != null)
                    {
                        await afterActivityLifecycle();
                    }

                    transitionAfter = await ExecuteActivityTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Activity,
                            resolvedSource,
                            resolvedReason,
                            currentRoute,
                            currentRoute,
                            previousActivity,
                            activityFlowResult.Activity),
                        activityTransitionMode);
                    if (!TryAcceptTransitionPhase(
                            transitionAfter,
                            "After",
                            out string activityAfterObserveIssue))
                    {
                        transitionGateDiagnostics = ReleaseTransitionGate(
                            transitionGateMode,
                            transitionGateSnapshot);
                        readinessExecution = readinessExecution.WithPresentation(
                            revealOccurred: false,
                            loadingReleased: afterActivityLifecycle != null,
                            transitionGateReleased: true,
                            recoveryGateApplied: true);
                        return CreateCommittedActivityRevealFailure(
                            activityAfterObserveIssue,
                            targetActivity,
                            resolvedSource,
                            resolvedReason,
                            activityFlowResult,
                            transitionBefore,
                            transitionAfter,
                            transitionGateDiagnostics,
                            activityTransitionMode,
                            readinessExecution);
                    }
                }

                var transitionDiagnostics = FrameworkTransitionDiagnostics.Completed(
                    TransitionScope.Activity,
                    transitionBefore,
                    transitionAfter);
                transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                readinessExecution = readinessExecution.WithPresentation(
                    readinessExecution.Policy != ActivityEntryReadinessPolicy.WaitCovered ||
                    readinessExecution.IsReady,
                    afterActivityLifecycle != null &&
                    (readinessExecution.Policy != ActivityEntryReadinessPolicy.WaitCovered ||
                     readinessExecution.IsReady),
                    transitionGateReleased: true,
                    recoveryGateApplied: readinessExecution.IsFailure);

                if (readinessExecution.IsSuperseded)
                {
                    if (readinessExecution.Policy ==
                        ActivityEntryReadinessPolicy.WaitCovered &&
                        afterActivityLifecycle != null)
                    {
                        await afterActivityLifecycle();
                        readinessExecution = readinessExecution.WithPresentation(
                            readinessExecution.RevealOccurred,
                            loadingReleased: true,
                            transitionGateReleased:
                                readinessExecution.TransitionGateReleased,
                            recoveryGateApplied: false);
                    }

                    ReleaseActivityEntryReadinessRecoveryGate();
                    return CreateCommittedActivityReadinessResult(
                        readinessExecution,
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        transitionDiagnostics,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                }

                if (readinessExecution.IsFailure)
                {
                    ApplyActivityEntryReadinessRecoveryGate(
                        readinessExecution,
                        resolvedSource,
                        resolvedReason);
                    return CreateCommittedActivityReadinessResult(
                        readinessExecution,
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        transitionDiagnostics,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                }

                activityFlowResult = readinessExecution.ActivityFlowResult;
                ReleaseActivityEntryReadinessRecoveryGate();
                RefreshCurrentFlowContext();
                return FrameworkActivityRequestResult.SucceededWith(
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    activityFlowResult,
                    transitionDiagnostics,
                    transitionGateDiagnostics: transitionGateDiagnostics,
                    activityTransitionMode: activityTransitionMode);
            }
            finally
            {
                RollbackPendingActivityPlayerLifecycleAdmission(
                    playerAdmissionAuthorization ?? playerAdmissionPreparation,
                    resolvedSource,
                    "activity-request-finalization");
                ReleaseTransitionGateIfStillActive();
                _activityRequestInFlight = false;
                CompleteActivityEntryReadinessActiveOperation(operationId);
            }
        }

        internal async Task<FrameworkActivityRequestResult> ClearActivityAsync(string source, string reason)
        {
            return await ClearActivityAsync(source, reason, beforeActivityLifecycle: null, afterActivityLifecycle: null);
        }

        internal Task<FrameworkActivityRequestResult> ClearActivityAsync(
            string source,
            string reason,
            Func<Awaitable> beforeActivityLifecycle,
            Func<Awaitable> afterActivityLifecycle)
        {
            return ClearActivityAsync(
                source,
                reason,
                beforeActivityLifecycle,
                afterActivityLifecycle,
                NoOpFrameworkLoadingProgressReporter.Instance);
        }

        internal async Task<FrameworkActivityRequestResult> ClearActivityAsync(
            string source,
            string reason,
            Func<Awaitable> beforeActivityLifecycle,
            Func<Awaitable> afterActivityLifecycle,
            IFrameworkLoadingProgressReporter progressReporter)
        {
            string resolvedSource = source.NormalizeTextOrFallback("Unknown");
            string resolvedReason = reason.NormalizeTextOrFallback("None");

            if (!_routeLifecycleRuntime.HasActiveRoute)
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Request failed. No active Route is available.",
                    null,
                    resolvedSource,
                    resolvedReason,
                    ActivityVisualTransitionMode.Seamless,
                    GameFlowRequestOperationKind.ActivityClear);
            }

            await InterruptActiveActivityEntryReadinessForActivityClearAsync();

            var gateEvaluation = EvaluateLifecycleRequestAdmission("ClearActivityRequest", resolvedSource, resolvedReason);
            if (!gateEvaluation.IsAllowed)
            {
                return FrameworkActivityRequestResult.IgnoredBlockedByGate(
                    null,
                    resolvedSource,
                    resolvedReason,
                    gateEvaluation,
                    CreateBlockedTransitionGateDiagnostics(gateEvaluation),
                    GameFlowRequestOperationKind.ActivityClear);
            }

            if (!_routeLifecycleRuntime.HasActiveActivity)
            {
                return FrameworkActivityRequestResult.IgnoredNoActiveActivity(resolvedSource, resolvedReason);
            }

            var currentRoute = _routeLifecycleRuntime.CurrentRoute;
            var previousActivity = _routeLifecycleRuntime.CurrentActivity;
            var activityTransitionMode = ResolveActivityTransitionMode(previousActivity);
            var operationPreview = PreviewActivityOperation(
                ActivityOperationKind.Clear,
                previousActivity,
                null,
                activityTransitionMode,
                resolvedSource,
                resolvedReason);
            if (operationPreview.IsBlocked)
            {
                return FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Clear blocked by ActivityOperationPlan. " + operationPreview.ToDiagnosticString(),
                    null,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode,
                    GameFlowRequestOperationKind.ActivityClear);
            }

            _activityRequestInFlight = true;
            TransitionGateDiagnostics transitionGateDiagnostics = default;
            try
            {
                var operationId = CreateTransitionOperationId(TransitionScope.ActivityClear);
                var transitionGateMode = ResolveActivityTransitionGateMode(previousActivity);
                var transitionGateSnapshot = ApplyTransitionGate(
                    operationId,
                    TransitionKind.ActivityClear,
                    transitionGateMode,
                    resolvedSource,
                    resolvedReason);
                var transitionBefore = await ExecuteActivityTransitionAsync(
                    TransitionRequest.Before(
                        operationId,
                        TransitionScope.ActivityClear,
                        resolvedSource,
                        resolvedReason,
                        currentRoute,
                        currentRoute,
                        previousActivity,
                        null),
                    activityTransitionMode);
                if (!TryAcceptTransitionPhase(
                        transitionBefore,
                        "Before",
                        out string clearBeforeIssue))
                {
                    transitionGateDiagnostics = ReleaseTransitionGate(
                        transitionGateMode,
                        transitionGateSnapshot);
                    return CreatePreCommitClearTransitionFailure(
                        clearBeforeIssue,
                        previousActivity,
                        resolvedSource,
                        resolvedReason,
                        transitionBefore,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                }

                if (beforeActivityLifecycle != null)
                {
                    await beforeActivityLifecycle();
                }

                var activityFlowResult = await _routeLifecycleRuntime.ClearActivityAsync(resolvedSource, resolvedReason, progressReporter);

                if (afterActivityLifecycle != null)
                {
                    await afterActivityLifecycle();
                }

                var transitionAfter = await ExecuteActivityTransitionAsync(
                    TransitionRequest.After(
                        operationId,
                        TransitionScope.ActivityClear,
                        resolvedSource,
                        resolvedReason,
                        currentRoute,
                        currentRoute,
                        previousActivity,
                        activityFlowResult.Activity),
                    activityTransitionMode);
                var transitionDiagnostics = FrameworkTransitionDiagnostics.Completed(
                    TransitionScope.ActivityClear,
                    transitionBefore,
                    transitionAfter);
                transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);

                if (!activityFlowResult.Completed)
                {
                    return FrameworkActivityRequestResult.FailedInvalidConfig(
                        activityFlowResult.Message,
                        null,
                        resolvedSource,
                        resolvedReason,
                        activityFlowResult,
                        transitionDiagnostics,
                        transitionGateDiagnostics,
                        activityTransitionMode,
                        GameFlowRequestOperationKind.ActivityClear);
                }

                if (!TryAcceptTransitionPhase(
                        transitionAfter,
                        "After",
                        out string clearAfterIssue))
                {
                    // Clear already committed to no-Activity; never restore previous Activity.
                    ReleaseActivityEntryReadinessRecoveryGate();
                    RefreshCurrentFlowContext();
                    return CreatePostCommitClearTransitionFailure(
                        clearAfterIssue,
                        resolvedSource,
                        resolvedReason,
                        activityFlowResult,
                        transitionBefore,
                        transitionAfter,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                }

                if (activityFlowResult.HasPostCommitCompositionFailure)
                {
                    ReleaseActivityEntryReadinessRecoveryGate();
                    RefreshCurrentFlowContext();
                    return FrameworkActivityRequestResult.FailedCommittedCleanup(
                        "Activity Clear committed, but owner-scoped cleanup did not complete. " +
                        activityFlowResult.Message,
                        resolvedSource,
                        resolvedReason,
                        activityFlowResult,
                        transitionDiagnostics,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                }

                ReleaseActivityEntryReadinessRecoveryGate();
                RefreshCurrentFlowContext();
                return FrameworkActivityRequestResult.SucceededWith(
                    null,
                    resolvedSource,
                    resolvedReason,
                    activityFlowResult,
                    transitionDiagnostics,
                    transitionGateDiagnostics: transitionGateDiagnostics,
                    activityTransitionMode: activityTransitionMode);
            }
            finally
            {
                ReleaseTransitionGateIfStillActive();
                _activityRequestInFlight = false;
            }
        }

        internal Awaitable<FrameworkActivityRestartFlowResult> RestartActivityAsync(
            ActivityAsset targetActivity,
            string source,
            string reason)
        {
            return RestartActivityAsync(targetActivity, source, reason, beforeRestartLifecycle: null);
        }

        internal async Awaitable<FrameworkActivityRestartFlowResult> RestartActivityAsync(
            ActivityAsset targetActivity,
            string source,
            string reason,
            Func<Awaitable<bool>> beforeRestartLifecycle)
        {
            string resolvedSource = source.NormalizeTextOrFallback("Unknown");
            string resolvedReason = reason.NormalizeTextOrFallback("None");

            if (targetActivity == null)
            {
                var clearMissingTarget = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart failed. Target Activity is missing.",
                    null,
                    resolvedSource,
                    resolvedReason,
                    ActivityVisualTransitionMode.Seamless,
                    GameFlowRequestOperationKind.ActivityClear);
                var reenterMissingTarget = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart failed. Target Activity is missing.",
                    null,
                    resolvedSource,
                    resolvedReason,
                    ActivityVisualTransitionMode.Seamless,
                    GameFlowRequestOperationKind.Activity);
                return FrameworkActivityRestartFlowResult.FailedClear(
                    clearMissingTarget,
                    reenterMissingTarget,
                    "Activity Restart failed. Target Activity is missing.");
            }

            if (!_routeLifecycleRuntime.HasActiveRoute)
            {
                var clearNoRoute = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart failed. No active Route is available.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    ActivityVisualTransitionMode.Seamless,
                    GameFlowRequestOperationKind.ActivityClear);
                var reenterNoRoute = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart failed. No active Route is available.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    ActivityVisualTransitionMode.Seamless,
                    GameFlowRequestOperationKind.Activity);
                return FrameworkActivityRestartFlowResult.FailedClear(
                    clearNoRoute,
                    reenterNoRoute,
                    "Activity Restart failed. No active Route is available.");
            }

            var gateEvaluation = EvaluateLifecycleRequestAdmission("ActivityRestartRequest", resolvedSource, resolvedReason);
            if (!gateEvaluation.IsAllowed)
            {
                var blockedTransitionGateDiagnostics = CreateBlockedTransitionGateDiagnostics(gateEvaluation);
                var clearBlocked = FrameworkActivityRequestResult.IgnoredBlockedByGate(
                    null,
                    resolvedSource,
                    resolvedReason,
                    gateEvaluation,
                    blockedTransitionGateDiagnostics,
                    GameFlowRequestOperationKind.ActivityClear);
                var reenterBlocked = FrameworkActivityRequestResult.IgnoredBlockedByGate(
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    gateEvaluation,
                    blockedTransitionGateDiagnostics,
                    GameFlowRequestOperationKind.Activity);
                return FrameworkActivityRestartFlowResult.FailedClear(
                    clearBlocked,
                    reenterBlocked,
                    "Activity Restart ignored. Request is blocked by Gate admission.");
            }

            if (!_routeLifecycleRuntime.HasActiveActivity)
            {
                var clearNoActivity = FrameworkActivityRequestResult.IgnoredNoActiveActivity(resolvedSource, resolvedReason);
                var reenterNoActivity = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart failed. No active Activity is available to restart.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    ActivityVisualTransitionMode.Seamless,
                    GameFlowRequestOperationKind.Activity);
                return FrameworkActivityRestartFlowResult.FailedClear(
                    clearNoActivity,
                    reenterNoActivity,
                    "Activity Restart failed. No active Activity is available to restart.");
            }

            if (!_routeLifecycleRuntime.IsActivityActive(targetActivity))
            {
                var currentActivity = _routeLifecycleRuntime.CurrentActivity;
                var clearMismatch = FrameworkActivityRequestResult.FailedInvalidConfig(
                    $"Activity Restart failed. Target Activity must be the current active Activity. current='{(currentActivity != null ? currentActivity.ActivityName : string.Empty)}' target='{targetActivity.ActivityName}'.",
                    null,
                    resolvedSource,
                    resolvedReason,
                    ActivityVisualTransitionMode.Seamless,
                    GameFlowRequestOperationKind.ActivityClear);
                var reenterMismatch = FrameworkActivityRequestResult.FailedInvalidConfig(
                    $"Activity Restart failed. Target Activity must be the current active Activity. current='{(currentActivity != null ? currentActivity.ActivityName : string.Empty)}' target='{targetActivity.ActivityName}'.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    ActivityVisualTransitionMode.Seamless,
                    GameFlowRequestOperationKind.Activity);
                return FrameworkActivityRestartFlowResult.FailedClear(
                    clearMismatch,
                    reenterMismatch,
                    "Activity Restart failed. Target Activity must be the current active Activity.");
            }

            var currentRoute = _routeLifecycleRuntime.CurrentRoute;
            var previousActivity = _routeLifecycleRuntime.CurrentActivity;
            var activityTransitionMode = ResolveActivityTransitionMode(targetActivity);
            var clearPreview = PreviewActivityOperation(
                ActivityOperationKind.Clear,
                previousActivity,
                null,
                activityTransitionMode,
                resolvedSource,
                BuildRestartStageReason(resolvedReason, "clear"));
            if (clearPreview.IsBlocked)
            {
                var clearBlocked = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart clear stage blocked by ActivityOperationPlan. " + clearPreview.ToDiagnosticString(),
                    null,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode,
                    GameFlowRequestOperationKind.ActivityClear);
                var reenterBlocked = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart clear stage blocked by ActivityOperationPlan. Activity re-enter was not requested.",
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode,
                    GameFlowRequestOperationKind.Activity);
                return FrameworkActivityRestartFlowResult.FailedClear(
                    clearBlocked,
                    reenterBlocked,
                    "Activity Restart failed. Clear stage was blocked by ActivityOperationPlan.");
            }

            var reenterPreview = PreviewActivityOperation(
                ActivityOperationKind.Start,
                null,
                targetActivity,
                activityTransitionMode,
                resolvedSource,
                BuildRestartStageReason(resolvedReason, "reenter"));
            if (reenterPreview.IsBlocked)
            {
                var clearBlocked = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart re-enter stage blocked by ActivityOperationPlan. Activity clear was not requested.",
                    null,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode,
                    GameFlowRequestOperationKind.ActivityClear);
                var reenterBlocked = FrameworkActivityRequestResult.FailedInvalidConfig(
                    "Activity Restart re-enter stage blocked by ActivityOperationPlan. " + reenterPreview.ToDiagnosticString(),
                    targetActivity,
                    resolvedSource,
                    resolvedReason,
                    activityTransitionMode,
                    GameFlowRequestOperationKind.Activity);
                return FrameworkActivityRestartFlowResult.FailedReenter(
                    clearBlocked,
                    reenterBlocked,
                    "Activity Restart failed. Re-enter stage was blocked by ActivityOperationPlan.");
            }

            _activityRequestInFlight = true;
            TransitionGateDiagnostics transitionGateDiagnostics = default;
            try
            {
                var operationId = CreateTransitionOperationId(TransitionScope.Activity);
                var transitionGateMode = ResolveActivityTransitionGateMode(targetActivity);
                var transitionGateSnapshot = ApplyTransitionGate(
                    operationId,
                    TransitionKind.ActivitySwitch,
                    transitionGateMode,
                    resolvedSource,
                    resolvedReason);
                var transitionBefore = await ExecuteActivityTransitionAsync(
                    TransitionRequest.Before(
                        operationId,
                        TransitionScope.Activity,
                        resolvedSource,
                        resolvedReason,
                        currentRoute,
                        currentRoute,
                        previousActivity,
                        targetActivity),
                    activityTransitionMode);
                if (!TryAcceptTransitionPhase(
                        transitionBefore,
                        "Before",
                        out string restartBeforeIssue))
                {
                    transitionGateDiagnostics = ReleaseTransitionGate(
                        transitionGateMode,
                        transitionGateSnapshot);
                    return CreatePreCommitRestartTransitionFailure(
                        restartBeforeIssue,
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        transitionBefore,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                }

                if (beforeRestartLifecycle != null)
                {
                    bool shouldContinue;
                    try
                    {
                        shouldContinue = await beforeRestartLifecycle();
                    }
                    catch
                    {
                        shouldContinue = false;
                    }

                    if (!shouldContinue)
                    {
                        await ExecuteActivityTransitionAsync(
                            TransitionRequest.After(
                                operationId,
                                TransitionScope.Activity,
                                resolvedSource,
                                resolvedReason,
                                currentRoute,
                                currentRoute,
                                previousActivity,
                                previousActivity),
                            activityTransitionMode);
                        transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                        var clearPreStageFailed = FrameworkActivityRequestResult.FailedInvalidConfig(
                            "Activity Restart failed. Pre-clear restart stage failed; Activity clear was not requested.",
                            null,
                            resolvedSource,
                            BuildRestartStageReason(resolvedReason, "clear"),
                            activityTransitionMode,
                            GameFlowRequestOperationKind.ActivityClear,
                            transitionGateDiagnostics);
                        var reenterPreStageSkipped = FrameworkActivityRequestResult.FailedInvalidConfig(
                            "Activity Restart failed. Pre-clear restart stage failed; Activity re-enter was not requested.",
                            targetActivity,
                            resolvedSource,
                            BuildRestartStageReason(resolvedReason, "reenter"),
                            activityTransitionMode,
                            GameFlowRequestOperationKind.Activity,
                            transitionGateDiagnostics);
                        return FrameworkActivityRestartFlowResult.FailedClear(
                            clearPreStageFailed,
                            reenterPreStageSkipped,
                            "Activity Restart failed. Pre-clear restart stage failed.");
                    }
                }

                var clearFlowResult = await _routeLifecycleRuntime.ClearActivityAsync(
                    resolvedSource,
                    BuildRestartStageReason(resolvedReason, "clear"),
                    NoOpFrameworkLoadingProgressReporter.Instance);

                if (!clearFlowResult.Completed)
                {
                    await ExecuteActivityTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Activity,
                            resolvedSource,
                            resolvedReason,
                            currentRoute,
                            currentRoute,
                            previousActivity,
                            clearFlowResult.Activity),
                        activityTransitionMode);
                    transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);
                    var clearResult = FrameworkActivityRequestResult.FailedInvalidConfig(
                        clearFlowResult.Message,
                        null,
                        resolvedSource,
                        BuildRestartStageReason(resolvedReason, "clear"),
                        activityTransitionMode,
                        GameFlowRequestOperationKind.ActivityClear,
                        transitionGateDiagnostics);
                    var reenterSkippedResult = FrameworkActivityRequestResult.FailedInvalidConfig(
                        "Activity Restart failed. Activity Clear did not complete; Activity re-enter was not requested.",
                        targetActivity,
                        resolvedSource,
                        BuildRestartStageReason(resolvedReason, "reenter"),
                        activityTransitionMode,
                        GameFlowRequestOperationKind.Activity,
                        transitionGateDiagnostics);
                    return FrameworkActivityRestartFlowResult.FailedClear(
                        clearResult,
                        reenterSkippedResult,
                        "Activity Restart failed. Activity Clear did not complete.");
                }

                if (clearFlowResult.HasPostCommitCompositionFailure)
                {
                    var clearTransitionAfter = await ExecuteActivityTransitionAsync(
                        TransitionRequest.After(
                            operationId,
                            TransitionScope.Activity,
                            resolvedSource,
                            resolvedReason,
                            currentRoute,
                            currentRoute,
                            previousActivity,
                            clearFlowResult.Activity),
                        activityTransitionMode);
                    var clearTransitionDiagnostics = FrameworkTransitionDiagnostics.Completed(
                        TransitionScope.Activity,
                        transitionBefore,
                        clearTransitionAfter);
                    transitionGateDiagnostics = ReleaseTransitionGate(
                        transitionGateMode,
                        transitionGateSnapshot);
                    RefreshCurrentFlowContext();

                    var clearCompositionFailed = FrameworkActivityRequestResult.FailedCommittedCleanup(
                        "Activity Restart clear committed, but Object Entry composition lifecycle cleanup remains pending. " +
                        clearFlowResult.Message + " " + clearTransitionAfter.Message,
                        resolvedSource,
                        BuildRestartStageReason(resolvedReason, "clear"),
                        clearFlowResult,
                        clearTransitionDiagnostics,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                    var reenterSkippedForCleanup = FrameworkActivityRequestResult.FailedInvalidConfig(
                        "Activity Restart re-enter was not requested because Object Entry composition lifecycle cleanup remains pending.",
                        targetActivity,
                        resolvedSource,
                        BuildRestartStageReason(resolvedReason, "reenter"),
                        activityTransitionMode,
                        GameFlowRequestOperationKind.Activity,
                        transitionGateDiagnostics);
                    return FrameworkActivityRestartFlowResult.FailedClear(
                        clearCompositionFailed,
                        reenterSkippedForCleanup,
                        "Activity Restart stopped after its committed clear because Object Entry composition lifecycle cleanup remains pending.");
                }

                var reenterFlowResult = await _routeLifecycleRuntime.StartActivityAsync(
                    targetActivity,
                    resolvedSource,
                    BuildRestartStageReason(resolvedReason, "reenter"),
                    NoOpFrameworkLoadingProgressReporter.Instance);
                var transitionAfter = await ExecuteActivityTransitionAsync(
                    TransitionRequest.After(
                        operationId,
                        TransitionScope.Activity,
                        resolvedSource,
                        resolvedReason,
                        currentRoute,
                        currentRoute,
                        previousActivity,
                        reenterFlowResult.Activity),
                    activityTransitionMode);
                var transitionDiagnostics = FrameworkTransitionDiagnostics.Completed(
                    TransitionScope.Activity,
                    transitionBefore,
                    transitionAfter);
                transitionGateDiagnostics = ReleaseTransitionGate(transitionGateMode, transitionGateSnapshot);

                var clearSucceededResult = FrameworkActivityRequestResult.SucceededWith(
                    null,
                    resolvedSource,
                    BuildRestartStageReason(resolvedReason, "clear"),
                    clearFlowResult,
                    transitionDiagnostics,
                    transitionGateDiagnostics: transitionGateDiagnostics,
                    activityTransitionMode: activityTransitionMode);

                if (!reenterFlowResult.Completed)
                {
                    var reenterFailedResult = FrameworkActivityRequestResult.FailedInvalidConfig(
                        reenterFlowResult.Message,
                        targetActivity,
                        resolvedSource,
                        BuildRestartStageReason(resolvedReason, "reenter"),
                        activityTransitionMode,
                        GameFlowRequestOperationKind.Activity,
                        transitionGateDiagnostics);
                    return FrameworkActivityRestartFlowResult.FailedReenter(
                        clearSucceededResult,
                        reenterFailedResult,
                        "Activity Restart failed. Activity re-enter did not complete.");
                }

                if (reenterFlowResult.HasPostCommitCompositionFailure)
                {
                    RefreshCurrentFlowContext();
                    var reenterCompositionFailed = FrameworkActivityRequestResult.FailedCommittedTargetNotReady(
                        "Activity Restart re-enter committed, but Object Entry composition lifecycle did not complete. " +
                        reenterFlowResult.Message + " " + transitionAfter.Message,
                        targetActivity,
                        resolvedSource,
                        BuildRestartStageReason(resolvedReason, "reenter"),
                        reenterFlowResult,
                        transitionDiagnostics,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                    return FrameworkActivityRestartFlowResult.FailedReenter(
                        clearSucceededResult,
                        reenterCompositionFailed,
                        "Activity Restart re-enter committed with an Object Entry composition lifecycle failure.");
                }

                if (!TryAcceptTransitionPhase(
                        transitionAfter,
                        "After",
                        out string restartAfterIssue))
                {
                    // Re-enter already committed the new Activity/occurrence; never roll back.
                    RefreshCurrentFlowContext();
                    return CreatePostCommitRestartRevealFailure(
                        restartAfterIssue,
                        targetActivity,
                        resolvedSource,
                        resolvedReason,
                        clearFlowResult,
                        reenterFlowResult,
                        transitionBefore,
                        transitionAfter,
                        transitionGateDiagnostics,
                        activityTransitionMode);
                }

                var reenterSucceededResult = FrameworkActivityRequestResult.SucceededWith(
                    targetActivity,
                    resolvedSource,
                    BuildRestartStageReason(resolvedReason, "reenter"),
                    reenterFlowResult,
                    transitionDiagnostics,
                    transitionGateDiagnostics: transitionGateDiagnostics,
                    activityTransitionMode: activityTransitionMode);

                return FrameworkActivityRestartFlowResult.Completed(
                    clearSucceededResult,
                    reenterSucceededResult,
                    "Activity Restart flow completed with a single Activity transition.");
            }
            finally
            {
                ReleaseTransitionGateIfStillActive();
                _activityRequestInFlight = false;
            }
        }


        internal async Task<CycleResetResult> RequestRouteCycleResetAsync(string source, string reason)
        {
            return await RequestCycleResetAsync(CycleResetScope.Route, CycleResetPolicy.RouteDefault(), source, reason);
        }

        internal async Task<CycleResetResult> RequestActivityCycleResetAsync(string source, string reason)
        {
            return await RequestCycleResetAsync(CycleResetScope.Activity, CycleResetPolicy.ActivityDefault(), source, reason);
        }

        internal async Task<CycleResetResult> RequestCycleResetAsync(
            CycleResetScope scope,
            CycleResetPolicy policy,
            string source,
            string reason)
        {
            var gateEvaluation = EvaluateLifecycleRequestAdmission("CycleResetRequest", source, reason);
            if (!gateEvaluation.IsAllowed)
            {
                string blockedMessage = GateRequestAdmission.FormatBlockedMessage(
                    "Cycle Reset Request",
                    gateEvaluation);

                return CycleResetResult.RejectedInvalidRequest(
                    default,
                    new[]
                    {
                        CycleResetIssue.BlockingIssue(
                            CycleResetIssueKind.RequestAlreadyInFlight,
                            default,
                            scope,
                            blockedMessage)
                    },
                    source,
                    reason,
                    blockedMessage);
            }

            _cycleResetRequestInFlight = true;
            try
            {
                if (scope == CycleResetScope.Route)
                {
                    return await _routeLifecycleRuntime.RequestRouteCycleResetAsync(policy, source, reason);
                }

                if (scope == CycleResetScope.Activity)
                {
                    return await _routeLifecycleRuntime.RequestActivityCycleResetAsync(policy, source, reason);
                }

                return CycleResetResult.RejectedInvalidRequest(
                    default,
                    new[]
                    {
                        CycleResetIssue.BlockingIssue(
                            CycleResetIssueKind.InvalidRequest,
                            default,
                            scope,
                            "Cycle Reset Request failed because scope is invalid.")
                    },
                    source,
                    reason,
                    "Cycle Reset Request failed because scope is invalid.");
            }
            finally
            {
                _cycleResetRequestInFlight = false;
            }
        }

        internal GateEvaluationResult EvaluateExternalLifecycleRequestAdmission(
            string subject,
            string source,
            string reason,
            bool objectResetRequestInFlight)
        {
            if (_transitionGateSnapshot.HasBlockers && TransitionGateBlockerPolicy.BlocksLifecycleRequests(_transitionGateMode))
            {
                var transitionGateEvaluation = EvaluateTransitionGateAdmission(
                    GateScope.GameFlow,
                    GateDomain.LifecycleRequest,
                    subject,
                    source,
                    reason);
                if (!transitionGateEvaluation.IsAllowed)
                {
                    return transitionGateEvaluation;
                }
            }

            return GateRequestAdmission.EvaluateLifecycleRequest(
                subject,
                source,
                reason,
                _routeRequestInFlight,
                _activityRequestInFlight,
                _cycleResetRequestInFlight,
                objectResetRequestInFlight);
        }

        private GateEvaluationResult EvaluateLifecycleRequestAdmission(
            string subject,
            string source,
            string reason)
        {
            return EvaluateExternalLifecycleRequestAdmission(
                subject,
                source,
                reason,
                objectResetRequestInFlight: false);
        }

        internal GateEvaluationResult EvaluateTransitionGateAdmission(
            GateScope scope,
            GateDomain domain,
            string subject,
            string source,
            string reason)
        {
            return CurrentActivityEntryReadinessGateSnapshot.Evaluate(
                scope,
                domain,
                default,
                subject.NormalizeTextOrFallback("TransitionGateAdmission"),
                source,
                reason,
                TransitionGateBlockerPolicy.PolicySource);
        }

        private Task<RouteLifecycleStartResult> StartRouteCoreAsync(RouteAsset route, string source, string reason)
        {
            return StartRouteCoreAsync(route, source, reason, NoOpFrameworkLoadingProgressReporter.Instance);
        }

        private void SetCurrentFlowContext(RouteLifecycleStartResult routeLifecycleResult)
        {
            _currentRouteLifecycleResult = routeLifecycleResult;
            _hasCurrentFlowContext = routeLifecycleResult.Started &&
                _routeLifecycleRuntime.HasActiveRoute;
        }

        private void RefreshCurrentFlowContext()
        {
            if (_routeLifecycleRuntime.TryGetCurrentRouteResult(out RouteLifecycleStartResult result))
            {
                SetCurrentFlowContext(result);
            }
        }

        private bool CanConsumeCommittedTargetNotReadyFault(
            ActivityAsset targetActivity,
            ActivityFlowStartResult activityFlowResult,
            ActivityPlayerLifecycleAdmissionResult authorization,
            out string issue)
        {
            issue = string.Empty;
            if (targetActivity == null || !targetActivity.HasValidActivityId ||
                !ReferenceEquals(_routeLifecycleRuntime.CurrentActivity, targetActivity))
            {
                issue = "Committed target diagnostic fault requires the published target Activity.";
                return false;
            }

            if (authorization == null || authorization.NotRequired ||
                authorization.CurrentSnapshot == null ||
                !authorization.CurrentSnapshot.Token.IsValid ||
                _activityPlayerLifecycleAdmissionRuntime == null)
            {
                issue = "Committed target diagnostic fault requires a Player lifecycle authorization.";
                return false;
            }

            ActivityPlayerLifecycleAdmissionSnapshot lifecycle =
                _activityPlayerLifecycleAdmissionRuntime.CreateSnapshot();
            RuntimeContentOwner targetOwner = RuntimeContentOwner.Activity(
                targetActivity.ActivityId.StableText,
                targetActivity.ActivityName,
                RuntimeDefinitionToken.FromUnityObject(targetActivity));
            if (lifecycle == null || !lifecycle.IsCommitted ||
                lifecycle.IsRollbackAvailable || lifecycle.TargetOwner != targetOwner ||
                lifecycle.IsReadyToCommit || lifecycle.IsTransitionAuthorized)
            {
                issue = "Committed target diagnostic fault requires an irreversible Player lifecycle commit for the published target.";
                return false;
            }

            if (!ReferenceEquals(activityFlowResult.Activity, targetActivity))
            {
                issue = "Committed target diagnostic fault requires target Activity flow evidence.";
                return false;
            }

            return true;
        }

        private Task<RouteLifecycleStartResult> StartRouteCoreAsync(
            RouteAsset route,
            string source,
            string reason,
            IFrameworkLoadingProgressReporter progressReporter,
            Func<ActivityActivationGateResult> beforeStartupActivityActivation = null)
        {
            return _routeLifecycleRuntime.StartRouteAsync(
                route,
                source,
                reason,
                progressReporter,
                beforeStartupActivityActivation);
        }

        private async Awaitable<TransitionResult> ExecuteActivityTransitionAsync(
            TransitionRequest request,
            ActivityVisualTransitionMode mode)
        {
            if (!ShouldExecuteActivityTransition(mode))
            {
                return CreateSkippedActivityTransitionResult(request, mode);
            }

            return await ExecuteTransitionAsync(request);
        }

        private static string BuildRestartStageReason(string resolvedReason, string stage)
        {
            return $"{resolvedReason.NormalizeTextOrFallback("Activity Restart")}:{stage}";
        }


        private static ActivityOperationKind ResolveActivityOperationKind(ActivityAsset previousActivity, ActivityAsset targetActivity)
        {
            if (targetActivity == null)
            {
                return ActivityOperationKind.Clear;
            }

            return previousActivity == null
                ? ActivityOperationKind.Start
                : ActivityOperationKind.Switch;
        }

        private static ActivityVisualTransitionMode ResolveActivityTransitionMode(ActivityAsset activity)
        {
            return activity != null ? activity.VisualTransitionMode : ActivityVisualTransitionMode.Seamless;
        }

        private static TransitionGateMode ResolveRouteTransitionGateMode(RouteAsset route)
        {
            return route != null ? route.TransitionGateMode : TransitionGateMode.InputInteractionAndGameplay;
        }

        private static TransitionGateMode ResolveActivityTransitionGateMode(ActivityAsset activity)
        {
            return activity != null ? activity.TransitionGateMode : TransitionGateMode.LifecycleRequestsOnly;
        }

        private static bool ShouldExecuteActivityTransition(ActivityVisualTransitionMode mode)
        {
            return mode is ActivityVisualTransitionMode.Fade or ActivityVisualTransitionMode.FadeWithLoading;
        }

        private static TransitionResult CreateSkippedActivityTransitionResult(
            TransitionRequest request,
            ActivityVisualTransitionMode mode)
        {
            var step = TransitionStep.Skipped(
                0,
                request.Phase,
                BuildSkippedActivityTransitionStepLabel(request),
                $"Activity Transition skipped by policy. mode='{mode}'.");

            return TransitionResult.SkippedResult(
                request.OperationId,
                request.Kind,
                request.Source,
                request.Reason,
                "SkippedByActivityPolicy",
                new[] { step },
                TransitionEffectKind.Unknown,
                TransitionEffectStatus.Skipped,
                0,
                "None",
                0);
        }

        private static string BuildSkippedActivityTransitionStepLabel(TransitionRequest request)
        {
            string phase = request.Phase == TransitionPhase.OperationOpened ? "before" : "after";
            return $"{request.Scope.ToString().ToLowerInvariant()}-{phase}-policy-skip";
        }

        private Awaitable<TransitionResult> ExecuteTransitionAsync(TransitionRequest request)
        {
            return _transitionOrchestrator.ExecuteAsync(request);
        }

        private GateSnapshot ApplyTransitionGate(
            TransitionOperationId operationId,
            TransitionKind kind,
            TransitionGateMode mode,
            string source,
            string reason)
        {
            _transitionGateMode = Enum.IsDefined(typeof(TransitionGateMode), mode)
                ? mode
                : TransitionGateMode.None;
            _transitionGateSnapshot = TransitionGateBlockerPolicy.CreateRunningSnapshot(
                operationId,
                kind,
                _transitionGateMode,
                source,
                reason);
            return _transitionGateSnapshot;
        }

        private TransitionGateDiagnostics ReleaseTransitionGate(TransitionGateMode mode, GateSnapshot appliedSnapshot)
        {
            _transitionGateSnapshot = TransitionGateBlockerPolicy.CreateReleasedSnapshot();
            _transitionGateMode = TransitionGateMode.None;

            return appliedSnapshot.HasBlockers
                ? TransitionGateDiagnostics.AppliedAndReleased(mode, appliedSnapshot)
                : TransitionGateDiagnostics.NotApplied(mode);
        }

        private void ReleaseTransitionGateIfStillActive()
        {
            if (!_transitionGateSnapshot.HasBlockers)
            {
                return;
            }

            _transitionGateSnapshot = TransitionGateBlockerPolicy.CreateReleasedSnapshot();
            _transitionGateMode = TransitionGateMode.None;
        }

        private TransitionGateDiagnostics CreateBlockedTransitionGateDiagnostics(GateEvaluationResult gateEvaluation)
        {
            if (!_transitionGateSnapshot.HasBlockers || !gateEvaluation.IsValid || gateEvaluation.IsAllowed)
            {
                return default;
            }

            return TransitionGateDiagnostics.Rejected(_transitionGateMode, _transitionGateSnapshot, gateEvaluation);
        }

        private TransitionOperationId CreateTransitionOperationId(TransitionScope scope)
        {
            _transitionRequestSequence++;
            return TransitionOperationId.From($"framework.{scope.ToString().ToLowerInvariant()}.{_transitionRequestSequence}");
        }
    }
}
