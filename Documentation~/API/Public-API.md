# Public API Reference

This is a curated map of supported consumer surfaces, not a list of every public C# type. Follow the linked guide for normal usage and check each row’s maturity before depending on it.

See [Public Unity Component Catalog](Unity-Component-Catalog.md) for GameObject components, Inspector titles, Add Component paths, naming recommendations and serialization boundaries.

## Compatibility baseline

Framework `1.1.0` remains the first official Stable compatibility baseline.
Framework 1.2.0 was the first Stable release in the 1.2.x line. Framework
1.3.0 is the current package line and includes accepted Stable promotions.
Stable compatibility guarantees apply only to each contract classified Stable
under [IF-GOV-001](../Architecture/Governance/IF-GOV-001-API-MATURITY-AND-VALIDATION-GOVERNANCE.md) and [IF-ADR-047](../Architecture/ADRs/IF-ADR-047-Initial-Stable-Baseline-and-Versioning-Policy.md).
Earlier releases, including 1.0.2 and 1.1.0-preview.*, remain historical and
do not establish a compatibility or migration obligation to this baseline.
Package releases do not promote an Experimental or Internal contract. The
accepted Activity/Route lifecycle, optional Audio BGM, Activity visibility,
LoadingProgress and project frame-rate contracts are Stable in 1.3.0. The
UnityEvent lifecycle bridges and broader LocalContentIdentity remain
Experimental. Package version alone does not make an Actor, Object Entry or
gameplay input surface Stable.

## Maturity and categories

The package uses type-level `FrameworkApiStatusAttribute` metadata to classify types as `Stable`, `Experimental`, `Internal`, `Deferred`, `Removed` or `DevelopmentTooling`. A Stable type can still have a scope limitation, and one authoring workflow may combine types of different maturity. See [API maturity governance](../Architecture/Governance/IF-GOV-001-API-MATURITY-AND-VALIDATION-GOVERNANCE.md).

## API maturity metadata

During the approved 1.x review, the [source-indexed contract ledger](../Architecture/Reconciliation/IF-API-MATURITY-1X-LEDGER.v1.md) supplements this curated map with Experimental declarations and provisional dispositions. The ledger is traceability, not independent maturity authority; its member-level reconciliation remains in progress.

| Surface | Category / maturity | Purpose |
|---|---|---|
| `FrameworkApiStatus`, `FrameworkApiStatusAttribute` | Governance metadata · Stable | Define the canonical maturity categories and type-level declaration metadata, including `FrameworkApiStatusAttribute.Status` and `Note`. They do not create Runtime authority, define a feature's full contract scope, or promote dependent/annotated contracts. Changes to category meanings are governed by IF-GOV-001. |

The canonical categories are:

| Category | Meaning for consumers |
|---|---|
| Stable | Supported consumer contract; breaking changes require an explicit architecture and migration decision. |
| Experimental | Available for controlled development without compatibility guarantees. |
| Internal | Implementation detail; do not build game code against it. |
| Deferred | Publicly visible or reserved, but not an available consumer contract. |
| Removed | Retained only as a migration/history marker; do not use. |
| Development Tooling | Editor convenience or diagnostics, not runtime/gameplay authority. |

A public type without an explicit consumer status is not automatically a recommended direct API. Prefer authored components/assets and the guide’s stated usage path.

## Application

| Surface | Category / maturity | Purpose |
|---|---|---|
| `GameApplicationAsset` | Authoring asset · Stable | Application root: Startup Route, Session policies, Persistent Content and application-scoped features. |
| `PersistentContentComposition` and Persistent Content Scene Template | Authoring configuration/template · Stable workflow | Explicit scene composition retained for application lifetime. The template does not create or register the consumer scene automatically. |
| `FrameworkValidationMode`, `FrameworkValidationModePolicy` | Authoring validation policy · Stable | Defines diagnostic strictness for `Strict`, `Standard`, `Release` and unknown values; required configuration fails in every mode. [IF-GOV-001](../Architecture/Governance/IF-GOV-001-API-MATURITY-AND-VALIDATION-GOVERNANCE.md) owns the policy semantics; [IF-ADR-010](../Architecture/ADRs/IF-ADR-010-Editor-and-Inspector-Product-Surface-Authority.md) owns the product diagnostics surface. |
| `FrameworkEditorPlayModeStartup` | Editor startup setting · Stable | Selects Framework startup or current-scene-only startup while entering Play Mode in the Editor; Player/runtime builds use Framework startup. See [IF-ADR-001](../Architecture/ADRs/IF-ADR-001-Core-Lifecycle-and-Runtime-Authority.md), which links the current startup-isolation reconciliation. |

Guide: [Getting Started](../Guides/Getting-Started.md), [Persistent Content Scene Template](../Guides/Persistent-Content-Scene-Template.md).

## Boundary identities

| Surface | Category / maturity | Purpose |
|---|---|---|
| `IFrameworkIdentity`, `FrameworkIdentityDomain`, `FrameworkIdentityKey`, `FrameworkIdentityValue`, `RouteId`, `ActivityId`, `PlayerSlotId` | Boundary identity primitives · Stable | Preserve typed identity domains and value validation; erased comparisons use domain plus value. `Group = 260` extends the Stable domain vocabulary under IF-ADR-047's MINOR rule; Group contracts remain Experimental. Identity contracts do not replace exact authored asset references or lifecycle/occurrence authority. See [IF-ADR-014](../Architecture/ADRs/IF-ADR-014-Authored-Definition-and-Stable-Identity-Authority.md) and [IF-ADR-047](../Architecture/ADRs/IF-ADR-047-Initial-Stable-Baseline-and-Versioning-Policy.md). |

`RouteId`, `ActivityId` and `PlayerSlotId` are domain-specific identities;
they are not interchangeable across domains. Authored identity and stable
addressing rules are owned by [IF-ADR-014](../Architecture/ADRs/IF-ADR-014-Authored-Definition-and-Stable-Identity-Authority.md)
and the feature ADRs that consume them.

## Object Entry Occurrence Queries

