# Public Unity Component Catalog

**Snapshot:** 2026-12-08. This catalog inventories public `MonoBehaviour` contracts intended for Unity scene composition across the Immersive packages in this workspace. It complements [Public API](Public-API.md), which remains the source for the broader C# API and contract maturity. The suggestions below are naming recommendations; they do not silently promote or rename contracts.

## Inspector naming rules

A component has several independent names:

- **C# type and namespace** are the compiled API identity. They may appear in code, logs and serialization tooling.
- **Source file and `.meta` GUID** identify the Unity script asset. Keep the file aligned with its `MonoBehaviour` type and preserve its GUID when moving an existing script.
- **`AddComponentMenu` path** controls the Add Component menu location. The Unity 6 Inspector title resolver also reads its final path segment for component headers. The EditMode checks below attach the component to a GameObject and verify Unity's title resolver; they do not include a rendered Inspector screenshot.
- **Tooltip text** is attached to serialized fields. It does not name the component. Put a short component summary in a custom Inspector body or first-field label when a general explanation is needed.

`RouteContentContribution` keeps its Stable C# type and serialized fields. Its menu leaf is `Immersive Framework Route Lifecycle Binding`, and its custom Inspector includes a direct summary tooltip. The Unity 6000.6.10f1 EditMode test `AttachedContribution_UsesTheFrameworkOwnedInspectorTitle` passed with the component attached to a GameObject and confirmed this title through Unity's Inspector title resolver.

### Compatibility rule

For a display-name revision, preserve the C# type, namespace, assembly, source file identity, `.meta` GUID, serialized field names/types/defaults, and `m_Script` references. The `AddComponentMenu` path/leaf is presentation metadata; existing scene/prefab component references are not encoded as menu paths. It affects Add Component search and, in Unity 6's Inspector title resolution, the header label for already attached instances. Renaming a file alone does not change compiled type identity; renaming a C# type is an API and serialization migration.

Do not rename a Stable C# type or serialized field as a naming-only cleanup. Stable API breaks require the owner decision, migration plan and SemVer treatment in IF-GOV-001 and IF-ADR-047. `RouteContentContribution` is Stable under IF-ADR-041 Amendment 002; its public C# identity and serialized fields must remain stable.

## Immersive Framework scene components

Owner: `com.immersive.framework`. The Add Component paths and expected Inspector title values below are read from the current source `AddComponentMenu` attributes. Visual validation in the installed Editor is still required for changed titles.

