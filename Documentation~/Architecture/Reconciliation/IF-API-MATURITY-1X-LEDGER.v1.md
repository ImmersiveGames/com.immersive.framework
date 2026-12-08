# IF-API-MATURITY-1X-LEDGER.v1

Status: **Activity visibility and LoadingProgress Stable promotions accepted and verified on current source; portfolio reconciliation remains open.**
As of: 2026-12-07
Checkout: Framework 1.2.3 source, branch codex/api-maturity-route-observer-041, baseline commit cad0929aa253ff9bb21aa1780d6b7e54302ce925.

## Purpose and authority

This ledger indexes public Experimental declarations by consumer-contract family for the approved [1.x maturity plan](../Plans/IF-PLAN-1X-API-MATURITY-AND-2.0-READINESS.v1.md). It is traceability, not an independent maturity authority. IF-GOV-001, the owning accepted ADR, source metadata, and documented behavior remain authoritative. The [Public API](../../API/Public-API.md) is explicitly a curated map; this ledger supplements it with the source-wide Experimental declaration index.

A family disposition below is a portfolio record, not an independent maturity authority. The original inventory pass did not change Runtime metadata; subsequent owner-accepted amendments promoted the bounded contracts listed in the current reconciliation update.

## Source inventory method and totals

The source scan covers Runtime and Editor C# declarations carrying FrameworkApiStatusAttribute in this checkout. The attribute targets types (class, struct, interface, enum, delegate), so the scan accounts for type declarations and does not infer member-level contract guarantees. It matched each attribute to the following type declaration, then compared public type declarations against status metadata. Appendix A records every public Experimental type, its source path and metadata note.

| Scope | Stable | Experimental | Internal | DevelopmentTooling | Deferred | Removed | Total |
|---|---:|---:|---:|---:|---:|---:|---:|
| Public Runtime/Editor types | 137 | 452 | 18 | 27 | 0 | 0 | 634 |
| Non-public Runtime/Editor types | 0 | 31 | 200 | 0 | 2 | 0 | 233 |
| Total attributed types | 137 | 483 | 218 | 27 | 2 | 0 | 867 |

**Inventory correction (2026-12-07):** The earlier table counted two public nested `Binding` declarations as non-public: `ActivityPlayerRelocationAuthoring.Binding` and `RoutePlayerSpatialEntryAuthoring.Binding`. The prior Stable total was also one too high. Recounting source declarations and their `FrameworkApiStatusAttribute` values yields 634 public declarations and 867 attributed types, as shown above. The metadata test suite checks attribute behavior; it does not assert these inventory totals.

All 452 current public Experimental declarations are under Runtime; the scan found none under Editor. The current 137 public Stable declarations include the initial 107-type baseline, the accepted Frame Rate and Route observer promotions, the dependency-closed Activity/Route/shared-value/optional-BGM contracts, four Activity visibility declarations accepted under IF-ADR-009 Amendment 002, and `LoadingProgress` accepted under IF-ADR-006 Amendment 001. The source inventory found no public type declaration without maturity metadata and no unmatched public Stable or Experimental metadata declaration. Public DevelopmentTooling and Internal types are not product consumer contracts and are outside this portfolio.

Source counts are not test or compatibility evidence. The 31 non-public Experimental declarations are included in the count but are not assigned consumer contracts here. The 1.1.0 Stable baseline and migration rule remain those of IF-ADR-047; no compatibility obligation is inferred for pre-1.1.0 data or Experimental contracts.

## Candidate queue and current dispositions

The first three queue positions preserve the approved plan order. Project Frame Rate authoring is now accepted Stable under IF-ADR-017 Amendment 001; its diagnostic result/status declarations remain Experimental.

| Queue | Contract | Current disposition | Evidence and open gate |
|---:|---|---|---|
| 1 | Committed Activity transition observer, independent binding and Route Content dependency | Stable in current source under IF-ADR-041 Amendments 001/002; Route Content callbacks were added by the 2026-12-07 owner-approved dependency closure. | Prior observer suites were 13/13, RouteLifecycle 17/17 and metadata 13/13. Latest current-source RouteLifecycle suite passed 37/37 and API metadata passed 15/15; the independent marker remains a supported registration option. |
| 2 | Project Frame Rate authoring: ApplicationFrameRatePolicy + ApplicationFrameRateMode | Stable in source for 1.x authoring; result/status remain Experimental | The Project Owner accepted Amendment 001 on 2026-12-06. Current-source Performance suite 15/15, host lifecycle regression 9/9, and post-promotion FrameworkApiStatusMetadataTests 12/12. Exact serialized fields, modes and exclusions are in the accepted amendment. Result/status still have no public access path. No mobile Player run was performed. Included for the next eligible MINOR after 1.2.3. |
| 3 | Player Gameplay Input Reader and its binding/availability vocabulary | Retain Experimental through 1.x; no promotion accepted | Focused current-source package tests passed 9/9 on 2026-12-08; the full PlayerParticipation Editor suite passed 116/116 on 2026-12-07. The corrected planet-devourer StandaloneWindows64 PlayMode scenario passed 1/1 on Unity 6000.6.10f1. It verifies existing PlayerInput actions, Gate-closed rejection and restoration, positive Move/Jump phases, paired synthetic Keyboard/Mouse, prepared Actor replacement, stale-reader invalidation, Player Leave/rejoin and fresh binding. See the Task 3 archive links. | Keep the full nine-type family Experimental until the Project Owner accepts the exact Stable API boundary; candidate scope is the four read methods, with broader binding/diagnostic vocabulary reviewed separately. Physical hardware and product/release builds are not claimed. |
| 4 | Optional BGM bridge: RouteBgmAuthoring, ActivityBgmAuthoring, FrameworkBgmDirector, policies and provider-confirmed operation result vocabulary | Stable in current source under IF-ADR-013 Amendment 001 for the next eligible 1.x MINOR after 1.2.3 | IF-ADR-009 Amendment 001 and IF-ADR-041 Amendment 002 close the Activity/Route lifecycle dependencies. Historical IF-ADR-013 evidence includes Scene Composition 5/5, QA-NEW-005 12/12 (2026-10-03) and three consumer contexts. Current-source `FrameworkBgmDirectorCompositionTests` passed 6/6 with provider v0.2.4; current metadata passed 15/15. The existing `planet-devourer` consumer passed current authoring/import and logical runtime checks 4/4 with local Framework 1.2.3 and Audio provider 0.2.4 ([test source](../../../../../planet-devourer/Assets/Tests/EditMode/BgmConsumerValidation/BgmConsumerSceneImportTests.cs), [NUnit XML](../../../../_codex_validation/maturity-stable-20261207/PlanetDevourer-BgmConsumerTests-final2.xml)). Physical transition timing remains provider-owned. |
| 5 | LoadingProgress normalized scalar | Stable in current source under IF-ADR-006 Amendment 001 for the next eligible 1.x MINOR after 1.2.3 | Current-source LoadingProgress tests passed 13/13, post-promotion API metadata tests passed 15/15, and a non-friend consumer probe compiled and ran against the local package. This immutable finite 0–1 scalar does not imply readiness, UI or adapter guarantees. |

Audio remains the fourth discovered candidate in the original review order; its boundary is now accepted and promoted in source by IF-ADR-013 Amendment 001. LoadingProgress is a later, independent narrow promotion. This ledger records current dispositions and does not publish a package.

## First-pass reconciliation of prioritized candidates

This section reconciles public surface shape, serialization/lifetime, dependencies and evidence for queue positions 1–4. Route observer, Project Frame Rate, the dependency-closed optional BGM contract and LoadingProgress are Stable in current source; Player Gameplay Input Reader remains Experimental. Current RouteLifecycle tests pass 37/37 and FrameworkApiStatusMetadataTests pass 15/15. Current BGM behavior and LocalContentIdentity suites, plus BGM consumer authoring/import, remain to be rerun before packaging the next eligible MINOR.

### 1. Route Activity transition observer

RouteActivityTransitionContext exposes PreviousActivity, CurrentActivity, Source and Reason; its constructor is internal. IRouteActivityTransitionObserver exposes one read-only committed-transition callback. The Stable path discovers observers beneath RouteActivityTransitionObserverBinding in explicit active Route composition roots, including inactive descendant GameObjects. The marker declares no local-content identity or requiredness.

RouteContentContribution and the callback/observer-discovery path are Stable under IF-ADR-041 Amendment 002 and depend on the Stable local-content value vocabulary in IF-ADR-009 Amendment 001. The independent binding remains separately supported. Route `Requiredness` does not enforce missing contributions; the local ID is exposed but is not required by callback dispatch.

Pre-expansion current-source evidence on 2026-12-07:

### 2. Project Frame Rate

The accepted Stable authoring boundary is **ApplicationFrameRatePolicy** and **ApplicationFrameRateMode**, serialized through the Stable ImmersiveFrameworkSettingsAsset.FrameRatePolicy project setting. The policy serializes mode (default UseUnityDefaults), targetFrameRate (default 60) and vSyncCount (default 1), and exposes Mode, TargetFrameRate, VSyncCount and TryValidate. The enum values are UseUnityDefaults=0, TargetFrameRate=10 and VerticalSync=20. The accepted decision is in [IF-ADR-017 Amendment 001](../ADRs/IF-ADR-017-AMENDMENT-001-STABLE-BOUNDARY.md).

The Stable behavior preserves current Unity values for UseUnityDefaults; requires a positive target FPS for TargetFrameRate and applies that FPS with VSync 0; and requires VSync count 1–4 for VerticalSync and applies target FPS -1. The host validates the project policy before creation and applies it at startup before Game Flow work. Invalid policy blocks boot before Unity pacing values are mutated. The contract has no Session override, Preferences persistence or adaptive pacing.

ApplicationFrameRateApplicationStatus and ApplicationFrameRateApplicationResult are public declarations but are not a public consumer contract in the inspected source: FrameworkRuntimeHost and ApplicationFrameRatePolicyApplier are Internal, LastFrameRateApplicationResult is internal, and the result constructor is internal. They remain Experimental under accepted Amendment 001. If consumers need typed runtime diagnostics, expose and review a separate public access path before stabilizing those types. The internal result currently records raw serialized policy fields in RequestedTargetFrameRate/RequestedVSyncCount, even when one field is inactive for the selected mode; that behavior is covered by tests but is not part of the Stable authoring surface. ApplicationFrameRatePolicyApplier remains Internal.

Current-source Unity 6000.6.10f1 CLI evidence on 2026-12-06: ApplicationFrameRatePolicyTests passed 15/15, FrameworkRuntimeHostControlledStopTests passed 9/9, and FrameworkApiStatusMetadataTests passed 12/12 after promotion. The focused suite covers defaults preservation, both application modes, invalid/unknown rejection without partial mutation, idempotence, host-creation rejection and platform-limited result projection. The latter uses synthetic Android results plus the current Editor platform; it is not a mobile Player execution. The host class exercises current startup/stop lifecycle with the default policy but does not assert target-FPS application end to end. Source inspection confirmed Project Settings → boot validation → explicit bootstrap policy → host startup application, and that GameApplication has no Frame Rate authority. [Focused XML](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-policy-current.xml), [host regression XML](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-host-current.xml), [accepted metadata XML](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-accepted-maturity-current.xml).

IF-ADR-017 records 13/13 for each mode on 2026-08-11. The plan records that source was imported later on 2026-09-23, so that record remains historical rather than current-source certification. The current-source matrix passes; the Policy + Mode Stable decision is accepted. Result/status remain Experimental because they have no typed public consumer access path. No current Android/iOS/tvOS Player run exists. The Project Owner accepted this exact boundary on 2026-12-06; do not broaden it by implication.

### 3. Player Gameplay Input Reader

The family contains nine public Experimental types: IPlayerGameplayInputReader, PlayerGameplayInputAvailability, PlayerGameplayInputBindingResult, PlayerGameplayInputBindingSnapshot, PlayerGameplayInputBindingState, PlayerGameplayInputBindingStatus, PlayerGameplayInputBindingSummary, PlayerGameplayInputBindingToken and PlayerGameplayInputReader.

The reader has no serialized fields for action bindings. Its interface exposes HasCurrentGameplayBinding, GameplayReady, RuntimeGameplayAvailability, RuntimeGameplayAvailable, BindingRevision, CurrentBindingToken and Diagnostic, plus TryReadValue<TValue>, TryIsPressed, TryWasPressedThisFrame and TryWasReleasedThisFrame. Authored InputActionReference is used as action identity; runtime reads resolve that identity against the exact bound PlayerInput.actions and current Gameplay map. The current Activity Actor hierarchy may contribute at most one reader. The runtime binds it to the current occurrence, requires matching admission/input tokens and releases it when the reader or Actor occurrence is replaced. Gate adapters continue to own Gameplay-map posture.

**Current-source package evidence:** Unity 6000.6.10f1 CLI ran focused PlayerGameplayInputReaderTests at 9/9 on 2026-12-08 and the full PlayerParticipation Editor suite at 116/116 on 2026-12-07. [Focused reader NUnit XML](../../../../_codex_validation/maturity-stable-20261208/PlayerGameplayInputReader-final.xml).

**Current-source consumer evidence:** The corrected planet-devourer Activity fixture uses [CharacterSelectionActorMovement](../../../../../planet-devourer/Assets/_Sample/PlayerSamples/CharacterSelection/Scripts/CharacterSelectionActorMovement.cs), retaining the serialized Move InputActionReference and reading through the Actor PlayerGameplayInputReader. Its [StandaloneWindows64 PlayMode test](../../../../../planet-devourer/Assets/Tests/PlayMode/ActivitySceneStaging/ActivityStagedGameplayReadinessPlayModeTests.cs) passed 1/1 on Unity 6000.6.10f1. Archived evidence: [NUnit XML](../../../../_codex_validation/maturity-stable-20261208/PlanetDevourer-ActivityStaging-Lifecycle-Standalone-20261208.xml), [Unity CLI log](../../../../_codex_validation/maturity-stable-20261208/PlanetDevourer-ActivityStaging-Lifecycle-Standalone-20261208.log) and [Standalone Player.log](../../../../_codex_validation/maturity-stable-20261208/PlanetDevourer-ActivityStaging-Lifecycle-Standalone-Player-20261208.log).

The consumer manifest and lock resolve Framework 1.4.0 through the local file path D:/Projetos/ImmersivePackages/com.immersive.framework, not a published archive. The consumer checkout was based on f937ff33e28a7e6ed65ba21479192bac644c98ca on branch codex/pd-staged-activity-playmode-cli-2026-12-01; the Framework checkout was based on cad0929aa253ff9bb21aa1780d6b7e54302ce925 on branch codex/inspector-component-display-names, with a dirty working tree. The test exercised the live local contents; no immutable source-tree hash or released package is asserted.

The integration scenario verifies staged Activity B behavior: the exact existing PlayerInput retains its authored actions and Keyboard/Mouse pairing; the closed transition Gate blocks reader access and disables the Gameplay map; completing required readiness releases the Gate and restores the map; Move values and Jump press/hold/release phases are read through the same serialized references. It then replaces the prepared Farmer Actor with Cow through the scoped prepared-replacement request, verifies the same PlayerInput and paired devices survive with a fresh Reader binding, Leaves the Session and confirms the old Reader stops reading, rejoins and selects Farmer, and confirms a fresh PlayerInput/Reader binding reads Move again before Activity B unloads on return to A.

**Evidence limits:** The Standalone test runner creates a temporary test Player; no product/release build or Unity UI session is claimed. Keyboard and Mouse are synthetic Input System devices paired through the actual PlayerInput path; physical hardware input is not claimed. Earlier Editor batchmode stalls and pre-correction test failures are historical and superseded by this passing current-source Standalone consumer run.

**Disposition:** Keep all nine types Experimental through 1.x pending an explicit Project Owner decision on the public-member and dependency boundary. Candidate for review: the four gameplay read methods; keep token, binding summary/result/snapshot and diagnostic APIs Experimental or internal unless a separate consumer need justifies them. The consumer evidence gate is closed, but no Stable promotion or 2.0 break is accepted by this ledger.

### 4. Optional Audio BGM

**RouteBgmAuthoring** serializes route cue/policy and migration version, and inherits Stable RouteContentBehaviour. **ActivityBgmAuthoring** serializes Activity, cue and policy, and inherits Stable ActivityContentBehaviour. Both receive the director through composition. **FrameworkBgmDirector** exposes route/activity/effective/confirmed state, SetRouteBgm and ClearRouteBgm overloads, SetActivityBgm, ClearActivityBgm overloads, and Refresh; **FrameworkBgmOperationResult** exposes operation/outcome, requested and confirmed cue/silence, reason and provider-confirmation state. All eight public BGM authoring/director/policy/result declarations are Stable under IF-ADR-013 Amendment 001 for the next eligible 1.x MINOR after 1.2.3.

The implementation is optional and delegates physical playback to `com.immersive.audio`. Framework.Audio has version define expression `0.2.4`, the provider version used by the previous current-source composition suite and `planet-devourer` import. The prior `FrameworkBgmDirectorCompositionTests` passed 5/5 on Unity 6000.6.10f1 with provider v0.2.4; it covers composition/injection and retained presentation on scene release, not the complete public Director surface. The provider types/API files consumed by Framework were unchanged from v0.2.0 to v0.2.4, while `AudioBgmService` physical implementation changed. The Stable Framework guarantee covers intent and provider-reported outcomes, not physical fade/crossfade behavior or timing. This exact revision did not receive Unity test or import execution because a Unity process was active at preflight.

IF-ADR-013 records historical EditMode 5/5 and QA-NEW-005 12/12 with three real consumers on 2026-10-03. Those records support their original scenarios and do not certify physical fade/crossfade timing. IF-ADR-013 Amendment 001 now accepts the exact eight-type Stable boundary, provider expression 0.2.4, and Stable Activity/Route lifecycle dependencies. Before releasing the next eligible MINOR, rerun the current composition/metadata tests and import the current consumer; current exact-revision execution is pending because Unity was already active.

## Contract-family disposition register

Each family below maps to the exact declarations in Appendix A. Remain Experimental through 1.x is the conservative disposition when no bounded Stable contract and evidence gate has been approved. It does not assert a defect or claim that existing evidence is absent. The original candidate queue is retained for traceability. Route observer and Frame Rate authoring have accepted Stable boundaries; Player Gameplay Input Reader remains Experimental; Optional BGM and its required lifecycle/value dependencies have accepted Stable boundaries, with exact-revision verification still open.

For every family, the Framework subsystem named in the owner column owns the source boundary. Where an ADR is identified, it is the decision owner for that scope. Exact public members, owner lifetime, serialized fields, dependency closure, current focused tests and consumer evidence are marked NOT ASSESSED unless a row or reconciliation section explicitly records them. That label means this inventory has not reconciled them; it is not a failure claim.