| Surface | Category / maturity | Purpose |
|---|---|---|
| `ObjectEntryId`, `ObjectEntryIdReference`, `ObjectEntryDeclaration`, `StableObjectReference` | Logical Object Entry addressing · Experimental | `ObjectEntryId` is the canonical logical identity. `ObjectEntryIdReference` is its Unity-serializable identity-only authoring transport; it does not define identity or owner semantics. `StableObjectReference` carries the same identity with an optional exact Route or Activity selector, not a retained physical object. Their shared Inspector field accepts text entry or paste and offers indexed declarations as picker suggestions; an ID need not be indexed to remain authorable. |
| ObjectEntryCompositionProfile, ObjectEntryCompositionAuthoring | Optional Object Entry capability authoring · Experimental | Composition remains optional. Allow Runtime Contributions defaults off; when enabled, a Profile may be omitted. Authored Profile parts still materialize only under the exact admitted binding and Framework lifecycle. See [Object Entry composition authoring and runtime](../Guides/Object-Entry-Composition-Authoring.md). |
| `ObjectEntryCompositionAccessGrant` | Exact Object Entry composition access · Experimental | Opt-in grant tied to one committed physical occurrence and composition context. Opens independent contributions only for that occurrence; it does not select a Player or grant gameplay authorization. |
| `ObjectEntryCompositionContribution`, `ObjectEntryCompositionPartDefinition`, `ObjectEntryCompositionOperationStatus`, `ObjectEntryCompositionOperationResult` | Dynamic Object Entry composition · Experimental | Framework-owned handle supports single-part Set, Remove and intent Close. The immutable part definition carries a key, prefab asset and optional dependency keys. Results expose status, revision, changed keys, diagnostic and EffectsMayHaveApplied. Owner release retains physical cleanup authority. C1–C3 lifecycle tests have Project Owner Unity Edit Mode evidence (566/566 full suite), and QAFramework C4 has 21/21 Play Mode evidence in the specified Route/Activity scenario; this is scoped technical validation, not universal production, Session/dynamic-spawn or supported Player-build certification. The API remains Experimental; abrupt Host teardown does not confirm asynchronous cleanup. See the usage guide and Framework tracker. |
| `IObjectEntryOccurrenceQuery`, `ObjectEntryOccurrenceQueryBinding`, `ObjectEntryOccurrenceResolution`, `ObjectEntryOccurrenceResolutionStatus` | Scoped occurrence query · Experimental | `ObjectEntryOccurrenceQueryBinding` is bound when its containing Route/Activity owner commits its materialized roots and unbound on rollback/release or Framework host teardown. Hand its interface to plain C# consumers explicitly. `Resolve(StableObjectReference)` reads the existing committed binding authority and returns `Resolved`, `Unavailable`, `InvalidReference` or `Ambiguous`. It does not create objects, register bindings, mutate query state or grant gameplay authorization. Results are point-in-time evidence; use them when needed instead of retaining the GameObject as identity. From 1.3.0 the bounded scene-authored Route/Activity resolution behavior is Stable under [IF-ADR-014](../Architecture/ADRs/IF-ADR-014-STABLE-OBJECT-ENTRY-OCCURRENCE-QUERY.md). See [Object Entry Occurrence Queries](../Guides/Object-Entry-Occurrence-Queries.md). |
| `IObjectEntryRecognitionQuery`, `ObjectEntryRecognitionResult`, `ObjectEntryRecognitionStatus` | Physical Object Entry recognition · Experimental | The existing `ObjectEntryOccurrenceQueryBinding` also implements this optional contract. `Recognize(Collider)` inspects the nearest declaration and the existing committed binding for its exact GameObject; it does not perform spatial discovery, expose owners, mutate bindings or grant gameplay authorization. See [Object Entry Occurrence Queries](../Guides/Object-Entry-Occurrence-Queries.md). |

The query anchor owner defines access lifetime only; the `StableObjectReference`
selector decides which committed occurrence is addressed. An unscoped reference
is ambiguous when multiple live occurrences match. A destroyed Unity object is
unavailable even while its content owner remains committed.

Guide: [Object Entry Occurrence Queries](../Guides/Object-Entry-Occurrence-Queries.md).

## Application Frame Rate

| Surface | Category / maturity | Purpose |
|---|---|---|
| `ImmersiveFrameworkSettingsAsset` | Project Settings asset · Stable | Owns framework-level project settings. |
| `ApplicationFrameRatePolicy` | Project Settings policy · Stable from 1.3.0 | Preserves serialized mode, targetFrameRate and vSyncCount fields/defaults; validates policy intent and applies the selected project-level Unity settings at Framework boot. Actual frame rate depends on the engine and platform. See IF-ADR-017 Amendment 001. |
| `ApplicationFrameRateMode` | Project Settings policy enum · Stable from 1.3.0 | Stable serialized values: UseUnityDefaults=0, TargetFrameRate=10, VerticalSync=20. |
| `ApplicationFrameRateApplicationResult` | Runtime diagnostic declaration · Experimental | Typed result has no public consumer access path in the current Framework host. |
| `ApplicationFrameRateApplicationStatus` | Runtime diagnostic declaration · Experimental | Typed status has no public consumer access path in the current Framework host. |
Guide: [Application Frame Rate](../Guides/Application-Frame-Rate-Usage.md). Check the tracker for current validation scope.

## Game Flow, Route and Activity