| Public C# type | API status | Add Component path | Expected Inspector header (Unity 6) | Scene-composition role | Naming recommendation |
|---|---|---|---|---|---|
| [`ActivityBgmAuthoring`](../../Runtime/Audio/ActivityBgmAuthoring.cs) | Stable | `Immersive Framework/Audio/Framework Activity Music` | Framework Activity Music | Declares music intent for an Activity. | Keep. |
| [`ActivityContentContribution`](../../Runtime/ActivityFlow/ActivityContentContribution.cs) | Stable | `Immersive Framework/Framework Activity Content Group` | Framework Activity Content Group | Makes a subtree Activity-owned callback content. | Keep. |
| [`ActivityContentLifecycleEvents`](../../Runtime/ActivityFlow/ActivityContentLifecycleEvents.cs) | Experimental | `Immersive Framework/Framework Activity Entry and Exit Events` | Framework Activity Entry and Exit Events | Connects UnityEvents to Activity content entry/exit. | Keep. |
| [`ActivityCycleResetTrigger`](../../Runtime/CycleReset/ActivityCycleResetTrigger.cs) | Experimental | `Immersive Framework/Cycle Reset/Framework Reset Activity Cycle` | Framework Reset Activity Cycle | Requests an Activity cycle reset. | Keep. |
| [`ActivityCycleResetTriggerUnityEventBridge`](../../Runtime/CycleReset/ActivityCycleResetTriggerUnityEventBridge.cs) | Experimental | `Immersive Framework/Cycle Reset/Framework Activity Cycle Reset Events` | Framework Activity Cycle Reset Events | Connects UnityEvents to Activity cycle reset requests. | Keep. |
| [`ActivityPauseAuthoring`](../../Runtime/Pause/ActivityPauseAuthoring.cs) | Stable | `Immersive Framework/Pause/Framework Activity Pause Setup` | Framework Activity Pause Setup | Declares the Activity's required Player pause binding. | Keep. |
| [`ActivityPlayerRelocationAuthoring`](../../Runtime/PlayerParticipation/Authoring/ActivityPlayerRelocationAuthoring.cs) | Experimental | `Immersive Framework/Player/Framework Activity Player Destinations` | Framework Activity Player Destinations | Maps Activity destinations for Players. | Keep. |
| [`ActivityReadinessEvents`](../../Runtime/ActivityFlow/ActivityReadinessEvents.cs) | Experimental | `Immersive Framework/Framework Activity Readiness Events` | Framework Activity Readiness Events | Exposes Activity setup/readiness events. | Consider `Framework Activity Setup Events`. |
| [`ActivityReadinessParticipant`](../../Runtime/ActivityFlow/ActivityReadinessParticipant.cs) | Experimental | `Immersive Framework/Framework Activity Setup Requirement` | Framework Activity Setup Requirement | Adds preparation callbacks and a readiness requirement. | Keep. |
| [`ActivityRequestTrigger`](../../Runtime/GameFlow/ActivityRequestTrigger.cs) | Stable | `Immersive Framework/Framework Request Activity` | Framework Request Activity | Requests a change to an Activity. | Keep. |
| [`ActivityRequestTriggerUnityEventBridge`](../../Runtime/GameFlow/ActivityRequestTriggerUnityEventBridge.cs) | Stable | `Immersive Framework/Framework Activity Request Events` | Framework Activity Request Events | Connects UnityEvents to Activity requests. | Keep. |
| [`ActivityRestartTrigger`](../../Runtime/ActivityRestart/ActivityRestartTrigger.cs) | Experimental | `Immersive Framework/Activity Restart/Framework Restart Activity` | Framework Restart Activity | Requests an Activity restart. | Keep. |
| [`ActivityVisibilityRule`](../../Runtime/ActivityFlow/ActivityVisibilityRule.cs) | Stable | `Immersive Framework/Framework Activity Visibility` | Framework Activity Visibility | Shows or hides one object based on the active Activity. | Keep. |
| [`ActorCameraSubjectAuthoring`](../../Runtime/Actors/ActorCameraSubjectAuthoring.cs) | Experimental | `Immersive Framework/Actors/Framework Actor Camera Target` | Framework Actor Camera Target | Selects the observation point for an Actor camera. | Keep. |
| [`ActorDeclaration`](../../Runtime/Actors/ActorDeclaration.cs) | Experimental | `Immersive Framework/Actors/Framework Actor Identity` | Framework Actor Identity | Declares the identity of an Actor. | Keep. |
| [`ActorGroupAccessBinding`](../../Runtime/Actors/ActorGroupAccessBinding.cs) | Experimental | `Immersive Framework/Actors/Framework Actor Groups` | Framework Actor Groups | Limits which Actor groups this object can query. | Consider `Framework Actor Group Access`. |
| [`ActorOccurrencePublication`](../../Runtime/Actors/References/ActorOccurrencePublication.cs) | Experimental | `Immersive Framework/Actors/Framework Make Actor Available` | Framework Make Actor Available | Makes an Actor occurrence available within its owner scope. | Keep. |
| [`ActorOccurrencePublicationScope`](../../Runtime/Actors/References/ActorOccurrencePublication.cs) | Experimental | `Immersive Framework/Actors/Framework Dynamic Actor Availability` | Framework Dynamic Actor Availability | Scopes dynamic Actor availability. | Keep title; fix script asset identity separately (see finding below). |
| [`ActorOccurrenceQueryBinding`](../../Runtime/Actors/References/ActorOccurrenceQueryBinding.cs) | Experimental | `Immersive Framework/Actors/Framework Find Actor` | Framework Find Actor | Provides an owner-scoped Actor query. | Keep. |
| [`ActorOccurrenceReferenceBinding`](../../Runtime/Actors/References/ActorOccurrenceReferenceBinding.cs) | Experimental | `Immersive Framework/Actors/Framework Link to Actor` | Framework Link to Actor | Links to an explicitly selected Actor. | Keep. |
| [`CameraOutputAuthoring`](../../Runtime/Camera/Bindings/CameraOutputAuthoring.cs) | Stable | `Immersive Framework/Camera/Framework Camera Output` | Framework Camera Output | Owns a scoped Camera output session. | Keep. |
| [`CameraRigComposer`](../../Runtime/CameraAuthoring/CameraRigComposer.cs) | Stable | `Immersive Framework/Camera/Framework Camera Rig Setup` | Framework Camera Rig Setup | Sets up the Camera rig on a concrete GameObject. | Keep. |
| [`FrameworkBgmDirector`](../../Runtime/Audio/FrameworkBgmDirector.cs) | Stable | `Immersive Framework/Audio/Framework Route and Activity Music` | Framework Route and Activity Music | Combines Route and Activity music intent. | Keep. |
| [`LocalPlayerHostAuthoring`](../../Runtime/PlayerParticipation/Authoring/LocalPlayerHostAuthoring.cs) | Stable | `Immersive Framework/Player/Framework Local Player Setup` | Framework Local Player Setup | Configures the Local Player host. | Keep. |
| [`LocalPlayerProvisioningAuthoring`](../../Runtime/PlayerParticipation/Authoring/LocalPlayerProvisioningAuthoring.cs) | Experimental | `Immersive Framework/Player/Provisioning/Framework Player Join Setup` | Framework Player Join Setup | Configures Player joining through an explicit manager. | Keep. |
| [`LocalPlayerProvisioningEndpointRegistration`](../../Runtime/PlayerParticipation/Authoring/LocalPlayerProvisioningEndpointRegistration.cs) | Experimental | `Immersive Framework/Player/Provisioning/Framework Player Join Point` | Framework Player Join Point | Connects the explicit Player join endpoint. | Keep; tooltip should spell out what the “join point” references. |
| [`ObjectEntryCompositionAuthoring`](../../Runtime/ObjectEntry/ObjectEntryCompositionAuthoring.cs) | Experimental | `Immersive Framework/Object Entry/Framework Object Entry Attachments` | Framework Object Entry Attachments | Declares optional attachments for a tracked object. | Consider `Framework Tracked Object Attachments`. |
| [`ObjectEntryDeclaration`](../../Runtime/ObjectEntry/ObjectEntryDeclaration.cs) | Experimental | `Immersive Framework/Object Entry/Framework Tracked Object Identity` | Framework Tracked Object Identity | Declares the identity of a tracked object. | Keep. |
| [`ObjectEntryOccurrenceQueryBinding`](../../Runtime/ObjectEntry/ObjectEntryOccurrenceQueryBinding.cs) | Experimental | `Immersive Framework/Object Entry/Framework Find Tracked Object` | Framework Find Tracked Object | Provides a scoped query for a tracked object. | Keep. |
| [`PauseRequestTrigger`](../../Runtime/Pause/PauseRequestTrigger.cs) | Stable | `Immersive Framework/Pause/Framework Pause Controls` | Framework Pause Controls | Requests a pause-state change. | Keep. |
| [`PlayerActorCompositionAccess`](../../Runtime/PlayerParticipation/Authoring/PlayerActorCompositionAccess.cs) | Experimental | `Immersive Framework/Player/Framework Player Character Additions` | Framework Player Character Additions | Opens access to Player character composition additions. | Keep. |
| [`PlayerActorDeclaration`](../../Runtime/Actors/PlayerActorDeclaration.cs) | Experimental | `Immersive Framework/Actors/Framework Player Actor Identity` | Framework Player Actor Identity | Declares Player Actor identity. | Candidate: `Framework Player Character Identity`, if every Player Actor is a character in design language. |
| [`PlayerActorRuntimeHost`](../../Runtime/PlayerParticipation/Authoring/PlayerActorRuntimeHost.cs) | Experimental | `Immersive Framework/Player/Framework Player Character Root` | Framework Player Character Root | Identifies the Player character runtime root. | Consider `Framework Player Character`; confirm the component's role remains clear without “Root”. |
| [`PlayerGameplayAvailabilityBlockTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerGameplayAvailabilityBlockTrigger.cs) | Stable | `Immersive Framework/Player/Commands/Framework Block Player Gameplay` | Framework Block Player Gameplay | Requests that Player gameplay be blocked. | Keep. |
| [`PlayerGameplayInputReader`](../../Runtime/PlayerParticipation/Authoring/PlayerGameplayInputReader.cs) | Experimental | `Immersive Framework/Player/Framework Gameplay Input Access` | Framework Gameplay Input Access | Reads action values through the exact current Player gameplay binding. | Consider `Framework Player Controls`; clarify in its tooltip that it does not author bindings or change the Action Map. |
| [`PlayerPauseInput`](../../Runtime/Pause/PlayerPauseInput.cs) | Stable | `Immersive Framework/Pause/Framework Pause Button Setup` | Framework Pause Button Setup | Connects Player pause input. | Keep. |
| [`PlayerSessionClearActorSelectionCommandTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionClearActorSelectionCommandTrigger.cs) | Experimental | `Immersive Framework/Player/Commands/Framework Clear Player Actor Selection` | Framework Clear Player Actor Selection | Clears the selected Player Actor. | Candidate: `Framework Clear Player Character Selection`, if “Character” matches the product term. |
| [`PlayerSessionCloseJoiningCommandTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionCloseJoiningCommandTrigger.cs) | Experimental | `Immersive Framework/Player/Commands/Framework Close Player Joining` | Framework Close Player Joining | Stops additional Players joining the session. | Consider `Framework Stop New Player Joining`. |
| [`PlayerSessionDefaultActorSelectionCommandTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionDefaultActorSelectionCommandTrigger.cs) | Experimental | `Immersive Framework/Player/Commands/Framework Select Default Player Actor` | Framework Select Default Player Actor | Selects the default Player Actor. | Candidate: `Framework Select Default Player Character`, if “Character” matches the product term. |
| [`PlayerSessionJoinTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionJoinTrigger.cs) | Stable | `Immersive Framework/Player/Framework Add Player to Session` | Framework Add Player to Session | Adds a Player to the session. | Keep. |
| [`PlayerSessionLeaveCommandTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionLeaveCommandTrigger.cs) | Experimental | `Immersive Framework/Player/Commands/Framework Remove Player from Session` | Framework Remove Player from Session | Removes a Player from the session. | Keep. |
| [`PlayerSessionObserver`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionObserver.cs) | Experimental | `Immersive Framework/Player/Framework Player Session Status` | Framework Player Session Status | Observes the Player session status. | Keep. |
| [`PlayerSessionOpenJoiningCommandTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionOpenJoiningCommandTrigger.cs) | Experimental | `Immersive Framework/Player/Commands/Framework Open Player Joining` | Framework Open Player Joining | Allows new Players to join. | Consider `Framework Allow New Players to Join`. |
| [`PlayerSessionReplaceActorSelectionCommandTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionReplaceActorSelectionCommandTrigger.cs) | Experimental | `Immersive Framework/Player/Commands/Framework Replace Player Actor` | Framework Replace Player Actor | Replaces the selected Player Actor. | Candidate: `Framework Replace Player Character`, if “Character” matches the product term. |
| [`PlayerSessionSelectActorCommandTrigger`](../../Runtime/PlayerParticipation/Authoring/PlayerSessionSelectActorCommandTrigger.cs) | Experimental | `Immersive Framework/Player/Commands/Framework Select Player Actor` | Framework Select Player Actor | Selects an Actor for the Player. | Candidate: `Framework Select Player Character`, if “Character” matches the product term. |
| [`ResetComposition`](../../Runtime/Reset/Unity/ResetComposition.cs) | Experimental | `Immersive Framework/Reset/Framework Reset Group` | Framework Reset Group | Groups Resettable objects for one reset request. | Keep. |
| [`ResetRequestTrigger`](../../Runtime/Reset/Unity/ResetRequestTrigger.cs) | Experimental | `Immersive Framework/Reset/Framework Request Reset` | Framework Request Reset | Requests a reset of the configured target. | Keep. |
| [`Resettable`](../../Runtime/Reset/Unity/Resettable.cs) | Experimental | `Immersive Framework/Reset/Framework Reset Object` | Framework Reset Object | Marks an independently resettable object boundary. | Keep. |
| [`RouteActivityTransitionObserverBinding`](../../Runtime/RouteLifecycle/RouteActivityTransitionObserverBinding.cs) | Stable | `Immersive Framework/Framework Observe Activity Changes` | Framework Observe Activity Changes | Registers for committed Activity changes within a Route. | Consider `Framework Route Activity Change Events`. |
| [`RouteBgmAuthoring`](../../Runtime/Audio/FrameworkRouteBgmBinding.cs) | Stable | `Immersive Framework/Audio/Framework Route Music` | Framework Route Music | Declares music intent for a Route. | Keep. |
| [`RouteContentContribution`](../../Runtime/RouteLifecycle/RouteContentContribution.cs) | Stable | `Immersive Framework/Immersive Framework Route Lifecycle Binding` | Immersive Framework Route Lifecycle Binding | Connects a subtree to a Route's entry/exit callbacks. | Applied; attached-component title resolver test passed in Unity 6000.6.10f1. |
| [`RouteContentLifecycleEvents`](../../Runtime/RouteLifecycle/RouteContentLifecycleEvents.cs) | Experimental | `Immersive Framework/Framework Route Entry and Exit Events` | Framework Route Entry and Exit Events | Connects UnityEvents to Route content entry/exit. | Keep. |
| [`RouteCycleResetTrigger`](../../Runtime/CycleReset/RouteCycleResetTrigger.cs) | Experimental | `Immersive Framework/Cycle Reset/Framework Reset Route Cycle` | Framework Reset Route Cycle | Requests a Route cycle reset. | Keep. |
| [`RouteCycleResetTriggerUnityEventBridge`](../../Runtime/CycleReset/RouteCycleResetTriggerUnityEventBridge.cs) | Experimental | `Immersive Framework/Cycle Reset/Framework Route Cycle Reset Events` | Framework Route Cycle Reset Events | Connects UnityEvents to Route cycle reset requests. | Keep. |
| [`RoutePlayerSpatialEntryAuthoring`](../../Runtime/PlayerParticipation/Authoring/RoutePlayerSpatialEntryAuthoring.cs) | Experimental | `Immersive Framework/Player/Framework Route Player Start Points` | Framework Route Player Start Points | Maps Route entry slots to Player destinations. | Keep. |
| [`RouteRequestTrigger`](../../Runtime/GameFlow/RouteRequestTrigger.cs) | Stable | `Immersive Framework/Framework Request Route` | Framework Request Route | Requests a Route change. | Keep. |
| [`RouteRequestTriggerUnityEventBridge`](../../Runtime/GameFlow/RouteRequestTriggerUnityEventBridge.cs) | Stable | `Immersive Framework/Framework Route Request Events` | Framework Route Request Events | Connects UnityEvents to Route requests. | Keep. |
| [`SceneLifecycleEvents`](../../Runtime/SceneLifecycle/SceneLifecycleEvents.cs) | Experimental | `Immersive Framework/Framework Scene Entry and Exit Events` | Framework Scene Entry and Exit Events | Connects UnityEvents to Framework scene lifecycle events. | Keep. |
| [`SceneProvidedLocalPlayerAuthoring`](../../Runtime/PlayerParticipation/Authoring/SceneProvidedLocalPlayerAuthoring.cs) | Stable | `Immersive Framework/Player/Scene-Provided/Framework Player in Scene` | Framework Player in Scene | Declares a Local Player already authored in the scene. | Consider `Framework Scene Player Setup`. |
| [`SessionCameraAssignmentCommandTrigger`](../../Runtime/Camera/Assignments/SessionCameraAssignmentCommandTrigger.cs) | Experimental | `Immersive Framework/Camera/Framework Camera Assignment Events` | Framework Camera Assignment Events | Connects UnityEvents to Player camera assignment requests. | Consider `Framework Player Camera Assignment Events`. |
| [`UnityFadeCurtainEffectAdapter`](../../Runtime/TransitionEffects/UnityFadeCurtainEffectAdapter.cs) | Experimental | `Immersive Framework/Transition Effects/Framework Transition Fade` | Framework Transition Fade | Presents a transition fade effect. | Keep. |
| [`UnityGameObjectActiveResetParticipant`](../../Runtime/Reset/Unity/UnityGameObjectActiveResetParticipant.cs) | Experimental | `Immersive Framework/Reset/Framework Restore Active State on Reset` | Framework Restore Active State on Reset | Restores a GameObject's active state on reset. | Keep. |
| [`UnityLoadingSurfaceAdapter`](../../Runtime/Loading/UnityLoadingSurfaceAdapter.cs) | Experimental | `Immersive Framework/Loading/Framework Loading Screen` | Framework Loading Screen | Presents loading progress on configured UI objects. | Keep. |
| [`UnityPauseResidentSurfaceAdapter`](../../Runtime/Pause/UnityPauseResidentSurfaceAdapter.cs) | Stable | `Immersive Framework/Pause/Framework Persistent Pause Screen` | Framework Persistent Pause Screen | Presents the persistent pause screen. | Keep. |
| [`UnityPauseSurfaceAdapter`](../../Runtime/Pause/UnityPauseSurfaceAdapter.cs) | Stable | `Immersive Framework/Pause/Framework Pause Screen` | Framework Pause Screen | Presents pause state on configured Unity UI objects. | Keep. |
| [`UnityPlayerInputGateAdapter`](../../Runtime/UnityInput/UnityPlayerInputGateAdapter.cs) | Stable | `Immersive Framework/Unity Input/Framework Gameplay Input Availability` | Framework Gameplay Input Availability | Enables or blocks Framework gameplay input according to the gate. | Consider `Framework Enable or Block Player Controls`. |
| [`UnityTransformResetParticipant`](../../Runtime/Reset/Unity/UnityTransformResetParticipant.cs) | Experimental | `Immersive Framework/Reset/Framework Restore Object Transform on Reset` | Framework Restore Object Transform on Reset | Restores a Transform on reset. | Keep. |