| Source domain | Consumer-contract family | Types | Disposition | Owner and evidence state | Next gate |
|---|---|---:|---|---|---|
| ActivityFlow | Activity content execution | 23 | Remain Experimental through 1.x; provisionally redesign/reduce public surface in 2.0 after consumer audit | Owner: Framework Runtime/ActivityFlow with PlayerParticipation; decision authority: Project Owner. ActivityFlowRuntime resolves and executes participants; internal PlayerParticipation components implement the source/participant interfaces; public ActivityReadinessParticipant implements the participant interface and exposes Experimental ActivityContentExecutionRequiredness. No public source-registration path was found in the current API map. Existing tests exercise selected readiness and enter/exit integration, but no dedicated 23-type contract suite was found and no tests were run in this reconciliation. | Audit real external implementers and FIRSTGAME use; define the smallest supported authoring/observation seam; close ActivityReadinessParticipant dependency and current-source tests for ordering, duplicate identity, Required/Optional aggregation, invalid results, exceptions, replacement and cleanup; correct stale F10I metadata; then accept a 2.0 migration decision. |
| ActivityFlow | Activity entry readiness | 5 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending dependency closure and real-consumer validation | Owner: Framework Runtime/ActivityFlow; IF-ADR-007/011; decision authority: Project Owner. ADR-007 Stage A is technically closed; ADR-011 records historical certified QA (32/32, 34/34, Route Startup 25/25, Game Application Startup 20/20). The tracker also records owner-reported QA-NEW-002/003 readiness/Route PASS and 365/365 EditMode with Host integration 7/7; screenshots lack raw XML and execution fingerprint. FIRSTGAME/Stage B remains open. | Keep the five authoring/observation declarations Experimental: ActivityReadinessParticipant depends on Experimental IActivityContentExecutionParticipant and ActivityContentExecutionRequiredness. Consumers receive no 1.x serialized compatibility guarantee for ActivityAsset readiness policy or scene participant authoring. Revisit after dependency boundary, current candidate package and serialization checks, and real-consumer authoring of all three policies are reviewed by the owner. |
| ActivityFlow | Activity local content lifecycle | 1 | Stable for the five contribution/lifecycle contracts; the UnityEvent bridge remains Experimental | Owner: Framework Runtime/ActivityFlow; IF-ADR-009 Amendment 001 accepts the exact boundary. Historical 2026-08-30 post-split certification records 21/21 across Contribution Authority 3/3, Visibility Isolation 2/2 and lifecycle regression 16/16. Latest current-source RouteLifecycle passed 37/37 and API metadata passed 15/15. Focused LocalContentIdentity tests remain open. The contribution serializes Activity, localContentId and requiredness; ActivityContentLifecycleEvents remains Experimental and serializes UnityEvents. | Preserve those serialized fields and semantics for the next eligible 1.x MINOR. Before release, execute current identity tests and current consumer import/serialization verification. LocalContentId, LocalContentScopeKind and FrameworkContentRequiredness are Stable; LocalContentIdentity and ActivityContentLifecycleEvents remain Experimental. |
| ActivityFlow | Activity visibility policy | 4 | Stable in current source under IF-ADR-009 Amendment 002 for the next eligible 1.x MINOR | Owner: Framework Runtime/ActivityFlow. Historical IF-ADR-009 evidence records Visibility Isolation 2/2 and lifecycle regression 16/16; current-source ActivityVisibilityRuleTests passed 15/15, status/API metadata passed 14/14 before the later 15/15 LoadingProgress metadata run, serialized fields and enum values were checked, and the final external consumer probe passed 18/18. | Presentation-only; does not add ownership, Requiredness, readiness or transition authority. The `Activities` getter exposes a read-only view over unchanged serialized fields. See Amendment 002. |
| ActivityRestart | Activity restart requests/results | 4 | Retain Experimental through 1.x; revisit the request/result boundary with Reset redesign in 2.0 | Owner: Framework Runtime/ActivityRestart with Reset. Reset Usage documents clear/re-enter and ActivityRestartTrigger; one composition test file covers trigger setup. The trigger uses an internal runtime port while target/results depend on Experimental Reset vocabulary. No full restart transaction suite or restart-specific accepted ADR was found. | Define whether restart is a distinct public operation or composition of Reset clear and Activity re-entry; cover target validation, failure, ordering, cancellation and results; audit consumers before 2.0 reduction. |
| Actors | Actor camera subject authoring | 1 | Retain Experimental through 1.x and provisionally into 2.0 until Actor identity, occurrence and Camera assignment dependencies are bounded | Owner: Framework Runtime/Actors with Camera; IF-ADR-032/038/039 and Actor Composition, Camera Usage and Public-API describe connected paths. Three package test files cover Actor composition, camera authoring or Session assignment, but not this family independently. | Bound the declaration against Experimental Actor identity/occurrence and Camera assignment; add current consumer/import and failure/lifetime evidence before Stable or 2.0 redesign. |
| Actors | Actor declarations, profiles and validation | 20 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending member/dependency closure | Owner: Framework Runtime/Actors with PlayerParticipation dependencies; decision authority: Project Owner. IF-ADR-050 D00-D08 and known Actor Profile migration are recorded complete; later per-part serialization follow-up migrated identified profiles. ActorId, ActorProfile, admission/selection and composition remain separate Experimental contracts. Evidence is owner-reported and split across historical package candidates, not a current all-family certification. | No Stable 1.x promise for this 20-type family. Consumers must migrate serialized Actor Profile content as documented and pin a compatible Framework/Composition pair. Keep Experimental until member boundaries, current consumer package import and lifecycle dependencies are reconciled; any 2.0 change requires a per-member migration map and consumer evidence. |
| Actors | Actor Groups | 4 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending corrected-profile validation and dependency decision | Owner: Framework Runtime/Actors/Groups; decision authority: Project Owner. G04 reports 467/467 EditMode at source 17a1794e for the prior API. A later single-GroupProfile correction changed the public authoring shape and tests but was not rerun; Group membership also consumes Experimental ActorId. Player Slot relations, persistence across Sessions and gameplay capabilities are explicitly deferred. | Consumers use Groups by logical ActorId and must not infer Player membership or gameplay authorization. Keep the four declarations Experimental until the corrected API has current focused Unity evidence and a consumer/import check; do not infer Stable maturity from the earlier G04 result or Stable identity-domain enum values. |
| Actors | Actor occurrence composition | 4 | Retain Experimental through 1.x and provisionally into 2.0 until the scoped contribution contract is validated with a consumer | Owner: Framework Runtime/Actors and PlayerParticipation; decision authority: Project Owner. IF-ADR-050 D05/07 provide the architecture; later Player access and NonPlayer contribution tests are authored but the tracker records no Unity execution for that follow-up. The earlier 430/430 owner run closed D07's focused EditMode scope, not this later access surface. | Consumers have no Stable guarantee for keyed Actor part mutation, exact occurrence access or result semantics. Keep Experimental until current Player and NonPlayer integration tests, failure/cleanup behavior and consumer import evidence pass; no 2.0 redesign/removal is accepted. |
| Actors | Actor occurrence identity and queries | 15 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending exact current-source validation and consumer evidence | Owner: Framework Runtime/Actors/References; decision authority: Project Owner. IF-ADR-049 query and occurrence contracts are implemented; preview.4 includes prior query/teardown coverage, and Q02 reports owner-run ActorReferences results. The 2026-11-10 physical-recognition follow-up added test sources but its focused tests were not run; its PEGA use is owner-reported manual evidence without tested revision/logs. | Consumers receive no 1.x compatibility promise for occurrence identity, availability, query or recognition outcomes. Keep Experimental until the current recognition tests, host/owner lifecycle and candidate-package consumer path are validated; no broader Actor or gameplay authorization is implied. |
| Audio | Optional BGM bridge | 0 | Eight declarations Stable under IF-ADR-013 Amendment 001; excluded from the Experimental appendix | Owner: Framework Runtime/Audio; IF-ADR-009 Amendment 001 and IF-ADR-041 Amendment 002 close the Activity/Route dependencies. Historical composition evidence passed 5/5 with provider v0.2.4 and QA-NEW-005 passed 12/12; neither certifies physical transition timing. Current BGM composition passed 6/6 and API metadata passed 15/15. External `planet-devourer` consumer authoring/import and logical runtime probe passed 4/4 with provider 0.2.4 ([test source](../../../../../planet-devourer/Assets/Tests/EditMode/BgmConsumerValidation/BgmConsumerSceneImportTests.cs), [XML](../../../../_codex_validation/maturity-stable-20261207/PlanetDevourer-BgmConsumerTests-final2.xml)). | BGM consumer gate is closed for the current Stable logical contract; provider expression is 0.2.4. Do not claim physical fade/crossfade timing. |
| Bootstrap | Framework boot result | 1 | Retain Experimental through 1.x; provisionally internalize in 2.0 if external consumer audit confirms Framework-only use | Owner: Framework Runtime/Bootstrap. ImmersiveFrameworkBootstrap.Boot and validator are internal; result is constructed internally. No focused package tests, Public-API row or consumer guide was found. | Search external package/game imports and confirm no supported consumer reads the result; if Framework-only, accept a separate 2.0 internalization decision and retain internal diagnostics as needed. |
| Camera | Session Camera assignment runtime | 12 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 while transactional failure and full consumer gates remain open | Owner: Framework Runtime/Camera; decision authority: Project Owner. Tracker records Framework EditMode 175/175, Camera Editor 78/78, QA-NEW-004 9/9, IF-ADR-042 7/7, IF-ADR-043 7/7 and manual consumer scenarios. These are dated subsystem records, not rerun in this pass. CAMERA-038-H candidate rollback/output-preservation has Editor coverage; Unity failure-injection and multi-Output evidence remain open. Broader IF-ADR-038 recertification and legacy QA/consumer asset migration remain incomplete. | No Stable 1.x compatibility promise for this 12-type family. Consumers of Session Assignment assets and commands must follow the accepted migration from prior Presentation/Request assets. Keep Experimental until transaction failures and complete consumer migration are validated; no 2.0 redesign/removal decision is accepted. Any later 2.0 break needs an approved migration map and consumer evidence. |
| CameraAuthoring | Camera rig and output authoring | 11 | Retain Experimental through 1.x and provisionally into 2.0 until serialized authoring, Cinemachine and assignment dependencies are bounded | Owner: Framework Runtime/Camera; IF-ADR-032/038/039/042 and Camera Usage, Actor Composition and Cinemachine schema docs cover parts of the path. Nine package test files exercise authoring, preview, assignment and output integration, but span multiple serialized/runtime contracts. | Inventory serialized members and supported Cinemachine versions; close assignment transaction/failure and consumer migration; define owner boundary with current-source tests before Stable or 2.0 redesign. |
| ContentFlow | Framework content set/scope/handle | 6 |
| CycleReset | Route/Activity cycle reset | 24 | Retain Experimental through 1.x; provisionally reduce or internalize executor/source plumbing in 2.0 after external consumer audit | Owner: Framework Runtime/CycleReset. F11A defines a participant executor only and excludes Object, Player and gameplay reset. One FlowTriggerComposition test file covers a related trigger. FrameworkRuntimeHost.SetCycleResetParticipantSource is internal; no focused lifecycle suite or API guide was found. | Confirm whether external implementations consume executor/source models; if not, accept 2.0 internalization/reduction. Keep separate from Reset and add lifecycle/failure coverage for any retained public seam. |
| Loading | Normalized Loading progress primitive | 1 | Stable under IF-ADR-006 Amendment 001; excluded from the Experimental appendix | Owner: Framework Runtime/Loading. Current-source focused tests passed 13/13; post-promotion metadata passed 15/15; external consumer compile/use passed. This scalar does not certify readiness or presentation. | Preserve finite inclusive 0–1 semantics and rounding contract; included for the next eligible 1.x MINOR after 1.2.3. |
| Loading | Synchronous Loading surface policy and adapters | 9 | Retain Experimental through 1.x; no promotion accepted | Owner: Framework Runtime/Loading with Global UI/Game Flow; IF-ADR-006/011. The 2026-08-21 Game Flow Showcase baseline 34c01be proves persistent Unity Loading, covered Activity entry and determinate readiness progress. ADR-006 technical QA records order, terminal and failure cases. No direct Loading adapter suite exists in this package Tests tree. Source inspection found no serialized GameApplication policy field or runtime decision path for LoadingSurfacePolicy. | Add focused current-source tests for request/result, adapter discovery/failure and progress; verify Unity UI dependency/version and compile/import a current consumer. Reconcile LoadingSurfaceAdapterEvidence and the unbound policy declaration before any owner-approved Stable proposal. Keep source Experimental. |
| Loading | Async Loading adapter extension | 1 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending consumer and lifecycle evidence | Owner: Framework Runtime/Loading. IAsyncLoadingSurfaceAdapter is an optional awaitable extension; the Stage B Showcase exercises only the synchronous Unity adapter, and no current package tests or consumer proof cover async completion. | Require a real adapter consumer plus tests for Show/Update/Hide completion ordering, cancellation/interruption, operation replacement, and terminal failure before any maturity proposal. |
| LocalContribution | Local content identity | 1 | Stable LocalContentId and LocalContentScopeKind values are excluded from the Experimental appendix; LocalContentIdentity remains Experimental and is not a direct Activity/Route callback dependency | Owner: Framework Runtime/LocalContribution; LocalContentId equality/normalization and LocalContentScopeKind values are accepted Stable under IF-ADR-009 Amendment 001. LocalContentIdentity remains Experimental because its owner/scope composition depends on Experimental FrameworkContentScope. Focused tests are authored but were not run in this cut. | Keep the broader identity object Experimental; execute the focused identity suite before release. |
| ObjectEntry | Object Entry composition | 7 | Retain Experimental through 1.x; provisional 2.0 disposition: retain Experimental until broader scope is defined and validated | Owner: com.immersive.framework Runtime Content/Object Entry; decision authority: Project Owner. IF-ADR-014 Amendment 003 records accepted architecture and implementation; IF-PLAN-014-C records C1-C3 Framework integration, C3 owner-provided 566/566 Edit Mode, C4 QAFramework 21/21 Play Mode, plus separate B2 10/10 Play Mode. These are visual/console records without NUnit XML or immutable tested-source SHA; not rerun in this pass. Tested scope is Route/Activity. Session admission, dynamic spawning, owner transfer, mobile-item lifecycle, broader platforms and Player builds are excluded; abrupt Host teardown invalidates access but cannot confirm physical cleanup. | No Stable 1.x guarantee for the seven-type family. For 2.0, provisionally retain Experimental until the excluded owner/lifecycle scopes are defined or a smaller bounded Stable surface is separately accepted. Consumers must treat profile, grant, contribution, mutation and result behavior as changeable; any future 2.0 break requires an approved migration guide and consumer evidence. |
| ObjectEntry | Object Entry identity/declarations | 7 | Retain Experimental through 1.x and provisionally into 2.0 until identity, declaration and migration scope are bounded | Owner: Framework Runtime/Content/Object Entry; IF-ADR-014 Amendments 001-003, IF-PLAN-014 and Object Entry guides cover declarations/composition. Seven package test files exercise adjacent behavior; serialized migration and external consumer scope remain broad. | Bound identities and declaration members consumers may persist; close reference/query dependencies and serialized migration; retain Experimental until the accepted Object Entry plan defines a supportable boundary. |
| ObjectEntry | Object Entry occurrence/recognition queries | 7 | Retain Experimental through 1.x and provisionally into 2.0 pending current recognition and consumer validation | Owner: Framework Runtime/Content/Object Entry; IF-ADR-049 and Object Entry Occurrence Queries guide define the path. Four package test files cover related queries. Recognition tests authored 2026-11-10 have no recorded execution evidence in this inventory. | Run focused current-source recognition/query suite when separately authorized; verify stale, duplicate, unloaded and owner-scope outcomes and consumer imports; then decide retention or 2.0 redesign. |
| ObjectEntry | Object Entry runtime request/results | 10 | Retain Experimental through 1.x; provisionally reduce/internalize in 2.0 if external consumer audit finds no direct users | Owner: Framework Runtime/Content/Object Entry; IF-ADR-001/014. Three Host/Reset test files exercise adjacent request integration, but no normal consumer guide or direct focused request/result suite was found. | Trace external imports and exact host/runtime consumers; if Framework-only, accept 2.0 reduction/internalization. If retained, test validation, failures, cleanup and owner lifetime directly. |
| Performance | Project frame-rate authoring and runtime diagnostics | 4 | Policy + mode: Stable in 1.x; result/status: remain Experimental | IF-ADR-017 Amendment 001 accepted 2026-12-06. Current-source focused policy suite 15/15, host lifecycle regression 9/9, metadata suite 12/12. Typed diagnostic result/status have no public consumer access path. No mobile Player run. | Preserve the accepted authoring contract; create a separate decision before exposing/stabilizing typed diagnostics. |
| PlayerParticipation | Activity Player lifecycle, placement and relocation | 27 | Retain Experimental through 1.x; no family promotion inferred from Stable Join or availability | Owner: Framework Runtime/PlayerParticipation; IF-ADR-003/012/019 and IF-M07-10 address lifecycle/placement. Thirty-three package test files reference at least one family type, but full Player recertification provenance is partial and recertification remains open. | Map each member to current-source and consumer evidence; close Player recertification, replacement/relocation and cleanup coverage; keep Stable Join and availability independent. |
| PlayerParticipation | Gameplay admission, participation and readiness | 25 | Retain Experimental through 1.x; keep the Stable availability and Join guarantees independent | Owner: Framework Runtime/PlayerParticipation; IF-ADR-012/015/033/036 define related policy/lifecycle. Ten package test files exercise parts of admission/readiness. Stable IF-ADR-044 availability and IF-ADR-046 Join are narrower and do not certify this family. | Define exact readiness, admission, participation and Gate behavior; close current-source tests and real-consumer evidence for transitions/failures; do not broaden IF-ADR-044 or IF-ADR-046. |
| PlayerParticipation | Local Player input ownership evidence | 2 | Retain Experimental through 1.x as evidence only; it is not gameplay input authority | Owner: Framework Runtime/PlayerParticipation; IF-ADR-025 scopes the family to ownership evidence. No focused direct tests were found. Framework Gate and the exact Local Player PlayerInput remain the runtime authority. | Keep observational evidence distinct from PlayerGameplayInputReader and input bindings; add consumer evidence only to verify exact PlayerInput ownership and Gate posture. |
| PlayerParticipation | Local Player provisioning, join and leave | 13 | Retain Experimental through 1.x except the separately Stable Join contract | Owner: Framework Runtime/PlayerParticipation; IF-ADR-003/015/033/046. Thirteen package test files exercise provisioning/join/leave. IF-ADR-046 promotes only its exact Join boundary; current consumer recertification remains partial/incomplete. | Reconcile every declaration against IF-ADR-046 and current imports; test leave, failure, replacement and rejoin; do not infer Stable provisioning or leave semantics from Stable Join. |
| PlayerParticipation | Player Actor selection, preparation and composition | 31 | Retain Experimental through 1.x and provisionally into 2.0 pending dependency, migration and consumer closure | Owner: Framework Runtime/PlayerParticipation; IF-ADR-023/024/050. Fourteen package test files cover selected selection, preparation and composition behavior, but no current all-family certification was found; identity and composition migrations remain separate. | Inventory selection/preparation/composition members, serialized migration and dependencies; close current-source success/failure and consumer replacement evidence before Stable proposal or 2.0 redesign. |
| PlayerParticipation | Player Gameplay Input Reader | 9 | Retain Experimental through 1.x pending explicit owner acceptance of the Stable public-member and dependency boundary | Framework Runtime/PlayerParticipation; IF-ADR-003/012/015/016/020/021/024/025/046 and IF-PLAYER-SURFACE by family. Current-source focused reader tests 9/9, full PlayerParticipation Editor suite 116/116, and planet-devourer StandaloneWindows64 consumer test 1/1 on Unity 6000.6.10f1. The consumer test covers positive Move/Jump phases, Gate posture, existing PlayerInput pairing with synthetic Keyboard/Mouse, prepared Actor replacement, Leave/rejoin and stale-reader invalidation. The Standalone runner used a temporary test Player; no release build or physical hardware run is claimed. | Keep the whole nine-type family Experimental until an owner-approved contract ADR chooses exact members/dependencies. Review a four-method read boundary separately from token, binding summary/result/snapshot and diagnostics. |
| PlayerParticipation | Player Session access/configuration/observation | 12 | Retain Experimental through 1.x; do not promote the composite interface as a Stable snapshot/access contract | Owner: Framework Runtime/PlayerParticipation; IF-ADR-015/015A and S1-S3 manual or partial provenance. Eight package test files reference adjacent behavior. The interface combines access, configuration and observation without an independently bounded Stable snapshot contract. | Separate required consumer reads from commands/configuration; verify current-source observation consistency and failure behavior; complete immutable consumer provenance before any narrower Stable decision. |
| PlayerParticipation | Player Session commands | 7 | Retain Experimental through 1.x; explicit command surface remains separate from Stable Join | Owner: Framework Runtime/PlayerParticipation; IF-ADR-015A replaced a generic union trigger with five explicit commands. Player Usage documents them, but no direct focused command suite was found in this scan. | Cover each command validation, routing, failure result and lifecycle interaction with current-source tests and a consumer; keep command semantics separate from IF-ADR-046 Join. |
| PlayerParticipation | Player Session configuration resolution | 1 | Retain Experimental through 1.x; provisionally internalize in 2.0 if consumer audit confirms runtime/Editor-only use | Owner: Framework Runtime/PlayerParticipation. The resolver is used by internal runtime and Editor paths. No focused tests, Public-API entry or consumer guide was found. | Search external package/game imports and determine whether callers need public resolution; if not, accept 2.0 internalization and keep internal behavior covered. |
| PlayerParticipation | Player Slot assignment and reservation | 10 | Retain Experimental through 1.x; Stable PlayerSlotId stabilizes identity only, not assignment, reservation or lease semantics | Owner: Framework Runtime/PlayerParticipation; IF-ADR-033 and nine package test files cover parts of assignment/reservation. Stable PlayerSlotId does not stabilize tokens, leases, assignment policy or reservation lifetime. | Define assignment/reservation ownership, reuse, expiry and failure semantics; test current source and consumer replacement/rejoin; keep Stable identity separate. |
| PlayerParticipation | Prepared Player Actor replacement | 3 | Retain Experimental through 1.x; conditional later-1.x Stable candidate only after a separate Stable scoped-access boundary is approved | Owner: Framework Runtime/PlayerParticipation; IF-ADR-024 accepts Manager-Provisioned V1. Historical Player QA records 16/16 and four package test files exercise replacement. The method remains on Experimental IPlayerSessionScopedAccess and excludes Scene-Provided Players. | Approve and validate exact scoped-access boundary, current-source replacement/rollback behavior, consumer imports and serialized effects; limit any proposal to Manager-Provisioned V1. |
| PlayerParticipation | Scene-provided Player admission | 11 | Retain Experimental through 1.x; keep distinct from Manager-Provisioned prepared replacement | Owner: Framework Runtime/PlayerParticipation. Player Usage and full Player recertification discuss scene-provided admission, but no focused test file centered on these 11 declarations was found. | Add current-source tests for authored discovery, invalid/duplicate ownership, readiness, leave/re-entry and consumer import; define relation to Scene lifecycle and keep replacement scope separate. |
| ProgressionSave | Progression Save backend/profile composition | 9 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending ADR018-D | Owner: Framework Runtime/Progression Save; decision authority: Project Owner. ADR018-A backend contract and ADR018-B JSON implementation are certified; ADR018-C composition QA is certified 12/12. The tracker records an owner-reported Save suite 10/10 (2026-10-14), but has no raw NUnit XML or immutable execution identity for that result. ADR018-D/FIRSTGAME real-consumer proof remains NEXT; no current game consumer validates the authored Profile access/binding shape. | No Stable promise for concrete JSON construction/catalog, Profile authoring, or application composition. Keep the IProgressionSaveStore port and its 12 Stable value types independent. Revisit after a real consumer proves access, Profile selection, built-in JSON and alternate backend Save/Load behavior, and serialized/lifetime migration; obtain owner decision before changing status. |
| ProgressionSave | Progression Save explicit runtime requests | 9 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending ADR018-D | Owner: Framework Runtime/Progression Save; decision authority: Project Owner. ADR018-C proves composition can create an application-scoped, lifecycle-neutral ProgressionSaveRuntime; the real consumer access/injection shape is explicitly deferred to FIRSTGAME. The recorded 10/10 Save result covers payload/store contracts, not product consumer integration. | Do not infer an autosave lifecycle or a Stable gameplay binding API. Keep the runtime requests Experimental until a real consumer validates access, ownership and Save/Load/Delete behavior through the selected backend and an owner accepts the boundary. |
| ProgressionSave | Progression Save manifest data | 3 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 | Owner: Framework Runtime/Progression Save; decision authority: Project Owner. ADR018-A makes IProgressionSaveCatalog optional and ADR018-C does not promote catalog/manifest types; package QA and the reported Save suite do not establish a Stable metadata schema. | Keep manifest reads and metadata Experimental and optional, separate from the Stable slot store. Revisit only with a real consumer requirement, schema/version migration evidence, focused tests and owner decision. |
| Reset | Reset capability contracts and built-ins | 12 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending dependency and shipped-consumer migration closure | Owner: Framework Runtime/Reset; decision authority: Project Owner. IF-ADR-035 and RESET-035-H define the current capability path. The `planet-devourer` local-package import compiles this source, but PEGA pins tag v1.3.0 and no FirstGame checkout is present here. Owner-reported RESET-035-H EditMode/Play Mode totals lack raw logs and an execution SHA. | Keep these declarations Experimental. The linked sample compiles the current capability path, but does not certify PEGA migration or the capability contract across owners and lifecycle retry cases. |
| Reset | Reset registry and execution | 23 | Retain Experimental through 1.x and provisionally into 2.0 until owner lifecycle and shipped-consumer gates close | Owner: Framework Runtime/Reset; decision authority: Project Owner. Current Reset Editor tests pass 139/139 and the `planet-devourer` local-package import compiles the current checkout. Registry handles, cleanup, receipts and execution results still depend on owner-aware Route/Activity registration and rollback/release retry guarantees; PEGA does not resolve this checkout. | Keep all 23 Experimental; require a source-bound consumer runtime and migration review before any Stable or 2.0 change. |
| Reset | Reset semantic targeting and authoring | 9 | Retain Experimental until its exact public dependency boundary is closed; review a narrower 1.x Stable cut only by accepted owner decision | Owner: Framework Runtime/Reset; decision authority: Project Owner. Current Reset suite passed 139/139; a non-friend public consumer probe compiled the semantic targets; and the `planet-devourer` package linked this checkout and compiled on 2026-12-07. Its Minimal Game scene uses Resettable/ResetRequestTrigger and has no legacy Adapter reference; its documented eight-scenario manual run is dated 2026-10-02, before RESET-035-H. Public members expose Experimental Resettable, ResetExecutionResult and ResetSelectionResolution; PEGA pins tag v1.3.0 and no FirstGame checkout is present here. | Decide whether to stabilize those dependencies too or split/redesign the request and diagnostic surface. Keep all nine Experimental until a coherent boundary and a post-H runtime consumer scenario are accepted; package compile alone does not close behavior. |
| RouteLifecycle | Committed Activity transition observer and independent registration binding | 3 | Stable in current source; excluded from the 455 public Experimental declarations | Owner: Framework Runtime/RouteLifecycle; IF-ADR-041 Amendment 001 selects RouteActivityTransitionObserverBinding under explicit active Route composition roots. Earlier observer/RouteLifecycle/metadata and consumer import evidence covers that initial binding-only scope and predates Amendment 002. | Binding, context and observer interface remain Stable. Route-local typed callbacks/contribution are separately Stable under Amendment 002; the UnityEvent bridge remains Experimental. |
| RouteLifecycle | Route-local content callbacks | 1 | Stable for five callback/contribution declarations; the UnityEvent bridge remains Experimental | Owner: Framework Runtime/RouteLifecycle/Content; accepted IF-ADR-041 Amendment 002 stabilizes the scoped callback order, context/state timing, inactive descendant handling and exception isolation. Requiredness is descriptive; localContentId is not required for dispatch. Current RouteLifecycle passed 37/37 and metadata passed 15/15. | Preserve serialized Route/localContentId/requiredness fields; complete LocalContentIdentity tests and consumer import/serialization review before the next eligible 1.x MINOR. |
| RuntimeContent | Runtime Content identity, ownership and lifecycle | 12 | Retain Experimental through 1.x and provisionally into 2.0 until cross-module owner, incarnation and cancellation boundaries close | Owner: Framework Runtime/Content; F8 Runtime Content and IF-ADR-001/014 cover parts of the contract. Nineteen package test files reference related types across modules, but no full family suite or complete owner/incarnation/cancellation boundary was found. | Map identity, owner scope, incarnation, cancellation, release and stale-reference behavior to current-source tests/consumers; define subset needed by Object Entry and Activity before 2.0 redesign. |
| RuntimeContent | Runtime Content materialization/release adapters | 14 | Retain Experimental through 1.x; provisionally internalize or reduce in 2.0 if external audit confirms Framework-only adapters | Owner: Framework Runtime/Content; F8 and IF-ADR-014 define adjacent content/reference semantics. Built-in adapters use internal Host/runtime wiring. One direct package test file was found and no public adapter registration guide. | Audit external adapter implementations/imports; if Framework-only, accept 2.0 internalization/reduction. If public, add registration, ownership, ordering, failure and release/retry tests plus consumer guide. |
| RuntimeContent | Stable Object Entry reference | 2 | Retain Experimental through 1.x; the Stable name denotes logical addressing and does not stabilize Experimental metadata or queries | Owner: Framework Runtime/Content/Object Entry; IF-ADR-014/049/035 plus Object Entry and Reset guides describe references. Five package test files cover related reference/query behavior. Declaration metadata and query/owner dependencies remain Experimental. | Separate logical address stability from API maturity; close identity, query, owner lifecycle, stale-reference and serialization migration contracts with current-source consumer evidence before Stable. |
| SceneLifecycle | Framework Scene lifecycle observer | 1 | Retain Experimental through 1.x pending callback, failure and consumer-import evidence | Owner: Framework Runtime/SceneLifecycle. Public-API and Scene Lifecycle guide document the observer; it bridges internal official runtime and does not subscribe directly to SceneManager. No direct package test file for the public observer was found. | Add current-source tests for callback order, duplicate delivery, failure isolation, disable/unsubscribe and consumer import; keep Experimental until the public callback contract is demonstrated. |
| Transition | Transition orchestrator adapter | 2 | Retain Experimental through 1.x; provisionally internalize/remove from public surface in 2.0 pending consumer audit | Owner: Framework Runtime/Transition with Game Flow; Project Owner decides. FrameworkRuntimeHost creates the implementation internally; GameFlowRuntime is internal. No direct package test or Public-API consumer path was found for ITransitionOrchestrator/NoOpTransitionOrchestrator. The documented stable request path is through Game Flow triggers. | Keep Experimental with no 1.x compatibility promise. Before 2.0, audit external package consumers; if none require this seam, internalize the interface and no-op type. Preserve stable Route/Activity request triggers and outcomes. |
| Transition | Transition request/result model | 10 | Retain Experimental through 1.x; provisionally internalize/reduce to internal diagnostics in 2.0 pending consumer audit | Owner: Framework Runtime/Transition with Game Flow; Project Owner decides. Current package use is internal to GameFlowRuntime/FrameworkRuntimeHost; no direct package tests or documented consumer path were found. TransitionResult publicly carries Experimental Transition Effect kind/status. | Do not stabilize passive implementation-facing models by association with Stable Game Flow triggers. Before 2.0, audit external imports; if no consumer requires them, internalize or replace with the minimum internal diagnostic projection. Preserve Stable trigger, event and request-result contracts. |
| Transition | Transition to Gate policy | 2 | Retain Experimental through 1.x and provisionally into 2.0 pending policy and migration decision | Owner: Framework Runtime/Transition and Gate; IF-ADR-036; Project Owner decides maturity. QA-IF-ADR-036 is user-reported at 8/8 for a supported Transition Gate then Pause sequence. Public-API explicitly keeps TransitionGateMode behavior Experimental even though its value is serialized on Stable Route/Activity assets. Simultaneous Pause and Transition Gate blockers are unsupported and uncertified. | Keep the serialized schema guarantee separate from mode behavior. Revisit only with an accepted policy boundary, coverage for each mode and unknown serialized value, a migration map, and owner approval; preserve IF-ADR-036 composition limits. |
| TransitionEffects | Transition effect adapter execution | 3 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending dependency-closed boundary review | Owner: Framework Runtime/TransitionEffects with Global UI/Game Flow; IF-ADR-006; Project Owner decides maturity. The 2026-08-21 Game Flow Showcase (consumer baseline 34c01be) uses UnityFadeCurtainEffectAdapter for successful covered transitions. IF-ADR-006 records Stage A transaction-order and required/optional effect failure QA. This positive consumer record does not certify current package bytes or the whole Experimental family. | Keep the interfaces and Unity adapter Experimental until a current-candidate contract suite covers sync/async execution and failure. Any Stable boundary must include or replace the Experimental TransitionEffectRequest/Result and TransitionOperationId/TransitionKind dependencies; no metadata changes now. |
| TransitionEffects | Transition effect plan and policy | 12 | Retain Experimental through 1.x; provisionally retain Experimental into 2.0 pending dependency-closed boundary review | Owner: Framework Runtime/TransitionEffects; IF-ADR-006; Project Owner decides maturity. The Sample proves valid Fade authoring and covered transitions, while required/optional policy, duplicate IDs, multi-adapter choice and aggregate result behavior remain a broader contract than the single consumer path. Plan/request types depend on Experimental TransitionOperationId and TransitionKind. | Reconcile a complete public member contract and test current policy/evaluation outcomes, required and optional missing adapters, duplicate identities, adapter ordering and invalid inputs. Include or decouple identity dependencies before a Stable proposal or an accepted 2.0 redesign. |