| Surface | Category / maturity | Purpose |
|---|---|---|
| `RouteAsset`, `ActivityAsset` | Authoring assets · Stable | From the 1.1.0 baseline, Stable authoring includes preservation and interpretation of the existing serialized schema and stored intent. `RoutePlayerSpatialEntryPolicy` and `TransitionGateMode` remain Experimental behaviors despite being stored by these assets. Activity Player projection/readiness remain Experimental under [IF-ADR-012](../Architecture/ADRs/IF-ADR-012-Activity-Player-Participation-Profile-and-Readiness-Compatibility.md); Route spatial entry and Activity relocation remain Experimental under [IF-ADR-021](../Architecture/ADRs/IF-ADR-021-Activity-Player-Actor-Initial-Placement-Authority.md). Stored fields do not promote those behaviors or require compatibility with pre-1.1.0 assets. |
| `RouteContentProfileAsset`, `ActivityContentProfileAsset` | Profiles · Stable | Declare content owned by their Route or Activity scope. |
| `RouteRequestTrigger`, `ActivityRequestTrigger` | Request components · Stable | Request a Route, request an Activity or clear the Activity from an authored scene/UI event; they do not own navigation authority. |
| `FlowRequestOutcome`, `FlowRequestEventPhase` | Request event vocabulary · Stable | Coarse public outcome and event phase only; detailed framework result kinds remain outside this contract. |
| `RouteContentSceneEntry`, `ActivityContentSceneEntry`, `ActivityContentSceneLoadMode`, `ActivityContentReleasePolicy`, `ActivityVisualTransitionMode` | Serialized content declarations · Stable | Stable declarations and stored intent; their presence does not independently guarantee that every declared scene or transition behavior executes. Runtime ownership and execution remain governed by [IF-ADR-006](../Architecture/ADRs/IF-ADR-006-Loading-Transition-Persistence-and-Diagnostics.md), [IF-ADR-007](../Architecture/ADRs/IF-ADR-007-Activity-Entry-Readiness-and-Reveal-Gating.md), [IF-ADR-008](../Architecture/ADRs/IF-ADR-008-Persistent-Application-Content-Composition.md) and [IF-ADR-011](../Architecture/ADRs/IF-ADR-011-Participant-Aware-Activity-Readiness-Loading-Progress.md). |
| `RouteRequestTriggerUnityEventBridge`, `ActivityRequestTriggerUnityEventBridge`, `RouteRequestTriggerEvent`, `ActivityRequestTriggerEvent` | Request event adapters/payloads · Stable | UnityEvent delivery and request event data for the corresponding triggers; they do not own navigation authority. |
| `RouteContentContribution`, `RouteContentBehaviour`, `IRouteContentLifecycleReceiver`, `RouteContentLifecycleContext`, `RouteContentLifecyclePhase` | Route-owned content lifecycle · Stable | Explicit Route-owned scene content and descendant Enter/Exit callbacks. Contributions may be in the Primary Scene or an execution-ready Additional Scene in that Route's profile. Discovery starts only from loaded roots in the active Route composition and requires the exact assigned Route asset; unrelated loaded scenes are not searched. Enter is parent-first; Exit is child-first; inactive descendants are included and receiver failures are isolated. `localContentId` is explicit identity data but is not required for Route callback dispatch. `Requiredness` is declarative metadata and does not reject Route transitions. This contribution hierarchy can also host Stable Route Activity observers; `RouteActivityTransitionObserverBinding` remains the independent registration option. See [Scene Lifecycle Events](../Guides/Scene-Lifecycle-Events.md), [IF-ADR-041](../Architecture/ADRs/IF-ADR-041-Route-Scoped-Activity-Transition-Observation.md) and [Amendment 002](../Architecture/ADRs/IF-ADR-041-AMENDMENT-002-STABLE-ROUTE-CONTENT-LIFECYCLE.md). |
| `RouteContentLifecycleEvents` | Route Inspector callback bridge · Experimental | Serialized UnityEvent adapter for Route content. The Stable base/interface/context path is available for typed callbacks. |
| `RouteActivityTransitionContext`, `IRouteActivityTransitionObserver` | Lifecycle observer · Stable | Read-only facts and one callback for each committed Activity transition in the active Route scope. Initial entry has a null PreviousActivity; clearing has a null CurrentActivity. Delivery follows Activity Exit/Enter and precedes outgoing content release; failed pre-commit transitions produce no callback. The callback cannot control Activity Flow. |
| `RouteActivityTransitionObserverBinding` | Route Activity observer registration · Stable | Place beneath a loaded root in the active Route composition to discover observers on that object and its descendants. Registration follows hierarchy membership: disabled markers/observers and inactive GameObjects remain registered until the marker or observer is removed or the Route scope is released. Explicit Route scope supplies ownership; the binding has no Route-content identity or requiredness fields. Overlapping binding/legacy discovery notifies each observer once. |

Guide: [Game Flow](../Guides/Game-Flow.md); [Activity Readiness](../Guides/Activity-Readiness.md).

## Activity Readiness

| Surface | Category / maturity | Purpose |
|---|---|---|
| `ActivityReadinessParticipant` | Authoring component · Experimental | Contributes one Required or Optional preparation condition to an Activity readiness occurrence. |
| `ActivityReadinessEvents` | Observer component · Experimental | Presents Preparing, Ready and Not Ready events; it observes readiness and does not decide it. |

Guide: [Activity Readiness](../Guides/Activity-Readiness.md).

## Loading and Transition Presentation

| Surface | Category / maturity | Purpose |
|---|---|---|
| `LoadingProgress` | Normalized Loading progress scalar · Stable | Immutable finite value in the inclusive range 0–1; `FromPercent` converts 0–100 and `PercentRounded` rounds midpoints away from zero. This value alone does not promise a UI, supported adapter or readiness progress. See [IF-ADR-006 Amendment 001](../Architecture/ADRs/IF-ADR-006-AMENDMENT-001-STABLE-LOADING-PROGRESS.md). |
| `LoadingSurfacePolicy`, `ILoadingSurfaceAdapter`, `ILoadingSurfaceProgressPresentationAdapter`, `UnityLoadingSurfaceAdapter` | Loading policy/presentation adapters · Experimental | Persistent presentation and its request/result contracts remain Experimental. `LoadingSurfacePolicy` currently has no serialized GameApplication field or runtime decision path; do not treat it as an active configured policy. Determinate progress requires a progress-capable adapter. |
| `IAsyncLoadingSurfaceAdapter` | Async Loading adapter extension · Experimental | Optional Awaitable show/update/hide extension. It remains separately Experimental pending consumer and lifecycle evidence. |
| `ITransitionEffectAdapter`, `IAsyncTransitionEffectAdapter`, `UnityFadeCurtainEffectAdapter` | Transition presentation adapters · Experimental | Present covered transitions; these adapters do not own Route or Activity flow. |

Guide: [Game Flow](../Guides/Game-Flow.md), [Activity Readiness](../Guides/Activity-Readiness.md). Wait Covered has explicit transition and persistent surface prerequisites.

## Player Participation and Actor

