# Changelog

All notable package changes are documented in this file.

## [1.3.0] - 2026-12-08

- Gives RouteContentContribution the Framework-owned Inspector title Immersive Framework Route Lifecycle Binding through its Add Component menu leaf; its Stable C# type, serialized fields and existing component references are preserved. See the Unity component catalog.
- Requires Foundation 0.3.1 for the design-facing Unity timer host title.
- Updates the Composition kernel dependency from preview.3 to Stable 0.1.0; Framework-owned Actor and Object Entry composition APIs remain Experimental.
- Keeps Object Entry composition close retryable after protected-root detach failures and preserves prerequisites while dependent cleanup is pending.
- Aligns Route Content Contribution authoring validation with the active Route composition: the Primary Scene and execution-ready Additional Scenes are accepted, while unrelated loaded scenes remain outside Route discovery.
- Removes the unreferenced Internal type ProgressionSaveManifestWriteResult.
- Removes the unreferenced Internal Activity Content lifecycle bridge and participant merge helper; transactional content and event publication remain.
- Removes the unreferenced Internal Local Contribution discovery and validation pipeline. Route and Activity contribution components and public local identity values remain available.
- Removes unreferenced Experimental passive Transition plan, observation policy and effect snapshot types.
- Removes two unreferenced Internal helpers for flow diagnostics and scope-tail operations.
- Removes the unreferenced Experimental local Player provisioning access snapshot.
- Removes unused Experimental generic RuntimeContent Unity adapter proofs and their adapter interfaces; logical request/result/handle contracts remain.
- Removes two unreferenced private scene-component count validation wrappers.
- Promotes Route and Activity local content lifecycle contracts and shared local ID, scope and requiredness values to Stable under IF-ADR-009 Amendment 001 and IF-ADR-041 Amendment 002. The UnityEvent lifecycle bridges and broader LocalContentIdentity remain Experimental.
- Promotes ActivityVisibilityRule, ActivityVisibilityEvaluation, ActivityVisibilityMatchMode and ActivityVisibilityNoActivePolicy to Stable under IF-ADR-009 Amendment 002. Serialized field names and enum values remain unchanged; Activities returns a read-only view.
- Promotes standalone LoadingProgress to Stable under IF-ADR-006 Amendment 001; this does not stabilize Loading surface policies, adapters or readiness progress behavior.
- Promotes optional Audio BGM authoring, Director, policies and logical result contracts to Stable under IF-ADR-013 Amendment 001. Framework.Audio uses provider version define 0.2.4; physical playback and fade/crossfade timing remain provider-owned.
- Promotes RouteActivityTransitionObserverBinding, RouteActivityTransitionContext and IRouteActivityTransitionObserver to Stable under IF-ADR-041; registration is limited to the active Route composition.
- Promotes the minimum Scene-Provided local Player flow: automatic adoption on Activity entry, physical retention across an Activity switch in the same Route, and release after controlled Session stop.
- Promotes direct Object Reset of one registered Route subject with an explicit active-state baseline.
- Promotes sequential local JSON slot write, reopen, read and delete through the Progression Save store port.
- Promotes the bounded single local Player camera sequence: initial fallback, exact Output binding after Join, and fallback after Leave.
- Promotes the bounded read-only Object Entry occurrence query under committed Route or Activity owners.
- Promotes the bounded Route-scoped Actor occurrence query for the minimum composed local Player, including Slot and exact-instance selection, replacement and controlled owner release.
- Promotes CameraOutputDefinition authored identity to Stable, including persistence, the CameraOutputId projection and duplicate rejection within a Camera Session.
- Promotes the bounded single local Manager-Provisioned Player flow with one authored visual Base part and successful controlled Session stop.
- Promotes ApplicationFrameRatePolicy and ApplicationFrameRateMode to Stable for the 1.3.0 release under IF-ADR-017 Amendment 001. ApplicationFrameRateApplicationResult and ApplicationFrameRateApplicationStatus remain Experimental.
- Keeps PlayerGameplayInputReader Experimental; it reads from the exact current PlayerInput and Activity gameplay binding but does not author action bindings or control Action Map posture.