## Stable, serialization, dependency and 2.0 boundaries

- Stable compatibility continues from 1.1.0 and applies per accepted Stable consumer contract. Current source contains 137 Stable and 452 Experimental public declarations (18 Internal and 27 DevelopmentTooling; 634 public total), across 50 remaining Experimental contract families. The 107-type Stable figure is the initial baseline inventory, not the current count.
- Stable contracts adjacent to Experimental features remain independent. IProgressionSaveStore and its backend-neutral values remain Stable; JSON backend, profile and automatic-save behavior are not promoted by association. Stable Camera command ports do not stabilize Experimental assignment assets. Stable Player Join/readiness contracts do not stabilize the wider Player Session or Reader surface.
- Experimental serialized fields inside Stable RouteAsset, ActivityAsset, GameApplicationAsset or other Stable schemas require field-specific treatment. Stored schema compatibility is not the same as promoting field behavior. Every family-level serialization conclusion not stated in an owning ADR remains NOT ASSESSED.
- No 2.0 redesign or removal decision is accepted by this ledger. A 2.0 compatibility map must name each changed Stable contract, its replacement and consumer migration path.
- FrameworkBgmDirector is compiled only when the optional Audio integration is present. Framework package.json does not require `com.immersive.audio`; the Audio asmdef version define is now `0.2.4`. `planet-devourer` locks provider tag v0.2.4 at `481f5e01a26f158118ff475230910944aba676ef`; its batch import compiled the local Framework Audio runtime/editor assemblies and its non-friend external consumer suite passed 4/4 on 2026-12-07 ([test source](../../../../../planet-devourer/Assets/Tests/EditMode/BgmConsumerValidation/BgmConsumerSceneImportTests.cs), [NUnit XML](../../../../_codex_validation/maturity-stable-20261207/PlanetDevourer-BgmConsumerTests-final2.xml), [CLI import log](../../../../_codex_validation/maturity-stable-20261207/PlanetDevourer-BgmImport.log)). The tests cover Route/Activity authoring, Activity cues and explicit Route silence in scenes, shared host/director prefab wiring, and provider-confirmed logical outcome. Provider API files consumed by Framework were unchanged from v0.2.0 to v0.2.4, while the physical `AudioBgmService` implementation changed. The current Stable integration boundary uses the 0.2.4 expression and makes no physical transition timing claim.

## Evidence provenance and limits

Route observer results are current-source CLI Unity evidence from 2026-12-06/07 and are recorded in the approved plan/tracker; those runs predate the Amendment 002 metadata changes. Frame Rate 13/13-per-mode is dated IF-ADR-017 evidence from 2026-08-11, before the later source import; it is not current-source certification. Player Gameplay Input evidence is bounded by the 2026-10-11 recertification matrix, which states isolated bind/read/rebind validation was not located. Audio evidence includes the dated IF-ADR-013 record (Scene Composition EditMode 5/5 and QA-NEW-005 12/12 on 2026-10-03), current-source composition tests 6/6 with provider v0.2.4, and current external consumer authoring/import/logical-result tests 4/4. This proves consumer authoring and provider-confirmed logical result only; it does not prove physical fade/crossfade behavior or timing. These records retain their individual limits.

Broad families, except the four candidates

## Task 0 progress and open gates

- [x] Inventory every public Runtime/Editor Experimental type-level declaration and group the initial 480 into the contract families in Appendix A; the current appendix contains 452 Experimental declarations.
- [x] Assign one provisional current disposition to each family; preserve the approved first-three queue and record Audio BGM as an additional candidate at position 4.
- [x] Verify all 634 current public types have type-level maturity metadata. Earlier inventory figures are preserved as historical scan results; the dependency-closed checkpoint before Activity visibility and `LoadingProgress` is corrected to 132 Stable/457 Experimental across 51 families. The current inventory is 137/452 across 50 families.
- [x] Captured first-pass public surface, lifecycle/serialization boundaries, dependencies and recorded evidence for the four prioritized candidate cuts; their remaining gates are listed above.
- [ ] Complete member-by-member reconciliation of every family against its owning ADR, implementation behavior, serialized data, current focused tests, consumer evidence and migration obligations. Rows marked NOT ASSESSED remain open.

Ruling: Preserve the approved Route observer → Project Frame Rate → Player Gameplay Input review order and record Optional BGM as candidate 4 — the source-wide scan found a technically evidenced optional surface omitted from the original top-three snapshot, while the plan fixes the first three order — cost if wrong: BGM promotion review could be deferred behind a lower-value candidate.

## References

- [IF-GOV-001 — API Maturity and Validation Governance](../Governance/IF-GOV-001-API-MATURITY-AND-VALIDATION-GOVERNANCE.md)
- [IF-ADR-047 — Initial Stable Baseline and Versioning Policy](../ADRs/IF-ADR-047-Initial-Stable-Baseline-and-Versioning-Policy.md)
- [IF-PLAN — 1.x API Maturity and 2.0 Readiness](../Plans/IF-PLAN-1X-API-MATURITY-AND-2.0-READINESS.v1.md)
- [Public API map](../../API/Public-API.md)
- [Framework tracker](../Tracking/IF-TRACK-Framework.md)
- [Route observer decision](../ADRs/IF-ADR-041-Route-Scoped-Activity-Transition-Observation.md) and [accepted Amendment 001](../ADRs/IF-ADR-041-AMENDMENT-001-STABLE-OBSERVER-REGISTRATION.md)
- [Project Frame Rate decision](../ADRs/IF-ADR-017-Application-Frame-Rate-Project-Authority.md)
- [Accepted Project Frame Rate Stable boundary]
- [Player full recertification matrix](IF-PLAYER-FULL-RECERTIFICATION-2026-10-11.md)
- [Optional Audio BGM decision](../ADRs/IF-ADR-013-Optional-Audio-BGM-Adapter.md)
- [Object Entry decision](../ADRs/IF-ADR-014-Authored-Definition-and-Stable-Identity-Authority.md) and [dynamic composition plan](../Plans/IF-PLAN-014-C-DYNAMIC-OBJECT-ENTRY-COMPOSITION.md)
- [Actor occurrence decision](../ADRs/IF-ADR-049-Public-Actor-Occurrence-Reference-and-Resolution.md), [Actor composition plan](../Plans/IF-PLAN-ADR-050-ACTOR-COMPOSITION-AND-OCCURRENCE-LIFECYCLE.v1.md), and [Actor Groups decision](../ADRs/IF-ADR-051-Actor-Groups-Identity-Membership-and-Player-Slot-Associations.md)
- [Reset decision](../ADRs/IF-ADR-035-Reset-Composition-Ownership-Membership-and-Targeting.md)
- [Camera assignment decision](../ADRs/IF-ADR-038-Session-Player-Camera-Assignments-and-Occurrence-Lifecycle.md) and [command-boundary decision](../ADRs/IF-ADR-039-Session-Camera-Assignment-Command-Boundary.md)
- [Progression Save decision](../ADRs/IF-ADR-018-Progression-Save-Backend-Independence-and-Persistence-Domain-Boundaries.md)

### 5. Activity entry readiness authoring and observation

The five public declarations are ActivityEntryReadinessPolicy

**Technical evidence:** IF-ADR-007 records Stage A as closed with zero technical work remaining and confirms WaitCovered, WaitVisible and ObserveOnly behavior, occurrence cleanup, cancellation/supersession and readiness-gate ordering. FIRSTGAME/Stage B is explicitly partial and remains the real product/consumer proof. IF-ADR-011 records technical certification for participant-aware Loading progress: 32/32 direct progression, 34/34 terminal/failure semantics, 25/25 Route Startup parity and 20/20 Game Application Startup parity at its inspected 2026-08-11 baselines. Its rule is successful 100% only after aggregate Ready, with stale/foreign occurrences rejected.

The Framework tracker records owner-reported QA-NEW-002/003 PASS for Activity readiness requests and Route replacement, and an owner-reported 365/365 EditMode run including Host integration 7/7 with post-commit direct Activity and Route readiness recovery. These reports have no raw NUnit XML or execution-generated source fingerprint. The current checkout was not rerun for this reconciliation. The integration evidence validates behavior; it does not close FIRSTGAME usability or the public authoring-contract review.

**Dependency and disposition:** retain all five declarations as Experimental through 1.x and provisionally into 2.0. ActivityReadinessParticipant implements Experimental IActivityContentExecutionParticipant and consumes Experimental ActivityContentExecutionRequiredness; a Stable promise would therefore require a separate dependency-boundary decision or API decoupling. A later 1.x Stable proposal needs the current candidate's package and serialized round-trip evidence, real-consumer authoring of all three entry policies and their Loading behavior, and an owner-approved compatibility boundary. No source metadata changed.
### 6. Synchronous Loading surface policy and adapters (9 declarations)

These nine Experimental declarations form the remaining synchronous path: LoadingSurfacePolicy, ILoadingSurfaceAdapter, ILoadingSurfaceProgressPresentationAdapter, LoadingSurfaceAction, LoadingSurfaceAdapterEvidence, LoadingSurfaceRequest, LoadingSurfaceResult, LoadingSurfaceResultStatus and UnityLoadingSurfaceAdapter. `LoadingProgress` is separately Stable under IF-ADR-006 Amendment 001. FrameworkRuntimeHost creates the internal LoadingSurfaceRuntime from adapters collected by the GlobalUiSceneRuntime for persistent Global UI roots. The adapter reports presentation outcomes; it does not own Route, Activity or scene lifecycle. Source inspection found no serialized GameApplication policy field or runtime decision path for LoadingSurfacePolicy; do not describe it as an active configured policy.