| Surface | Category / maturity | Purpose |
|---|---|---|
| `SceneProvidedLocalPlayerAuthoring` | Authoring component · Stable | Declares a scene-authored Local Player candidate, Slot/Profile references and admission timing. Its required `ActorProfile` and admission timing type have separate Experimental maturity. |
| Minimum Scene-Provided local Player flow | Bounded behavior · Stable from 1.3.0 | Adopts one authored Host and Actor on Activity entry, retains them across a same-Route Activity switch, and releases them after successful controlled Session stop. See [IF-ADR-003 promotion](../Architecture/ADRs/IF-ADR-003-STABLE-MINIMUM-SCENE-PROVIDED-PLAYER-FLOW.md). |
| `LocalPlayerHostAuthoring` | Authoring component · Stable | Explicit technical Host boundary for PlayerInput, ActorMount and Actor Runtime Host configuration. Manager provisioning remains Experimental. |
| `PlayerGameplayInputReader`, `IPlayerGameplayInputReader` | Actor-local gameplay input reader · Experimental | Optional Actor endpoint bound by the Framework to the exact current Activity gameplay input occurrence. Accepts `InputActionReference` as stable action identity and reads from the bound `PlayerInput`'s exact Gameplay Action Map only while gameplay is ready and available. It does not author bindings, own `PlayerInput`, or change map posture. Reuse the Input Actions asset assigned to `PlayerInput`. See [Player Gameplay Input Usage](../Guides/Player-Gameplay-Input-Usage.md). |
| `PlayerSlotProfile` | Profile · Stable for Scene-Provided use | Owns a stable Slot ID and presentation metadata; optional default Actor intent is separate from runtime allocation. |
| `ActorProfile` | Profile · Experimental | Reusable Actor identity/classification and ordered references to Base content part assets. The `visual` key uses the Actor root's existing `VisualContentMount`; the profile does not own an Actor occurrence or its spatial state. Existing inline or legacy serialized data requires the explicit part-asset migration before materialization; no Runtime fallback is used. |
| `GroupId` | Identity value · Experimental | Typed identity of one logical Group, independent of `ActorId`, membership and physical occurrences. |
| `GroupProfile` | Group authoring asset · Experimental | The sole asset that authors a Group's `GroupId` and optional game-neutral presentation. Referencing or loading it does not create runtime state. |
| `ActorGroupSnapshot` | Runtime Group view · Experimental | Read-only value exposing a live Group's `GroupId` and optional `GroupProfile` reference. It does not expose membership or own Group lifecycle. |
| `ActorGroupAccessBinding` | Scoped Group access · Experimental | Binds through a committed Session, Route or Activity content owner. Explicitly creates a Group from its `GroupProfile` or from a dynamic `GroupId`, looks up live Groups, and joins, leaves or queries logical `ActorId` membership. Member and Group list queries return read-only copies within a caller-supplied maximum count and fail rather than truncate. Exact owner release unbinds the component and releases Groups created under that owner. See the [Actor Groups guide](../Guides/Actor-Groups.md). |
| `ActorOccurrenceReference`, `ActorOccurrenceReferenceKind`, `ActorOccurrenceId`, `ActorOccurrence`, `ActorOccurrenceResolution`, `ActorOccurrenceResolutionStatus` | Read-only Actor occurrence contract · Experimental | Selects a Player Slot or ActorId, resolves one current physical root with owner/incarnation evidence, and reports invalid, unavailable, stale or ambiguous outcomes. Exact occurrence selectors become stale after replacement or release. |
| `ActorOccurrenceReferenceBinding`, `ActorOccurrenceReferenceChange`, `ActorOccurrenceReferenceChangeKind` | Scene binding and observer · Experimental | Binds an authored Player Slot or Actor declaration to the host-scoped resolver, exposes `Current` / `TryGetCurrent`, and notifies available, replaced, unavailable, invalidated and scope-release changes. C# consumers use the component without inheriting from it. |
| `IActorOccurrenceQuery`, `ActorOccurrenceQueryBinding` | Scoped on-demand query · Experimental | `ActorOccurrenceQueryBinding` is bound by the commit of the Session, Route or Activity content owner whose roots contain it, and unbound on that owner's rollback/release or at Framework host teardown. Hand its `IActorOccurrenceQuery` to plain C# consumers explicitly. `Resolve(ActorOccurrenceReference)` reads committed state once with the same resolver as the binding. It never throws, dispatches no notification and mutates no binding. Unbound queries return `Unavailable`. The owner defines lifetime only: it does not filter what can be resolved and grants no gameplay authorization. For exact selectors, `Stale` means not physically available now, not end of life. Use it per event or decision, not per frame. The bounded Route-scoped local Player behavior is Stable from 1.3.0 under [IF-ADR-049 Amendment 002](../Architecture/ADRs/IF-ADR-049-AMENDMENT-002-STABLE-LOCAL-PLAYER-OCCURRENCE-QUERY.md). See [Query on demand](../Guides/Actor-Occurrence-References.md#query-on-demand). |
| `IActorOccurrenceRecognitionQuery`, `ActorOccurrenceRecognitionResult`, `ActorOccurrenceRecognitionStatus` | Physical Actor recognition · Experimental | The existing `ActorOccurrenceQueryBinding` also implements this optional read-only capability. `Recognize(Collider)` validates the nearest `ActorDeclaration` and matches its exact GameObject to one current committed Player or NonPlayer occurrence through the existing Actor authority. It returns typed `ActorOccurrence` evidence. Different roots with the same `ActorId` are physically disambiguated; multiple current exact-root matches return `Ambiguous`. Missing declarations return `Unrecognized`; invalid declarations return `Invalid`; uncommitted, released or otherwise unavailable occurrences return `Unavailable`. Recognition does not perform spatial discovery or visibility checks, mutate bindings, or grant gameplay authority. See [Physical Actor recognition](../Guides/Actor-Occurrence-References.md#physical-actor-recognition). |
| `ActorOccurrencePublication`, `ActorOccurrencePublicationScope`, `ActorOccurrencePublicationToken` | Explicit NonPlayer publication · Experimental | A publication marker must sit on the same GameObject as its NonPlayer `ActorDeclaration`. Owner-registered static Route, Activity and Persistent Content roots open contributions directly on `ActorOccurrencePublication`; dynamic producers use an explicitly composed Scope and exact token. |
| `PlayerActorCompositionAccess`, `IPlayerActorCompositionAccess`, `PlayerActorCompositionContributionRequest`, `PlayerActorCompositionContribution`, `PlayerActorCompositionPart`, `PlayerActorCompositionOperationResult` | Player Actor keyed contribution · Experimental | `PlayerActorCompositionAccess` receives a Route/Activity-scoped binding for game components and opens contributions for the exact current Player/Actor occurrence through the existing Composer. Results include occurrence identities, revision, status and issue. |
| `ActorOccurrenceCompositionPart`, `ActorOccurrenceCompositionContribution`, `ActorOccurrenceCompositionOperationResult` | NonPlayer keyed contribution · Experimental | Adds, removes or adopts keyed parts for an exact current NonPlayer occurrence. Static owner-registered content opens through its root publication; dynamic content uses its publication token. Results retain occurrence, owner, revision, status and issue. The authored mount is explicit and separate from camera observation. |
| `PlayerActorSelectionDuplicatePolicy` | Session Actor-selection policy · Experimental | Selects whether ActorProfile identities may repeat across joined Slots. The type carries `FrameworkApiStatusAttribute(Experimental)` and is stored by Stable `GameApplicationAsset`; its existing serialized data remains covered by that asset's Stable authoring schema. See [IF-ADR-003](../Architecture/ADRs/IF-ADR-003-Player-Participation-and-Actor-Lifecycle.md). |
| `PlayerSessionProfile`, `PlayerHostProvisioningMode` | Session profile/configuration · Experimental | Configure supported Slots, initial Session intent and Scene-Provided or Manager-Provisioned Host mode. |
| `LocalPlayerProvisioningAuthoring` | Authoring · Experimental | Configures explicit runtime Manager-Provisioned Player creation. |
| `LocalPlayerProvisioningSetupCreator.TryApplyDerivedPlayerLimit` | Editor authoring · Development Tooling | Applies the Player Session Profile's Supported Slots count to the supplied PlayerInputManager. Available from 1.2.3. Save the owning scene or prefab after applying it. |
| `PlayerSessionJoinTrigger`, `LocalPlayerProvisioningConsumerScope`, `LocalPlayerJoinRequest`, `LocalPlayerJoinOutcome`, `LocalPlayerJoinOutcomeCode`, `LocalPlayerJoinAdmissionState` | Manager-Provisioned Join boundary · Stable | The single public Join request boundary under IF-ADR-046. The trigger delegates through the active Route/Activity occurrence; the bounded outcome does not expose Session/Slot, Host or Actor evidence. `InputDevice` is part of the request contract. |
| `PlayerSessionObserver` and remaining Player Session command triggers | Observation/request components · Experimental | Explicit Session observation and Leave/Actor-selection/Joining commands. They do not replace physical Actor materialization and do not provide a second Join request path. The inherited `PlayerSessionScopedAccessConsumer.TryGetAccess` helper is protected for derived implementations; external consumers use Observer reads and authored command triggers. |
| `IPlayerSessionScopedAccess` | Scoped Player access contract · Experimental | Exposes independent Session observation, Leave, Joining, Slot/Actor operations and Gameplay Availability block/release. It is not a Join request entry point. Its broader Session contract remains Experimental. |
| `LocalPlayerJoinStatus` | Runtime diagnostic value · Experimental | Used by `PlayerActorPreparationRuntimeHostSnapshot.LastJoinStatus`; it is separate from the bounded `LocalPlayerJoinOutcome` returned by the Join boundary. |
| `PlayerGameplayAvailabilityBlockToken`, `PlayerGameplayAvailabilityBlockResult`, `PlayerGameplayAvailabilityBlockStatus` | Gameplay Availability values · Stable | Stable contract for independent occurrence-scoped block ownership and operation outcome. Result Message is diagnostic text, not a control value or localization contract. These blocks affect Runtime Gameplay Availability, not structural `GameplayReady`; they do not promote `IPlayerSessionScopedAccess`. |
| `PlayerGameplayAvailabilityBlockTrigger` | Authoring component · Stable | UnityEvent/UI surface for one consumer-owned block targeting one authored `PlayerSlotProfile`. It owns/releases only its token, binds through Route/Activity scoped access and does not represent turns or select among Players. Its scoped runtime dependency `IPlayerSessionScopedAccess` remains Experimental; arbitrary Persistent Content does not receive Activity binding. |
| `SceneProvidedLocalPlayerCreator` | Editor tooling · DevelopmentTooling | Creates an initial technical composition shell. It is not runtime ownership, admission or a completion check. |

Maturity scope: IF-ADR-044 certifies the runtime block/release scenarios at 8/8 with BaselineRestored; FirstGame manually validates trigger composition, independent P1/P2 ownership, teardown and Pause. Neither result promotes IPlayerSessionScopedAccess as a whole. Separately, user-reported QA-IF-ADR-036 Play Mode evidence is 8/8 for the supported Transition Gate sequence, including Pause rejection while the Gate is active and Pause/Resume after release; simultaneous active Pause and Transition Gate remains unsupported and uncertified. None of this expands Stable contracts. Gameplay readiness semantics remain Experimental and are defined by [IF-ADR-036](../Architecture/ADRs/IF-ADR-036-Gameplay-Readiness-and-Runtime-Gameplay-Availability-Separation.md) and [IF-ADR-012](../Architecture/ADRs/IF-ADR-012-Activity-Player-Participation-Profile-and-Readiness-Compatibility.md).

Guide: [Player Participation and Local Player](../Guides/Player-Usage.md), [Actor Composition Usage](../Guides/Actor-Composition-Usage.md), [Actor Occurrence References](../Guides/Actor-Occurrence-References.md). Scene-Provided is Stable authoring that requires Experimental Actor/session-profile configuration; the end-to-end composition therefore has a mixed maturity boundary. IF-ADR-046 and accepted Amendments 001–003 make only the `PlayerSessionJoinTrigger` + `LocalPlayerProvisioningConsumerScope` + request/outcome types listed above Stable for technical Session admission and Host commit. Actor preparation and composition remain outside the original Join outcome guarantee. From 1.3.0, the [minimum composed local Player flow](../Architecture/ADRs/IF-ADR-046-AMENDMENT-004-MINIMUM-COMPOSED-PLAYER-FLOW.md) separately provides a Stable behavior guarantee for one Manager-Provisioned Slot, its default Actor with one authored visual Base part, and release after successful controlled Session stop. The underlying profile APIs, general composition, Gameplay Readiness and Session observation retain their individual maturity. Certification accepts the partial provenance and residual risk recorded in Amendment 003; artifact hashes do not imply execution SHA linkage.

Local multiplayer is composed from Player Slots, admission/provisioning and camera Output assignments; there is no separate local multiplayer authority. See [Player Usage](../Guides/Player-Usage.md) and [Camera Usage](../Guides/Camera-Usage.md).

## Camera

From 1.3.0, the [single local Player camera flow](../Architecture/ADRs/IF-ADR-043-STABLE-SINGLE-PLAYER-CAMERA-OUTPUT.md)
has a bounded Stable behavior guarantee for initial fallback, exact
`PlayerInput.camera` binding after Join and restored fallback after Leave.

| Surface | Category / maturity | Purpose |
|---|---|---|
| `CameraOutputAuthoring` | Unity authoring component · Stable | Binds an explicit Unity Camera, Cinemachine Brain and Fallback rig to an Output. |
| `CameraRigComposer` | Authoring/materialization component · Stable | Configures and materializes a local Cinemachine rig; it does not select an active camera or own the Unity Camera/Brain. |
| `FollowCameraRigBehaviorDefinition`, `FollowCameraRigMode` | Rig behavior asset and mode · Experimental | Fixed Offset remains the default for existing assets. Screen Composer Follow maps to Cinemachine `CinemachinePositionComposer` and keeps orientation fixed; Cinemachine 3.1.7 does not expose an independent Soft Zone control for this component. |
| `CameraRigPreviewController` | Editor authoring tool · Development Tooling | Enables an Edit Mode output for the original materialized `CinemachineCamera` using a temporary Unity Camera and CinemachineBrain under the owning rig. Save Configuration writes supported fields to their existing authoring owners and persists selected prefab properties; Disable restores transient target/channel state and unsaved rig edits. It does not participate in runtime camera selection. |
| `CameraOutputId`, `CameraRigReference`, `CameraRigPresentationIntent`, `CameraTargetRequirement`, `CameraResolvedTargets`, `CameraOperationStatus`, `CameraIssue`, `CameraIssueSeverity` | Camera supporting values · Stable within the per-Output Session 1..N surface | Values and diagnostics used by the supported Output/rig surface under [IF-ADR-038](../Architecture/ADRs/IF-ADR-038-Session-Player-Camera-Assignments-and-Occurrence-Lifecycle.md); they do not stabilize Session Assignment assets, Actor Subject authoring, split-screen or additional Session Camera operations. |
| `CameraOutputDefinition` | Physical Output identity asset · Stable from 1.3.0 | Preserves the exact authored definition reference and its persisted `CameraOutputId` projection. Invalid IDs fail validation. A Camera Session rejects duplicate IDs across its Outputs. See [IF-ADR-032 promotion](../Architecture/ADRs/IF-ADR-032-STABLE-CAMERA-OUTPUT-IDENTITY.md). |
| `SessionCameraAssignmentAsset` | Session Camera policy asset · Experimental | Configures the policy with a direct Rig Prefab reference. |
| `ActorCameraSubjectAuthoring` | Actor authoring component · Experimental | Supplies an explicit Observation Transform for an exact Actor occurrence. |
| `GameApplicationAsset.StartupCameraAssignments` and `SessionCameraAssignmentAsset` | Session authoring · Experimental | Configure occurrence mode, membership/target policy, Rig Prefab and explicit Output mapping. Assignment assets are the sole Player Slot → Output authority; `CameraSessionConfiguration` owns only physical Output capacity. Focused evidence: IF-ADR-042 QA 7/7, IF-ADR-043 QA 7/7, QA-NEW-004 9/9 and Camera Editor 78/78; broader IF-ADR-038 recertification and transactional failure-path coverage remain separate. |
| `SessionCameraAssignmentCommandTrigger`, `SessionCameraAssignmentCommandKind` | Runtime request component and command selection · Experimental | The Trigger is an optional Inspector/UnityEvent adapter for activating, transactionally replacing, or clearing a Session Camera Assignment through Session Camera authority. The command kind is Experimental with this Trigger; this does not change the separate IF-ADR-039 Stable command port/consumer contract. Binding is covered by Framework Editor tests, but direct execution of all command modes through this trigger has no recorded consumer validation. Its Assignment asset dependency remains Experimental. |
| `ISessionCameraAssignmentCommandPort`, `ISessionCameraAssignmentCommandConsumer` | Runtime command/injection contract · Stable | The Session command port exposes Activate/Replace/Clear independently of UI. Scene-local gameplay components can implement the consumer contract and receive the exact port for their composition lifetime; the optional Trigger uses the same contract. The methods accept Experimental Assignment assets; this promotion does not stabilize those assets or extend evidence beyond the IF-ADR-039 flow. |

Maturity scope: the Stable command boundary is limited to IF-ADR-039 Activate/Replace/Clear, exact composition binding and the successful GameFlow sequence. Framework Editor tests cover invalid-candidate preservation/rollback; QA/consumer execution does not certify every Assignment/Output failure topology. Assignment and Actor Subject assets remain Experimental.

Activate/Replace/Clear belong to the Session Camera command contract and are independent of UI. Gameplay components receive the public port through `ISessionCameraAssignmentCommandConsumer`; the Trigger is one optional UnityEvent adapter implementing that contract. Consumers reference Assignment assets; their generated IDs are not manually authored integration inputs. Composition binding follows [IF-ADR-040](../Architecture/ADRs/IF-ADR-040-Scene-Composition-Binding-Model.md).

Guide: [Camera Usage](../Guides/Camera-Usage.md).

## Input and Pause

| Surface | Category / maturity | Purpose |
|---|---|---|
| `PlayerPauseInput` | Authoring component · Stable, single-player scope | Binds a Pause action to the admitted Local Player Host. |
| `PauseRequestTrigger` | Request component · Stable, single-player scope | Requests Pause, Resume or Toggle without owning Pause state. |
| `ActivityPauseAuthoring` | Activity authoring · Stable, single-player scope | Declares required/optional Activity Pause binding intent. |
| `GateBlocker`, `GateSnapshot`, `GateDecision`, `GateDecisionStatus`, `GateEvaluationResult`, `GateScope`, `GateDomain` | Gate values and evaluation · Stable, single-player Pause/Input/Gate scope | Expresses logical blockers and evaluation results. It does not own a generic Gate service or physically mutate PlayerInput. |
| `UnityPlayerInputGateAdapter` | Unity Input adapter · Stable, single-player scope | Projects the logical Gate onto the explicitly configured PlayerInput/Gameplay Action Map when its canonical binding and physical write succeed. `IsBlockedByAdapter` is true only while the adapter owns a block and read-back confirms the exact map is disabled; bounded automatic retries and explicit retry controls do not guarantee physical suppression after persistent failure. See [IF-ADR-005](../Architecture/ADRs/IF-ADR-005-Input-Pause-Gate-and-Reset.md). |
| `PlayerInputActionMapReference` | Input reference value · Stable, single-player scope | Identifies a map by stable map ID rather than runtime name lookup. |
| `UnityPauseSurfaceAdapter`, `UnityPauseResidentSurfaceAdapter` | Unity presentation adapters · Stable | Project Pause state onto explicit authored surfaces. |
| `IPauseSurfaceAdapter` | Consumer adapter contract · Stable | Presents a Pause snapshot; does not own Pause, input or time scale. |
| `PauseState`, `PauseSnapshot`, `PauseRequest`, `PauseRequestId`, `PauseRequestKind`, `PauseRequestStatus`, `PauseResult`, `PauseIssue`, `PauseIssueSeverity`, `PauseInputActionId`, `PauseInputCommandKind`, `PauseInputIntent`, `PauseInputSignal`, `PauseInputSourceKind`, `PauseActivityBindingIntent`, `PauseActivityBindingIntentResolution`, `PauseActivityBindingIntentStatus`, `PauseActivityBindingRequiredness`, `PausePresentationIntent`, `PauseVisualSurfaceKind`, `PauseGateBlockerPolicy` | Pause supporting values/policy · Stable, single-player scope | Typed request and observation vocabulary plus passive logical Gate projection. The policy does not own Pause/Gate state or physical input; see [IF-ADR-005](../Architecture/ADRs/IF-ADR-005-Input-Pause-Gate-and-Reset.md). |
| `ActivityPauseAuthoringValidator` | Explicit-root authoring validator · Stable | Resolves supplied Activity Pause declarations only; it does not perform global discovery or create runtime bindings. |
These Stable surfaces do not define multiplayer Pause policy. InputMode was
removed as a public subsystem, including its former Stable vocabulary. The
Pause binding performs its internal transaction within the Pause owner; the
Gate remains logical authorization, and the Unity adapter/writer remains the
only authority that applies physical `PlayerInput` posture. See [IF-ADR-005](../Architecture/ADRs/IF-ADR-005-Input-Pause-Gate-and-Reset.md)
for the explicit breaking decision and migration.

Guide: [Input and Pause](../Guides/Pause-Usage.md).

## Progression Save

| Surface | Category / maturity | Purpose |
|---|---|---|
| `IProgressionSaveStore` | Backend adapter contract · Stable | Backend-neutral slot read/write/delete contract for custom or third-party storage adapters. |
| `ProgressionSaveBackendId`, `ProgressionSaveRecordId`, `ProgressionSaveSlotId`, `ProgressionSavePayload`, `ProgressionSavePayloadFormat`, `ProgressionSaveSlotRecord`, `ProgressionSaveReadStatus` / `ProgressionSaveReadResult`, `ProgressionSaveWriteStatus` / `ProgressionSaveWriteResult`, `ProgressionSaveDeleteStatus` / `ProgressionSaveDeleteResult` | Backend contract values · Stable | Data and operation vocabulary for the Stable store port. This does not promote `ProgressionSaveProfile`, the built-in JSON backend, autosave or gameplay snapshotting. See [IF-ADR-018](../Architecture/ADRs/IF-ADR-018-Progression-Save-Backend-Independence-and-Persistence-Domain-Boundaries.md). |
| `ProgressionSaveProfile` | Authoring profile · Experimental | Selects the application backend; it does not hold live save state or issue gameplay requests. |
| `JsonProgressionSaveStore` | Concrete backend API · Experimental | From 1.3.0, sequential slot write, reopen, read and delete through the store port have a bounded Stable behavior guarantee. See [IF-ADR-018 promotion](../Architecture/ADRs/IF-ADR-018-STABLE-LOCAL-JSON-SLOT-PERSISTENCE.md). Physical transaction files are implementation details. |

Guides: [Progression Save authoring](../Guides/Progression-Save-Authoring.md), [backend adapter contract](../Guides/Progression-Save-Backend-Adapter-Contract.md), [built-in JSON backend](../Guides/Progression-Save-Built-In-Json-Backend.md).

## Reset

From 1.3.0, [direct Object active-state Reset](../Architecture/ADRs/IF-ADR-035-STABLE-DIRECT-OBJECT-ACTIVE-RESET.md)
has a bounded Stable behavior guarantee for one registered Route subject
with an explicit baseline.

Reset authoring is Experimental. The supported consumer model is semantic authoring around Resettable, capabilities, compositions and Reset targets; registry mechanics and runtime-generated identities are not the normal gameplay API.

`UnityResetSubjectAdapter` and its independent registration contract were deliberately removed under RESET-035-H and IF-GOV-001. Existing authored Adapter components and custom implementations of its ID/registration contracts must migrate to `Resettable` owner-aware composition; no compatibility API is provided. See the migration guidance in [Reset Usage](../Guides/Reset-Usage.md).

| Surface | Category / maturity | Purpose |
|---|---|---|
| `Resettable` | Authoring component · Experimental | One independently executable Reset subject and hierarchy boundary for local Reset capabilities. Nested Resettables form independent boundaries. |
| `ResetComposition` | Authoring component · Experimental | Resolves a deterministic set of Resettables. It is not itself a Reset subject. |
| `ResetRequestTrigger` | Request component · Experimental | Sole normal Reset request surface for Object, Composition, CurrentActivity and CurrentRoute targets. |
| `ActivityRestartTrigger`, `ActivityRestartTriggerEvent`, `ActivityRestartResult`, `ActivityRestartResultStatus` | Activity restart request/results · Experimental | Clears and re-enters an Activity while executing its selected ResetTarget. Use this component for restart; it is not a substitute for ordinary Reset requests. See [Reset Usage](../Guides/Reset-Usage.md). |
| `ResetTarget`, `ResetObjectTarget`, `ResetCompositionTarget` | Target values · Experimental | Express semantic target intent and Direct/Stable addressing without exposing registry mechanics. |
| `ResetMembership` | Authoring policy · Experimental | Controls CurrentActivity/CurrentRoute inclusion independently from content ownership. |
| `ResetReferenceMode` | Addressing policy · Experimental | Selects Direct typed references or Stable IF-ADR-014 addressing for Object/Composition. |
| `UnityResetParticipantBehaviour`, `IUnityResettable` | Capability contracts · Experimental | Implement synchronous Reset capabilities collected within a `Resettable` hierarchy boundary; authored participant IDs are not required. |
| `IUnityResettableMetadata` | Optional capability metadata · Experimental | Supplies `ResetRequiredness`, `ResetOrder` and `ResetDisplayName` for a custom `IUnityResettable`. |
| `UnityTransformResetParticipant` | Reset capability · Experimental | Restores an authored Transform baseline. |
| `UnityGameObjectActiveResetParticipant` | Reset capability · Experimental | Restores an authored GameObject active-state baseline. |

Under `Resettable`, collected capability identity is runtime-generated/deterministic; consumers do not need to author participant IDs for the normal path.

Guide: [Reset Usage](../Guides/Reset-Usage.md). Architecture: [IF-ADR-035](../Architecture/ADRs/IF-ADR-035-Reset-Composition-Ownership-Membership-and-Targeting.md).

## Optional Audio

The Audio assembly and BGM feature are optional; Framework Core does not require Audio to start an application. The following contract is Stable when `Immersive.Framework.Audio` is enabled with the `com.immersive.audio` provider boundary at v0.2.4 or newer.

| Surface | Category / maturity | Purpose |
|---|---|---|
| `RouteBgmAuthoring`, `ActivityBgmAuthoring`, `FrameworkBgmDirector`, `FrameworkBgmRoutePolicy`, `FrameworkBgmActivityPolicy`, `FrameworkBgmOperationResult`, `FrameworkBgmOperation`, `FrameworkBgmOperationOutcome` | Optional Audio BGM intent and logical outcomes · Stable | Independent Route/Activity intent policies, explicit Director operations and provider-confirmed logical outcomes. The Framework owns intent and confirmed evidence; the Audio provider owns physical playback and transition execution. Stable status does not guarantee audibility, fade/crossfade behavior or timing. See [IF-ADR-013 Amendment 001](../Architecture/ADRs/IF-ADR-013-AMENDMENT-001-STABLE-OPTIONAL-BGM-CONTRACT.md). |

Guide: [Audio Usage](../Guides/Audio-Usage.md).

## Logging

Framework logging configuration uses the separate `com.immersive.logging` package. Its types are not Framework package APIs.

Guide: [Logging Usage](../Guides/Logging-Usage.md).

## Scene Lifecycle

| Surface | Category / maturity | Purpose |
|---|---|---|
| `SceneLifecycleEvents` | Observer component · Experimental | Observes events for Framework-managed scene scope; it does not replace Unity SceneManager or create a general lifecycle authority. |
| `ActivityContentContribution`, `ActivityContentBehaviour`, `IActivityContentLifecycleReceiver`, `ActivityContentLifecycleContext`, `ActivityContentLifecyclePhase` | Activity-owned content and lifecycle callbacks · Stable | Explicit Activity plus localContentId ownership with descendant Enter/Exit receivers. Use the base/interface when callback code needs the immutable transition context. Invalid Required contributions may reject before commit; invalid Optional contributions are non-blocking. Visibility remains a separate ActivityVisibilityRule contract. Shared ID/scope/requiredness values are listed below. See [Scene Lifecycle Events](../Guides/Scene-Lifecycle-Events.md) and [IF-ADR-009 Amendment 001](../Architecture/ADRs/IF-ADR-009-AMENDMENT-001-STABLE-CONTENT-CONTRIBUTION-BOUNDARY.md). |
| `ActivityContentLifecycleEvents` | Activity Inspector callback bridge · Experimental | Serialized UnityEvent adapter without lifecycle context parameters; use the Stable receiver/base-class path for typed callbacks. |
| `LocalContentId`, `LocalContentScopeKind`, `FrameworkContentRequiredness` | Shared local contribution values · Stable | `LocalContentId` is explicit, normalized and ordinally compared; its default is invalid. `LocalContentScopeKind` values are Unknown=0 and SceneAuthored=10. `FrameworkContentRequiredness` values are Optional=0 and Required=10; each owning contract defines whether and how that value affects behavior. `LocalContentIdentity` remains Experimental. See [IF-ADR-009 Amendment 001](../Architecture/ADRs/IF-ADR-009-AMENDMENT-001-STABLE-CONTENT-CONTRIBUTION-BOUNDARY.md). |
| `LocalContentIdentity` | Local content identity composition · Experimental | Combines the stable local ID with broader scope/owner metadata and depends on Experimental `FrameworkContentScope`. Use `LocalContentId` and `LocalContentScopeKind` directly when only the stable value vocabulary is needed. See [IF-ADR-009 Amendment 001](../Architecture/ADRs/IF-ADR-009-AMENDMENT-001-STABLE-CONTENT-CONTRIBUTION-BOUNDARY.md). |
| `ActivityVisibilityRule`, `ActivityVisibilityEvaluation`, `ActivityVisibilityMatchMode`, `ActivityVisibilityNoActivePolicy` | Activity presentation visibility · Stable | Evaluates an explicit Activity list and match/no-active policies, then controls only the rule GameObject presentation state. Invalid rules are ignored and non-blocking. It does not own content, Requiredness or transition readiness. See [Scene Lifecycle Events](../Guides/Scene-Lifecycle-Events.md) and [IF-ADR-009 Amendment 002](../Architecture/ADRs/IF-ADR-009-AMENDMENT-002-STABLE-ACTIVITY-VISIBILITY-BOUNDARY.md). |

Guide: [Scene Lifecycle Events](../Guides/Scene-Lifecycle-Events.md).

## UI Integration

The Framework has no general-purpose UI system or standalone UI API. Use feature-owned request triggers and presentation adapters listed in the relevant sections; game screens and their composition remain consumer-owned.

## Types not recommended for direct game use

Internal hosts, runtime modules, binders, binding results, token types and projection/evidence structures exist to implement lifecycle and diagnostics. They are not a second authoring or gameplay API. Use the supported feature-specific command/request contracts and adapters; do not infer support solely from a type being declared `public`.

## Related architecture

- [IF-ADR-003 — Player Participation and Actor lifecycle](../Architecture/ADRs/IF-ADR-003-Player-Participation-and-Actor-Lifecycle.md)
- [IF-ADR-005 — Input, Pause, Gate and Reset](../Architecture/ADRs/IF-ADR-005-Input-Pause-Gate-and-Reset.md)
- [IF-ADR-015 — Player provisioning commands and observation](../Architecture/ADRs/IF-ADR-015-Player-Provisioning-Commands-and-Consumer-Observation-Surface.md)
- [IF-ADR-019 — Session Player lifetime and Activity representation](../Architecture/ADRs/IF-ADR-019-Session-Player-Lifetime-and-Activity-Representation-Authority.md)
- [IF-ADR-038 — Session Camera and Actor occurrence authority](../Architecture/ADRs/IF-ADR-038-Session-Player-Camera-Assignments-and-Occurrence-Lifecycle.md)
- [IF-ADR-039 — Session Camera Assignment command boundary](../Architecture/ADRs/IF-ADR-039-Session-Camera-Assignment-Command-Boundary.md)
- [IF-ADR-040 — Scene Composition Binding Model](../Architecture/ADRs/IF-ADR-040-Scene-Composition-Binding-Model.md)
- [IF-ADR-041 — Route-Scoped Activity Transition Observation](../Architecture/ADRs/IF-ADR-041-Route-Scoped-Activity-Transition-Observation.md)
- [IF-ADR-049 — Public Actor Occurrence Reference and Resolution](../Architecture/ADRs/IF-ADR-049-Public-Actor-Occurrence-Reference-and-Resolution.md)