## [1.2.3] — Published Stable on GitHub Releases and OpenUPM
- Exposes one Editor operation for Inspector and CLI authoring to apply the
  PlayerInputManager limit derived from its Player Session Profile.
- Reports a missing materialized Camera Session fallback during boot preflight
  and in the Project Settings boot status, before runtime startup.
- Reconciles consumer documentation with the `1.2.x` release and maturity
  boundaries, including the shared Input Actions asset/Gate split, Experimental
  gameplay input, Actor composition/occurrence surfaces, and version-specific
  boot diagnostics.
- A disposable Unity `6000.6.10f1` project verified the `1.2.3` release's
  repeated limit application and the camera preflight with and without a
  materialized fallback. Full Play Mode boot and Player admission remain
  unverified for this release.

## [1.2.2] — Published on OpenUPM

- Declares Unity UI (`com.unity.ugui` `2.6.0`) as a package dependency, carrying
  forward the fix already present in the 1.2.1 source. The published 1.2.0
  package omitted this dependency, which caused compilation failures in clean
  projects when the loading surface referenced `UnityEngine.UI`.
- Retains the 1.2.1 source baseline of Unity `6000.6.10f1` or newer.
- A disposable Unity `6000.6.10f1` project imported the OpenUPM package and
  committed its Startup Route in Play Mode with a materialized fallback and
  Player Session disabled.

## [1.2.0] - 2026-11-15 — Stable package release

This is a Stable package release under the per-contract policy in IF-ADR-047
and IF-GOV-001. `1.1.0` remains the first Stable compatibility baseline. The
package version does not promote Experimental or Internal APIs; maturity remains
declared per contract in [Public API](Documentation~/API/Public-API.md).

- Adds Stable identity vocabulary `FrameworkIdentityDomain.Group = 260`;
  Actor Group authoring and runtime contracts remain Experimental.
- Includes Experimental Actor Groups, Actor Profile composition, Actor
  occurrence references and scoped queries, plus Object Entry identity,
  recognition, optional composition and dynamic contributions. Existing
  serialized Actor Profile content requires the documented part-asset
  migration; no Runtime fallback is provided.
- Adds Experimental `IActorOccurrenceRecognitionQuery.Recognize(Collider)` to
  the existing owner-bound Actor occurrence query anchor. Recognition checks
  the nearest `ActorDeclaration` against an exact current committed Player or
  NonPlayer root and returns typed `ActorOccurrence` evidence. Different roots
  with the same `ActorId` are distinguished by physical evidence. It does not
  discover candidates, evaluate visibility, mutate occurrence state or grant
  gameplay authority.
- Project Owner evidence reports **566/566 Edit Mode PASS** for the IF-ADR-014
  C3 source baseline and **21/21 Play Mode PASS** for its specified Route /
  Activity C4 scenario. These results are scoped to those behaviors and do not
  identify the current 1.2.0 revision. The Project Owner confirms the Actor
  recognition path was run and proven in PEGA under Unity `6000.5.0f1`, using
  the Framework's local package path. The owner also confirms existing
  `CameraRigComposer` assets authored under `1.1.0` were exercised with Preview,
  Save Configuration and Apply/Rebuild. PEGA's code uses recognition in its
  Actor attack and NPC perception consumers. This is manual, owner-reported
  consumer evidence; PEGA's Git revision and execution logs were unavailable
  for this record, so no immutable tested SHA is claimed. The focused Actor
  recognition Editor test cases were authored but not executed.
- The package declares Composition `0.1.0-preview.3`, Foundation `0.2.3`,
  Logging `0.2.4`, Cinemachine `3.1.7` and Input System `1.19.0`. The
  Composition dependency is still a prerelease; composition-dependent feature
  contracts remain Experimental.

Publication and candidate validation status are tracked in
[`IF-TRACK-Framework`](Documentation~/Architecture/Tracking/IF-TRACK-Framework.md).