**Technical and consumer evidence:** IF-ADR-006 reconciliation records technical QA for transition-before/after failure authority, supersession, readiness-governed Loading completion, pure Transition Gate separation and terminal cleanup. IF-ADR-011 records participant-aware monotonic progress certification. The 2026-08-21 Game Flow Showcase record closes positive Stage B consumer proof on baseline 34c01be: persistent Unity Loading, Route cover/reveal, Activity Fade/FadeWithLoading, all three readiness policies, one Required participant, determinate progress, release and reentry. This is real consumer evidence for the synchronous Unity path, but not current-candidate certification. No matching Loading adapter test source exists in this package Tests tree and this reconciliation did not rerun Unity.

**Provisional disposition:** retain the nine-type synchronous surface Experimental through 1.x. Before a proposal, add current-source contract tests for request/result behavior, configured/missing/invalid adapter paths, progress reporting, multiple adapters and result evidence; verify the Unity UI package/version dependency and any intended serialization/decision path; compile/import a current real consumer; and accept the exact member boundary with the Project Owner. LoadingSurfaceResult publicly exposes LoadingSurfaceAdapterEvidence; either include and certify it or internalize it while the contract is still Experimental. LoadingProgress is separately Stable; do not treat LoadingSurfacePolicy as active configuration until source has a real serialized and runtime decision path.

### 7. Async Loading adapter extension

IAsyncLoadingSurfaceAdapter adds awaitable ShowAsync/UpdateAsync/HideAsync phases to the synchronous interface. The positive Game Flow Showcase uses UnityLoadingSurfaceAdapter and does not prove this extension's completion, interruption, replacement or failure semantics. Keep the extension Experimental through 1.x and provisionally into 2.0 until a real consumer and focused lifecycle tests validate those semantics. No source metadata changed.
### 8. Transition Effect execution, plans and policy (15 types)

The adapter execution (three declarations) and plan/policy (twelve declarations) form one consumer flow: GlobalUiSceneRuntime collects adapters, the internal TransitionEffectOrchestrator uses explicit request plans and policy, and adapters return visual-only results without taking Route, Activity or Gate authority. The Stage B Game Flow Showcase uses UnityFadeCurtainEffectAdapter with Fade/FadeWithLoading. Its record closes positive consumer proof for covered transitions; it does not cover every adapter-policy branch.

IF-ADR-006 Stage A QA records transaction ordering, required-presentation failure, optional absence and terminal Gate cleanup. This is historical technical certification, and this reconciliation did not rerun Unity. No direct TransitionEffects contract suite exists in this package Tests tree.

**Disposition:** retain all 15 declarations Experimental through 1.x and provisionally into 2.0. A later Stable boundary remains possible only after a current-candidate suite covers async settle as well as sync behavior, required/optional selection, missing/duplicate adapters, invalid requests and result mapping. TransitionEffectRequest/Plan depend on Experimental TransitionOperationId and TransitionKind, so the Stable boundary must include or decouple those dependencies. Obtain an owner-approved member/migration boundary before promotion or a 2.0 break. No source maturity metadata changed.
### 9. Transition orchestrator adapter (2 types)

ITransitionOrchestrator exposes synchronous and awaitable execution of TransitionRequest, but the current FrameworkRuntimeHost creates the implementation internally. GameFlowRuntime and TransitionEffectOrchestrator are internal; consumers configure a Transition surface through Global UI and use Stable Game Flow triggers to request Route/Activity changes. No direct test or documented public consumer path for this interface or NoOpTransitionOrchestrator was found in this package.

**Disposition:** retain both declarations as Experimental through 1.x. Provisionally internalize/remove them in 2.0 only if a full external consumer audit confirms no supported consumer injects or calls them. This is not authorization to remove the stable Game Flow trigger/result surface.

### 10. Transition request/result model (10 types)

The model includes operation identity, kind/scope/phase, passive plan/request/result/snapshot/step diagnostics. Current callers are the internal GameFlow runtime and host. No direct package tests or documented consumer path use the model. TransitionResult also reports Experimental Transition Effect kind/status, which prevents an independent Stable promise without closing that dependency.

**Disposition:** retain the full model as Experimental through 1.x. Before 2.0, audit package consumers; if no external consumer requires it, internalize or reduce it to the internal diagnostics required by GameFlow. Keep the documented Stable request triggers, events and outcome vocabulary as their separate contract. No source metadata changed.

### 11. Transition to Gate policy (2 types)

TransitionGateMode is serialized by the Stable RouteAsset and ActivityAsset authoring assets; the Public API map explicitly keeps its behavior Experimental. TransitionGateBlockerPolicy maps a running Transition to lifecycle, input, interaction and gameplay Gate blockers but does not itself own registration or release.

QA-IF-ADR-036 is recorded by the owner at 8/8 for a supported Transition Gate followed by Pause sequence and baseline cleanup. It does not certify simultaneous active Pause and Transition Gate blockers; that composition is unsupported by the current Pause policy. No current source/tests were rerun for this review.

**Disposition:** retain both declarations as Experimental through 1.x and provisionally into 2.0. Do not equate Stable asset-schema preservation with a Stable interpretation of TransitionGateMode. Any future Stable or 2.0 change needs a bounded policy decision, per-mode and unknown-value validation, serialized migration evidence, and owner approval.

### 12. Activity Content Execution (23 types)

The 23 declarations cover participant and source contracts, identity/requiredness/order data, participant collections and validation issues, Enter/Exit requests and phase plans, execution, aggregate results, and lifecycle diagnostics. The complete declaration list remains in Appendix A.

**Runtime path:** ActivityFlowRuntime.ExecuteActivityContentLifecycle resolves an explicit source for an Activity transition, creates Exit for the previous Activity before Enter for the next, executes each phase plan, and returns aggregate lifecycle diagnostics. Internal FrameworkRuntimeHost wiring supplies sources. Internal PlayerParticipation components (ActivityPlayerActorLifecycleParticipant and SceneLocalPlayerAdmissionCompositeLifecycleParticipant) implement the participant/source interfaces. The public ActivityReadinessParticipant also implements the participant interface and exposes ActivityContentExecutionRequiredness; therefore a 2.0 internalization would require an adapter/refactor of this authoring component and a deliberate serialized/public requirement-type migration. The inspected Public-API.md documents the authoring component, but no public registration route for external participant sources was found.

**Current evidence:** ActorCompositionRecompositionTests contains selected direct Enter/Exit request/result coverage; FrameworkRuntimeHostControlledStopTests covers Activity readiness authoring through Host integration. The package has no dedicated suite named or directly centered on the 23-type execution contract. These references show partial integration, not a complete contract certification. This reconciliation did not run tests. No owner-reported focused result for this exact family was found in the inspected plan/ledger evidence.

**Metadata discrepancy:** ActivityContentExecutionLifecycleResult still labels its lifecycle diagnostics “empty by default until participant discovery exists,” while the current ActivityFlowRuntime resolves a participant source and returns lifecycle results during Activity transitions. Correct the stale status note and inspect related F10 comments before using them as maturity evidence.

**Disposition and 2.0 gate:** retain all 23 declarations as Experimental through 1.x. Provisionally redesign/reduce the public surface in 2.0 after auditing external consumers; retain only the authoring/observation path a real consumer needs, and move executor/planning/source plumbing behind internal adapters where no supported extension is required. Before that change, validate FIRSTGAME or another real consumer, close current-source cases for source failure, ordering and duplicate IDs, Required/Optional aggregation, invalid/mismatched results, participant exceptions, Activity replacement/supersession and cleanup, then accept a migration decision. No source maturity metadata changed.

### 13. Activity local content lifecycle (6 types)

The Stable Activity boundary is ActivityContentContribution, ActivityContentBehaviour, IActivityContentLifecycleReceiver, ActivityContentLifecycleContext and ActivityContentLifecyclePhase. ActivityContentLifecycleEvents remains Experimental as a UnityEvent bridge. ActivityContentContribution requires an explicit Activity asset and localContentId; object names and hierarchy paths are diagnostic only. Activity Required/Optional semantics remain owned by this contribution contract; ActivityVisibilityRule remains separate.

**Stable runtime contract:** ActivityContentRuntime

**Evidence and limits:** [IF-ADR-009]

**Dependency and serialized boundary:** ActivityContentContribution

**Disposition:** IF-ADR-009 Amendment 001 accepts the five Activity contribution/lifecycle declarations and three shared values as Stable for the next eligible 1.x MINOR. ActivityContentLifecycleEvents and LocalContentIdentity remain Experimental. Preserve the current Activity/localContentId/requiredness schema. Historical 21/21 Activity certification remains scoped to its recorded source. Latest current-source RouteLifecycle passed 37/37 and API metadata passed 15/15; focused LocalContentIdentity tests and consumer import/serialized-data verification remain open before release. The 2.0 disposition remains open to a separate consumer and migration audit.

## Reconciliation batch — 2026-12-06

The remaining 27 generic family rows have provisional dispositions, owners, available evidence and next gates recorded above. Across the register, these decisions remain recommendations; this batch changed no source maturity metadata and accepted no owner decision. The scan reconciled package source, API map, guides, ADRs, plans and test-file references. Tests were not run, and test-file counts or historical QA records are not pass claims for this revision.

Future later-1.x review candidates include Reset semantic targeting (held on dependency closure and runtime-consumer evidence) and prepared Player Actor replacement, subject to separate accepted decisions. The remaining synchronous Loading policy/adapters have no active serialized policy path and remain Experimental; only the independent LoadingProgress scalar was promoted. Activity visibility was promoted under IF-ADR-009 Amendment 002 after its current-source, serialization and consumer gates closed. Activity content callbacks and Route content callbacks were promoted under accepted IF-ADR-009 Amendment 001 and IF-ADR-041 Amendment 002; the independent observer binding remains Stable under IF-ADR-041 Amendment 001. LocalContentIdentity, both UnityEvent bridges, readiness and generic content systems remain Experimental where listed.

## Reconciliation update — 2026-12-07 (Route Activity observer)

This update records the 2026-12-07 observer registration promotion as it stood at that cut. IF-ADR-041 Amendment 002 later expands the Stable boundary to RouteContentContribution and its Route lifecycle/observer discovery path; IF-ADR-009 Amendment 001 closes the shared local identity/requiredness dependencies.

## Reconciliation update — 2026-12-07 (dependency-closed Route/Activity/BGM)

The Project Owner authorized stabilization of the preceding Route/Activity lifecycle contracts so Optional Audio BGM could be Stable. Accepted IF-ADR-009 Amendment 001, IF-ADR-041 Amendment 002 and IF-ADR-013 Amendment 001 promoted 21 public declarations at that reconciliation cutoff: five Activity contracts, five Route contracts, three shared identity/requiredness values and eight optional BGM contracts. The corrected source totals at that cutoff were 634 public declarations: 132 Stable, 457 Experimental, 18 Internal and 27 DevelopmentTooling; 51 Experimental contract families remained. The appendix indexes only current Experimental declarations.

The Activity/Route UnityEvent bridges and `LocalContentIdentity` remain Experimental. Route Requiredness is descriptive and does not enforce missing contributions. `Immersive.Framework.Audio` remains optional and now has provider version define `0.2.4`; BGM stability is limited to logical intent and provider-confirmed result vocabulary, not physical playback or transition timing.

Historical note for the dependency-closed source checkpoint before the latest CLI reruns: same-day evidence (observer 13/13, RouteLifecycle 17/17, metadata 13/13, BGM composition 5/5 with provider v0.2.4) predates the later amendments and test changes. At that checkpoint, Unity CLI preflight detected an already-running Unity instance and stopped before editing the existing test project's manifest or lockfile. The later current-source results are recorded below; this historical note does not describe the present test-project state.
## Reconciliation update — 2026-12-07 (Stable Activity visibility)

The Project Owner accepted IF-ADR-009 Amendment 002 after current-source policy tests, serialized-boundary review and an external consumer import passed. At this historical checkpoint the four Activity visibility declarations brought source to 136 Stable / 453 Experimental public declarations. That checkpoint is superseded by the `LoadingProgress` promotion below; the current 137 / 452 inventory is recorded at the top of this ledger. The four visibility declarations remain excluded from Appendix A, which indexes only current Experimental types.

Unity 6000.6.10f1 CLI evidence: `ActivityVisibilityRuleTests` passed 15/15, including match modes, both no-active policies through evaluation and runtime, malformed rules, serialized field/value preservation, read-only list access, inactive-object rediscovery and invalid non-blocking behavior. The final temporary `Assets` consumer probe passed 18/18 and its source/metadata were removed. See [Activity Visibility EditMode XML](../../../../_codex_validation/maturity-stable-20261207/Current-ActivityVisibilityRuleTests-green.xml) and [external consumer XML](../../../../_codex_validation/maturity-stable-20261207/Current-ActivityVisibilityExternalConsumer-final.xml). Metadata test result is recorded after the final post-promotion run.

This Stable boundary remains presentation-only; it does not include content ownership, Requiredness, readiness, lifecycle bridges, Player builds or product-specific gameplay evidence.
Provisional 2.0 surface-reduction candidates, subject to external consumer audit and separate owner decisions, include Framework boot result, Player Session configuration resolution, CycleReset executor/source plumbing, Object Entry runtime request/results, and Runtime Content materialization/release adapters. These are investigation directions, not accepted removals. The accepted IF-ADR-017 Amendment 001 Frame Rate split remains independent: only ApplicationFrameRatePolicy and ApplicationFrameRateMode are Stable for the next eligible MINOR; result/status remain Experimental.

## Reconciliation update — 2026-12-07 (Stable LoadingProgress)

The Project Owner accepted IF-ADR-006 Amendment 001. `LoadingProgress` is Stable in current source for the next eligible 1.x MINOR after 1.2.3. Current inventory is 634 public declarations: 137 Stable, 452 Experimental, 18 Internal and 27 DevelopmentTooling; 50 Experimental contract families remain. The standalone scalar was removed from Appendix A; the other nine synchronous Loading surface declarations and the async adapter extension remain Experimental.

Unity 6000.6.10f1 CLI evidence: `LoadingProgressTests` passed 13/13, `FrameworkApiStatusMetadataTests` passed 15/15 after promotion, and a temporary non-friend consumer probe compiled and called `LoadingProgress.FromPercent`/`PercentRounded`; its source and metadata were removed. See [LoadingProgress EditMode XML](../../../../_codex_validation/maturity-stable-20261207/Current-LoadingProgressTests-red.xml), [external consumer XML](../../../../_codex_validation/maturity-stable-20261207/Current-LoadingProgressExternalConsumer.xml), and [metadata XML](../../../../_codex_validation/maturity-stable-20261207/Current-FrameworkApiStatusMetadata-LoadingProgress.xml).

The remaining Loading policy discrepancy is explicit: `LoadingSurfacePolicy` has no serialized GameApplication field or runtime decision path in current source. Keep the synchronous policy/adapters and async extension Experimental until a real configured consumer path, focused tests and an accepted boundary close.

## Appendix A — complete public Experimental declaration index

Each declaration appears once under its provisional consumer-contract family. The source path and declaration line allow direct inspection. Metadata notes are preserved as provenance hints; they do not independently define contract scope.


### Activity content execution (23 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActivityContentExecutionAggregateResult | struct | Runtime/ActivityFlow/ActivityContentExecutionAggregateResult.cs:16 | F10C Activity Content Execution aggregate result contract; no execution runtime or Unity side effects. |
| ActivityContentExecutionAggregateStatus | enum | Runtime/ActivityFlow/ActivityContentExecutionAggregateStatus.cs:10 | F10C Activity Content Execution aggregate status contract. |
| ActivityContentExecutionLifecycleResult | struct | Runtime/ActivityFlow/ActivityContentExecutionLifecycleResult.cs:14 | F10I Activity Content Execution lifecycle integration result; diagnostics only and empty by default until participant discovery exists. |
| ActivityContentExecutionLifecycleStatus | enum | Runtime/ActivityFlow/ActivityContentExecutionLifecycleStatus.cs:10 | F10I Activity Content Execution lifecycle integration status; diagnostics only and no Unity side effects. |
| ActivityContentExecutionParticipantCollection | struct | Runtime/ActivityFlow/ActivityContentExecutionParticipantCollection.cs:14 | F10E Activity Content Execution participant collection and ordering model; no discovery runtime or Unity side effects. |
| ActivityContentExecutionParticipantCollectionIssue | struct | Runtime/ActivityFlow/ActivityContentExecutionParticipantCollectionIssue.cs:11 | F10E Activity Content Execution participant collection issue; no discovery runtime or Unity side effects. |
| ActivityContentExecutionParticipantCollectionIssueKind | enum | Runtime/ActivityFlow/ActivityContentExecutionParticipantCollectionIssueKind.cs:9 | F10E Activity Content Execution participant collection issue kind; no discovery runtime or Unity side effects. |
| ActivityContentExecutionParticipantDescriptor | struct | Runtime/ActivityFlow/ActivityContentExecutionParticipantDescriptor.cs:13 | F10D Activity Content Execution participant descriptor; no discovery runtime or Unity side effects. |
| ActivityContentExecutionParticipantEntry | struct | Runtime/ActivityFlow/ActivityContentExecutionParticipantEntry.cs:12 | F10E Activity Content Execution participant entry; no execution runtime or Unity side effects. |
| ActivityContentExecutionParticipantSourceRequest | struct | Runtime/ActivityFlow/ActivityContentExecutionParticipantSourceRequest.cs:13 | F10K Activity Content Execution participant source request; lifecycle context only. |
| ActivityContentExecutionParticipantSourceResult | struct | Runtime/ActivityFlow/ActivityContentExecutionParticipantSourceResult.cs:12 | F10K Activity Content Execution participant source result; source diagnostics only. |
| ActivityContentExecutionParticipantSourceStatus | enum | Runtime/ActivityFlow/ActivityContentExecutionParticipantSourceStatus.cs:10 | F10K Activity Content Execution participant source boundary status; no Unity side effects. |
| ActivityContentExecutionPhase | enum | Runtime/ActivityFlow/ActivityContentExecutionPhase.cs:10 | F10B Activity Content Execution contract phase; logical enter/exit only. |
| ActivityContentExecutionPhasePlan | struct | Runtime/ActivityFlow/ActivityContentExecutionPhasePlan.cs:17 | F10F Activity Content Execution phase plan; no execution runtime or Unity side effects. |
| ActivityContentExecutionPhasePlanStatus | enum | Runtime/ActivityFlow/ActivityContentExecutionPhasePlanStatus.cs:9 | F10F Activity Content Execution phase plan status contract. |
| ActivityContentExecutionRequest | struct | Runtime/ActivityFlow/ActivityContentExecutionRequest.cs:14 | F10B Activity Content Execution request contract; no execution runtime or Unity side effects. |
| ActivityContentExecutionRequestFactory | class | Runtime/ActivityFlow/ActivityContentExecutionRequestFactory.cs:14 | F10F Activity Content Execution request factory; no execution runtime or Unity side effects. |
| ActivityContentExecutionRequiredness | enum | Runtime/ActivityFlow/ActivityContentExecutionRequiredness.cs:10 | F10B Activity Content Execution requiredness contract. |
| ActivityContentExecutionResult | struct | Runtime/ActivityFlow/ActivityContentExecutionResult.cs:13 | F10B Activity Content Execution result contract; no execution runtime or Unity side effects. |
| ActivityContentExecutionRuntime | class | Runtime/ActivityFlow/ActivityContentExecutionRuntime.cs:13 | F10G Activity Content Execution runtime executor; executes supplied participants only and has no Unity side effects. |
| ActivityContentExecutionStatus | enum | Runtime/ActivityFlow/ActivityContentExecutionStatus.cs:10 | F10B Activity Content Execution status contract. |
| IActivityContentExecutionParticipant | interface | Runtime/ActivityFlow/IActivityContentExecutionParticipant.cs:10 | F10D Activity Content Execution participant contract; no discovery runtime or Unity side effects. |
| IActivityContentExecutionParticipantSource | interface | Runtime/ActivityFlow/IActivityContentExecutionParticipantSource.cs:10 | F10K Activity Content Execution participant source boundary; explicit input only. |


### Activity entry readiness (5 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActivityEntryReadinessPolicy | enum | Runtime/ActivityFlow/ActivityEntryReadinessPolicy.cs:10 | IF-ADR-007 Activity entry-readiness authoring policy. |
| ActivityReadinessEvents | class | Runtime/ActivityFlow/ActivityReadinessEvents.cs:11 | M03 authorable Activity readiness UI observer. |
| ActivityReadinessParticipant | class | Runtime/ActivityFlow/ActivityReadinessParticipant.cs:19 | M03 authorable Activity readiness participant. |
| ActivityReadinessParticipantState | enum | Runtime/ActivityFlow/ActivityReadinessParticipantState.cs:6 | M03 authorable Activity readiness participant state. |
| ActivityReadinessSnapshot | struct | Runtime/ActivityFlow/ActivityReadinessSnapshot.cs:8 | M03 public activity readiness presentation snapshot. |