### Framework public abstract bases

These public types support inheritance; they are not directly attachable scene components and have no Add Component title:

| C# type | Status | Role |
|---|---|---|
| `ActivityContentBehaviour` | Stable | Base class for scripts receiving Activity content callbacks. |
| `RouteContentBehaviour` | Stable | Base class for scripts receiving Route content callbacks. |
| `UnityResetParticipantBehaviour` | Experimental | Base class for Unity reset participants. |
| `PlayerSessionCommandTriggerBase` | Internal | Shared implementation base for Player session commands. |
| `PlayerSessionScopedAccessConsumer` | Internal | Shared implementation base for scoped Player access. |

## Other Immersive packages

| Package / workspace version | Public scene component | Add Component path | Expected Inspector header (Unity 6) | Role / review |
|---|---|---|---|---|
| `com.immersive.foundation` 0.3.1 | [`UnityTimerHost`](https://github.com/ImmersiveGames/com.immersive.foundation/blob/v0.3.1/Runtime/Timing/Unity/UnityTimerHost.cs) | `Immersive Foundation/Timing/Foundation Timer Updater` | Foundation Timer Updater | Advances explicitly registered Foundation timers with Unity time. | Applied; attached-component title resolver test passed in Unity 6000.6.10f1. |
| `com.immersive.audio` 0.2.4 | `AudioRuntimeHost` | `Immersive Audio/Playback/Audio Playback Setup` | Audio Playback Setup | Composes audio playback services. Suggested title: `Immersive Audio Playback Setup`. |
| `com.immersive.audio` 0.2.4 | `AudioListenerRuntimeHost` | `Immersive Audio/Listener/Audio Listener Setup` | Audio Listener Setup | Creates/maintains the listener. Suggested title: `Immersive Audio Listener Setup`. |
| `com.immersive.pooling` 0.2.3 | `PoolRuntimeHost` | `Immersive Pooling/Setup/Pooling Setup` | Pooling Setup | Configures pooling services. Suggested title: `Immersive Pooling Setup`. |
| `com.immersivegames.face-system` 1.1.0 | `FaceController` | `Immersive Face System/Animation/Face System Face Animation` | Face System Face Animation | Applies face states/animations to visual tracks. Suggested title: `Immersive Face System Animation`. This package is not installed in Planet Devourer. |

`com.immersive.composition` 0.1.1 and `com.immersive.logging` 0.2.4 contain no public scene-composition `MonoBehaviour` in this snapshot. Audio playback services/handles and Pool return handles are runtime-created or hidden; they are not designer-facing Add Component choices. QA-only pooling components are excluded from the public scene-composition list.

## Tooltip guidance

Unity has field-level `[Tooltip]` metadata rather than a general component-class tooltip. Use an Inspector `HelpBox` or explanatory field label for the component summary, then keep tooltips on individual fields for their serialized values. Keep the description direct: state the capability and its boundary.

Suggested copy for the two reference components:

- **`UnityTimerHost`:** “Advances timers registered with Foundation using Unity time. It does not register or configure timers.”
- **`RouteContentContribution`:** “Associates this group with a Route so its components receive entry and exit callbacks. It does not load or unload scenes or control visibility.”

Suggested copy for the other reviewed titles:

- **`ActivityReadinessEvents`:** “Exposes Activity setup events. It does not activate content or load scenes.”
- **`ActorGroupAccessBinding`:** “Limits which Actor groups this object can query. It does not create or own Actors.”
- **`PlayerGameplayInputReader`:** “Reads actions through the current Player gameplay binding. It does not create bindings or change the Gameplay Action Map.”
- **`RouteActivityTransitionObserverBinding`:** “Receives committed Activity changes for this Route. It does not start or cancel transitions.”
- **`UnityPlayerInputGateAdapter`:** “Enables or blocks the Framework gameplay gate. It does not read device keys or create bindings.”

These are copy proposals only. The current authoring fields and custom Editors remain the source for the exact serialized behavior and presentation.

## Script identity finding

`ActorOccurrencePublicationScope` currently shares `ActorOccurrencePublication.cs` with `ActorOccurrencePublication`. Unity CLI could create it in memory, but a saved/reopened scene did not retain it as a component because it has no independent `MonoScript` asset path/GUID. A Planet Devourer scene/prefab scan found no serialized references in this consumer. Keep the C# type name, but give it a matching `ActorOccurrencePublicationScope.cs` script asset before promoting or relying on scene serialization; verify external consumers first. This is an authoring/serialization follow-up, not an Inspector-title fix.

## Release/version snapshot

- Foundation `v0.3.0` is tagged at `613ec3935edc595e13ed91cfe61bef3ab96b1fc0`, the current `main`/`origin/main` commit in its checkout. Its local Inspector-menu change and `docs/` files are uncommitted and are not part of that tag. Planet Devourer's manifest and lock now pin Foundation `v0.3.0` at the tag hash above.
- Framework manifest in this checkout is `1.3.0` as a local candidate; GitHub Releases lists `1.2.3` as the latest published stable release. No `1.3.0` release has been published.
- The candidate manifest pins Foundation `0.3.0` and Composition `0.1.0`; Planet Devourer's lock resolves Foundation `0.3.0`. Release gates and attached-component header verification remain before distribution.
- This Framework repository has a local `v1.3.0` tag and `release/1.3.0` branch at the previous preparation commit `0fa109e387fd8c3342a55d6f2dd24de6912f9b29`. They remain unchanged while this candidate is reconciled. Before publication, align the accepted source commit, package manifest, changelog and tag under the signed release workflow.
- The previous local label `1.4.0` appears in test-provenance notes recorded before the owner resumed the `1.3.0` line. Those results remain historical evidence for the then-labeled dirty source; they do not certify the retargeted 1.3.0 candidate.

No package is published by this catalog. Confirm package version, dependency pins, tag/source identity and owner release gates as a separate release operation.