## [1.2.0-preview.5] - 2026-11-06 — Object Entry recognition and dynamic composition

- Adds Experimental `IObjectEntryRecognitionQuery.Recognize(Collider)` to the existing Route/Activity owner-bound Object Entry query anchor. Recognition is read-only and uses the exact non-ambiguous committed physical binding; it does not discover spatial targets or authorize gameplay.
- Adds `ObjectEntryIdReference` and focused Object Entry ID authoring/picker improvements; stable identity remains independent of scene object names or hierarchy.
- Implements IF-ADR-014 Amendment 002: optional `ObjectEntryCompositionProfile` and authoring, validated prefab-backed Base capabilities, same-root materialization only after owner commit, and cleanup/retry coordinated with Route/Activity release. Plain Object Entries remain uncomposed.
- Implements accepted IF-ADR-014 Amendment 003 (C1–C3): opt-in exact-occurrence `ObjectEntryCompositionAccessGrant`, independent contribution handles, Experimental `SetPartAsync`/`RemovePartAsync`/`CloseAsync`, per-part key/prefab/dependency validation, priority/conflict/dependency semantics delegated to Composition, typed outcomes including `Stale`, `Degraded` and `EffectsMayHaveApplied`.
- Closes the dynamic-operation/owner-release race with a per-occurrence async operation ledger. Release revokes grants, cancels and drains work through materializer cleanup before Composer close, reconciliation and physical owner release. Controlled Stop fences new dynamic writes before waiting on admitted work; recoverable cleanup keeps its binding for retry.
- C4 consumer QA is integrated in QAFramework [PR #3](https://github.com/rinnocenti/QAFramework/pull/3), and the Framework architecture/usage documentation has been reconciled. The Project Owner's Unity `6000.5.0f1` evidence reports **566/566 Edit Mode PASS** for the C3 source baseline, **21/21 C4 Play Mode PASS** in the specified Route/Activity scenario (including physical cleanup before owner-scene unload, stale handles and Activity readmission), and separate **10/10 B2 Play Mode PASS**. These are owner-provided screenshots/logs, not an immutable package-tarball/commit-fingerprinted consumer test or NUnit XML report.
- **Scope and limits:** C4 certifies the tested Route/Activity composition paths only. `OnDestroy`/`OnApplicationQuit` synchronously invalidate grants and request cancellation, but cannot confirm asynchronous physical cleanup; Controlled Stop retains its awaited cleanup guarantee. Session and dynamic Object Entry spawning/transfers, supported Player builds and broad platform validation are not claimed. All new Object Entry APIs remain **Experimental**; no Stable contract is promoted.
- Declared package dependency minimums are unchanged from `1.2.0-preview.4`: Composition `0.1.0-preview.3`, Foundation `0.2.3`, Logging `0.2.4`, Cinemachine `3.1.7` and Input System `1.19.0`.

## [1.2.0-preview.4] - 2026-11-01 — Actor composition and scoped occurrence queries

- Stores Actor Profile base composition parts as referenced `ActorCompositionPartAsset` ScriptableObjects. The Editor migration converts existing inline parts and reports migrated, unchanged, ignored, invalid, conflicting and blocked profiles.
- Adds Experimental Actor Groups with explicit `GroupProfile`/`GroupId` creation, owner-scoped lifetime and logical Actor membership. `GroupProfile` is the single authoring asset for Group identity and optional presentation; referencing it does not create runtime state.
- Adds the Experimental IF-ADR-049 Amendment 001 on-demand Actor occurrence query. `IActorOccurrenceQuery` reuses the existing resolver and is bound by committed Session, Route or Activity content owners, then unbound on rollback/release or Framework host teardown. Existing Actor occurrence reference bindings and resolver behavior remain unchanged.
- Adds Experimental Player Actor keyed composition contribution access through the existing Composer for the exact current Player/Actor occurrence.
- Adds Experimental `IObjectEntryOccurrenceQuery` and `ObjectEntryOccurrenceQueryBinding` for read-only, point-in-time `StableObjectReference` resolution through existing Route/Activity owner transactions and `StableObjectBindingRegistry`. Invalid, unavailable and ambiguous results are explicit; queries do not create/register objects, mutate bindings or authorize gameplay access.
- Updates minimum package dependencies to Composition `0.1.0-preview.3`, Foundation `0.2.3` and Logging `0.2.4`.
- The Project Owner reports QAFramework passed **491/491 EditMode tests with zero failures in Unity `6000.5.0f1`**, including `StableObjectBindingHostTeardownTests.OccurrenceQuery_FrameworkHostDestroyUnbindsPreviouslyHandedOffInterface`. The QAFramework package dependency resolves this worktree through its local `file:` path and locks Composition `0.1.0-preview.3`. This is owner-reported evidence; no NUnit XML or execution-time source SHA was supplied, and Codex did not run Unity.
- No Stable API is promoted. The Actor Profile serialization migration remains explicit; PEGA consumer integration is not part of this release.

## [1.2.0-preview.3] - 2026-10-18 — IF-ADR-050 Actor lifecycle and composition preview

- Adds Experimental committed Actor occurrence identity, guarded prepared Actor replacement, in-place keyed composition, root-stable Camera observation and owner-scoped NonPlayer composition integration. Existing Stable contracts are not promoted or changed; the Experimental Actor Profile serialization change has an explicit Editor migration.
- Pins the Framework dependency on `com.immersive.composition` `0.1.0-preview.2`. Project-level Git consumers should pin Composition to `v0.1.0-preview.2` in `Packages/manifest.json`; Unity does not support Git dependencies inside a package's `package.json`.
- The Project Owner reports that QAFramework imported the local D08 candidate tarballs and its EditMode run passed 430/430 tests (Composition 16/16; Camera 99/99). The supplied NUnit XML does not record package hashes or Unity version. The tested Framework tarball SHA-256 was `d3f2b5c46a15446fa4cc5e250e2b8782687abe5cb6811b110aa2122dc86f9235`.
- No Stable contract is promoted. Migration of populated legacy Actor Profiles in FirstGame and PEGA remains unverified; use **Tools > Immersive Framework > Migrate Actor Profile Visual Content** and review the per-asset result before relying on those migrated assets.

## [1.2.0-preview.2] - 2026-10-17 — Experimental Actor occurrence references; PEGA integration pending

- Implemented IF-ADR-049 Experimental Actor occurrence references for Player Slot and ActorId selection, owner-scoped NonPlayer publication, committed Route/Activity/Persistent Content lifecycles, read-only change observation and stale/ambiguous outcomes.
- The Project Owner reports 11/11 PASS for `Immersive.Framework.ActorReferences.Editor.Tests` in Unity EditMode. PEGA consumer integration was pending for this preview; subsequent local-source recognition evidence is recorded in the 1.2.0 Stable release entry. This preview does not promote Stable contracts.

## [1.2.0-preview.1] - 2026-10-16 — experimental Camera Authoring candidate; OpenUPM publication pending

- Evolution candidate: added Experimental Screen Composer Follow through Cinemachine Position Composer while keeping Fixed Offset as the default. No Stable contract promotion is included.
- Refactored Camera Rig Preview to use the original materialized CinemachineCamera with only a temporary Unity Camera and CinemachineBrain output. Enable/Disable restores target and channel state; uncaptured edits revert to the latest captured state, and Apply / Rebuild retains captured values.
- Added read-only materialization preflight, focused Editor tests, and Camera Usage/Public API guidance for original-camera identity, FixedOffset/ScreenComposer ownership, external OrbitalFollow conflicts, Save Configuration, Prefab Stage, shared Behavior Definitions and Play Mode limits. This tag produced a signed candidate artifact but no GitHub Release or OpenUPM version; IF-ADR-049 is first included in `1.2.0-preview.2`.

## [1.1.0] - 2026-10-14 — first official Stable baseline

This release establishes the compatibility baseline defined by IF-ADR-047.
SemVer guarantees apply to APIs and contracts classified Stable; Experimental
and Internal surfaces keep their existing maturity and guarantees. Earlier
versions remain historical and do not create a generic migration obligation
to 1.1.0.

- Stable API scope is the reviewed per-contract inventory in
  `Documentation~/API/Public-API.md` and the owning ADRs. The package version
  does not promote every public or implemented feature.
- The bounded `PlayerSessionJoinTrigger` Join request closure is Stable under
  IF-ADR-046; Manager-Provisioned setup and adjacent Player APIs keep their
  existing classifications.
- Breaking removals from the preview line include `UnityResetSubjectAdapter`
  and the public `InputMode` subsystem. Consumers migrating from those preview
  surfaces should follow the migration notes in [Reset Usage](Documentation~/Guides/Reset-Usage.md)
  and [Pause Usage](Documentation~/Guides/Pause-Usage.md). No compatibility
  shim is included.
- Package dependencies remain Foundation `0.2.2`, Logging `0.2.3`, Cinemachine
  `3.1.7` and Input System `1.19.0`.

See IF-ADR-047, IF-GOV-001 and the framework tracker for the baseline decision,
validation scope and exact release evidence.

## [1.1.0-preview.11] - 2026-10-14 — candidate, not published

This candidate preserves the approved 1.1.0 stabilization source and corrects
the signed-release workflow after two immutable prerelease tags failed before
producing an artifact.

- The workflow now scopes `runner.temp` to supported step-level contexts and
  compares the installed UPM CLI's exact semantic version while accepting its
  platform suffix, such as `(x64)`. No Runtime, public API or serialized
  authoring behavior changes are intended relative to the `.9` source.
- `v1.1.0-preview.9` was rejected during workflow validation, and
  `v1.1.0-preview.10` stopped at the UPM CLI version check before packing.
  Neither tag produced a package artifact or Release. This `.11` candidate
  remains unpublished until its signed artifact is built and consumer
  certification is complete.

## [1.1.0-preview.10] - 2026-10-14 — failed workflow, not published

Run 18 installed Unity UPM CLI `v9.34.0`, while `upm --version` reported
`v9.34.0(x64)`. The strict comparison failed before package packing or signing;
no artifact or Release was created. The `.10` tag remains immutable.

## [1.1.0-preview.9] - 2026-10-14 — failed workflow, not published

This prerelease candidate contains the approved 1.1.0 stabilization work for
Phase 4 exact-artifact certification. It is not published and does not replace
the latest published preview, `1.1.0-preview.8`.

- Product decision approved: `1.1.0` will be the first official Stable
  baseline, pending release-candidate gates and publication. Compatibility
  guarantees begin there and remain per contract/API maturity. Earlier
  versions, including `1.0.2` and `1.1.0-preview.*`, stay in this changelog as
  history but create no compatibility or generic migration obligation to the
  baseline. See IF-ADR-047 and the tracker for objective GO/NO-GO criteria.
- Removed `UnityResetSubjectAdapter` and its Adapter-only ID/discovery contracts,
  registration port, binding, Scene Lifecycle integration and Editor authoring.
  Removed authored Reset ID suggestion methods and the descriptor-provider
  members used by that path; retained the shared `ResetAuthoringIdentityUtility`
  for prefab recording and retained canonical capability execution metadata.
  `Resettable` owner-aware Route/Activity transactions remain the sole
  registration path. This is a deliberate breaking change under IF-GOV-001;
  authored Adapter components and custom ID/descriptor implementations must
  migrate as documented in Reset Usage. There is no compatibility shim. The
  package version is unchanged in this source cut.
- Removed the public `Immersive.Framework.InputMode` subsystem, including its
  former Stable contracts and the unused `FrameworkIdentityDomain.InputMode`
  value. Pause now owns the only required internal
  transaction. The Pause/Input Gate/physical PlayerInput authority boundaries
  are unchanged. This is a breaking API change; see IF-ADR-005 and the Pause
  Usage migration section. Package version is unchanged in this source cut.
- User-reported Unity evidence for the current pre-release source: QAFramework
  EditMode 310/310 PASS, Pause EditMode 18/18 PASS, Player Participation
  EditMode 101/101 PASS, and QA-IF-ADR-036 Play Mode 8/8 PASS with request B
  accepted/completed, `BaselineRestored` cleanup and no divergences. Raw logs,
  exact execution SHA and immutable candidate resolution were not supplied;
  this evidence is not yet candidate-specific release certification.
- Hardened physical Gate and Pause release integrity: `AlreadyBlocked` now
  requires Action Map read-back; PlayerInput posture restoration compensates
  partial writes; binding tokens and receipts remain owned after recoverable
  release failure; destroyed targets terminate cleanup without claiming
  restoration. Gate automatic projection retries are bounded. Focused tests
  were added, but Unity execution for this source cut is pending.

## [1.1.0-preview.8] - 2026-10-12 — published

This preview release converges Manager-Provisioned Player Join on the
`PlayerSessionJoinTrigger`. IF-ADR-046 records **APPROVED — Player Join Stable**
for the bounded Join request closure only. The evidence amendment accepts
declared partial provenance for the supplied runs; it does not associate them
with a retrospective execution SHA. Unity import/compile of consumer projects
against an immutable package revision and PEGA compatibility remain unverified.

- Removed the replaced Experimental `PlayerSessionJoinCommandTrigger`,
  `ILocalPlayerJoinAccess`, `TryGetJoinAccess`, public
  `LocalPlayerProvisioningAuthoring.RequestJoin` overloads and public
  `LastJoinResult`/`LocalPlayerJoinResult` exposure. The canonical Manager,
  provisioning bridge, Session/Slot/Actor/Leave observation contracts and
  `PlayerSessionJoinTrigger` remain.
- Framework EditMode was reported as 292/292 PASS, PlayerParticipation
  101/101, zero failures. QAFramework IF-ADR-042/043/044 was reported as
  22/22 PASS with cleanup 3/3 `BaselineRestored`. These reports have no
  execution SHA, timestamp or original log/XML associated.
- FirstGame Local Multiplayer Join/Leave/Rejoin was reported functional.
  Character Selection was not independently validated. PEGA resolves the
  earlier `1.1.0-preview.7` and was not tested against this candidate.
- The original FirstGame log, Test Runner screenshot and QA terminal transcript
  are archived in QAFramework's Player Stable evidence set with member hashes
  verified. No execution SHA or timestamp is claimed.
- `PlayerSessionJoinTrigger` and its bounded Join request contracts are Stable
  under IF-ADR-046. Manager-Provisioned configuration and adjacent APIs retain
  their existing maturity. I4.2 LEASE remains
  historically BLOCKED 3/3; P1/P2 are documented residual risks supported by
  static review, not direct test claims.

## [1.1.0-preview.7] - 2026-10-10 — published

This preview delivers the IF-ADR-045 Persistent Content scene-reference and
lifecycle cut. It does not promote additional API surfaces or certify the
Framework as a whole.

- Persistent Content authoring now stores a scene path/name reference, with an
  explicit Editor migration path, path-driven Scene Picker, and validation.
- Runtime composition retains source roots until Session composition succeeds,
  then transfers those roots to application lifetime. Focused regression tests
  cover scene-reference migration/resolution and Session release behavior.
- D7 QAFramework Play Mode evidence reported by the user is partial: 6/7
  checkpoints passed and Session shutdown remains BLOCKED. D8 classifies that
  checkpoint as PACKAGE-LEVEL because consumers have no supported shutdown
  request/result. D9 Edit Mode results (194 passed, 0 failed, 0 ignored) were
  reported by the user; no Unity tests were run for this release preparation.
- Unity package import/compile, complete host-shutdown integration, broader
  IF-ADR-038 Camera recertification, Standalone/WebGL Player Build validation,
  and independent reproduction of the consumer WebGL incident remain pending.

## [1.1.0-preview.6] - 2026-10-09 — published

This candidate consolidates bounded API maturity decisions and their existing
validation records. It changes no runtime behavior or public signatures and
does not certify the Framework as a whole.

- Promoted `PlayerGameplayAvailabilityBlockTrigger`,
  `PlayerGameplayAvailabilityBlockToken`, `PlayerGameplayAvailabilityBlockResult`
  and `PlayerGameplayAvailabilityBlockStatus` to Stable for the bounded
  IF-ADR-044 block/release contract.
- Promoted `ISessionCameraAssignmentCommandPort` and
  `ISessionCameraAssignmentCommandConsumer` to Stable for the bounded
  IF-ADR-039 Activate/Replace/Clear command flow.
- Consolidated the existing IF-ADR-039/042/043/044 evidence and corrected the
  Camera Usage maturity statement. Recorded QA outcomes remain scoped: IF-ADR-042
  7/7, IF-ADR-043 7/7 and IF-ADR-044 8/8; FirstGame results are manual consumer
  integration evidence, not automated certification of every operation or
  failure path.
- `IPlayerSessionScopedAccess`, broader Player Session and Actor surfaces,
  Manager-Provisioned Player, Session Camera Assignment assets,
  `CameraOutputDefinition`, `ActorCameraSubjectAuthoring` and
  `SessionCameraAssignmentCommandTrigger` remain Experimental. The broader
  IF-ADR-038 Camera surface remains separately unrecertified.
- Historical QA and FirstGame runs used a local `file:` Framework dependency
  without an immutable Framework SHA. They remain evidence for the recorded
  behavior, but do not certify this candidate revision; future certifications
  must record the resolved Framework revision.

Unity package import/compile and broader IF-ADR-038 recertification remain
pending.

## [1.1.0-preview.5] - 2026-10-08 — published

This preview adds the consumer-controlled Player gameplay availability block
and completes focused SharedGroup, Individual Output participation and Player
availability validation. It remains a preview: Unity package import/compile
and broader IF-ADR-038 recertification are still required before relying on the
full Camera surface in a production game.

- Added occurrence-scoped Player gameplay availability block commands,
  independent block tokens, scoped cleanup and the `PlayerGameplayAvailabilityBlockTrigger`
  authoring surface.
- Integrated consumer block state with the canonical Unity input gate while
  preserving Pause and other runtime gate ownership.
- Completed focused SharedGroup projection and Individual Player Output
  participation, including Player Leave when no Activity representation exists.
- Recorded IF-ADR-044 runtime QA and Local Multiplayer authoring validation,
  alongside focused IF-ADR-042/043 Camera evidence.
- Updated public API, authoring guides and architecture tracking for the
  validated contracts and remaining release limits.

## [1.1.0-preview.4] - 2026-10-06 — published

This candidate completes the Session Camera Assignment migration and adds
consumer-facing validation for the Local Multiplayer SharedGroup and
CharacterSelection Fixed Follow samples. Automated package QA, broader
IF-ADR-038 recertification and Framework Unity import/compile remain pending.

- Added the explicit Session Camera Assignment command boundary and trigger
  authoring for activation and clearing.
- Completed SharedGroup subject projection, group framing materialization and
  Individual Player Output physical participation with one Fallback Camera at
  zero bound Players.
- Added Route-scoped Activity transition observation while preserving
  ActivityFlow as transition authority.
- Added the Scene Composition binding model and refreshed Camera authoring and
  Editor workflows.
- Integrated the Camera model into Local Multiplayer SharedGroup,
  CharacterSelection Fixed Follow and CharacterSelectionMultiplayerSplitScreen
  consumer samples; manual Play Mode evidence is recorded in the workspace
  tracker.
- Completed the Audio BGM composition/injection refinement and recorded its
  consumer validation.

## [1.1.0-preview.3] - 2026-10-02

This candidate consolidates the IF-ADR-035 Reset authoring and runtime cut.
Reset consumer scenarios 1-8 were integrated and manually validated in
`planet-devourer`; package import/compile and broader Camera/Player validation
remain pending. Published through GitHub Releases and OpenUPM as a preview.

- Reconciled Reset around owner-scoped `Resettable` registration,
  `ResetComposition` and explicit `ResetTarget`, and removed the superseded
  Object Reset Trigger/Group authoring path.
- Closed Activity and Route membership targeting semantics, including Route
  resets covering resettable Activity membership within the current Route.
- Preserved Activity Restart survivor filtering for Route-owned state and
  completed its Reset Target Inspector surface.
- Fixed scoped Object Entry identity duplicate detection and contextualized
  Reset Participant authoring for Resettable and legacy Adapter boundaries.
- Added Active reset baseline authoring and immediate verification diagnostics.

## [1.1.0-preview.2] - 2026-09-30

First preview of the Session Camera Assignment and Player occurrence authority
redesign defined by IF-ADR-038. This package version is a preview and remains
subject to API and serialized-authoring changes.

- Replaced the package Camera Presentation/Request runtime path with Session
  Camera Outputs, Assignments, mode-specific Occurrences and Output Fallback.
- Integrated Camera Assignment creation, Player membership reconciliation and
  transactional Assignment replacement into the Framework runtime host.
- Added Editor regression test sources for Session, Individual and Shared Group
  assignment behavior, membership changes and replacement.
- Only the project's own test fixture requires migration; no external consumer
  migration has been identified. Unity import/compile and runtime validation
  remain pending.

## [1.1.0-preview.1] - 2026-09-30 — unpublished

The tag was created, but release stopped during signed-archive verification
before creating a GitHub Release or publishing to OpenUPM. The verification
pipeline is corrected in `1.1.0-preview.2`.

## [1.0.3-preview.1] - 2026-09-24 — unpublished, superseded

This preview preparation was not included in a tagged package release. Its
distribution and dependency updates are included in the later
`1.1.0-preview.2` candidate.

- Added signed Unity UPM release distribution through GitHub Releases and OpenUPM.
- Updated Foundation to `0.2.2` and Logging to `0.2.3` for the signed registry graph.
- Updated Cinemachine to `3.1.7` for Unity `6000.5` compatibility.
- Preserved Framework runtime behavior and public APIs.

## [1.0.2] - 2026-09-24

- Added the public MIT license and OpenUPM distribution metadata.
- Updated `com.immersive.foundation` to `0.2.1` and
  `com.immersive.logging` to `0.2.2` for automatic registry resolution.
- Preserved Cinemachine `3.1.0`, Input System `1.19.0`, runtime behavior and
  public APIs.

## [1.0.1] - 2026-09-24

First documented GitHub Release of the stable package line. The pre-existing
`v1.0.0` Git tag is preserved as an immutable historical tag; no GitHub Release
was published for it.

### Included product boundaries

- Application bootstrap, Persistent Content, Session, Route and Activity
  lifecycle authorities.
- Route/Activity authoring, content contribution, visibility, readiness,
  loading and transition policies.
- Player Session observation and explicit command surfaces, Manager-Provisioned
  and Scene-Provided local Players, Actor selection, preparation, replacement,
  spatial entry and relocation.
- IF-ADR-032 Camera Outputs, Presentations, requests, rig materialization,
  Subjects, split-layout integration and lifecycle ownership.
- Pause/Input Mode, Reset, Progression Save, Scene Lifecycle Events and
  application frame-rate authoring.
- Optional Audio/BGM integration and Logging guidance.
- Designer-first Inspectors, validation, diagnostics and focused Unity Test
  Framework assemblies.

### Changed

- Rewrote the package README for the current public product surface.
- Added pinned Git installation and getting-started instructions.
- Documented per-surface API maturity and current validation limits.
- Linked the complete set of active usage guides.

### Validation note

This release-preparation cut changes package metadata and documentation only.
Camera aggregate Unity recertification after the IF-ADR-032 legacy removal
remains pending as recorded by the current tracker.