### Activity content UnityEvent bridge (1 type)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActivityContentLifecycleEvents | class | Runtime/ActivityFlow/ActivityContentLifecycleEvents.cs:14 | Baseline surface kept for development use until the owning roadmap phase stabilizes it. |


### Activity restart requests/results (4 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActivityRestartResult | class | Runtime/ActivityRestart/ActivityRestartResult.cs:14 | preview.12G Activity Restart composed result over ResetExecutor. |
| ActivityRestartResultStatus | enum | Runtime/ActivityRestart/ActivityRestartResultStatus.cs:9 | F40A Activity Restart aggregate status. |
| ActivityRestartTrigger | class | Runtime/ActivityRestart/ActivityRestartTrigger.cs:20 | H2.2.6 explicit runtime binding for Activity Restart. |
| ActivityRestartTriggerEvent | class | Runtime/ActivityRestart/ActivityRestartTriggerEvent.cs:12 | F40A Activity Restart trigger event payload. |


### Actor camera subject authoring (1 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActorCameraSubjectAuthoring | class | Runtime/Actors/ActorCameraSubjectAuthoring.cs:14 | CAMERA-038 Actor occurrence observation Transform; IF-ADR-050 D07 requires targets outside replaceable composition mounts. |


### Actor declarations, profiles and validation (20 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActorDeclaration | class | Runtime/Actors/ActorDeclaration.cs:18 | F45A/P3J.1 base Actor identity declaration shared by specialized Actor declarations. |
| ActorDescriptor | struct | Runtime/Actors/ActorDescriptor.cs:12 | F45A generic actor passive descriptor. |
| ActorId | struct | Runtime/Actors/ActorId.cs:12 | F31A actor identity primitive. |
| ActorKind | enum | Runtime/Actors/ActorKind.cs:10 | F31A minimal actor identity vocabulary. |
| ActorProfile | class | Runtime/Actors/ActorProfile.cs:21 | P3H immutable selectable Actor Profile authoring foundation. |
| ActorProfileId | struct | Runtime/Actors/ActorProfileId.cs:14 | P3H immutable Actor Profile identity primitive. |
| ActorRole | enum | Runtime/Actors/ActorRole.cs:10 | F45A actor role identity vocabulary. |
| ActorSet | class | Runtime/Actors/ActorSet.cs:14 | F45A generic actor validation set. |
| ActorSetIssue | struct | Runtime/Actors/ActorSetIssue.cs:11 | F45A generic actor validation issue. |
| ActorSetIssueKind | enum | Runtime/Actors/ActorSetIssueKind.cs:9 | F45A generic actor validation issue kinds. |
| ActorValidator | class | Runtime/Actors/ActorValidator.cs:14 | F45A generic actor declaration validator. |
| IActor | interface | Runtime/Actors/IActor.cs:10 | F31A/F45A minimal actor identity contract. |
| IActorOccurrenceQuery | interface | Runtime/Actors/References/IActorOccurrenceQuery.cs:13 | IF-ADR-049 Amendment 001 read-only point-in-time Actor occurrence query. |
| IActorOccurrenceRecognitionQuery | interface | Runtime/Actors/References/IActorOccurrenceRecognitionQuery.cs:14 | Owner-bound physical Actor occurrence recognition using the existing Actor occurrence authority. |
| PlayerActorDeclaration | class | Runtime/Actors/PlayerActorDeclaration.cs:19 | P3J.2 contextual Player Actor declaration separated from the stable Local Player Host. |
| PlayerActorDescriptor | struct | Runtime/Actors/PlayerActorDescriptor.cs:12 | F31A/F45A PlayerActor passive descriptor. |
| PlayerActorSet | class | Runtime/Actors/PlayerActorSet.cs:14 | F31A PlayerActor validation set. |
| PlayerActorSetIssue | struct | Runtime/Actors/PlayerActorSetIssue.cs:11 | F31A PlayerActor validation issue. |
| PlayerActorSetIssueKind | enum | Runtime/Actors/PlayerActorSetIssueKind.cs:9 | F31A PlayerActor validation issue kinds. |
| PlayerActorValidator | class | Runtime/Actors/PlayerActorValidator.cs:12 | F31A PlayerActor declaration validator. |


### Actor Groups (4 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActorGroupAccessBinding | class | Runtime/Actors/ActorGroupAccessBinding.cs:12 | IF-ADR-051 owner-bound Group creation, membership and query surface. |
| ActorGroupSnapshot | struct | Runtime/Actors/ActorGroupSnapshot.cs:7 | IF-ADR-051 runtime Group snapshot. |
| GroupId | struct | Runtime/Actors/GroupId.cs:12 | IF-ADR-051 logical Group identity. |
| GroupProfile | class | Runtime/Actors/GroupProfile.cs:17 | IF-ADR-051 authored Group identity and presentation. |


### Actor occurrence composition (4 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActorOccurrenceCompositionContribution | class | Runtime/Actors/References/ActorOccurrenceCompositionContribution.cs:16 | IF-ADR-050 D07 owner-bound NonPlayer composition contribution. |
| ActorOccurrenceCompositionOperationResult | class | Runtime/Actors/References/ActorOccurrenceCompositionOperationResult.cs:21 | IF-ADR-050 D07 NonPlayer composition operation outcome. |
| ActorOccurrenceCompositionOperationStatus | enum | Runtime/Actors/References/ActorOccurrenceCompositionOperationResult.cs:8 | IF-ADR-050 D07 NonPlayer composition operation outcome. |
| ActorOccurrenceCompositionPart | class | Runtime/Actors/References/ActorOccurrenceCompositionPart.cs:12 | IF-ADR-050 D07 owner-bound NonPlayer composition part. |


### Actor occurrence identity and queries (15 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActorOccurrence | struct | Runtime/Actors/References/ActorOccurrence.cs:11 | IF-ADR-049 current physical Actor occurrence evidence. |
| ActorOccurrenceId | struct | Runtime/Actors/References/ActorOccurrence.cs:38 | IF-ADR-049 Actor incarnation identity. |
| ActorOccurrencePublication | class | Runtime/Actors/References/ActorOccurrencePublication.cs:12 | IF-ADR-049 owner-aware NonPlayer occurrence declaration; IF-ADR-050 D07 optional composition mount. |
| ActorOccurrencePublicationScope | class | Runtime/Actors/References/ActorOccurrencePublication.cs:135 | IF-ADR-049 owner-bound NonPlayer publisher; IF-ADR-050 D07 exact-occurrence composition access. |
| ActorOccurrencePublicationToken | struct | Runtime/Actors/References/ActorOccurrencePublication.cs:112 | IF-ADR-049 owner-bound NonPlayer publication token. |
| ActorOccurrenceQueryBinding | class | Runtime/Actors/References/ActorOccurrenceQueryBinding.cs:20 | Owner-bound on-demand Actor occurrence query and physical recognition anchor. |
| ActorOccurrenceRecognitionResult | struct | Runtime/Actors/References/ActorOccurrenceRecognitionResult.cs:8 | Read-only physical Actor occurrence recognition result. |
| ActorOccurrenceRecognitionStatus | enum | Runtime/Actors/References/ActorOccurrenceRecognitionResult.cs:38 | Outcomes for physical Actor occurrence recognition. |
| ActorOccurrenceReference | struct | Runtime/Actors/References/ActorOccurrenceReference.cs:11 | IF-ADR-049 read-only Actor occurrence selector. |
| ActorOccurrenceReferenceBinding | class | Runtime/Actors/References/ActorOccurrenceReferenceBinding.cs:15 | IF-ADR-049 scene binding for read-only Actor occurrence resolution. |
| ActorOccurrenceReferenceChange | struct | Runtime/Actors/References/ActorOccurrenceResolution.cs:40 | IF-ADR-049 read-only occurrence change notification. |
| ActorOccurrenceReferenceChangeKind | enum | Runtime/Actors/References/ActorOccurrenceResolution.cs:58 | IF-ADR-049 occurrence change vocabulary. |
| ActorOccurrenceReferenceKind | enum | Runtime/Actors/References/ActorOccurrenceReference.cs:105 | IF-ADR-049 Actor reference selector kind. |
| ActorOccurrenceResolution | struct | Runtime/Actors/References/ActorOccurrenceResolution.cs:17 | IF-ADR-049 immutable Actor reference resolution result. |
| ActorOccurrenceResolutionStatus | enum | Runtime/Actors/References/ActorOccurrenceResolution.cs:7 | IF-ADR-049 explicit Actor reference outcomes. |


### Framework boot result (1 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| FrameworkBootResult | struct | Runtime/Bootstrap/FrameworkBootResult.cs:11 | Baseline surface kept for development use until the owning roadmap phase stabilizes it. |


### Session Camera assignment runtime (12 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| CameraMembershipPolicy | enum | Runtime/Camera/Assignments/SessionCameraAssignment.cs:11 | IF-ADR-038 Session Camera Assignment membership policy. |
| CameraOccurrenceIdentity | struct | Runtime/Camera/Assignments/CameraOccurrenceIdentity.cs:9 | CAMERA-038-B Camera Occurrence identity. |
| CameraOccurrenceMode | enum | Runtime/Camera/Assignments/SessionCameraAssignment.cs:9 | IF-ADR-038 Session Camera Assignment occurrence policy. |
| CameraOutputMapping | struct | Runtime/Camera/Assignments/SessionCameraAssignment.cs:16 | IF-ADR-038 Session Camera Assignment Output mapping value. |
| CameraPlayerOutputMapping | struct | Runtime/Camera/Assignments/SessionCameraAssignment.cs:27 | IF-ADR-038 Session Camera Assignment Player-to-Output mapping value. |
| CameraSubject | struct | Runtime/Camera/Subjects/CameraSubject.cs:9 | CAMERA-026-A presentation-neutral Camera Subject description. |
| CameraSubjectId | struct | Runtime/Camera/Subjects/CameraSubjectId.cs:9 | CAMERA-026-A typed Camera Subject identity. |
| CameraTargetPolicy | enum | Runtime/Camera/Assignments/SessionCameraAssignment.cs:13 | IF-ADR-038 Session Camera Assignment target policy. |
| SessionCameraAssignment | class | Runtime/Camera/Assignments/SessionCameraAssignment.cs:48 | CAMERA-038-B Session Camera Assignment contract. |
| SessionCameraAssignmentCommandKind | enum | Runtime/Camera/Assignments/SessionCameraAssignmentCommandKind.cs:6 | IF-ADR-039 command selection used by the Experimental Session Camera Assignment Trigger. |
| SessionCameraAssignmentCommandTrigger | class | Runtime/Camera/Assignments/SessionCameraAssignmentCommandTrigger.cs:10 | IF-ADR-039 game-facing Session Camera Assignment command boundary. |
| SessionCameraAssignmentId | struct | Runtime/Camera/Assignments/SessionCameraAssignmentId.cs:9 | CAMERA-038-B Session Camera Assignment identity. |


### Camera rig and output authoring (11 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| CameraOutputDefinition | class | Runtime/CameraAuthoring/CameraOutputDefinition.cs:13 | CAMERA-027-A authored definition identity. |
| CameraRigBehaviorDefinition | class | Runtime/CameraAuthoring/CameraRigBehaviorDefinition.cs:12 | CAMERA-027-C reusable Camera Rig behavior authority. |
| CameraSessionConfiguration | class | Runtime/CameraAuthoring/CameraSessionConfiguration.cs:19 | CAMERA-038 explicit Session Camera capacity and Player Output integration configuration on GameApplication. |
| FixedCameraRigBehaviorDefinition | class | Runtime/CameraAuthoring/FixedCameraRigBehaviorDefinition.cs:9 | CAMERA-027-C reusable Camera Rig behavior; IF-ADR-038 Session Camera use. |
| FollowCameraRigBehaviorDefinition | class | Runtime/CameraAuthoring/FollowCameraRigBehaviorDefinition.cs:19 | CAMERA-027-C reusable Camera Rig behavior; IF-ADR-038 Session Camera use. |
| FollowCameraRigMode | enum | Runtime/CameraAuthoring/FollowCameraRigBehaviorDefinition.cs:11 | Selectable follow behavior within the experimental Camera Rig authoring surface. |
| GroupCameraRigBehaviorDefinition | class | Runtime/CameraAuthoring/GroupCameraRigBehaviorDefinition.cs:12 | CAMERA-027-C reusable Camera Rig behavior; IF-ADR-038 Session Camera use. |
| MountedCameraRigBehaviorDefinition | class | Runtime/CameraAuthoring/MountedCameraRigBehaviorDefinition.cs:9 | CAMERA-027-C reusable Camera Rig behavior; IF-ADR-038 Session Camera use. |
| SessionCameraAssignmentAsset | class | Runtime/CameraAuthoring/SessionCameraAssignmentAsset.cs:33 | IF-ADR-038 Session Camera Assignment asset authoring. |
| SessionCameraMemberOutputAuthoring | class | Runtime/CameraAuthoring/SessionCameraAssignmentAsset.cs:13 | IF-ADR-038 serialized member Output authoring value inside the Experimental Session Camera Assignment asset. |
| ThirdPersonCameraRigBehaviorDefinition | class | Runtime/CameraAuthoring/ThirdPersonCameraRigBehaviorDefinition.cs:9 | CAMERA-027-C reusable Camera Rig behavior; IF-ADR-038 Session Camera use. |


### Framework content set/scope/handle (6 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| FrameworkContentHandle | struct | Runtime/ContentFlow/FrameworkContentHandle.cs:13 | Baseline surface kept for development use until the owning roadmap phase stabilizes it. |
| FrameworkContentId | struct | Runtime/ContentFlow/FrameworkContentId.cs:12 | Minimal typed content id introduced by F1F. |
| FrameworkContentIdentity | struct | Runtime/ContentFlow/FrameworkContentIdentity.cs:12 | Minimal content identity introduced by F1F. |
| FrameworkContentKind | enum | Runtime/ContentFlow/FrameworkContentKind.cs:9 | Baseline surface kept for development use until the owning roadmap phase stabilizes it. |
| FrameworkContentScope | enum | Runtime/ContentFlow/FrameworkContentScope.cs:9 | Baseline surface kept for development use until the owning roadmap phase stabilizes it. |
| FrameworkContentSet | struct | Runtime/ContentFlow/FrameworkContentSet.cs:14 | Baseline surface kept for development use until the owning roadmap phase stabilizes it. |


### Route/Activity cycle reset (24 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActivityCycleResetTrigger | class | Runtime/CycleReset/ActivityCycleResetTrigger.cs:14 | F11F public authored trigger for Activity Cycle Reset requests. |
| ActivityCycleResetTriggerUnityEventBridge | class | Runtime/CycleReset/ActivityCycleResetTriggerUnityEventBridge.cs:16 | F11F optional UnityEvent bridge for Activity Cycle Reset authored triggers. |
| CycleResetContext | struct | Runtime/CycleReset/CycleResetContext.cs:12 | F11A Cycle Reset participant context; no object/component/player target. |
| CycleResetIssue | struct | Runtime/CycleReset/CycleResetIssue.cs:11 | F11A Cycle Reset structured issue. |
| CycleResetIssueKind | enum | Runtime/CycleReset/CycleResetIssueKind.cs:9 | F11A Cycle Reset issue kind primitive. |
| CycleResetParticipantDescriptor | struct | Runtime/CycleReset/CycleResetParticipantDescriptor.cs:12 | F11A Cycle Reset participant descriptor; passive metadata only. |
| CycleResetParticipantEntry | struct | Runtime/CycleReset/CycleResetParticipantEntry.cs:10 | F11A Cycle Reset participant entry; no execution side effects. |
| CycleResetParticipantId | struct | Runtime/CycleReset/CycleResetParticipantId.cs:12 | F11A typed Cycle Reset participant identity; no GameObject-name fallback. |
| CycleResetParticipantRequiredness | enum | Runtime/CycleReset/CycleResetParticipantRequiredness.cs:10 | F11A Cycle Reset participant requiredness primitive. |
| CycleResetParticipantResult | struct | Runtime/CycleReset/CycleResetParticipantResult.cs:11 | F11A Cycle Reset participant result; diagnostics only. |
| CycleResetParticipantResultStatus | enum | Runtime/CycleReset/CycleResetParticipantResultStatus.cs:9 | F11A Cycle Reset participant result status primitive. |
| CycleResetPlan | struct | Runtime/CycleReset/CycleResetPlan.cs:14 | F11A Cycle Reset passive plan; no execution side effects. |
| CycleResetPlanStatus | enum | Runtime/CycleReset/CycleResetPlanStatus.cs:9 | F11A Cycle Reset plan status primitive. |
| CycleResetPolicy | struct | Runtime/CycleReset/CycleResetPolicy.cs:11 | F11A Cycle Reset policy primitive; no physical reset or gameplay behavior. |
| CycleResetRequest | struct | Runtime/CycleReset/CycleResetRequest.cs:13 | F11A Cycle Reset request contract; Route/Activity cycle only, no physical reset. |
| CycleResetResult | struct | Runtime/CycleReset/CycleResetResult.cs:13 | F11A Cycle Reset aggregate result; diagnostics only. |
| CycleResetRuntime | class | Runtime/CycleReset/CycleResetRuntime.cs:13 | F11A Cycle Reset executor; executes supplied participants only and has no Unity side effects. |
| CycleResetScope | enum | Runtime/CycleReset/CycleResetScope.cs:10 | F11A Cycle Reset scope primitive; Route/Activity cycle reset only. |
| CycleResetStatus | enum | Runtime/CycleReset/CycleResetStatus.cs:9 | F11A Cycle Reset aggregate result status primitive. |
| CycleResetTriggerEvent | class | Runtime/CycleReset/CycleResetTriggerEvent.cs:13 | F11F Cycle Reset authored trigger event surface. |
| ICycleResetParticipant | interface | Runtime/CycleReset/ICycleResetParticipant.cs:10 | F11A Cycle Reset participant contract; no object/player/gameplay reset contract. |
| ICycleResetParticipantSource | interface | Runtime/CycleReset/ICycleResetParticipantSource.cs:11 | F11C Cycle Reset participant source boundary; explicit input only. |
| RouteCycleResetTrigger | class | Runtime/CycleReset/RouteCycleResetTrigger.cs:18 | F11F public authored trigger for Route Cycle Reset requests. |
| RouteCycleResetTriggerUnityEventBridge | class | Runtime/CycleReset/RouteCycleResetTriggerUnityEventBridge.cs:16 | F11F optional UnityEvent bridge for Route Cycle Reset authored triggers. |


### Synchronous Loading surface policy and adapters (9 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ILoadingSurfaceAdapter | interface | Runtime/Loading/LoadingSurfaceContracts.cs:833 | F24D Loading surface adapter contract; no registry or lifecycle ownership. |
| ILoadingSurfaceProgressPresentationAdapter | interface | Runtime/Loading/LoadingSurfaceContracts.cs:857 | F26C Loading surface progress presentation receiver contract. |
| LoadingSurfaceAction | enum | Runtime/Loading/LoadingSurfaceContracts.cs:28 | F24D Loading surface adapter action boundary; no lifecycle ownership. |
| LoadingSurfaceAdapterEvidence | struct | Runtime/Loading/LoadingSurfaceContracts.cs:281 | F43 Loading surface adapter evidence for aggregate diagnostics. |
| LoadingSurfacePolicy | enum | Runtime/Loading/LoadingSurfaceContracts.cs:16 | F24D Loading surface policy for GameApplication authoring. |
| LoadingSurfaceRequest | struct | Runtime/Loading/LoadingSurfaceContracts.cs:55 | F24D Loading surface request boundary; visual adapter data only. |
| LoadingSurfaceResult | struct | Runtime/Loading/LoadingSurfaceContracts.cs:395 | F24D Loading surface result boundary; no lifecycle ownership. |
| LoadingSurfaceResultStatus | enum | Runtime/Loading/LoadingSurfaceContracts.cs:40 | F24D Loading surface adapter status boundary; no lifecycle ownership. |
| UnityLoadingSurfaceAdapter | class | Runtime/Loading/UnityLoadingSurfaceAdapter.cs:16 | F24D/F26C minimal Unity loading surface adapter boundary; no registry, tweening or lifecycle ownership. |


### Async Loading surface adapter extension (1 type)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| IAsyncLoadingSurfaceAdapter | interface | Runtime/Loading/LoadingSurfaceContracts.cs:868 | F24D4 Awaitable Loading surface adapter boundary for visible show/hide phases. |
### LocalContentIdentity remainder (1 type)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| LocalContentIdentity | struct | Runtime/LocalContribution/LocalContentIdentity.cs:13 | Local content identity introduced by F5B. |


### Object Entry composition (7 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ObjectEntryCompositionAccessGrant | class | Runtime/ObjectEntry/ObjectEntryCompositionAccessGrant.cs:10 | IF-ADR-014 Amendment 003 C1 exact-occurrence composition access grant. |
| ObjectEntryCompositionAuthoring | class | Runtime/ObjectEntry/ObjectEntryCompositionAuthoring.cs:15 | IF-ADR-014 Amendments 002/003 optional Object Entry composition authoring and exact-occurrence access handoff. |
| ObjectEntryCompositionContribution | class | Runtime/ObjectEntry/ObjectEntryCompositionContribution.cs:10 | IF-ADR-014 Amendment 003 Framework-owned contribution handle. |
| ObjectEntryCompositionOperationResult | class | Runtime/ObjectEntry/ObjectEntryCompositionOperationResult.cs:23 | IF-ADR-014 Amendment 003 C2 operation result. |
| ObjectEntryCompositionOperationStatus | enum | Runtime/ObjectEntry/ObjectEntryCompositionOperationResult.cs:10 | IF-ADR-014 Amendment 003 C2 operation outcome. |
| ObjectEntryCompositionPartDefinition | class | Runtime/ObjectEntry/ObjectEntryCompositionPartDefinition.cs:12 | IF-ADR-014 Amendment 003 C2 dynamic Object Entry part input. |
| ObjectEntryCompositionProfile | class | Runtime/ObjectEntry/ObjectEntryCompositionProfile.cs:17 | IF-ADR-014 Amendment 002 optional Object Entry composition profile authoring. |


### Object Entry identity/declarations (7 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ObjectEntryDeclaration | class | Runtime/ObjectEntry/ObjectEntryDeclaration.cs:13 | Scene-authored Object Entry metadata admitted under its transaction owner. |
| ObjectEntryDeclarationSource | class | Runtime/ObjectEntry/ObjectEntryDeclarationSource.cs:19 | Passive Object Entry declaration source introduced by F13D; F13J adds owner-aware collection scoped to active Route scenes. |
| ObjectEntryDeclarationSourceResult | class | Runtime/ObjectEntry/ObjectEntryDeclarationSourceResult.cs:13 | Object Entry declaration source result introduced by F13D; diagnostics clarified by F13E. |
| ObjectEntryDescriptor | struct | Runtime/ObjectEntry/ObjectEntryDescriptor.cs:13 | Object Entry descriptor introduced by F13A. |
| ObjectEntryId | struct | Runtime/ObjectEntry/ObjectEntryId.cs:12 | Object Entry identity primitive introduced by F13A. |
| ObjectEntryIdReference | struct | Runtime/ObjectEntry/ObjectEntryIdReference.cs:13 | Unity-serializable identity-only authoring reference for ObjectEntryId. |
| ObjectEntrySourceKind | enum | Runtime/ObjectEntry/ObjectEntrySourceKind.cs:10 | Object Entry source kind primitive introduced by F13A. |


### Object Entry occurrence/recognition queries (7 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| IObjectEntryOccurrenceQuery | interface | Runtime/ObjectEntry/IObjectEntryOccurrenceQuery.cs:11 | Owner-scoped read-only Object Entry occurrence query. |
| IObjectEntryRecognitionQuery | interface | Runtime/ObjectEntry/IObjectEntryRecognitionQuery.cs:11 | Optional owner-bound physical Object Entry recognition query. |
| ObjectEntryOccurrenceQueryBinding | class | Runtime/ObjectEntry/ObjectEntryOccurrenceQueryBinding.cs:17 | Owner-bound Object Entry occurrence and physical recognition query anchor. |
| ObjectEntryOccurrenceResolution | struct | Runtime/ObjectEntry/ObjectEntryOccurrenceResolution.cs:8 | Read-only point-in-time Object Entry occurrence result. |
| ObjectEntryOccurrenceResolutionStatus | enum | Runtime/ObjectEntry/ObjectEntryOccurrenceResolutionStatus.cs:6 | Explicit outcomes for Object Entry occurrence queries. |
| ObjectEntryRecognitionResult | struct | Runtime/ObjectEntry/ObjectEntryRecognitionResult.cs:9 | Read-only physical Object Entry recognition result. |
| ObjectEntryRecognitionStatus | enum | Runtime/ObjectEntry/ObjectEntryRecognitionStatus.cs:7 | Outcomes for physical Object Entry recognition. |


### Object Entry runtime request/results (10 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ObjectEntryIssue | struct | Runtime/ObjectEntry/ObjectEntryIssue.cs:11 | Object Entry structured issue introduced by F13A. |
| ObjectEntryIssueKind | enum | Runtime/ObjectEntry/ObjectEntryIssueKind.cs:9 | Object Entry issue kind introduced by F13A. |
| ObjectEntryIssueSeverity | enum | Runtime/ObjectEntry/ObjectEntryIssueSeverity.cs:9 | Object Entry issue severity introduced by F13A. |
| ObjectEntryRequest | struct | Runtime/ObjectEntry/ObjectEntryRequest.cs:12 | Object Entry request envelope introduced by F13A. |
| ObjectEntryRequiredness | enum | Runtime/ObjectEntry/ObjectEntryRequiredness.cs:10 | Object Entry requiredness primitive introduced by F13A. |
| ObjectEntryResult | class | Runtime/ObjectEntry/ObjectEntryResult.cs:13 | Object Entry result envelope introduced by F13A. |
| ObjectEntryResultStatus | enum | Runtime/ObjectEntry/ObjectEntryResultStatus.cs:9 | Object Entry result status introduced by F13A. |
| ObjectEntryRuntimeContextSnapshot | class | Runtime/ObjectEntry/ObjectEntryRuntimeContextSnapshot.cs:13 | Object Entry runtime context snapshot introduced by F13G and extended with F13J scoped-filter diagnostics; no physical binding or reset authority. |
| ObjectEntryScope | enum | Runtime/ObjectEntry/ObjectEntryScope.cs:10 | Object Entry scope primitive introduced by F13A. |
| ObjectEntrySet | class | Runtime/ObjectEntry/ObjectEntrySet.cs:13 | Object Entry passive set introduced by F13A. |


### Project frame-rate policy (4 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ApplicationFrameRateApplicationResult | struct | Runtime/Performance/ApplicationFrameRateApplicationResult.cs:12 | Runtime diagnostic result introduced by IF-APPLICATION-FRAME-RATE-01. |
| ApplicationFrameRateApplicationStatus | enum | Runtime/Performance/ApplicationFrameRateApplicationStatus.cs:11 | Runtime diagnostic result introduced by IF-APPLICATION-FRAME-RATE-01. |
| ApplicationFrameRateMode | enum | Runtime/Performance/ApplicationFrameRateMode.cs:11 | Application-level frame pacing authoring introduced by IF-APPLICATION-FRAME-RATE-01. |
| ApplicationFrameRatePolicy | class | Runtime/Performance/ApplicationFrameRatePolicy.cs:15 | Application-level frame pacing authoring introduced by IF-APPLICATION-FRAME-RATE-01. |


### Activity Player lifecycle, placement and relocation (27 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ActivityParticipationProjectionMode | enum | Runtime/PlayerParticipation/Contracts/ActivityParticipationProjectionMode.cs:10 | IF-ADR-012 Activity Player Slot projection behavior; serialized ActivityAsset data remains Stable. |
| ActivityParticipationZeroParticipantPolicy | enum | Runtime/PlayerParticipation/Contracts/ActivityParticipationZeroParticipantPolicy.cs:9 | IF-ADR-012 Activity zero-participant projection behavior; serialized ActivityAsset data remains Stable. |
| ActivityPlayerActorLifecycleSnapshot | class | Runtime/PlayerParticipation/Contracts/ActivityPlayerActorLifecycleSnapshot.cs:15 | IF-M07-10 Activity-scoped Logical Player Actor lifecycle diagnostics. |
| ActivityPlayerActorLifecycleStatus | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerActorLifecycleStatus.cs:11 | IF-M07-10 Activity-scoped Logical Player Actor lifecycle status with readiness reconcile. |
| ActivityPlayerActorReadinessReason | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerActorReadinessReason.cs:11 | IF-M07-10 Manager-Provisioned Player Activity readiness reason. |
| ActivityPlayerActorReconcileResult | class | Runtime/PlayerParticipation/Contracts/ActivityPlayerActorReconcileResult.cs:12 | IF-M07-10 explicit active-Activity Player lifecycle reconcile result. |
| ActivityPlayerActorReconcileStatus | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerActorReconcileStatus.cs:11 | IF-M07-10 explicit delta reconcile status. |
| ActivityPlayerActorSlotLifecycleSnapshot | struct | Runtime/PlayerParticipation/Contracts/ActivityPlayerActorSlotLifecycleSnapshot.cs:13 | P3J.6 per-Slot Activity-owned Logical Player Actor lifecycle evidence. |
| ActivityPlayerAdmissionEvaluationCode | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerAdmissionEvaluationCode.cs:11 | P3K.6 Activity Player admission diagnostic code. |
| ActivityPlayerAdmissionEvaluationResult | class | Runtime/PlayerParticipation/Contracts/ActivityPlayerAdmissionEvaluationResult.cs:15 | P3K.6 Activity Player admission evaluation result. |
| ActivityPlayerAdmissionEvaluationStatus | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerAdmissionEvaluationStatus.cs:11 | P3K.6 Activity Player admission evaluation status. |
| ActivityPlayerAdmissionMissingRequirement | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerAdmissionMissingRequirement.cs:11 | P3K.6 missing Activity Player admission requirement evidence. |
| ActivityPlayerAdmissionSlotResult | struct | Runtime/PlayerParticipation/Contracts/ActivityPlayerAdmissionSlotResult.cs:17 | P3K.6 immutable per-Slot Activity Player admission result. |
| ActivityPlayerAdmissionSlotStatus | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerAdmissionSlotStatus.cs:11 | P3K.6 per-Slot Activity admission status. |
| ActivityPlayerLifecycleAdmissionFlowKind | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerLifecycleAdmissionFlowKind.cs:11 | Activity Player lifecycle admission flow identity. |
| ActivityPlayerLifecycleAdmissionResult | class | Runtime/PlayerParticipation/Contracts/ActivityPlayerLifecycleAdmissionResult.cs:9 | Activity Player lifecycle admission operation result. |
| ActivityPlayerLifecycleAdmissionSnapshot | class | Runtime/PlayerParticipation/Contracts/ActivityPlayerLifecycleAdmissionSnapshot.cs:12 | Immutable Activity Player lifecycle admission evidence for same-Route and Route Startup flows. |
| ActivityPlayerLifecycleAdmissionState | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerLifecycleAdmissionState.cs:8 | Activity Player lifecycle admission transaction state. |
| ActivityPlayerLifecycleAdmissionStatus | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerLifecycleAdmissionStatus.cs:8 | Activity Player lifecycle admission operation status. |
| ActivityPlayerLifecycleAdmissionToken | struct | Runtime/PlayerParticipation/Contracts/ActivityPlayerLifecycleAdmissionToken.cs:12 | Exact Activity Player lifecycle admission token, including flow and Route identity when applicable. |
| ActivityPlayerPreviousExitDisposition | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerPreviousExitDisposition.cs:11 | Explicit previous Activity exit disposition during Player handoff. |
| ActivityPlayerRelocationAuthoring | class | Runtime/PlayerParticipation/Authoring/ActivityPlayerRelocationAuthoring.cs:19 | IF-ADR-021 Model B Activity-owned explicit Player relocation authoring surface. |
| ActivityPlayerRelocationPolicy | enum | Runtime/PlayerParticipation/Contracts/ActivityPlayerRelocationPolicy.cs:10 | IF-ADR-021 Activity Player relocation behavior; serialized ActivityAsset data remains Stable. |
| Binding | class | Runtime/PlayerParticipation/Authoring/ActivityPlayerRelocationAuthoring.cs:23 | IF-ADR-021 Model B Activity-owned explicit Player relocation binding. |
| Binding | class | Runtime/PlayerParticipation/Authoring/RoutePlayerSpatialEntryAuthoring.cs:22 | IF-ADR-021 Model B Route-owned explicit Player spatial-entry binding. |
| RoutePlayerSpatialEntryAuthoring | class | Runtime/PlayerParticipation/Authoring/RoutePlayerSpatialEntryAuthoring.cs:18 | IF-ADR-021 Model B Route-owned Player spatial entry authoring surface. |
| RoutePlayerSpatialEntryPolicy | enum | Runtime/PlayerParticipation/Contracts/RoutePlayerSpatialEntryPolicy.cs:8 | IF-ADR-021 Model B Route-owned baseline Player spatial entry policy. |


### Gameplay admission, participation and readiness (25 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ManagerProvisionedPlayerGateEvidenceScope | enum | Runtime/PlayerParticipation/Contracts/ManagerProvisionedPlayerGateEvidenceScope.cs:11 | IF-ADR-015 Manager-Provisioned Player lifecycle diagnostic evidence; outside IF-ADR-046 Stable Join outcome. |
| ManagerProvisionedPlayerLifecycleSlotSnapshot | class | Runtime/PlayerParticipation/Contracts/ManagerProvisionedPlayerLifecycleSlotSnapshot.cs:11 | IF-ADR-015 Player lifecycle observation; outside the bounded Stable Join outcome in IF-ADR-046. |
| ManagerProvisionedPlayerLifecycleSnapshot | class | Runtime/PlayerParticipation/Contracts/ManagerProvisionedPlayerLifecycleSnapshot.cs:14 | IF-ADR-015 Player lifecycle observation; outside the bounded Stable Join outcome in IF-ADR-046. |
| ManagerProvisionedPlayerLifecycleStatus | enum | Runtime/PlayerParticipation/Contracts/ManagerProvisionedPlayerLifecycleStatus.cs:10 | IF-ADR-015 Manager-Provisioned Player lifecycle diagnostic; outside IF-ADR-046 Stable Join outcome. |
| PlayerGameplayAdmissionResult | struct | Runtime/PlayerParticipation/Contracts/PlayerGameplayAdmissionResult.cs:13 | P3K.5 gameplay admission operation result. |
| PlayerGameplayAdmissionSnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerGameplayAdmissionSnapshot.cs:14 | P3K.5 Session gameplay admission snapshot. |
| PlayerGameplayAdmissionState | enum | Runtime/PlayerParticipation/Contracts/PlayerGameplayAdmissionState.cs:8 | P3K.5 derived gameplay admission and readiness state. |
| PlayerGameplayAdmissionStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerGameplayAdmissionStatus.cs:8 | P3K.5 gameplay admission operation status. |
| PlayerGameplayAdmissionSummary | struct | Runtime/PlayerParticipation/Contracts/PlayerGameplayAdmissionSummary.cs:10 | P3K.5 immutable Player gameplay admission summary. |
| PlayerGameplayAdmissionToken | struct | Runtime/PlayerParticipation/Contracts/PlayerGameplayAdmissionToken.cs:18 | P3K.5 compact current gameplay admission token. |
| PlayerGameplayOccupancyResult | class | Runtime/PlayerParticipation/Contracts/PlayerGameplayOccupancyResult.cs:12 | P3K.2 effective Player gameplay occupancy operation result. |
| PlayerGameplayOccupancySnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerGameplayOccupancySnapshot.cs:14 | P3K.2 Session effective Player gameplay occupancy snapshot. |
| PlayerGameplayOccupancyState | enum | Runtime/PlayerParticipation/Contracts/PlayerGameplayOccupancyState.cs:8 | P3K.2 effective runtime Player Slot occupancy state. |
| PlayerGameplayOccupancyStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerGameplayOccupancyStatus.cs:8 | P3K.2 effective runtime Player Slot occupancy operation status. |
| PlayerGameplayOccupancySummary | struct | Runtime/PlayerParticipation/Contracts/PlayerGameplayOccupancySummary.cs:16 | P3K.2 immutable per-Slot effective gameplay occupancy summary. |
| PlayerGameplayOccupancyToken | struct | Runtime/PlayerParticipation/Contracts/PlayerGameplayOccupancyToken.cs:16 | P3K.2 current effective Player gameplay occupancy token. |
| PlayerGameplayRuntimeHostSnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerGameplayRuntimeHostSnapshot.cs:12 | P3K.7F official Session Player gameplay authority composition snapshot. |
| PlayerGameplayRuntimeOperationResult | class | Runtime/PlayerParticipation/Contracts/PlayerGameplayRuntimeOperationResult.cs:14 | P3K.7F current Player gameplay chain operation result. |
| PlayerGameplayRuntimeOperationStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerGameplayRuntimeOperationStatus.cs:8 | P3K.7F host-scoped Player gameplay runtime operation status. |
| PlayerParticipationOperationResult | class | Runtime/PlayerParticipation/Contracts/PlayerParticipationOperationResult.cs:10 | P3F Player participation operation result. |
| PlayerParticipationOperationStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerParticipationOperationStatus.cs:6 | P3F typed Player participation operation status. |
| PlayerParticipationReadinessEvidence | enum | Runtime/PlayerParticipation/Contracts/PlayerParticipationReadinessEvidence.cs:11 | IF-ADR-003/012 Activity Player readiness evidence for Experimental participation behavior. |
| PlayerParticipationRequirementLevel | enum | Runtime/PlayerParticipation/Contracts/PlayerParticipationRequirementLevel.cs:10 | IF-ADR-012 progressive Activity Player readiness behavior; serialized ActivityAsset data remains Stable. |
| PlayerParticipationSnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerParticipationSnapshot.cs:11 | P3F/P3H Session Player participation snapshot with Actor selection evidence. |
| PlayerProvisioningStatusAvailability | enum | Runtime/PlayerParticipation/Authoring/PlayerSessionObserver.cs:16 | IF-PLAYER-SURFACE-06 public Player Session observation availability. |


### Local Player input ownership evidence (2 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| LocalPlayerInputDeviceSummary | struct | Runtime/PlayerParticipation/Contracts/LocalPlayerInputDeviceSummary.cs:8 | ADR-025 immutable local Player input device evidence. |
| LocalPlayerInputOwnershipSummary | struct | Runtime/PlayerParticipation/Contracts/LocalPlayerInputOwnershipSummary.cs:11 | ADR-025 immutable local Player physical input ownership evidence. |


### Local Player provisioning, join and leave (13 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| LocalPlayerJoinCallbackConfirmation | enum | Runtime/PlayerParticipation/Contracts/LocalPlayerJoinCallbackConfirmation.cs:7 | P3G.2 PlayerInputManager callback correlation evidence. |
| LocalPlayerJoinOperationId | struct | Runtime/PlayerParticipation/Contracts/LocalPlayerJoinOperationId.cs:13 | P3G.2 local Player join operation identity. |
| LocalPlayerJoinStatus | enum | Runtime/PlayerParticipation/Contracts/LocalPlayerJoinStatus.cs:6 | P3G/P3J local Player join result status model. |
| LocalPlayerProvisioningAuthoring | class | Runtime/PlayerParticipation/Authoring/LocalPlayerProvisioningAuthoring.cs:23 | P3G/P3J Local Player Provisioning setup, preparation and lifecycle observation surface. |
| LocalPlayerProvisioningConsumerAccessSnapshot | class | Runtime/PlayerParticipation/Contracts/LocalPlayerProvisioningConsumerAccessSnapshot.cs:9 | IF-PLAYER-SURFACE-03 immutable scoped consumer access diagnostic. |
| LocalPlayerProvisioningEndpointRegistration | class | Runtime/PlayerParticipation/Authoring/LocalPlayerProvisioningEndpointRegistration.cs:17 | Explicit UIGlobal registration for Local Player provisioning bootstrap composition. |
| PlayerHostBindingIdentity | struct | Runtime/PlayerParticipation/Contracts/PlayerHostBindingIdentity.cs:14 | CPSA-1 typed Local Player Host binding identity. |
| PlayerHostEvidenceSummary | struct | Runtime/PlayerParticipation/Contracts/PlayerHostEvidenceSummary.cs:13 | CPSA-3 public non-physical Host evidence summary. |
| PlayerHostProvisioningMode | enum | Runtime/PlayerParticipation/Contracts/PlayerHostProvisioningMode.cs:13 | ADR-016 effective Player Session host provisioning intent. |
| PlayerOccurrenceId | struct | Runtime/PlayerParticipation/Contracts/PlayerOccurrenceId.cs:10 | CAMERA-038-B exact Player occurrence identity. |
| SessionPlayerLeaveRequest | struct | Runtime/PlayerParticipation/Contracts/SessionPlayerLeaveRequest.cs:14 | ADR-020 exact Session Player Leave request correlated by Slot and occurrence revision. |
| SessionPlayerLeaveResult | class | Runtime/PlayerParticipation/Contracts/SessionPlayerLeaveResult.cs:12 | ADR-020 canonical Session Player Leave orchestration result and bounded diagnostics. |
| SessionPlayerLeaveStatus | enum | Runtime/PlayerParticipation/Contracts/SessionPlayerLeaveStatus.cs:11 | ADR-020 canonical Session Player Leave orchestration status. |


### Player Actor selection, preparation and composition (31 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| IPlayerActorCompositionAccess | interface | Runtime/PlayerParticipation/Contracts/IPlayerActorCompositionAccess.cs:9 | IF-ADR-050 D05 owner-scoped in-place Actor composition access. |
| PlayerActorCompositionAccess | class | Runtime/PlayerParticipation/Authoring/PlayerActorCompositionAccess.cs:16 | IF-ADR-050 public scoped binding for exact Player Actor composition contributions. |
| PlayerActorCompositionContribution | class | Runtime/PlayerParticipation/Contracts/PlayerActorCompositionContribution.cs:18 | IF-ADR-050 D05 owner-scoped keyed Actor composition contribution. |
| PlayerActorCompositionContributionRequest | class | Runtime/PlayerParticipation/Contracts/PlayerActorCompositionContributionRequest.cs:11 | IF-ADR-050 D05 exact-occurrence contribution request. |
| PlayerActorCompositionOperationResult | class | Runtime/PlayerParticipation/Contracts/PlayerActorCompositionOperationResult.cs:26 | IF-ADR-050 D05 Actor composition operation outcome. |
| PlayerActorCompositionOperationStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerActorCompositionOperationResult.cs:11 | IF-ADR-050 D05 Actor composition operation outcome. |
| PlayerActorCompositionPart | class | Runtime/PlayerParticipation/Contracts/PlayerActorCompositionPart.cs:14 | IF-ADR-050 D05 prefab-backed keyed Actor composition part. |
| PlayerActorCorrelationEvidence | struct | Runtime/PlayerParticipation/Contracts/PlayerActorCorrelationEvidence.cs:16 | CPSA-3 current Logical Player Actor correlation evidence. |
| PlayerActorMaterializationOperationId | struct | Runtime/PlayerParticipation/Contracts/PlayerActorMaterializationOperationId.cs:16 | P3J.3 contextual Player Actor materialization operation identity. |
| PlayerActorMaterializationRequest | struct | Runtime/PlayerParticipation/Contracts/PlayerActorMaterializationRequest.cs:15 | P3J.3 contextual Logical Player Actor materialization request. |
| PlayerActorMaterializationResult | class | Runtime/PlayerParticipation/Contracts/PlayerActorMaterializationResult.cs:16 | P3J.3 attached Logical Player Actor materialization result. |
| PlayerActorMaterializationSnapshot | struct | Runtime/PlayerParticipation/Contracts/PlayerActorMaterializationSnapshot.cs:14 | P3J.3 immutable Player Actor materialization snapshot. |
| PlayerActorMaterializationState | enum | Runtime/PlayerParticipation/Contracts/PlayerActorMaterializationState.cs:12 | P3J.3 physical Player Actor materialization state vocabulary. |
| PlayerActorMaterializationStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerActorMaterializationStatus.cs:11 | P3J.3 attached Logical Player Actor materialization result status. |
| PlayerActorPhysicalOwnership | enum | Runtime/PlayerParticipation/Contracts/PlayerActorPhysicalOwnership.cs:12 | P3M4B2B explicit physical ownership for prepared Logical Player Actors. |
| PlayerActorPreparationResult | class | Runtime/PlayerParticipation/Contracts/PlayerActorPreparationResult.cs:12 | P3J.4 Session Logical Player Actor prepare, release and replace result. |
| PlayerActorPreparationRuntimeHostSnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerActorPreparationRuntimeHostSnapshot.cs:12 | P3J.5 runtime-host Player Actor preparation diagnostics snapshot. |
| PlayerActorPreparationSnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerActorPreparationSnapshot.cs:13 | P3J.4 Session Logical Player Actor preparation snapshot. |
| PlayerActorPreparationState | enum | Runtime/PlayerParticipation/Contracts/PlayerActorPreparationState.cs:12 | P3J.4 Session Logical Player Actor preparation state vocabulary. |
| PlayerActorPreparationStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerActorPreparationStatus.cs:11 | P3J.4 Session Logical Player Actor preparation operation status. |
| PlayerActorPreparationSummary | struct | Runtime/PlayerParticipation/Contracts/PlayerActorPreparationSummary.cs:14 | P3J.4 immutable per-Slot Logical Player Actor preparation summary. |
| PlayerActorPreparationToken | struct | Runtime/PlayerParticipation/Contracts/PlayerActorPreparationToken.cs:17 | P3J.4 typed current Logical Player Actor preparation token. |
| PlayerActorReplacementIdentityPolicy | enum | Runtime/PlayerParticipation/Contracts/PlayerPreparedActorReplacementRequest.cs:11 | IF-ADR-050 M02 explicit logical Actor identity policy for a prepared physical replacement. |
| PlayerActorResolutionPolicy | enum | Runtime/PlayerParticipation/Contracts/PlayerActorResolutionPolicy.cs:13 | ADR-016 effective Player Session Actor resolution intent. |
| PlayerActorRuntimeHost | class | Runtime/PlayerParticipation/Authoring/PlayerActorRuntimeHost.cs:17 | ADR-038 Actor occurrence runtime host; optional visual content is subordinate. |
| PlayerActorSelectionDuplicatePolicy | enum | Runtime/PlayerParticipation/Contracts/PlayerActorSelectionDuplicatePolicy.cs:10 | IF-ADR-003 Session Actor-selection duplicate policy; GameApplicationAsset serialization remains Stable. |
| PlayerActorSelectionRequest | struct | Runtime/PlayerParticipation/Contracts/PlayerActorSelectionRequest.cs:12 | P3H Player Actor selection request. |
| PlayerActorSelectionResult | class | Runtime/PlayerParticipation/Contracts/PlayerActorSelectionResult.cs:12 | P3H Player Actor selection result. |
| PlayerActorSelectionStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerActorSelectionStatus.cs:6 | P3H typed Player Actor selection status. |
| PlayerCurrentActorEvidenceResult | class | Runtime/PlayerParticipation/Contracts/PlayerCurrentActorEvidenceResult.cs:9 | CPSA-3 immutable current Logical Player Actor evidence result. |
| PlayerCurrentActorEvidenceStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerCurrentActorEvidenceStatus.cs:8 | CPSA-3 current Logical Player Actor evidence status. |


### Player Gameplay Input Reader (9 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| IPlayerGameplayInputReader | interface | Runtime/PlayerParticipation/Contracts/IPlayerGameplayInputReader.cs:15 | IF-PLAYER-GAMEPLAY-INPUT-CONSUMER-01 generic Actor-local gameplay input read surface. |
| PlayerGameplayInputAvailability | enum | Runtime/PlayerParticipation/Contracts/PlayerGameplayInputAvailability.cs:8 | P3K.3 Gate-derived gameplay input availability. |
| PlayerGameplayInputBindingResult | class | Runtime/PlayerParticipation/Contracts/PlayerGameplayInputBindingResult.cs:12 | P3K.3 gameplay input binding operation result. |
| PlayerGameplayInputBindingSnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerGameplayInputBindingSnapshot.cs:14 | P3K.3 Session gameplay input binding snapshot. |
| PlayerGameplayInputBindingState | enum | Runtime/PlayerParticipation/Contracts/PlayerGameplayInputBindingState.cs:8 | P3K.3 typed gameplay input binding state. |
| PlayerGameplayInputBindingStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerGameplayInputBindingStatus.cs:8 | P3K.3 typed gameplay input binding operation status. |
| PlayerGameplayInputBindingSummary | struct | Runtime/PlayerParticipation/Contracts/PlayerGameplayInputBindingSummary.cs:16 | P3K.3 immutable per-Slot gameplay input binding summary. |
| PlayerGameplayInputBindingToken | struct | Runtime/PlayerParticipation/Contracts/PlayerGameplayInputBindingToken.cs:16 | P3K.3 current typed gameplay input binding token. |
| PlayerGameplayInputReader | class | Runtime/PlayerParticipation/Authoring/PlayerGameplayInputReader.cs:22 | IF-PLAYER-GAMEPLAY-INPUT-CONSUMER-01 Actor-local generic gameplay input binding. |


### Player Session access/configuration/observation (12 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| EffectivePlayerSessionConfiguration | class | Runtime/PlayerParticipation/Contracts/EffectivePlayerSessionConfiguration.cs:16 | ADR-016 resolved immutable Player Session initial configuration. |
| IPlayerSessionScopedAccess | interface | Runtime/PlayerParticipation/Contracts/IPlayerSessionScopedAccess.cs:14 | ACCESS-2 provider-neutral scoped Player Session access. |
| PlayerSessionChange | class | Runtime/PlayerParticipation/Contracts/PlayerSessionChange.cs:14 | IF-PLAYER-SURFACE-08 scoped Player Session change observation. |
| PlayerSessionChangeKind | enum | Runtime/PlayerParticipation/Contracts/PlayerSessionChangeKind.cs:12 | IF-PLAYER-SURFACE-08 scoped Player Session change kind. |
| PlayerSessionInitializationFailure | enum | Runtime/PlayerParticipation/Contracts/PlayerSessionInitializationFailure.cs:12 | ADR-016 Player Session initialization configuration failure vocabulary. |
| PlayerSessionInitializationResult | class | Runtime/PlayerParticipation/Contracts/PlayerSessionInitializationResult.cs:14 | ADR-016 Player Session initialization configuration result. |
| PlayerSessionObserver | class | Runtime/PlayerParticipation/Authoring/PlayerSessionObserver.cs:33 | IF-PLAYER-SURFACE-06 read-only scoped Player Session observer. |
| PlayerSessionProfile | class | Runtime/PlayerParticipation/Authoring/PlayerSessionProfile.cs:21 | ADR-016 reusable authored Player Session initial configuration. |
| PlayerSessionScopedAccessSnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerSessionScopedAccessSnapshot.cs:9 | ACCESS-2 immutable scoped Player Session access diagnostic. |
| PlayerSessionScopedAccessState | enum | Runtime/PlayerParticipation/Authoring/PlayerSessionScopedAccessConsumer.cs:279 | IF-PLAYER-SURFACE-06 direct scoped consumer access lifetime status. |
| PlayerSessionScopedObservationSnapshot | class | Runtime/PlayerParticipation/Contracts/PlayerSessionScopedObservationSnapshot.cs:73 | ACCESS-2 scoped provider-neutral Player Session observation. |
| PlayerSessionScopedSlotObservation | struct | Runtime/PlayerParticipation/Contracts/PlayerSessionScopedObservationSnapshot.cs:12 | ACCESS-2 typed per-Slot provider-neutral Player Session observation. |


### Player Session commands (7 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| PlayerSessionClearActorSelectionCommandTrigger | class | Runtime/PlayerParticipation/Authoring/PlayerSessionClearActorSelectionCommandTrigger.cs:11 | IF-PLAYER-SURFACE-07 explicit Player Session Actor-selection clear command. |
| PlayerSessionCloseJoiningCommandTrigger | class | Runtime/PlayerParticipation/Authoring/PlayerSessionCloseJoiningCommandTrigger.cs:10 | IF-PLAYER-SURFACE-07 explicit Player Session Close Joining command. |
| PlayerSessionDefaultActorSelectionCommandTrigger | class | Runtime/PlayerParticipation/Authoring/PlayerSessionDefaultActorSelectionCommandTrigger.cs:11 | IF-PLAYER-SURFACE-07 explicit Player Session default Actor selection command. |
| PlayerSessionLeaveCommandTrigger | class | Runtime/PlayerParticipation/Authoring/PlayerSessionLeaveCommandTrigger.cs:11 | IF-PLAYER-SURFACE-07 explicit Player Session Leave command. |
| PlayerSessionOpenJoiningCommandTrigger | class | Runtime/PlayerParticipation/Authoring/PlayerSessionOpenJoiningCommandTrigger.cs:10 | IF-PLAYER-SURFACE-07 explicit Player Session Open Joining command. |
| PlayerSessionReplaceActorSelectionCommandTrigger | class | Runtime/PlayerParticipation/Authoring/PlayerSessionReplaceActorSelectionCommandTrigger.cs:12 | IF-PLAYER-SURFACE-07 explicit Player Session Actor-selection replacement command. |
| PlayerSessionSelectActorCommandTrigger | class | Runtime/PlayerParticipation/Authoring/PlayerSessionSelectActorCommandTrigger.cs:12 | IF-PLAYER-SURFACE-07 explicit Player Session Actor selection command. |


### Player Session configuration resolution (1 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| PlayerSessionConfigurationResolver | class | Runtime/PlayerParticipation/Contracts/PlayerSessionConfigurationResolver.cs:16 | ADR-016 pure Player Session initial configuration resolver. |


### Player Slot assignment and reservation (10 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| CurrentPlayerSlotActorSnapshot | struct | Runtime/PlayerParticipation/Contracts/CurrentPlayerSlotActorSnapshot.cs:13 | CPSA-3 aggregate current Player Slot, Host and Actor read model. |
| EffectivePlayerSlotProvisioning | struct | Runtime/PlayerParticipation/Contracts/EffectivePlayerSlotProvisioning.cs:16 | ADR-016 effective per-Slot Player provisioning contract. |
| PlayerSlotAllocationState | enum | Runtime/PlayerParticipation/Contracts/PlayerSlotAllocationState.cs:10 | P3F Session Player Slot allocation state. |
| PlayerSlotAssignmentResult | class | Runtime/PlayerParticipation/Contracts/PlayerSlotAssignmentResult.cs:12 | CPSA-1 current Player Slot assignment operation result. |
| PlayerSlotAssignmentSnapshot | struct | Runtime/PlayerParticipation/Contracts/PlayerSlotAssignmentSnapshot.cs:13 | CPSA-1 canonical current Player Slot assignment snapshot. |
| PlayerSlotAssignmentState | enum | Runtime/PlayerParticipation/Contracts/PlayerSlotAssignmentState.cs:8 | CPSA-1 canonical current Player Slot assignment state. |
| PlayerSlotAssignmentStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerSlotAssignmentStatus.cs:8 | CPSA-1 typed current Player Slot assignment operation status. |
| PlayerSlotAssignmentToken | struct | Runtime/PlayerParticipation/Contracts/PlayerSlotAssignmentToken.cs:14 | CPSA-1 current Player Slot assignment token. |
| PlayerSlotReservationToken | struct | Runtime/PlayerParticipation/Contracts/PlayerSlotReservationToken.cs:12 | P3F atomic Player Slot reservation token. |
| PlayerSlotRuntimeSnapshot | struct | Runtime/PlayerParticipation/Contracts/PlayerSlotRuntimeSnapshot.cs:12 | P3F/P3H Player Slot runtime snapshot with Actor selection evidence. |


### Prepared Player Actor replacement (3 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| PlayerPreparedActorReplacementRequest | struct | Runtime/PlayerParticipation/Contracts/PlayerPreparedActorReplacementRequest.cs:18 | ADR-024 public prepared Actor replacement request. |
| PlayerPreparedActorReplacementResult | class | Runtime/PlayerParticipation/Contracts/PlayerPreparedActorReplacementResult.cs:7 | ADR-024 typed public prepared Actor replacement result. |
| PlayerPreparedActorReplacementStatus | enum | Runtime/PlayerParticipation/Contracts/PlayerPreparedActorReplacementStatus.cs:6 | ADR-024 typed public prepared Actor replacement status. |


### Scene-provided Player admission (11 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| SceneLocalPlayerAdmissionActivityLifecycleResult | class | Runtime/PlayerParticipation/Contracts/SceneLocalPlayerAdmissionActivityLifecycleResult.cs:10 | P3M4B2A immutable Scene Local Player Activity lifecycle result. |
| SceneLocalPlayerAdmissionActivityLifecycleStatus | enum | Runtime/PlayerParticipation/Contracts/SceneLocalPlayerAdmissionActivityLifecycleStatus.cs:8 | P3M4B2A/P3M4B2B Scene Local Player Activity lifecycle status vocabulary. |
| SceneLocalPlayerAdmissionDiagnosticsSnapshot | struct | Runtime/PlayerParticipation/Contracts/SceneLocalPlayerAdmissionDiagnosticsSnapshot.cs:10 | PLAYER-DIAG-1 persistent Scene-Provided Player admission diagnostics. |
| SceneLocalPlayerAdmissionRuntimeResult | class | Runtime/PlayerParticipation/Contracts/SceneLocalPlayerAdmissionRuntimeResult.cs:12 | P3M4B1 Scene Local Player admission transaction result and diagnostics. |
| SceneLocalPlayerAdmissionRuntimeStatus | enum | Runtime/PlayerParticipation/Contracts/SceneLocalPlayerAdmissionRuntimeStatus.cs:12 | P3M4B1 Scene Local Player host and Slot admission transaction status. |
| SceneLocalPlayerAdmissionTiming | enum | Runtime/PlayerParticipation/Contracts/SceneLocalPlayerAdmissionTiming.cs:11 | P3M4 scene local Player admission timing intent. |
| SceneLocalPlayerAdmissionToken | struct | Runtime/PlayerParticipation/Contracts/SceneLocalPlayerAdmissionToken.cs:16 | P3M4B1 typed Scene Local Player admission correlation and foreign/stale rejection evidence. |
| ScenePlayerActorAdoptionResult | class | Runtime/PlayerParticipation/Contracts/ScenePlayerActorAdoptionResult.cs:15 | P3M4B2B Scene Logical Player Actor adoption result. |
| ScenePlayerActorAdoptionStatus | enum | Runtime/PlayerParticipation/Contracts/ScenePlayerActorAdoptionStatus.cs:8 | P3M4B2B typed Scene Logical Player Actor adoption status. |
| ScenePlayerActorAdoptionToken | struct | Runtime/PlayerParticipation/Contracts/ScenePlayerActorAdoptionToken.cs:16 | P3M4B2B foreign/stale-safe Scene Logical Player Actor adoption token. |
| SceneProvidedLocalPlayerAuthoringStatus | enum | Runtime/PlayerParticipation/Contracts/SceneProvidedLocalPlayerAuthoringStatus.cs:11 | Scene-Provided Local Player authoring composition status. |


### Progression Save backend/profile composition (9 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| IProgressionSaveCatalog | interface | Runtime/ProgressionSave/IProgressionSaveCatalog.cs:16 | ADR018-A optional Progression Save catalog capability; separate from the core backend contract. |
| JsonProgressionSaveStore | class | Runtime/ProgressionSave/JsonProgressionSaveStore.cs:25 | ADR018-B CERTIFIED built-in minimum JSON backend; concrete construction/catalog API remains Experimental pending ADR018-C product composition. |
| ProgressionSaveApplicationComposition | class | Runtime/ProgressionSave/Authoring/ProgressionSaveApplicationComposition.cs:17 | ADR018-C canonical authored Progression Save application composition. |
| ProgressionSaveApplicationCompositionResult | class | Runtime/ProgressionSave/Authoring/ProgressionSaveApplicationCompositionResult.cs:13 | ADR018-C typed Progression Save application composition result. |
| ProgressionSaveApplicationCompositionStatus | enum | Runtime/ProgressionSave/Authoring/ProgressionSaveApplicationCompositionStatus.cs:8 | ADR018-C Progression Save application composition status. |
| ProgressionSaveBackendSelection | enum | Runtime/ProgressionSave/Authoring/ProgressionSaveBackendSelection.cs:13 | ADR018-C authored Progression Save backend selection. |
| ProgressionSaveProfile | class | Runtime/ProgressionSave/Authoring/ProgressionSaveProfile.cs:21 | ADR018-C Progression Save backend authoring profile. |
| ProgressionSaveStoreCreationContext | struct | Runtime/ProgressionSave/Authoring/ProgressionSaveStoreCreationContext.cs:14 | ADR018-C explicit Progression Save store materialization context. |
| ProgressionSaveStoreProviderAsset | class | Runtime/ProgressionSave/Authoring/ProgressionSaveStoreProviderAsset.cs:17 | ADR018-C typed custom Progression Save backend provider asset boundary. |


### Progression Save explicit runtime requests (9 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ProgressionSaveMoment | struct | Runtime/ProgressionSave/ProgressionSaveMoment.cs:12 | F21G Progression Save autosave/manual moment contract; passive only. |
| ProgressionSaveMomentId | struct | Runtime/ProgressionSave/ProgressionSaveMomentId.cs:12 | F21G Progression Save moment identity primitive; no autosave scheduler. |
| ProgressionSaveMomentKind | enum | Runtime/ProgressionSave/ProgressionSaveMomentKind.cs:10 | F21G Progression Save moment contract; no automatic autosave execution. |
| ProgressionSaveRequest | struct | Runtime/ProgressionSave/ProgressionSaveRequest.cs:12 | F21G Progression Save runtime request primitive; no lifecycle autosave hook. |
| ProgressionSaveRequestId | struct | Runtime/ProgressionSave/ProgressionSaveRequestId.cs:12 | F21G Progression Save request identity primitive; runtime request path only. |
| ProgressionSaveRequestKind | enum | Runtime/ProgressionSave/ProgressionSaveRequestKind.cs:9 | F21G Progression Save runtime request kind primitive. |
| ProgressionSaveRequestResult | struct | Runtime/ProgressionSave/ProgressionSaveRequestResult.cs:12 | F21G Progression Save runtime request result primitive. |
| ProgressionSaveRequestStatus | enum | Runtime/ProgressionSave/ProgressionSaveRequestStatus.cs:9 | F21G Progression Save runtime request result status primitive. |
| ProgressionSaveRuntime | class | Runtime/ProgressionSave/ProgressionSaveRuntime.cs:12 | F21G Progression Save explicit runtime request path; store-backed and lifecycle-neutral. |


### Progression Save manifest data (3 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ProgressionSaveManifest | struct | Runtime/ProgressionSave/ProgressionSaveManifest.cs:13 | F21E Progression Save manifest primitive; metadata only. |
| ProgressionSaveManifestEntry | struct | Runtime/ProgressionSave/ProgressionSaveManifestEntry.cs:12 | F21E Progression Save manifest entry primitive; metadata only. |
| ProgressionSaveManifestReadResult | struct | Runtime/ProgressionSave/ProgressionSaveManifestReadResult.cs:11 | F21E Progression Save manifest read result primitive. |


### Progression Save JSON, Profile, runtime requests and manifest (21 Experimental types)

The portfolio separates these Experimental contracts from the already Stable IProgressionSaveStore and its twelve Stable associated value types. ADR018-A certified backend-independent Save/Load/Delete semantics and the optional catalog boundary. ADR018-B certified the built-in JSON implementation and its recovery behavior; the concrete JSON API intentionally remained Experimental. ADR018-C certified authored backend selection and application-scoped composition (12/12), while explicitly leaving the game-facing access/binding shape to ADR018-D/FIRSTGAME.

The Framework tracker records a Project Owner-reported Progression Save suite result of 10/10 within the 2026-10-14 QAFramework report. That report has no raw NUnit XML or embedded execution SHA. The same tracker says QAFramework has no active Save consumer, so the package contract result does not close consumer integration. The current checkout was not rerun for this reconciliation.

**Disposition:** retain all three families as Experimental through 1.x and provisionally into 2.0. No API maturity metadata changed. The real-consumer gate must establish how a game obtains the application-scoped runtime, uses a selected built-in or custom backend through Save/Load/Delete, and migrates Profile/configuration serialization. The Project Owner must accept the boundary before any Stable promotion or 2.0 redesign/removal. Do not infer autosave scheduling, Snapshot orchestration, or gameplay lifecycle ownership from the passive request/moment types.
### Reset capability contracts and built-ins (12 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| IResetParticipant | interface | Runtime/Reset/IResetParticipant.cs:10 | preview.12A synchronous Reset participant contract. |
| IUnityResettable | interface | Runtime/Reset/Unity/IUnityResettable.cs:7 | IF-ADR-035 custom Resettable capability. |
| IUnityResettableMetadata | interface | Runtime/Reset/Unity/IUnityResettableMetadata.cs:7 | IF-ADR-035 optional metadata for custom Resettable capabilities. |
| ResetParticipantDescriptor | struct | Runtime/Reset/ResetParticipantDescriptor.cs:11 | preview.12A Reset participant descriptor without ObjectEntry target dependency. |
| ResetParticipantId | struct | Runtime/Reset/ResetParticipantId.cs:12 | preview.12A Reset participant identity. |
| ResetParticipantRequiredness | enum | Runtime/Reset/ResetParticipantRequiredness.cs:10 | preview.12A Reset participant requiredness. |
| ResetParticipantResult | struct | Runtime/Reset/ResetParticipantResult.cs:11 | preview.12A Reset participant result primitive. |
| ResetParticipantResultStatus | enum | Runtime/Reset/ResetParticipantResultStatus.cs:9 | preview.12A Reset participant result status primitive. |
| Resettable | class | Runtime/Reset/Unity/Resettable.cs:21 | IF-ADR-035 RESET-035-B Resettable registered by owner-aware Route/Activity transactions. |
| UnityGameObjectActiveResetParticipant | class | Runtime/Reset/Unity/UnityGameObjectActiveResetParticipant.cs:14 | preview.12B Unity GameObject active reset participant using ResetSubject, not ObjectEntryDeclaration. |
| UnityResetParticipantBehaviour | class | Runtime/Reset/Unity/UnityResetParticipantBehaviour.cs:9 | IF-ADR-035 Resettable capability authoring behavior. |
| UnityTransformResetParticipant | class | Runtime/Reset/Unity/UnityTransformResetParticipant.cs:14 | preview.12B Unity Transform reset participant using ResetSubject, not ObjectEntryDeclaration. |


### Reset registry and execution (23 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ResetContext | struct | Runtime/Reset/ResetContext.cs:12 | preview.12A Reset context primitive for synchronous participants. |
| ResetExecutionRequest | struct | Runtime/Reset/ResetExecutionRequest.cs:14 | preview.12C ResetExecutor explicit subject request. |
| ResetExecutionResult | struct | Runtime/Reset/ResetExecutionResult.cs:13 | preview.12C ResetExecutor aggregate result. |
| ResetExecutionStatus | enum | Runtime/Reset/ResetExecutionStatus.cs:9 | preview.12C ResetExecutor aggregate status. |
| ResetExecutor | class | Runtime/Reset/ResetExecutor.cs:13 | preview.12C ResetExecutor over ResetRegistry. |
| ResetIssue | struct | Runtime/Reset/ResetIssue.cs:11 | preview.12A Reset structured issue. |
| ResetIssueKind | enum | Runtime/Reset/ResetIssueKind.cs:9 | preview.12A Reset issue kinds. |
| ResetIssueSeverity | enum | Runtime/Reset/ResetIssueSeverity.cs:9 | preview.12A Reset issue severity. |
| ResetRegistrationHandle | struct | Runtime/Reset/ResetRegistrationHandle.cs:10 | preview.12A Reset registration handle. |
| ResetRegistrationKind | enum | Runtime/Reset/ResetRegistrationKind.cs:9 | preview.12A Reset registration handle kind. |
| ResetRegistry | class | Runtime/Reset/ResetRegistry.cs:16 | preview.12A Reset subject registry independent from ObjectEntry. |
| ResetRegistryCleanupResult | struct | Runtime/Reset/ResetRegistryCleanupResult.cs:12 | preview.12A Reset registry stale cleanup result. |
| ResetRegistryOperationResult | struct | Runtime/Reset/ResetRegistryOperationResult.cs:13 | preview.12A Reset registry mutation result primitive. |
| ResetRegistryOperationStatus | enum | Runtime/Reset/ResetRegistryOperationStatus.cs:9 | preview.12A Reset registry operation status. |
| ResetSelectionMode | enum | Runtime/Reset/ResetSelectionMode.cs:9 | preview.12D Reset subject selection modes independent from ObjectEntry. |
| ResetSelectionResolution | struct | Runtime/Reset/ResetSelectionResolution.cs:13 | preview.12D reset selection resolution result. |
| ResetSelectionResolutionStatus | enum | Runtime/Reset/ResetSelectionResolutionStatus.cs:9 | preview.12D Reset selection resolution status. |
| ResetSubject | struct | Runtime/Reset/ResetSubject.cs:13 | preview.12A ResetSubject descriptor independent from ObjectEntry. |
| ResetSubjectId | struct | Runtime/Reset/ResetSubjectId.cs:12 | preview.12A Reset Subject identity; independent from ObjectEntry. |
| ResetSubjectOrigin | enum | Runtime/Reset/ResetSubjectOrigin.cs:9 | preview.12A Reset subject origin. |
| ResetSubjectResult | struct | Runtime/Reset/ResetSubjectResult.cs:13 | preview.12C Reset subject execution result. |
| ResetSubjectResultStatus | enum | Runtime/Reset/ResetSubjectResultStatus.cs:9 | preview.12C Reset subject result status. |
| ResetSubjectScope | enum | Runtime/Reset/ResetSubjectScope.cs:9 | preview.12A Reset subject selection scope. |


### Reset semantic targeting and authoring (9 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ResetComposition | class | Runtime/Reset/Unity/ResetComposition.cs:15 | IF-ADR-035 RESET-035-D ResetComposition authoring boundary. |
| ResetCompositionMemberMode | enum | Runtime/Reset/ResetCompositionMemberMode.cs:7 | IF-ADR-035 RESET-035-D member collection modes. |
| ResetCompositionTarget | struct | Runtime/Reset/ResetCompositionTarget.cs:12 | IF-ADR-035 Composition target with direct or stable addressing. |
| ResetMembership | enum | Runtime/Reset/ResetMembership.cs:7 | IF-ADR-035 RESET-035-C Resettable membership policy. |
| ResetObjectTarget | struct | Runtime/Reset/ResetObjectTarget.cs:12 | IF-ADR-035 Object target with direct or stable addressing. |
| ResetReferenceMode | enum | Runtime/Reset/ResetReferenceMode.cs:7 | IF-ADR-035 separates target kind from addressing mode. |
| ResetRequestTrigger | class | Runtime/Reset/Unity/ResetRequestTrigger.cs:12 | IF-ADR-035 RESET-035-E semantic Reset request surface. |
| ResetTarget | struct | Runtime/Reset/ResetTarget.cs:10 | IF-ADR-035 semantic Reset target and typed addressing payload. |
| ResetTargetKind | enum | Runtime/Reset/ResetTargetKind.cs:7 | IF-ADR-035 RESET-035-E/F semantic target kinds. |


### Route content UnityEvent bridge (1 type)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| RouteContentLifecycleEvents | class | Runtime/RouteLifecycle/RouteContentLifecycleEvents.cs:14 | Route local content callbacks are active in the F3 Route baseline and may still change before stabilization. |


### Runtime Content identity, ownership and lifecycle (12 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| RuntimeContentHandle | class | Runtime/RuntimeContent/RuntimeContentHandle.cs:12 | F8C passive RuntimeContentHandle with release state; no materialization or release execution. |
| RuntimeContentHandleTransitionResult | struct | Runtime/RuntimeContent/RuntimeContentHandleTransitionResult.cs:12 | F8C runtime content handle transition result; no release execution. |
| RuntimeContentHandleTransitionStatus | enum | Runtime/RuntimeContent/RuntimeContentHandleTransitionStatus.cs:10 | F8C runtime content handle transition status; passive diagnostics only. |
| RuntimeContentId | struct | Runtime/RuntimeContent/RuntimeContentId.cs:12 | F8B typed runtime content id primitive. |
| RuntimeContentIdentity | struct | Runtime/RuntimeContent/RuntimeContentIdentity.cs:11 | F8B runtime content identity primitive; no handle or materializer behavior yet. |
| RuntimeContentOwner | struct | Runtime/RuntimeContent/RuntimeContentOwner.cs:19 | F8B runtime content owner primitive; no registry lookup behavior. |
| RuntimeContentScope | enum | Runtime/RuntimeContent/RuntimeContentScope.cs:10 | F8B runtime ownership primitive; no root registry or materialization behavior yet. |
| RuntimeContentState | enum | Runtime/RuntimeContent/RuntimeContentState.cs:10 | F8B runtime content state primitive; passive vocabulary only. |
| RuntimeDefinitionToken | struct | Runtime/RuntimeContent/RuntimeDefinitionToken.cs:18 | IF-ID-05 process-local definition token for operational ownership. |
| RuntimeScopeCancellationToken | struct | Runtime/RuntimeContent/RuntimeScopeCancellationToken.cs:12 | F8H scoped runtime cancellation token for stale-transition validation; no callbacks, threads or async scheduling. |
| RuntimeScopeContext | struct | Runtime/RuntimeContent/RuntimeScopeContext.cs:12 | F8E explicit runtime scope context; passive owner context only, no root creation or materialization behavior. |
| RuntimeScopeTransitionState | enum | Runtime/RuntimeContent/RuntimeScopeTransitionState.cs:10 | F8H runtime scope transition state for scoped materialization guardrails; no async execution or release behavior. |


### Runtime Content materialization/release adapters (14 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| IRuntimeMaterializationAdapter | interface | Runtime/RuntimeContent/IRuntimeMaterializationAdapter.cs:10 | F8I materialization adapter boundary; no prefab, scene, Addressables, pooling or UnityEngine implementation in RuntimeContent core. |
| IRuntimeReleaseAdapter | interface | Runtime/RuntimeContent/IRuntimeReleaseAdapter.cs:10 | F8J release adapter boundary; no prefab, scene, Addressables, pooling or UnityEngine implementation in RuntimeContent core. |
| RuntimeMaterializationRequest | struct | Runtime/RuntimeContent/RuntimeMaterializationRequest.cs:12 | F8H explicit runtime materialization request with scoped cancellation token; no materializer implementation or UnityEngine reference. |
| RuntimeMaterializationResource | struct | Runtime/RuntimeContent/RuntimeMaterializationResource.cs:12 | F8G resource descriptor for RuntimeMaterializationRequest; no asset loading or UnityEngine reference. |
| RuntimeMaterializationResult | struct | Runtime/RuntimeContent/RuntimeMaterializationResult.cs:12 | F8G runtime materialization result contract; no release execution. |
| RuntimeMaterializationStatus | enum | Runtime/RuntimeContent/RuntimeMaterializationStatus.cs:10 | F8H runtime materialization result status; adds scoped transition/cancellation rejection statuses, no materializer implementation. |
| RuntimeReleasePolicy | enum | Runtime/RuntimeContent/RuntimeReleasePolicy.cs:10 | F8J logical runtime release policy; no physical cleanup implementation in RuntimeContent core. |
| RuntimeReleaseRequest | struct | Runtime/RuntimeContent/RuntimeReleaseRequest.cs:12 | F8J explicit runtime release request; no physical cleanup implementation. |
| RuntimeReleaseResult | struct | Runtime/RuntimeContent/RuntimeReleaseResult.cs:12 | F8J runtime release result; logical handle state and registry cleanup only. |
| RuntimeReleaseStatus | enum | Runtime/RuntimeContent/RuntimeReleaseStatus.cs:10 | F8J runtime release status vocabulary; logical handle/registry release only. |
| UnityObjectRuntimeReleaseAdapter | class | Runtime/RuntimeContent/UnityObjectRuntimeReleaseAdapter.cs:14 | F8R-E first explicit Unity physical release adapter proof; no pooling, Addressables or scene unload. |
| UnityPrefabRuntimeMaterializationAdapter | class | Runtime/RuntimeContent/UnityPrefabRuntimeMaterializationAdapter.cs:14 | F8R-E first explicit Unity prefab materialization adapter proof; no Addressables, pooling or actor spawn. |
| UnityRuntimeMaterializedObjectEvidence | class | Runtime/RuntimeContent/UnityRuntimeMaterializedObjectEvidence.cs:13 | F8R-E Unity adapter-side physical object evidence; GameObject references remain outside pure RuntimeContent core contracts. |
| UnityRuntimeMaterializedObjectRegistry | class | Runtime/RuntimeContent/UnityRuntimeMaterializedObjectRegistry.cs:14 | F8R-E local Unity materialized object registry for adapter proof; no singleton, pooling or Addressables. |


### Stable Object Entry reference (2 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| StableObjectOwnerSelectorKind | enum | Runtime/RuntimeContent/StableObjectReference.cs:12 | IF-ADR-014 owner-selector vocabulary within the Experimental StableObjectReference contract. |
| StableObjectReference | struct | Runtime/RuntimeContent/StableObjectReference.cs:17 | IF-ADR-014 stable Object Entry identity reference. |


### Framework Scene lifecycle observer (1 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| SceneLifecycleEvents | class | Runtime/SceneLifecycle/SceneLifecycleEvents.cs:16 | Scene lifecycle callbacks are an authoring bridge over the internal SceneLifecycleRuntime. |


### Transition orchestrator adapter (2 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| ITransitionOrchestrator | interface | Runtime/Transition/ITransitionOrchestrator.cs:11 | F24B Transition orchestration contract. |
| NoOpTransitionOrchestrator | class | Runtime/Transition/NoOpTransitionOrchestrator.cs:13 | F24B no-op Transition orchestrator; no visual, no waiting, no lifecycle ownership. |


### Transition request/result model (10 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| TransitionKind | enum | Runtime/Transition/TransitionKind.cs:10 | F18B Transition kind primitive; orchestration category only. |
| TransitionOperationId | struct | Runtime/Transition/TransitionOperationId.cs:12 | F18B Transition operation identity primitive; passive operation identity only. |
| TransitionPhase | enum | Runtime/Transition/TransitionPhase.cs:10 | F18B Transition phase primitive; orchestration diagnostics only. |
| TransitionPlan | struct | Runtime/Transition/TransitionPlan.cs:15 | F18B passive Transition plan primitive; no runtime execution or visual effects. |
| TransitionRequest | struct | Runtime/Transition/TransitionRequest.cs:13 | F24B Transition contract request; no visual or lifecycle ownership. |
| TransitionResult | struct | Runtime/Transition/TransitionResult.cs:15 | F18B passive Transition result primitive; diagnostics only. |
| TransitionScope | enum | Runtime/Transition/TransitionScope.cs:10 | F24B Transition request scope; no visual or lifecycle ownership. |
| TransitionSnapshot | struct | Runtime/Transition/TransitionSnapshot.cs:14 | F18B passive Transition snapshot primitive; diagnostics only. |
| TransitionStatus | enum | Runtime/Transition/TransitionStatus.cs:10 | F18B Transition status primitive; passive result status only. |
| TransitionStep | struct | Runtime/Transition/TransitionStep.cs:12 | F18B Transition step primitive; passive phase/status diagnostics. |


### Transition to Gate policy (2 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| TransitionGateBlockerPolicy | class | Runtime/Transition/TransitionGateBlockerPolicy.cs:14 | F18D passive Transition-to-Gate blocker policy; no runtime registry or flow mutation. |
| TransitionGateMode | enum | Runtime/Transition/TransitionGateMode.cs:9 | F37 Transition Gate policy; no Pause or TimeScale ownership. |


### Transition effect adapter execution (3 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| IAsyncTransitionEffectAdapter | interface | Runtime/TransitionEffects/ITransitionEffectAdapter.cs:32 | F24D3 async Transition Effect adapter boundary for visible fade-in/fade-out phases. |
| ITransitionEffectAdapter | interface | Runtime/TransitionEffects/ITransitionEffectAdapter.cs:12 | F19D Transition Effect adapter contract; no discovery registry or lifecycle ownership. |
| UnityFadeCurtainEffectAdapter | class | Runtime/TransitionEffects/UnityFadeCurtainEffectAdapter.cs:18 | F24D3 Unity fade/curtain adapter with explicit visual settle phases. |


### Transition effect plan and policy (12 types)

| Type | Kind | Source:line | FrameworkApiStatus note |
|---|---|---|---|
| TransitionEffectAuthoringPolicy | class | Runtime/TransitionEffects/TransitionEffectAuthoringPolicy.cs:12 | F19E required/optional Transition Effect policy; no discovery registry or fallback. |
| TransitionEffectId | struct | Runtime/TransitionEffects/TransitionEffectId.cs:12 | F19B Transition Effect identity primitive; passive effect identity only. |
| TransitionEffectKind | enum | Runtime/TransitionEffects/TransitionEffectKind.cs:10 | F19B Transition Effect kind primitive; no concrete visual implementation. |
| TransitionEffectPlan | struct | Runtime/TransitionEffects/TransitionEffectPlan.cs:15 | F19B passive Transition Effect plan; no adapter execution or authoring policy. |
| TransitionEffectPolicyEvaluation | struct | Runtime/TransitionEffects/TransitionEffectPolicyEvaluation.cs:14 | F19E Transition Effect policy evaluation; no adapter registry or runtime execution. |
| TransitionEffectPolicyIssue | struct | Runtime/TransitionEffects/TransitionEffectPolicyIssue.cs:12 | F19E Transition Effect policy issue; passive diagnostics only. |
| TransitionEffectPolicyIssueSeverity | enum | Runtime/TransitionEffects/TransitionEffectPolicyIssueSeverity.cs:10 | F19E Transition Effect policy issue severity; diagnostics and authoring guardrails only. |
| TransitionEffectRequest | struct | Runtime/TransitionEffects/TransitionEffectRequest.cs:13 | F19B passive Transition Effect request; no adapter execution. |
| TransitionEffectRequiredness | enum | Runtime/TransitionEffects/TransitionEffectRequiredness.cs:10 | F19B Transition Effect requiredness primitive; no authoring policy or fallback runtime. |
| TransitionEffectResult | struct | Runtime/TransitionEffects/TransitionEffectResult.cs:15 | F19B passive Transition Effect result; diagnostics only. |
| TransitionEffectSnapshot | struct | Runtime/TransitionEffects/TransitionEffectSnapshot.cs:15 | F19B passive Transition Effect snapshot; diagnostics only. |
| TransitionEffectStatus | enum | Runtime/TransitionEffects/TransitionEffectStatus.cs:10 | F19B Transition Effect status primitive; passive diagnostics only. |

