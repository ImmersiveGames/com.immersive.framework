# IF-TRACK — Immersive Framework

Status: **Complete — Stable 1.3.0 published and verified 2026-12-08**

Last updated: **2026-12-08**

## Stable package release 1.3.0 — 2026-12-08

**Source:** Tag `v1.3.0` resolves to commit
`ed353f9097439568ac8a9c231a43f5e7a78ddeb9`. The release branch is
`release/1.3.0`.

**Publication:** [GitHub Release `v1.3.0`](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.3.0)
is Stable and not marked as a prerelease. OpenUPM publishes
`com.immersive.framework@1.3.0`. The GitHub Release asset and OpenUPM tarball
are byte-identical, SHA-256
`cc5523820a736d943c368476dafcdecd9f9129502a8d6c42cb46681b8d7435e9`.
The [signed release workflow run #29](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/48160695343)
completed successfully, built the immutable candidate, verified provenance,
published the Release asset and confirmed the same bytes in OpenUPM.

**Dependencies:** Framework 1.3.0 requires Foundation `0.3.1`, Composition
`0.1.0`, Logging `0.2.4`, Cinemachine `3.1.7`, Input System `1.19.0` and Unity
UI `2.6.0`.

**Validation:** Unity `6000.6.10f1` CLI passed the complete Framework EditMode
suite **660/660** and PlayMode suite **1/1**. The Route Content Composition
suite passed **4/4**, including the inspector-title check on an attached
`RouteContentContribution`. [EditMode XML](../../../../_codex_validation/release-1x-gates-20261208/Framework-1.3.0-merged-EditMode-final.xml),
[PlayMode XML](../../../../_codex_validation/release-1x-gates-20261208/Framework-1.3.0-merged-PlayMode.xml),
[Route title and composition XML](../../../../_codex_validation/release-1x-gates-20261208/Framework-1.3.0-RouteContentContributionCompositionTests.xml).

**Component presentation:** The [Unity component catalog](../../API/Unity-Component-Catalog.md)
documents the public attachable MonoBehaviours. `RouteContentContribution`
keeps its Stable C# type, namespace, script identity, serialized fields and
existing references; its Framework-owned Inspector title comes from the leaf
of its `AddComponentMenu` path. The Foundation timer host's design-facing title
was released separately in Foundation `0.3.1`.

## Current API maturity checkpoint — 2026-12-08

`LoadingProgress` is Stable under IF-ADR-006 Amendment 001 in release 1.3.0. Current source and the published package contain 137 Stable / 452 Experimental / 18 Internal / 27 DevelopmentTooling public declarations (634 public total), with 50 Experimental families remaining.

**Evidence:** Unity 6000.6.10f1 CLI: LoadingProgressTests 13/13; FrameworkApiStatusMetadataTests 15/15 after promotion; a non-friend consumer probe compiled and exercised `FromPercent`/`PercentRounded`. [Focused XML](../../../../_codex_validation/maturity-stable-20261207/Current-LoadingProgressTests-red.xml), [external consumer XML](../../../../_codex_validation/maturity-stable-20261207/Current-LoadingProgressExternalConsumer.xml), [metadata XML](../../../../_codex_validation/maturity-stable-20261207/Current-FrameworkApiStatusMetadata-LoadingProgress.xml).

**Remaining maturity gates:** PlayerGameplayInputReader remains Experimental after 9/9 focused and 116/116 PlayerParticipation tests; positive Input Action phases and a Framework Gate/consumer integration are still missing. Reset semantic targeting remains Experimental after Reset 139/139 and a public consumer probe; `planet-devourer` uses the published `v1.3.0` tag, but its eight-scenario manual record predates H and the exact Stable dependency boundary remains unresolved. No FirstGame checkout is available here. The remaining nine synchronous Loading declarations and async adapter remain Experimental; `LoadingSurfacePolicy` has no serialized GameApplication field or runtime decision path in current source.

## Historical checkpoint — Stable Activity visibility promotion — 2026-12-07

The Project Owner accepted IF-ADR-009 Amendment 002. `ActivityVisibilityRule`, `ActivityVisibilityEvaluation`, `ActivityVisibilityMatchMode` and `ActivityVisibilityNoActivePolicy` are Stable in current source for the next eligible 1.x MINOR after 1.2.3. At this checkpoint, the corrected inventory was 136 Stable / 453 Experimental / 18 Internal / 27 DevelopmentTooling public declarations (634 public total). The later `LoadingProgress` promotion changed current totals to 137 / 452; the maturity ledger records the inclusive inventory.

**Current-source evidence:** Unity 6000.6.10f1 CLI: ActivityVisibilityRuleTests 15/15 passed; the final external consumer probe passed 18/18; FrameworkApiStatusMetadataTests later passed 15/15 after the LoadingProgress promotion. Both probe sources and their .meta files were removed. [Focused XML](../../../../_codex_validation/maturity-stable-20261207/Current-ActivityVisibilityRuleTests-green.xml), [external consumer XML](../../../../_codex_validation/maturity-stable-20261207/Current-ActivityVisibilityExternalConsumer-final.xml). The tests assert serialized field names and enum values; the cached read-only wrapper adds no serialized state.

**Boundary:** presentation only, using Framework-supplied Route/Activity scene scope. Invalid rules are ignored, non-mutating and non-blocking. No Activity ownership, Requiredness, readiness, transition, lifecycle bridge or scene authority is added. This does not publish a package or certify a Player build.

## Dependency-closed API maturity promotion — 2026-12-07 (historical snapshot)

The Project Owner authorized stabilizing the Route/Activity lifecycle and shared-value dependencies needed by Optional Audio BGM. Accepted IF-ADR-009 Amendment 001, IF-ADR-041 Amendment 002 and IF-ADR-013 Amendment 001 promote exactly 21 public declarations: five Activity lifecycle/contribution contracts, five Route lifecycle/contribution contracts, three local-content identity/requiredness values and eight optional BGM contracts. At this earlier checkpoint source had 132 Stable / 457 Experimental public declarations (18 Internal and 27 DevelopmentTooling; 634 public declarations total) across 51 Experimental families. Later Activity visibility and `LoadingProgress` promotions supersede those counts. The [maturity ledger](../Reconciliation/IF-API-MATURITY-1X-LEDGER.v1.md) contains the current inventory and family dispositions.

**Boundary:** Activity and Route typed lifecycle callbacks preserve the accepted order, context, hierarchy discovery and failure-isolation rules. `LocalContentId`, `LocalContentScopeKind` and `FrameworkContentRequiredness` are Stable values. The Activity/Route UnityEvent bridges and `LocalContentIdentity` remain Experimental. Optional `Immersive.Framework.Audio` remains a separate package and its provider floor is 0.2.4; Stable BGM covers authoring/director policies and provider-confirmed logical outcomes, not physical playback or transition timing. `PlayerGameplayInputReader` remains Experimental.

**Verification state:** current-source Unity CLI passed [RouteLifecycle 37/37](../../../../_codex_validation/maturity-stable-20261207/Current-RouteLifecycle-ActivityVisibility.xml), [ActivityVisibilityRuleTests 15/15](../../../../_codex_validation/maturity-stable-20261207/Current-ActivityVisibilityRuleTests-green.xml), [LoadingProgressTests 13/13](../../../../_codex_validation/maturity-stable-20261207/Current-LoadingProgressTests-red.xml), [FrameworkApiStatusMetadataTests 15/15](../../../../_codex_validation/maturity-stable-20261207/Current-FrameworkApiStatusMetadata-LoadingProgress.xml), [FrameworkBgmDirectorCompositionTests 6/6](../../../../_codex_validation/maturity-stable-20261207/Current3-FrameworkBgmDirectorCompositionTests-Provider.xml) and [FrameworkIdentityConformanceTests 16/16](../../../../_codex_validation/maturity-stable-20261207/Current-FrameworkIdentityConformanceTests.xml). External consumer probes passed Activity Visibility 18/18, LoadingProgress 13/13, and BGM 4/4 using the existing `planet-devourer` project and Audio provider 0.2.4 ([BGM test source](../../../../../planet-devourer/Assets/Tests/EditMode/BgmConsumerValidation/BgmConsumerSceneImportTests.cs), [NUnit XML](../../../../_codex_validation/maturity-stable-20261207/PlanetDevourer-BgmConsumerTests-final2.xml), [CLI log](../../../../_codex_validation/maturity-stable-20261207/PlanetDevourer-BgmConsumerTests-final2.log)). The BGM suite covers consumer scene authoring/import, prefab wiring and provider-confirmed logical outcome. LocalContentIdentity-specific behavior remains unverified on the latest source. No Player build or package release is claimed. Close the remaining identity check before packaging the next eligible 1.x MINOR after 1.2.3.

## Prior API maturity plan — Route observer restricted registration cut (2026-12-07; superseded for content dependencies)

### Original observer-only cut: decision and evidence

The Project Owner approved the staged maturity plan [IF-PLAN-1X-API-MATURITY-AND-2.0-READINESS.v1](../Plans/IF-PLAN-1X-API-MATURITY-AND-2.0-READINESS.v1.md) and selected the independent Route Activity observer registration boundary in accepted IF-ADR-041 Amendment 001. The dispatcher retains nested-contribution deduplication and now discovers observers beneath RouteActivityTransitionObserverBinding from explicit active Route composition roots.

**Current-source evidence:** Unity 6000.6.10f1, existing package-linked project: observer 13/13 PASS, RouteLifecycle assembly 17/17 PASS, FrameworkApiStatusMetadataTests 13/13 PASS. The `planet-devourer` package lock resolves this checkout; both GameFlow scenes serialize the new marker and consumer batch import/compile exited 0. XML and import log are linked in the maturity plan.

**Maturity status:** RouteActivityTransitionObserverBinding, RouteActivityTransitionContext and IRouteActivityTransitionObserver are Stable after focused tests, metadata validation and consumer import/compile passed on 2026-12-07. The marker is authored in the Basic and Basic_Readiness GameFlow scenes. At this initial observer-only cut, RouteContentContribution and its local identity/requiredness contracts remained Experimental; that disposition is superseded by the dependency-closed promotion above.

## API maturity ledger — source inventory pass (2026-12-06)

The first source-indexed pass is recorded in the [1.x API maturity ledger](../Reconciliation/IF-API-MATURITY-1X-LEDGER.v1.md). Its initial CLI scan reported 632 public declarations: 107 Stable, 480 Experimental, 18 Internal and 27 DevelopmentTooling, plus 33 non-public Experimental declarations. The 2026-12-07 inclusive recount found that the scan had placed two public nested `Binding` classes in the non-public bucket; the earlier totals are historical scan output, not an inclusive inventory. It also corrected the post-visibility source count. The corrected dependency-closed checkpoint is 132 Stable / 457 Experimental public declarations across 51 families; current source is 137 Stable / 452 Experimental across 50 families. The ledger records the full current totals.

The approved candidate review order remains Route observer, Project Frame Rate, then Player Gameplay Input Reader. The Frame Rate authoring pair and the Route Activity observer binding, context and interface are now Stable in source. Optional Audio BGM was the fourth candidate discovered by the scan; its Stable boundary and provider floor are now accepted under IF-ADR-013 Amendment 001. The observer binding adds one public type, now included in the current inventory above.

## Project Frame Rate source reconciliation — 2026-12-06

The current-source Performance Editor suite passed **15/15**, FrameworkRuntimeHostControlledStopTests passed **9/9**, and FrameworkApiStatusMetadataTests passed **12/12** after the maturity change, on Unity 6000.6.10f1 CLI using the existing linked project. The focused XML is [FrameRate-policy-current](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-policy-current.xml); the host regression XML is [FrameRate-host-current](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-host-current.xml); the [accepted maturity metadata XML](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-accepted-maturity-current.xml).

The accepted Amendment 001 establishes a Stable authoring boundary for ApplicationFrameRatePolicy and ApplicationFrameRateMode. ApplicationFrameRateApplicationResult and ApplicationFrameRateApplicationStatus remain Experimental because consumers have no public access path. The two authoring declarations, Public-API, guide and Unreleased changelog are aligned; the addition is intended for the next eligible MINOR after 1.2.3. FrameworkApiStatusMetadataTests passed 12/12. The editor suite projects mobile-limited diagnostic results but no Android/iOS/tvOS Player run was performed.

## 1.2.3 Stable package release — 2026-11-28

**Release:** Stable package version `1.2.3`; `1.1.0` remains the first Stable
compatibility baseline. Package publication does not promote Experimental or
Internal APIs. See the [Public API](../../API/Public-API.md) for per-contract
maturity.

**Source and artifact:** Tag `v1.2.3` resolves to
`cad0929aa253ff9bb21aa1780d6b7e54302ce925`. GitHub Release
[`v1.2.3`](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.2.3)
is published and not marked as a prerelease. Its package archive is
`com.immersive.framework-1.2.3.tgz`, SHA-256
`3ded4bfd29a713ffe90f6048fc142de8fd734abeb6fadcc250bdc5c999c9a071`.

**OpenUPM publication:** GitHub Actions run
[#28](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/46155560026)
completed successfully. The stable promotion verified the tagged source and
release asset, published the package through OpenUPM, and verified that the
registry tarball matched the release asset bytes.

**Validation boundary:** A disposable Unity `6000.6.10f1` project verified
repeated PlayerInputManager limit application and Camera fallback preflight
with and without a materialized fallback. Full Play Mode boot and Player
admission were not verified for this release. These results do not certify
unrelated runtime paths or promote Experimental APIs.

## 1.2.x maintenance review

**After the 1.2.x review:** migrate Framework-authored scene references to
Unity Addressables as a separate increment. Review the scene identity and
handle ownership contract, migration of existing authored assets, and Player
build evidence before implementation. The current 1.2.x review continues
against the scene path and name contract in
[IF-ADR-045](../ADRs/IF-ADR-045-Persistent-Content-Scene-Reference-Player-Builds.md).

## 1.2.0 Stable package release record

**Target:** Stable package version `1.2.0`. This package-level release does not
promote Experimental or Internal APIs. `1.1.0` remains the first Stable
compatibility baseline; maturity and compatibility continue to follow the
individual contracts in `FrameworkApiStatusAttribute`, Public-API and their
owning ADRs.

**Reviewed source boundary:** At preparation start, Framework `master` was at
`833dfe879c3e3dffd7e01d891ccdf7c2e95c93b4`, one commit after published
`v1.2.0-preview.5` (`0cb39de81f8ff63ae61c080fb7f13dfffef1b38a`). The additional
commit adds Experimental physical Actor occurrence recognition and focused
Editor test cases. The Project Owner confirms the current local Framework
source was exercised and proven in PEGA under Unity `6000.5.0f1`; PEGA's code
uses recognition in its Actor attack and NPC perception consumers. PEGA's
manifest and lock resolve Framework from this workspace's local package path.
The exact PEGA Git revision and execution logs were not captured, so this is
owner-reported manual integration evidence, not a revision-fingerprinted NUnit
result. Focused recognition Editor tests were authored but not executed.

**Stable-scope review:** `FrameworkIdentityDomain.Group = 260` is the compatible
Stable identity vocabulary addition allowed by IF-ADR-047; Actor Group APIs
remain Experimental. `CameraRigComposer` is Stable and gained hidden captured
camera-setting fields plus Editor capture/read methods since `1.1.0`. The
Project Owner confirms existing `1.1.0` rigs were exercised in PEGA for Preview,
Save Configuration and Apply/Rebuild. The new capture flags default off for
existing serialized data. No breaking Stable API or serialized-data change is
intended.

**Evidence boundary:** The Project Owner reports `566/566` Edit Mode PASS for
the IF-ADR-014 C3 source baseline and `21/21` Play Mode PASS for its specified
Route/Activity C4 scenario. These results do not identify or certify the current
candidate source revision and do not cover Actor physical recognition. The
manual PEGA evidence above covers the recognition consumer path and the
1.1.0-era CameraRigComposer regression scenarios; it is not automated test
evidence. The Experimental focused Editor tests remain unexecuted and do not
block this package release because no Experimental contract is being promoted.

**Dependencies:** The manifest declares Composition `0.1.0-preview.3`,
Foundation `0.2.3`, Logging `0.2.4`, Cinemachine `3.1.7` and Input System
`1.19.0`. PEGA's lockfile resolves this graph with the Framework package from
the workspace's local path. Composition remains a prerelease dependency; do
not describe the Framework release as an upgrade or Stable promotion of
Composition. A consumer installation from the versioned registry artifact is
not yet verified.

**Publication record:** Repository Actions variable
`STABLE_ARTIFACT_PROMOTION_ENABLED` was `true`; environment
`framework-stable-release` existed without a required reviewer, wait timer or
deployment branch/tag restriction. The annotated tag `v1.2.0` (tag object
`8833286f790e322ed481768dce29786071849bd0`) targets commit
`7ad97acb546398a807da3f74f6c48922343a7ae9`. GitHub Actions run
[#26](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/43780502431)
completed successfully: signed candidate build, identity/provenance checks,
GitHub Release asset hash verification, OpenUPM publication and byte-for-byte
OpenUPM tarball verification all passed. The Stable, non-draft GitHub Release
[`v1.2.0`](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.2.0)
contains `com.immersive.framework-1.2.0.tgz` (2,258,536 bytes), SHA-256
`199bd5c56b720efcaf004d769e145ed2d39431d9967475b49ae38fcc4c27849f`.
OpenUPM published version `1.2.0`; the workflow verified its tarball bytes
match that release asset.

The package versioned tarball has not been installed in a consumer project;
PEGA validation used the local Framework package path. This publication receipt
was added to the mutable tracker after the immutable `v1.2.0` tag, so the tag
contains the release preparation record but not this workflow result. Unity
Editor tests were not run by this task; the focused Actor recognition suite
remains unexecuted and Experimental, with no maturity promotion.

## 1.1.0 first Stable release readiness

IF-ADR-047 establishes `1.1.0` as the first official Stable baseline. Phases
1–5 are closed. The Project Owner gave explicit Phase 5 GO on 2026-10-14 for
Stable `v1.1.0`, derived from the Preview 11 candidate. The tagged workflow
run [#20, attempt 2](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/38625559085)
completed successfully, including candidate build and publication. The stable
GitHub Release [v1.1.0](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.1.0)
is non-prerelease and contains `com.immersive.framework-1.1.0.tgz` with
SHA-256 `ce86cff5eb8e4da3964ef8eab124042794cba9ecebc44c464881d4967013dd2e`.
The workflow published `com.immersive.framework@1.1.0` to OpenUPM, which
reported it as signed; its registry tarball byte-for-byte matched the GitHub
Release asset. The stable tag points to `c96227afccdb510b9d6bf5603d58f2ea8d126292`;
`Runtime/` and `Tests/` are unchanged from the tested Preview 11 tag.
Immutable prereleases `.9` and `.10` remain historical failed attempts; `.11`
was the successful Release Candidate. Previously published 1.0.2 and preview
artifacts remain historical; migration from 1.0.2 is not a blocker. This
disposition does not waive an explicit gate for an individual Stable contract
or serialized-data guarantee. [IF-ADR-048](../ADRs/IF-ADR-048-Framework-1.1.0-Stable-Readiness-Roadmap.md)
is the accepted readiness roadmap; its approval did not itself authorize
publication. The Project Owner's composed evidence acceptance closed Phases
2–4, and the later explicit Phase 5 GO plus successful publication closes the
release mission.

The integrated execution route is
[IF-PLAN-ADR-048-STABLE-READINESS.v1](../Plans/IF-PLAN-ADR-048-STABLE-READINESS.v1.md).
The [Gate A v2 approval record](../Plans/IF-GATE-A-ADR-048-STABLE-READINESS-REVIEW.v2.md)
records GO for exact plan blob `628f64b2878cdad9fbf8d89392e8e39725b6fe3a`
and the functional decisions, risk acceptances and evidence route. The
preparation record v1 is preserved as historical review. The mission's
conditional implementation authorization became effective after Gate A. Gate A
closed no workpackage or readiness phase. Phases 2–4 closed on composed
operational and candidate evidence; Phase 5 publication is now closed with the
execution evidence recorded below.

| Gate | GO criteria | Current evidence / disposition |
|---|---|---|
| Runtime integrity | Candidate imports and compiles in the supported Unity `6000.5` line; all release-blocking defects in Stable behavior are resolved; lifecycle rollback/retry/cleanup paths covered at their contract scope. | The latest user-reported QAFramework EditMode run is 365/365, including the controlled-stop integration suite at 7/7; complementary QA scenario results are recorded below. This closes Phase 2 operational integrity by composed evidence, but does not replace exact-candidate import/compile in Phases 3–4. |
| Contracts and architecture | `FrameworkApiStatusAttribute`, Public-API, accepted ADRs and observed implementation agree for every Stable contract included in 1.1.0; no Experimental/Internal promotion inferred from package version; breaking changes have explicit accepted decisions and consumer disposition. | **Phase 1 closed by explicit architectural review (2026-10-12):** approved inventory of 107 Stable Runtime types reconciled with Public-API and owning ADRs. Evidence is documentary/static only: symbol/status inventory, exact Public-API symbol coverage, relative-link checks and `git diff --check`. It does not certify Runtime behavior, a candidate package or publication. |
| QA coverage | Focused automated and integrated evidence covers each release Stable guarantee and its material failure/cleanup paths; evidence names exact candidate/package resolution where the claim depends on it. All failures are resolved or explicitly accepted by the responsible authority under the owning ADR. | **Phase 2 operational evidence accepted compositionally (2026-10-14):** QAFramework EditMode 365/365, including Framework Host controlled-stop 7/7 and the package assemblies shown in the Test Runner, combined with the named QA scenario results below. This is user-reported working-source evidence, not immutable RC certification. |
| Reproducible distribution | Immutable `v1.1.0` tag resolves to the reviewed source commit; tag, `package.json`, dependency graph and release archive identify the same candidate; signed-release workflow completes archive checks and publication; artifact identity and consumer import/compile are recorded. | **Closed:** Preview 11 candidate build and composed consumer import/compile evidence closed Phase 4. Stable tag `v1.1.0` resolves to `c96227afccdb510b9d6bf5603d58f2ea8d126292`; run #20 attempt 2 built and published successfully. Stable GitHub Release includes the `.tgz` with SHA-256 `ce86cff5eb8e4da3964ef8eab124042794cba9ecebc44c464881d4967013dd2e`; OpenUPM verified the same tarball bytes. `Runtime/` and `Tests/` match Preview 11. |

**GO only when all four gates pass** and no unresolved Stable-contract, package
resolution, import/compile or artifact-identity blocker remains. **NO-GO** for
any unexplained failure or mismatch in those areas. A known, bounded risk in an
Experimental contract may be documented and accepted only when it does not
undermine a Stable guarantee or a specific accepted release gate.

### Release-candidate sequence

1. Freeze the candidate source; review the per-contract Stable inventory and
   `package.json` dependency graph against accepted ADRs and Public-API.
2. Run the focused package and QAFramework lanes required by those Stable
   guarantees in the supported Unity version; record exact source revision,
   resolved package source/version, result and available raw evidence.
3. Run consumer import/compile and targeted smoke validation against the same
   immutable candidate. Keep unrelated or unsupported Experimental scenarios
   out of the release claim unless they affect Stable behavior.
4. Set package metadata and annotated release tag to the approved `1.1.0`
   source; verify signed-release workflow archive contents, hash/provenance,
   GitHub Release/OpenUPM artifact identity and installed package resolution.
5. Record gate disposition and residual risks here before declaring GO. Publish
   only after the gates pass; do not infer publication or validation from the
   existence of a local source SHA or old preview evidence.

The sequence above records the 1.1.0 release checklist, reconciled with the
five accepted IF-ADR-048 phases. Current 1.2.0 gates are recorded at the start
of this tracker. The tracker records execution evidence and phase status;
acceptance of the roadmap did not complete any phase.

The GitHub workflow's presence/attestation-file check is not itself proof of
independent cryptographic signature verification; record only what the run and
consumer installation actually establish.

## IF-ADR-048 phase status

| Phase | Status | Evidence / boundary |
|---|---|---|
| 1 — Architectural and contract closure | **Closed — documentary review approved 2026-10-12** | The 107-type Stable inventory is reconciled across `FrameworkApiStatusAttribute`, Public-API, IF-GOV-001 and owning ADRs. Static checks found all 107 symbols represented in Public-API, all relative Markdown targets in the reviewed documents present, and `git diff --check` clean. This approval covers contract scope and documentation only; it does not certify the Runtime, package import, candidate artifact or release. |
| 2 — Operational integrity | **Closed — composite evidence accepted by the Project Owner, 2026-10-14** | The latest QAFramework Test Runner result is 365/365, with Persistent Content 28/28 and `FrameworkRuntimeHostControlledStopTests` 7/7. These integrated tests are accepted together with the component Editor suites and the previously reported QA scenario terminals; a separate bespoke test for behavior already covered across those proofs is not required. Bounded residuals and evidence scope are recorded in the latest Phase 2 entry. |
| 3 — Transversal recertification | **Closed — candidate source validated, 2026-10-14** | Frozen source `e98b530a961bd4d5c9795398a2ff42096a4ea95d`; the user supplied QAFramework EditMode 365/365 and candidate-local `file:` resolution evidence plus the listed QA terminals. The test screenshot/logs are user-reported and do not include raw XML or a runner fingerprint. The complete test/runtime source matches the reviewed candidate; no code was changed after the freeze. |
| 4 — Immutable Release Candidate | **Closed — candidate built and consumer import/compile accepted compositionally, 2026-10-14** | Immutable tag `v1.1.0-preview.11` resolves to `a0d4f809fea5c0d7781e2161024eb3c0bcc532fd`. Signed candidate workflow run [#19](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/38617237048) completed successfully; pack/sign, candidate and provenance verification, and upload passed. Uploaded artifact `signed-upm-candidate-v1.1.0-preview.11-38617237048-attempt-1` has GitHub artifact SHA-256 `1f6833f1f95a39de3721fb7fef86e9f0f3d007b60532bb13db1edc81f345cff7`; the package `.tgz` SHA-256 recorded by its provenance is `ab9785e97c3076afa1e2c8565df5b172b5e4c3e55ffe862e9462e6722e0d42e5`. The Project Owner reports that both Git-based consumers temporarily installed this Preview 11 tarball and imported/compiled without errors; after validation both were restored to their normal Git package references. QAFramework's 365/365 Editor result covers the same candidate source commit; `Runtime/` and `Tests/` match the immutable candidate. No Unity run was performed by this session. The consumer import result is owner-reported, not independently captured from the transient package locks. Promotion was skipped as required for a prerelease. The workflow's candidate/provenance check is run evidence, not independent cryptographic signature verification. |
| 5 — Explicit publication decision | **Closed — Stable `v1.1.0` published and verified, 2026-10-14** | Project Owner authorized Stable `v1.1.0`. Run [#20, attempt 2](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/38625559085) succeeded: candidate build, Release asset identity/hash checks, GitHub Release creation, OpenUPM publication and same-tarball-byte verification. Tag commit `c96227afccdb510b9d6bf5603d58f2ea8d126292`; asset SHA-256 `ce86cff5eb8e4da3964ef8eab124042794cba9ecebc44c464881d4967013dd2e`. |

**Gate A — integrated plan approval:** **GO — 2026-10-13**, for exact plan blob `628f64b2878cdad9fbf8d89392e8e39725b6fe3a`; see the versioned approval record. Implementation/certification was authorized conditionally. **Phase 5 Stable publication GO:** the Project Owner explicitly approved `v1.1.0` on 2026-10-14, derived from Preview 11. That decision authorized the tag-triggered Stable release workflow; the subsequent build and publication were verified as recorded below.

### Phase 5 execution — Stable publication completed (2026-10-14)

The stable tag `v1.1.0` resolves to reviewed source commit
`c96227afccdb510b9d6bf5603d58f2ea8d126292`. GitHub Actions run #20 attempt 2
completed with `success`; both `Build immutable signed candidate` and
`Approve and promote the certified artifact` succeeded. The promoted GitHub
Release is non-prerelease and contains `com.immersive.framework-1.1.0.tgz`
(1,832,824 bytes; SHA-256
`ce86cff5eb8e4da3964ef8eab124042794cba9ecebc44c464881d4967013dd2e`).
OpenUPM reported `com.immersive.framework@1.1.0` as published and signed; the
workflow's follow-up registry fetch confirmed it served the same tarball bytes.
The stable tag has no `Runtime/` or
`Tests/` changes relative to Preview 11, whose consumer import/compile and
composed QA evidence are recorded in Phase 4. No new Unity run was needed for
the metadata-only stable release. The workflow's pack/sign and provenance
steps are recorded as pipeline evidence; independent cryptographic signature
verification is not claimed.

Phase 5 is **Closed**. All five IF-ADR-048 phases are closed and the Stable
1.1.0 release mission is **Complete**.

### Implementation-only continuation — I-08 Activity Observer ownership (2026-10-14)

The Project Owner supplied a later IF-ADR-042 terminal reporting **BLOCKED
0/6** before the first checkpoint. Its diagnostics showed an available Route
Player Session observation, one registered Output, one occurrence, and an
available Activity Observer, but did not expose the specific startup-readiness
predicate that remained false. This is a blocked scenario result, not a Shared
Group contract failure or a PASS.

The QAFramework scenario now resolves its Activity Observer only by enumerating
the loaded scenes explicitly declared by the startup Activity content profile;
it no longer searches every loaded Unity object. Observer cardinality, scope,
enabled state and declared-scene load state are included in the causal
diagnostic. The IF-ADR-042 README now matches the six implemented checkpoints
and no longer claims that this consumer scenario performs prepared-Actor
replacement, which I-08 excludes from public consumer QA. Package-level
Actor-preparation coverage remains pending.

No Unity import, Test Runner or Play Mode execution was performed for this
implementation-only continuation, at the Project Owner's direction to defer
tests. The source/doc changes alone did not close I-08 or any Phase 2 group;
the subsequently supplied PASS 6/6 terminal is recorded in the direct Play
Mode follow-up below. Phases 3–5 remain pending and publication remains
**NO-GO**.

### Wave 1 — implementation and package EditMode evidence (2026-10-13)

I-01, I-06 and I-07 implementation changes are present in this working source
cut. QAFramework `main` at `669b0e93ef63eadb6babd4a76498364f3319ef44`
resolved `com.immersive.framework` from the local `file:` package at
`1.1.0-preview.8`; Unity Editor was `6000.5.0f1`. The complete QAFramework
EditMode run passed **339/339** (0 failed, 0 skipped; 19.2355078 seconds):
`SessionCompositionReleaseTests` 3/3, `ProgressionSavePayloadTests` 8/8,
`FrameworkIdentityConformanceTests` 14/14 and
`FrameworkApiStatusMetadataTests` 5/5. The focused I-01 ledger test passed
1/1. Raw results: `QAFramework/Temp/IF-ADR-048-I01-contract.xml` and
`QAFramework/Temp/IF-ADR-048-wave1-final.xml`; runner logs use matching `.log`
names.

The I-01 test expectation was aligned with the approved contract after a
focused run showed that it incorrectly expected successful local rollback to
clear the Session ledger. The exact approved plan and IF-ADR-040 Amendment 001
retain every attempted participant until a successful aggregate Session
release; that release may revisit participants already released by rollback.
The Runtime was not changed for this expectation correction. The aggregate
release test now proves this retention and that a duplicate successful
release is idempotent.

Working source snapshot SHA-256 (sorted, non-ignored `Runtime/`, `Tests/` and
`package.json` file manifest):
`176de626ced99bfed0c0fc44c7bd428bac0d84885581fc56e6b84c1482a46b7a`.
This identifies the package source/test snapshot, not a commit or immutable
release candidate. Wave 1 package EditMode evidence passes; the full Host
controlled-stop/retry integration remains pending I-03. QAFramework was not
modified by this run, and no Phase 2 group is closed by this checkpoint.

### Wave 2 — I-02 Stable scoped release and physical receipts (2026-10-13)

I-02 package changes preserve scoped ownership until release callbacks and
physical Input projections are confirmed. `PlayerSessionScopedBindingRecipient`
remains retryable after a rejected release; `ActiveScopedBinding` now releases
the recipient before disposing its binding and lease, retaining both on
failure. Availability consumers retain their block token and report access as
unavailable while cleanup is pending. The runtime host retains its occurrence
token ledger and the Input context retains failed slot/adapter projection
receipts until physical restoration succeeds. The Input Gate adapter now
rejects an unavailable Gameplay Action Map instead of inferring successful
restoration from the inability to inspect that map. Pause/Input release
continues to retain its existing restoration receipt for retry.

QAFramework `main` at `669b0e93ef63eadb6babd4a76498364f3319ef44` resolved the
working package at `1.1.0-preview.8` with Unity Editor `6000.5.0f1`. Focused
EditMode evidence: `PauseProductTransactionTests` 19/19 and
`PlayerSessionJoinBindingTests` 11/11. The complete EditMode suite passed
**342/342** (0 failed, 0 skipped; 26.0337426 seconds). Raw results and runner
logs: `QAFramework/Temp/IF-ADR-048-I02-pause-green.xml` and `.log`,
`QAFramework/Temp/IF-ADR-048-I02-player-participation.xml` and `.log`, and
`QAFramework/Temp/IF-ADR-048-wave2-I02-final.xml` and `.log`. The targeted
physical restoration failure test proves the host retains both the occurrence
token ledger and projection receipt on failure, then clears them only after a
successful retry. QAFramework's Unity-mutated Standalone define was restored;
its worktree is clean. No QAFramework consumer migration is included in I-02.

Working source snapshot SHA-256 (sorted, non-ignored `Runtime/`, `Tests/` and
`package.json` per-file SHA-256/path manifest; 2,028 files):
`fc918370f608e6f14eae165911043eb19862c677958566e7b9d8f3967d8b42af`.
This identifies the working package source/test snapshot at the I-02 checkpoint,
not a commit or immutable release candidate. I-02 package EditMode evidence
passes; the I-08 migration and its current execution evidence are recorded
below. No Phase 2 group is closed by this checkpoint.

### Wave 2 — I-08 Observer/Command QA migration (2026-10-13)

The inherited `PlayerSessionScopedAccessConsumer.TryGetAccess` helper is now
protected, and the inspected QA consumers use the existing Join/Open/Close/
Leave/Availability triggers plus Observer reads. Raw stale/foreign/multiple
token probes remain with the Availability owner NUnit tests; no new trigger was
added for low-level token operations or prepared-Actor replacement. The QA
fixtures were regenerated successfully by the existing setup methods, including
the two independent IF-ADR-044 availability triggers. Temporary setup runner
files were removed after generation.

The complete QAFramework EditMode suite passed **345/345** (0 failed, 0
skipped; Unity Editor `6000.5.0f1`). New `PlayerSessionAccessGovernanceTests`
cover derived-only helper access, stale Leave revision rejection after same-slot
rejoin, and foreign/stale/multiple Availability token ownership and release.
Raw result and runner log: `QAFramework/Temp/Immersive-Framework-I08-EditMode-final.xml`
and `.log`. Setup runner output is
`QAFramework/Temp/Immersive-Framework-I08-QA-Setup-staging.log`; all nine
fixture setup markers reported `complete=true`.

At the 2026-10-13 checkpoint, I-08 runtime QA remained BLOCKED because its
migrated Play Mode scenarios had not been executed. The QAFramework project has
no automated Play Mode test lane for these scenario MonoBehaviours; fixture
setup and EditMode tests do not substitute for their runtime terminals.

#### I-08 direct Play Mode follow-up — 2026-10-14

Unity `6000.5.0f1` was started directly from the installed Editor against
QAFramework, using fresh Play Mode sessions and the exact scenario scenes. The
Framework source was resolved from the local package at HEAD
`861620ca00b662a31d3542ff79b5c1f632d843ee` with a dirty working tree; QAFramework
was at HEAD `669b0e93ef63eadb6babd4a76498364f3319ef44`, also dirty. These runs
are not immutable-candidate evidence.

- IF-ADR-036 completed **PASS 8/8**, with `cleanup='BaselineRestored'`:

  ```text
  [IF-ADR-036] status='Passed' verdict='PASS' cases='8/8' requestBAccepted='True' requestBCompleted='True' bOccurrence='2' cleanup='BaselineRestored' firstDivergence='' cleanupIssue=''.
  ```

- IF-ADR-042 completed **PASS 6/6** with `BaselineRestored` in a direct Play
  Mode run after the earlier user-supplied `Blocked 0/6` result. The terminal
  line was observed in this task. The Project Owner has now supplied its full
  terminal output in the conversation; it reports `targetMembers='0'`, blank
  `execution` and `cleanupIssue`, plus the assignment/output/occurrence
  identifiers shown below. The supplied line supplements the session-level
  evidence; no raw Editor log/XML, execution timestamp, or immutable package
  identity accompanied it, so it does not establish candidate certification.

  ```text
  [IF-ADR-042-SHARED-GROUP] status='Passed' verdict='PASS' cases='6/6' next='' completed='6' missing='' assignment='c1de6b74d45a4b04bff462646fbbb5c3' output='04200000000000000000000000000001' occurrence='c1de6b74d45a4b04bff462646fbbb5c3/04200000000000000000000000000001' targetMembers='0' cleanup='BaselineRestored' execution='' cleanupIssue=''.
  ```

  A fresh repeat on 2026-10-14 did not enter Play Mode:
  the directly launched Editor could not connect to `LicenseClient-renat`,
  asserted during licensing/WMI initialization, and exited before either the
  temporary runner or scenario emitted a marker. After the Project Owner said
  the Hub was activated, a second attempt with explicit `-hubIPC
  -licensingIpc LicenseClient-renat` arguments produced the same refusal and
  exited before a scenario marker. These are environment blocks, not scenario
  results. The settings asset remained byte-for-byte at its pre-run SHA-256
  `80263DC37583C0D0039308106EC1A824C64D8428A4BCDDD03006EF1CC8DBAF76`.
- IF-ADR-043 initially booted but emitted **BLOCKED 0/7** because the two
  Route Leave triggers had no serialized Player Slot references. The setup had
  loaded P1/P2 wrappers before creating Persistent Content with
  `NewScene(Single)` and then reused those invalidated wrappers. Reacquiring the
  profiles after that scene transition fixed serialization; setup validation now
  requires exactly two enabled Route Leave triggers bound to the exact Slots.
  The corrected fresh Play Mode run completed **PASS 7/7** with
  `BaselineRestored` and no frame without a participating camera:

  ```text
  [IF-ADR-043] status='Passed' verdict='PASS' cases='7/7' next='<none>' completed='7' missing='<none>' assignment='0303ca8e5a7b44758de8f7632f8f051b' framesObserved='10' framesWithoutCamera='0' firstFrameWithoutCamera='-1' execution='' unwind='public-leave-requests' cleanup='BaselineRestored' cleanupIssue=''.
  ```

- IF-ADR-044 initially exposed stale P1/P2 asset wrappers after setup changed
  scenes. Reacquiring both Profiles after each `NewScene(Single)` fixed the
  serialized Route Leave Slot references. The scenario also now authors two
  distinct Activity Availability Block triggers for P1, matching the plan's
  independent-consumer case. The corrected setup and fresh runtime completed
  **PASS 8/8**, `cleanup='BaselineRestored'`.
- IF-ADR-046 I4 minimal completed **PASS 1/1**,
  `cleanup='BaselineRestored'`. I4.2 OBSERVABLE reported **PASS 8/8**,
  `cleanup='BaselineRestored'`, for its eight named lifecycle/current-binding
  cases. Its supplementary `stalePublicCalls='3/3'` is the same three calls
  reported by the separate I4.2 LEASE lane, not independent lease evidence.
  Those calls returned `RejectedUnavailable` with no observed effects because
  Unity's destroyed-object guard ran before lease validation. The Lease lane
  remains **BLOCKED 0/3**, as already documented in the I4.2 specification and
  Player Join certification README. The current QAFramework source correction
  removes the three retired-trigger probes from the integrated occurrence
  fixture and stops emitting the duplicate Play Mode LEASE terminal. Its eight
  Observable cases now cover current Join/Leave and lifecycle/reentry assertions.
  The separate Framework EditMode `PlayerSessionJoinBindingTests` result (11/11
  in the Wave 2 record) is unchanged. Preserve the old I4.2 LEASE `BLOCKED 0/3`
  result as historical; this correction does not relabel it PASS. The Project
  Owner supplied a fresh terminal from the revised fixture, reporting PASS 8/8
  and `BaselineRestored`. This user-reported run has no attached Unity version,
  raw log or source SHA, so it validates the reported scenario behavior but is
  not candidate-specific evidence:

  ```text
  [QA-IF-ADR-046-I4.2-OBSERVABLE] scenario='IF-ADR-046-I4.2-SCOPED-BINDING-OBSERVABLE' status='Passed' verdict='PASS' cases='8/8' caseResults='activity-a1-current=PASS | route-a1-current=PASS | activity-a-reentry-new-occurrence=PASS | activity-a2-current=PASS | route-a-reentry-new-occurrence=PASS | route-a2-current=PASS | owner-route-change-recreates-activity-occurrence=PASS | activity-a-after-owner-route-change-current=PASS' activityOccurrences='activity-a1-to-a2=1->3 sceneHandle=568105589213751250->568105589213751200 | owner-route-activity-a3-to-a4=7->11' routeEntry='routeAssetSame='True' sceneHandle='568105589213751328->568105589213751174' unloadObserved='True' unloadedHandle='568105589213751328' reloadObserved='True' reloadedHandle='568105589213751174' routeSceneReloaded='True' initialLifecycleEntered='True' currentLifecycleActive='True' currentLifecycleContextAvailable='True' currentLifecycleEntered='True' currentLifecycleAssetSame='True' currentLifecycleContributionSame='True' lifecycleInstanceChanged='True' routeJoinInstanceChanged='True' activityObserverChanged='True' activityOccurrence='3->7' activityOccurrenceAdvanced='True' routeOccurrenceOrdinal='not-exposed-by-public-contract'' currentJoin='activity-a1-current:Joined/Admitted | route-a1-current:Joined/Admitted | activity-a2-current:Joined/Admitted | route-a2-current:Joined/Admitted | activity-a-after-owner-route-change-current:Joined/Admitted' cleanup='BaselineRestored' cleanupIssue='' firstCause=''
  ```
- Player Session Join completed **PASS 8/8** with
  `cleanup='BaselineRestored'`; invalid Join preserved revision, valid Join
  selected/prepared/materialized its Actor without admitting gameplay, and
  Leave released provisioning and committed the terminal result.
- Player Leave/Rejoin completed **PASS** with two distinct occurrences for the
  same Slot; both Join and Leave cycles succeeded and cleanup was
  `BaselineRestored`. Player Multiplayer Ownership completed **PASS**: P1/P2
  joined independently, P2 survived P1 Leave and rejoin, both final Leaves
  succeeded, and cleanup was `BaselineRestored`.
- These successful runs were observed in this task, but raw Editor logs/XML and
  immutable source identities were not retained. The user separately supplied
  the QAFramework EditMode Test Runner result **357/357 passed, 0 failed**; its
  assembly list includes Framework EditMode tests. That screenshot has no raw
  XML/package source hash and does not replace the scenario Play Mode terminals
  or immutable-candidate provenance.

#### Project Owner supplied terminal batch — 2026-10-14

The Project Owner subsequently supplied complete terminal lines for IF-ADR-036,
IF-ADR-043, IF-ADR-044, IF-ADR-046 I4 minimal, and the Player Session Join,
Leave/Rejoin, and Multiplayer Ownership scenarios. All report PASS and
`BaselineRestored`; IF-ADR-043 reports `framesWithoutCamera='0'`. The two
identical Leave/Rejoin lines in the message are one terminal result, not two
independent runs. IF-ADR-042's separately supplied PASS 6/6 remains recorded
above. These are user-supplied terminal records; the batch did not include the
Unity version, resolved Framework source identity, raw Editor log/XML, or
preceding causal diagnostics.

The newly supplied terminal details not already reproduced above are:

```text
[IF-ADR-044] status='Passed' verdict='PASS' cases='8/8' next='none' completed='8' missing='none' execution='' unwind='public-leave-requests' cleanup='BaselineRestored' cleanupIssue=''.
[QA-IF-ADR-046-I4] scenario='IF-ADR-046-I4-MINIMAL' scope='Activity' owner='QA IF-ADR-046 Activity A' cases='1/1' verdict='PASS' firstCause='' outcome='Joined' actorPrepared='False' gameplayAdmitted='False' sessionFinal='revision:7,available:1,reserved:0,joined:0,leaving:0,joiningOpen:False' sessionRestored='True' playerInputBaseline='0' playerInputFinal='0' keyboardRemoved='True' cleanup='BaselineRestored' cleanupIssue=''
[QA-PLAYER-LEAVE-REJOIN-OCCURRENCE][terminal] verdict='PASS' slot='PlayerSlot:player.1' actorA='Session:Session:568105589213753644:player-actor-content:3b9d3d2de5be429a8fa7250841ab7550:Session:568105589213753644:player.1:1' actorB='Session:Session:568105589213753644:player-actor-content:3b9d3d2de5be429a8fa7250841ab7550:Session:568105589213753644:player.1:2' joinA='Joined' leaveA='SucceededLeft' joinB='Joined' leaveB='SucceededLeft' cleanup='BaselineRestored' firstCause='' cleanupIssue=''
[QA-PLAYER-MULTIPLAYER-OWNERSHIP][terminal] verdict='PASS' stage='cleanup-leave' joinA='Joined' joinB='Joined' leaveA='SucceededLeft' rejoinA='Joined' leaveFinal='not-run,SucceededLeft,SucceededLeft' simultaneousIsolation='True' p2AfterLeave='True' p2AfterRejoin='True' cleanup='BaselineRestored' firstCause='' cleanupIssue=''
[QA-PLAYER-SESSION-JOIN] status='Passed' verdict='PASS' cases='8/8' next='' completed='8' missing='' invalidJoinStatus='RejectedInvalidRequest' invalidRevisionPreserved='True' joinStatus='Joined' joinSlotMatched='True' actorSelected='True' actorPrepared='True' actorMaterialized='True' gameplayAdmitted='False' leaveStatus='SucceededLeft' leaveProvisioningReleased='True' leaveTerminalCommitted='True' finalSession='initialized:True,joined:0,available:1,reserved:0,leaving:0,joiningOpen:False' cleanup='BaselineRestored' execution='' cleanupIssue=''.
```

The Project Owner next supplied the IF-ADR-046 Occurrence Binding log. Its boot
diagnostic identifies `QA IF-ADR-046 I4 Occurrence Binding`, startup Route
`I4_Binding_Route_A`, and Activity `QA IF-ADR-046 I4 Binding Activity A`,
confirming that the correct `GameApplication_I4_ScopedBinding` fixture ran.
The OBSERVABLE lane passed 8/8 and restored baseline. The separate LEASE lane
was `BLOCKED 0/3` because destroyed-Unity-object guards returned
`RejectedUnavailable` before lease validation; cleanup was also
`BaselineRestored`. The `stalePublicCalls='3/3'` telemetry printed on the
OBSERVABLE terminal refers to those same three calls; it confirms no observed
side effects, but does not independently prove stale-lease rejection. The
attachment contains the full log; its terminal lines are preserved as the
historical output from before the reporting correction:

```text
[QA-IF-ADR-046-I4.2-OBSERVABLE] scenario='IF-ADR-046-I4.2-SCOPED-BINDING-OBSERVABLE' status='Passed' verdict='PASS' cases='8/8' caseResults='activity-a1-current=PASS | route-a1-current=PASS | activity-a1-b-a2=PASS | activity-a2-current=PASS | route-a1-b-a2=PASS | route-a2-current=PASS | owner-route-change-invalidates-old-activity=PASS | activity-a-after-owner-route-change-current=PASS' activityOccurrences='activity-a1-to-a2=1->3 sceneHandle=568105589213752216->568105589213752166 | owner-route-activity-a3-to-a4=7->11' routeEntry='routeAssetSame='True' sceneHandle='568105589213752294->568105589213752140' unloadObserved='True' unloadedHandle='568105589213752294' reloadObserved='True' reloadedHandle='568105589213752140' routeSceneReloaded='True' initialLifecycleEntered='True' currentLifecycleActive='True' currentLifecycleContextAvailable='True' currentLifecycleEntered='True' currentLifecycleAssetSame='True' currentLifecycleContributionSame='True' lifecycleInstanceChanged='True' routeJoinInstanceChanged='True' activityObserverChanged='True' activityOccurrence='3->7' activityOccurrenceAdvanced='True' routeOccurrenceOrdinal='not-exposed-by-public-contract'' currentJoin='activity-a1-current:Joined/Admitted | route-a1-current:Joined/Admitted | activity-a2-current:Joined/Admitted | route-a2-current:Joined/Admitted | activity-a-after-owner-route-change-current:Joined/Admitted' stalePublicCalls='3/3' staleNoEffects='observed' staleEvidence='activity-a1-after-a-b-a:RejectedUnavailable,revision=13->13,destroyedUnityObject=True | route-a1-after-a-b-a:RejectedUnavailable,revision=19->19,destroyedUnityObject=True | activity-a-after-owner-route-change:RejectedUnavailable,revision=25->25,destroyedUnityObject=True' leaseValidation='separate-blocked-result' cleanup='BaselineRestored' cleanupIssue='' firstCause=''
[QA-IF-ADR-046-I4.2-LEASE] scenario='IF-ADR-046-I4.2-SCOPED-BINDING-LEASE' status='Blocked' verdict='BLOCKED' cases='0/3' blockedChecks='3/3' details='activity-a1-after-a-b-a: destroyed-object guard returned RejectedUnavailable before lease validation | route-a1-after-a-b-a: destroyed-object guard returned RejectedUnavailable before lease validation | activity-a-after-owner-route-change: destroyed-object guard returned RejectedUnavailable before lease validation' cleanup='BaselineRestored'
```

The required I-08 consumer scenario terminal set is now present in the
Project Owner's supplied results. The eight named I4.2 OBSERVABLE cases remain
reported PASS; the three repeated stale calls are not an independent pass and
do not establish lease validation. The I4.2 LEASE lane remains BLOCKED 0/3.
I-08 still requires the execution source identity to be tied to these
user-supplied logs.

The earlier agent-launched Unity attempt ended before Play Mode because of
Licensing Client IPC; this is an environment block, not an IF-ADR-042 failure.
The settings asset was unchanged during that earlier attempt. A prior full
worktree `git diff --check` reported whitespace in Unity `.meta`/scene YAML and
generated `obj` metadata; the tracker-only check passes. I-08 migration and
API Governance EditMode evidence are present (including the user-reported
357/357 QAFramework suite). The Project Owner supplied terminal lines are now
retained above, including I4.2 OBSERVABLE PASS 8/8. Raw Editor logs/XML, the
Unity version and exact executed Framework source identity are still missing.
I-08, dependent workpackage certification and Phase 2 remain open. Release
remains **NO-GO**.

### Wave 3/4 — I-03/I-04 implementation checkpoint (2026-10-13)

The controlled Host stop now routes joined/leaving Slots through canonical
Session Player Leave, clears an active Activity through GameFlow after Player
release, clears Session Camera Assignments, restores PlayerInput camera and
Output participation, and tears down the Output topology before releasing
Persistent Content. A pre-commit rejection keeps the same Host and owners
available for retry. Activity projection now follows `DestinationAuthoritative`
after committed clear failures, matching Route and Activity request projection.

Camera Assignment Clear/Replace now transfers committed Occurrences into an
exact pending-cleanup ledger before releasing Subject fallback ownership or
destroying roots. Controlled Host stop waits for that ledger to drain. Output
Session, topology and materialization teardown now return failures and retain
their live owners for retry; Player Camera integration retains exact
PlayerInput/Output receipts until physical cleanup is confirmed. The Editor
regression `ControlledStopClear_ReleasesEveryActiveAssignmentBeforeOwnerDisposal`
was added, but has not executed on this source cut.

I-04 now has a canonical shutdown-owned Route exit on the existing Route
Lifecycle owner. The Project Owner's 2026-10-13 ruling preserves the Primary
Scene loaded and active, releases Framework composition scopes, and unloads
only owned additive Route scenes; the decision is recorded in IF-ADR-001
Amendment 001-A and the Gate A v2 record. Route content callbacks, spatial
entry, Resettable/Stable Object Binding owners, additive release, scene-scope
release and Route root removal retain stage receipts for retry. Route authority
and `RouteExitedEvent` clear only after blocking stages complete. The Host
regression now asserts that a later Persistent Content rejection retains no
Route authority and preserves the exact active Primary Scene. Unity execution
remains pending.

The current Route-exit source cut statically compiled all 920 core Runtime C#
sources against 305 existing references with exit 0; `Runtime/Audio` was
excluded per its separate asmdef. The `PersistentContent.TestComponents` probe
and `FrameworkRuntimeHostControlledStopTests` Editor fixture also statically
compiled with their declared assembly identities. This is compiler evidence
only: NUnit, Unity Editor/Play Mode and QA scenarios were not executed, so no
runtime PASS is claimed.

Pause cleanup is already integrated into canonical Activity exit. The controlled
stop Editor regression now pauses at a non-default `Time.timeScale`, forces a
later Persistent Content release rejection, and asserts that Pause is Running
and the captured scale is restored before the same-Host retry. This regression
has not executed because Unity Licensing IPC is unavailable.
I-05's Activity-clear projection correction is implemented from the explicit
post-commit result path, but its integrated fault-injection regression remains
unexecuted; I-05 is not closed.

Static C# compilation of the current core Runtime sources passed using the
available MSBuild compiler and Unity `6000.5.0f1` reference assemblies; the
separate `Runtime/Audio` assembly was excluded according to its asmdef boundary.
`git diff --check` returned exit 0 in Framework and QAFramework. The existing
generated Rider `.csproj` was stale (229 of 1,065 source paths were absent), so
it is not a valid project-level result; the temporary static project filtered
those paths and compiled the current Runtime inventory instead. Unity Editor,
EditMode, Play Mode and QA scenarios were not executed for this checkpoint.
The latest Unity batch attempt is BLOCKED by Licensing Client IPC refusal; do
not count earlier 351/351 Editor results as validation of these later changes.

I-03/I-04/I-05 remain open and no Phase 2 group is closed. I-04 still needs
Unity execution of its Route-exit and retry regression; integrated retry
fixtures, fresh package NUnit execution and QA/consumer evidence remain
outstanding. Release stays **NO-GO**.

### Follow-up status and provenance check (2026-10-13)

The previously referenced Wave 1/Wave 2/I-08 NUnit XML and runner-log files are
not present at their recorded `QAFramework/Temp/` paths in the current
workspace. The counts above remain historical execution records from that
checkpoint; this check did not reproduce them, and they are not candidate-
specific evidence. Recover the originals or rerun the required lanes in an
authorized Unity session before using them to close a current gate.

Current consumer resolution is not an immutable-candidate certification:
QAFramework resolves the local Framework checkout (`file:`) whose package
metadata is still `1.1.0-preview.8`; FirstGame resolves OpenUPM
`1.1.0-preview.8`. PEGA exists at the mission path, but this session cannot
read its Git state or package resolution because access is denied. No consumer
has been shown to import the same immutable 1.1.0 candidate bytes. Phase 4
therefore remains pending.

This follow-up is status/provenance only. It does not change the approved plan,
reclassify historical counts, close I-01 through I-08, close Phase 2, or alter
the release disposition. No Unity execution was attempted in this verification:
the workspace `AGENTS.md` prohibits Unity build, tests, Play Mode, smoke and
batchmode. Runtime evidence therefore remains BLOCKED here.

### Execution follow-up — test fixture corrections and environment block (2026-10-13)

The focused Unity GUI result at
`QAFramework/Temp/IF-ADR-048-I03-fullstartup-gui.xml` and `.log` is **0/1**:
`FullStartupAndControlledStop_RetainExactRootsAndSameHostForReleaseRetry`
reached `FrameworkRuntimeHost.TryCreate` outside Play Mode, where Unity rejected
`DontDestroyOnLoad`. The fixture had enabled `DisableDomainReload` and
`DisableSceneReload` while yielding the default `EnterPlayMode` instruction
(`expectDomainReload: true`). The controlled-stop fixture now sets
`expectDomainReload: false` and asserts Play Mode before creating the Host. Its
scene builder also moves each participant root into the exact scene it saves;
the previous source did not explicitly do so. These are fixture corrections,
not verified Runtime fixes. The route-scene release rejection reported by the
preceding full-suite run is not reproducible from retained XML in this
workspace.

A later full QAFramework EditMode attempt against Unity `6000.5.0f1` terminated
before a test result was produced: Unity logged Licensing IPC refusal,
`Licensing initialization failed after 115.39s`, WMI assertions and a native
crash. Process exit was `-536870911`; the requested
`QAFramework/Temp/IF-ADR-048-final-editmode.xml` was not created. It is not a
PASS or a test failure. The earlier 353/355 count exists only in the prior
session transcript; its raw XML/log is absent from `QAFramework/Temp/` and it
cannot close a current gate.

I-05's post-commit Activity-clear result already carries destination authority
in the current source. Two focused NUnit cases were added under
`Tests/Editor/RouteLifecycle/ActivityCommitAuthorityProjectionTests.cs` for
post-commit no-Activity projection with Route/Session preservation and for
pre-commit non-authority. They have not compiled or executed in Unity here;
the broader I-05 GameFlow fault-injection/QA path remains unproven. The Host
fixture corrections and I-05 tests are therefore pending Unity validation.

No I-01–I-08 workpackage or Phase 2 group is closed by this update. Wave 1 and
I-02 implementations remain associated only with the historical counts above;
their raw results are still unavailable. I-08 QA migration is present, but its
required runtime scenarios remain BLOCKED. I-03/I-04 controlled shutdown and
integrated teardown remain BLOCKED on Unity/NUnit/QA evidence; I-05 remains
open pending fault-injection evidence. Phases 3–5 and publication remain
pending/NO-GO; no immutable candidate or same-artifact consumer certification
exists.

### User-run focused Unity follow-up — controlled stop and I-05 fixtures (2026-10-13)

The Project Owner supplied focused Test Runner output. The I-05 post-commit
projection test stopped in fixture construction because its in-memory
`ActivityAsset` had no valid `ActivityId`; the assertion did not reach state
projection. The Host controlled-stop output also showed that the Route-release
rejection probe was authored in the Route scene, while IF-ADR-040 discovers
dynamic participants from Persistent Content roots and retains them for managed
Scene scopes. The injected rejection therefore did not run. Its teardown then
called `StopAsync` again after the Host had already reached `Stopped`, and the
runtime retried cleanup against a terminal admission phase.

The test fixture now assigns valid Route/Activity IDs, puts the Route-release
probe under Persistent Content, asserts that the generated Game Application
retains a resolvable Startup Route/Primary Scene, and expects the intentional
controlled-stop rejection log. `FrameworkRuntimeHost.StopAsync` now returns
success for an already stopped Host, preserving repeated-stop idempotence. These
changes have not been rerun in Unity. The separately supplied
`FullStartupAndControlledStop...` output reported a Startup Primary Scene
preparation error with an empty scene label; the new asset assertions should
localize whether that is fixture resolution or runtime behavior on rerun.

`git diff --check` returned exit 0 after these edits. No Unity compilation,
NUnit rerun, Play Mode scenario, or QA evidence is claimed. I-03/I-04/I-05
remain open and the release remains NO-GO until the focused tests and required
runtime evidence pass on this source cut.

### User-run focused rerun — participant callback counts and Route fixture (2026-10-13)

The Project Owner supplied Unity Test Runner output for **354/357 passed**.
Both `ActivityCommitAuthorityProjectionTests` passed. The controlled Route
release test now reached its injected rejection and retry; its remaining failure
was the assertion expecting one callback although all three Persistent Content
participants correctly received the managed Scene release. The startup-failure
test likewise expected two participant callbacks after the fixture added the
third Persistent Content participant. Assertions now count the complete
three-participant callback set and separately verify the `route-scene` probe's
own first-attempt/retry calls.

`FullStartupAndControlledStop...` failed during `SetUp` because the generated
Route asset did not retain its Primary Scene path. The fixture now explicitly
marks SerializedObject edits dirty, checks the path immediately after authoring,
and verifies the reloaded Route asset after save/import. These changes are
unverified. The screenshot also showed **354 passed, 3 failed** overall; no
aggregate PASS is claimed. I-03/I-04/I-05 and Phase 2 remain open; release stays
NO-GO pending another focused Unity run and the required integrated scenarios.

### User-run follow-up — Route serialization and release-scope fixture (2026-10-13)

The Project Owner's next Unity run confirmed that `RouteAsset.PrimaryScenePath`
was correct immediately after authoring but empty after the fixture's broad
`SaveAssets`/`Refresh` cycle. The attached `FullStartup...` log also showed the
`second` probe rejecting the managed Scene release before the test reached its
intended Persistent Content Session-release failure. These are fixture/setup
issues; no Runtime behavior change is indicated by this output.

The Host fixture now serializes the Route fields together, saves the Activity,
Route and Game Application assets individually, imports the Route and
Application explicitly, and checks the serialized Route file before import as
well as the path and Activity reference after import. The scene save result is
asserted. Release rejection is now scoped: `second` rejects Session release,
while `route-scene` rejects managed Scene release. The existing `LogAssert`
expectations therefore exercise their intended shutdown stage.

`git diff --check` returned exit 0; it reported only existing LF-to-CRLF
conversion warnings. Unity compilation and NUnit rerun remain pending, so these
fixture corrections are unverified. I-03/I-04/I-05 and Phase 2 remain open;
release remains NO-GO.

### User-run confirmation — QAFramework EditMode suite (2026-10-13)

The Project Owner supplied a Unity Test Runner screenshot showing the full
QAFramework EditMode suite at **357/357 passed, 0 failed**. The
`Immersive.Framework.PersistentContent.Editor.Tests.dll` (24 tests) and
`Immersive.Framework.RouteLifecycle.Editor.Tests.dll` (8 tests) groups are
green in the screenshot, including the previously failing controlled Route
release/retry and startup/shutdown fixture groups. The expanded
`ActivityCommitAuthorityProjectionTests` node also shows both cases green.
This supersedes the prior 354/357 report for these test groups and confirms
their EditMode rerun passed; it does not close the corresponding workpackages.

This is user-reported execution evidence from the screenshot only: no raw XML,
runner log, exact package source hash, or candidate identity is attached. It
confirms this EditMode run and does not certify Play Mode scenarios, immutable
candidate provenance, consumer validation, or Phase 2 exit. I-03/I-04/I-05
remain open pending their remaining integrated evidence; release remains
NO-GO. The next execution dependency is Wave 2 I-08 runtime QA: run the
migrated IF-ADR-036, IF-ADR-042, IF-ADR-043, IF-ADR-044, both IF-ADR-046
scenarios, and the Player Session Join, Leave-Rejoin, and Multiplayer
Ownership scenarios in fresh Play Mode sessions; retain each complete terminal
line and preceding causal diagnostics. I-08 remains BLOCKED until these
user-run terminals are reviewed.

### Batchmode Play Mode attempt — environment BLOCKED (2026-10-13)

At the Project Owner's request, Unity `6000.5.0f1` was invoked against
QAFramework with `-batchmode -runTests -testPlatform playmode`. The first
attempt was rejected because the project was open in another Unity instance.
After the Project Owner closed that instance, the retry entered Unity startup
but did not reach test execution: the Licensing Client IPC channel was refused,
initialization timed out after 60 seconds, WMI assertions followed, and the
Editor crashed with exit code `-536870911`. The runner log is
`QAFramework/Temp/IF-ADR-048-playmode-batch-retry.log`; no result XML was
created. This is **BLOCKED environment**, not a fixture FAIL or PASS.

The resolved Framework test assembly definitions are under `Tests/Editor`
with `includePlatforms: Editor`; QAFramework has no separate Play Mode NUnit
assembly for the certifications listed above. Those certifications are
scene-driven QA components, not scenarios invoked by the standard
`-runTests -testPlatform playmode` lane. No such scenario was exercised by
this attempt. After the attempt, the
working tree showed `ImmersiveFrameworkSettings.asset` selecting
`GameApplication_QaIfAdr042` instead of the `QaIfAdr036` value present in the
pre-attempt status snapshot. This user/project setting was left untouched; its
change is not attributed to a test result.

## Phase 2 — Operational Integrity: initial assessment

This is an investigation and certification plan, not a Runtime defect report.
Its contract baseline is the Stable surface accepted for 1.1.0 under IF-ADR-047;
it does not introduce a generic compatibility or migration requirement for
pre-1.1.0 packages. Preserve IF-ADR-036's structural/operational readiness
split, IF-ADR-044's bounded availability contract and IF-ADR-046's bounded Join
closure and accepted evidence disposition.
Risk classes are kept separate: **Stable guarantee directly affected** means
failure could violate a published Stable contract; **indirect operational
risk** means a dependency or integration can impair the experience without
changing that contract; **Experimental-only gap** is outside the Stable claim
unless evidence shows otherwise; **post-release improvement** is not required
to satisfy the current Stable boundary. Existing Unity results below are
historical or user-reported at their recorded provenance; no tests were run for
this assessment.

| Priority / Stable group | Critical paths to assess | Existing automated coverage and QA evidence | Stable guarantee directly affected | Indirect operational risk | Experimental-only gap | Post-release improvement | Verifiable Phase 2 exit evidence |
|---|---|---|---|---|---|---|---|
| **P0 — Persistent Content** (`PersistentContentComposition`; part of Application authoring) | Successful bootstrap transfers exact roots to application lifetime; failed Session composition restores source roots; release on host shutdown; partial release failure, retry and repeated cleanup; scene identity/path resolution in Player build. | `Tests/Editor/PersistentContent/SessionCompositionReleaseTests.cs` covers failure aggregation/retry and repeated release; `PersistentContentSceneReferenceTests.cs` covers path/name and migration cases. Tracker records user-reported 194 EditMode passes and QA-045 partial 6/7; `FrameworkRuntimeHost.OnDestroy → ReleaseSessionScope` after successful full bootstrap remains explicitly uncovered. | Schema/scene reference and application-lifetime retention/release behavior in IF-ADR-045. The host-shutdown integration is a **material evidence gap**, not a proven Runtime defect. | Bootstrap/teardown ordering can strand roots or source scenes even if isolated release tests pass. | Player Admission discovery and unrelated scene lookup behavior remain outside this contract; do not change IF-ADR-040. | Additional supported Player-build/platform matrix beyond the release's declared support. | A test reaches successful full host bootstrap, destroys/shuts down the host, proves exact Session scope release, root ownership and source-scene outcome; injects release failure and proves retained retry authority; repeats shutdown without double release/orphans. Validate path resolution on the supported Player target. |
| **P1 — Player Join and availability** (13 Stable Player Participation types) | Join request through canonical Session authority; pre-commit and post-commit failure compensation across Session/Host; bounded public outcome; release of occurrence-scoped availability token; Leave cleanup interaction; retry without duplicate Slot/Host/Actor ownership. | `PlayerSessionJoinContractTests`, `PlayerSessionJoinBindingTests`, `PlayerSessionJoinTriggerTests`, `LocalPlayerProvisioningBridgeRollbackTests`, `LocalPlayerJoinOutcomeProjectionTests`, and `ActivityPlayerActorLeaveLedgerTests`. Recorded user reports include 101/101 Player Participation, IF-ADR-044 8/8 with `BaselineRestored`, and IF-ADR-046’s accepted partial-provenance Join closure. | Bounded Stable Join request/outcome and exact token-specific availability block/release (IF-ADR-044/046). Preserve the accepted IF-ADR-046 evidence disposition; this assessment does not reopen it. | Experimental Session/Leave/Actor lifecycle failures can affect downstream cleanup while remaining outside the Stable Join signature. | Observer, general provisioning configuration, Leave, Actor selection/preparation and broad scoped access. Keep their current maturity and authority. | Broader Manager-Provisioned configuration/product workflow only if a concrete consumer requires it. | Targeted failure matrix proves the Stable result never reports false success, rollback evidence matches the same Session/Slot occurrence, cleanup releases only owned tokens, and retry does not duplicate admission. Record accepted IF-ADR-046 residuals separately from new candidate evidence. |
| **P1 — Camera assignment and Output** (12 Stable Camera types) | Output/rig composition failure; assignment activation; replacement candidate validation and commit; failed replacement preserving current occurrence; fallback coverage/reveal; dispose/session shutdown ordering; reentrant or repeated release. | `SessionCameraAssignmentRuntimeTests`, `SessionCameraAssignmentCompositionTests`, `CameraOutputStateTests`, `CameraOutputAuthorityBoundaryTests`, `CameraAssignmentIdentityTests`, and Player/Output integration tests. Tracker records QA-NEW-004 9/9 and IF-ADR-042/043 focused PASS evidence; it also records transactional Assignment failure paths and broader IF-ADR-038 recertification as still pending. | Stable per-Output authoring/composer and bounded Session Assignment command/consumer operations as scoped by Public-API and IF-ADR-038/039. | Camera integration can disrupt a working Output or Player camera even when the request API remains correctly bounded. | Split-screen, additional Outputs/Assignment topologies, Actor Subject and world-target surfaces beyond the accepted scope. | Additional camera layouts or presentation features without a current consumer requirement. | Inject candidate/activation/replacement/release failures and prove current Assignment/Occurrence preservation, no uncovered output gap, exact cleanup order and idempotent dispose for each Stable topology. Do not count broader Experimental topologies as required Stable coverage. |
| **P1 — Pause, Input and Gate posture** (37 Stable Gate/Pause/Input types) | Pause/Resume physical transaction; apply failure and rollback; restore failure retaining suppression/receipt; retry; binding replacement/release; adapter disable/destroy; gate recomposition and Action Map readback. | `Tests/Editor/Pause/PauseProductTransactionTests.cs` covers commit/rollback/retry/release cases; user-reported Pause EditMode 18/18. QA-IF-ADR-036 Play Mode 8/8 and IF-ADR-044 8/8 are recorded, with their specific boundaries. | Stable single-player Pause requests/results and physical PlayerInput gate posture/recovery. | A failed adapter restore can leave physical input unavailable; suppression must remain until restoration succeeds or the target ends. | Simultaneous active Pause + Transition Gate remains unsupported/uncertified; IF-ADR-036 records rejection of Pause during an in-progress transition. This is not a reason to weaken Stable Pause assertions. | Additional diagnostics/telemetry beyond status and retry evidence already required by the contract. | Fail each transaction boundary and verify logical posture, current map, enabled maps, input-active state, suppression/receipt ownership, retry, and cleanup. Confirm only supported Gate/Pause compositions are claimed; no admission/readiness changes from Gate-only changes. |
| **P2 — Application, Route/Activity authoring, GameFlow and serialized content** (6 Application/settings, including Persistent Content covered separately at P0; 9 Route/Activity authoring; 8 GameFlow) | Required boot validation and module construction; source scene load failure before/after commit; transition cancellation/supersession; post-commit failure reports actual authority; transition Gate terminal cleanup; serialized schema round-trip/unknown enum validation. | `RouteActivityTransitionObserverTests` covers observer projection, not full flow authority. `FlowTriggerCompositionTests` covers composition boundaries. QA-IF-ADR-036 and QA-NEW-002 provide reported transition compositions; tracker reports 310/310 source-cut EditMode and QA-IF-ADR-036 8/8, without immutable candidate linkage. | Stable asset schema/intention and request/event surface. Stable GameApplication configuration must fail through the documented required gates; request results must not misrepresent committed authority. | Bootstrap and scene-transition failure can prevent consumers from using Stable authoring/request contracts. | Activity readiness, Loading/Transition presentation, `TransitionGateMode` behavior and Player projection remain Experimental; preserve IF-ADR-036 semantics and do not make them Stable by this validation. | More authoring diagnostics or transition presentation conveniences outside existing guarantees. | Add/identify focused checks for serialized round-trip and invalid values; exercise request accepted/rejected/superseded and pre-/post-commit failure; verify exact committed definition, terminal Gate cleanup and no false success. Separate stable asset schema proof from Experimental behavior claims. |
| **P2 — Progression Save** (13 Stable storage contract/value types) | Read/write/delete results across success, missing record, invalid payload and backend failure; idempotent delete/retry; payload/record/slot identity and format preservation. | IF-ADR-018 records historical B5 18/18 evidence including interruption/recovery; current Framework `Tests` contains no named Progression Save suite. Static QAFramework search found no Save runtime QA; its current Application fixtures disable Save. FirstGame references a future Persistence sample in planning documentation but no active Framework Save consumer was found in the inspected runtime/assets. The historical result is not candidate-SHA evidence. Built-in JSON/profile/runtime integration remains Experimental. | Stable `IProgressionSaveStore` method/value contracts; an incorrect result mapping or payload identity could break consumers. | A consumer backend can lose or duplicate data without changing Framework runtime authority. | Built-in JSON backend, Save profile/authoring and gameplay snapshot/autosave. | Additional built-in backends and high-level save workflows. | Establish current automated contract coverage for the Stable interface: deterministic success/failure mapping, retry/idempotence, and payload/identity preservation. Keep adapter-specific persistence guarantees outside the Stable claim unless separately accepted. |
| **P2 — Maturity metadata and typed identities** (2 governance metadata + 7 identity types; validation policy types are covered with Application) | Unknown status/config values fail according to policy; identity domain and exact-definition equality remain distinct; collision handling/serialization does not silently merge or regenerate identity. | Static status/API inventory and existing authoring/Camera/Player identity tests. No independent release evidence was run in this assessment. | Stable category vocabulary/metadata surface and typed identity contracts. | Incorrect identity interpretation can corrupt Route/Activity/Slot ownership across otherwise valid lifecycles. | Internal diagnostics and Experimental Actor/Session selection semantics. | Broader property-based collision or authoring usability checks where they do not cover an existing Stable promise. | Verify public enum values and metadata meanings; exercise domain mismatch, duplicate stable IDs, exact asset reference authority and fail-closed unknown configuration without silent regeneration. |

Phase 2 remains **in progress**. Its exit requires named source-revision evidence for all Stable guarantees and material lifecycle paths; every unresolved gap that directly affects a Stable guarantee, regardless of priority label, must be closed or explicitly risk-accepted by the responsible authority under IF-GOV-001 and the owning ADR. A reported aggregate pass count alone is insufficient. Experimental-only gaps stay excluded unless a causal path to a Stable guarantee is demonstrated. No phase beyond Phase 1 is marked complete by this assessment.

## Current Framework source cut — Pause physical restoration integrity

The Framework source removes `Runtime/InputMode`, including its former Stable
contracts, and places the remaining transaction evidence inside Pause. This
cut also makes Gate block status depend on current Action Map state, bounds
automatic projection attempts, and retains Pause release ownership and exact
receipts while restoration is recoverable. The decision and consumer migration
are recorded in [IF-ADR-005](../ADRs/IF-ADR-005-Input-Pause-Gate-and-Reset.md#2026-10-12-persistent-input-gate-failure-and-physical-release-amendment).
QAFramework resolves the local checkout and FirstGame resolves published
`1.1.0-preview.8`; neither has a direct InputMode source reference in the
inspected assets. The latest user-reported QA evidence for the current source
cut is recorded in the release-readiness gate above. This evidence has no raw
log or immutable candidate SHA and is not candidate-specific release
certification. Play Mode coverage outside the reported QA-IF-ADR-036 proof
remains separately scoped. PEGA resolves published `1.1.0-preview.8`; source
and GUID inspection for RESET-035-H found no removed Adapter references, but
consumer validation against this local candidate remains pending.

`PauseProductTransactionTests` coverage is reported as 18/18 for this source
cut. Activity-exit and Session Host recovery scenarios still require
Unity/QAFramework execution beyond the reported suites where applicable.

## Authority and status model

```text
Accepted ADRs    -> normative architecture
Governance       -> cross-cutting compatibility/product policy
Reconciliation   -> current technical alignment/certification
Tracker          -> current mutable delivery state
FIRSTGAME        -> Stage B real-consumer evidence
Archive          -> historical/non-authoritative execution history
```

A dated certification remains evidence for the boundary it executed. Later cuts add evidence; they do not retroactively relabel historical matrices.

## Public package distribution

The public OpenUPM graph is published:

| Package | Version | GitHub Release | OpenUPM |
|---|---:|---|---|
| `com.immersive.foundation` | `0.2.1` | [v0.2.1](https://github.com/ImmersiveGames/com.immersive.foundation/releases/tag/v0.2.1) | [package](https://openupm.com/packages/com.immersive.foundation/) |
| `com.immersive.logging` | `0.2.2` | [v0.2.2](https://github.com/ImmersiveGames/com.immersive.logging/releases/tag/v0.2.2) | [package](https://openupm.com/packages/com.immersive.logging/) |
| `com.immersive.pooling` | `0.2.1` | [v0.2.1](https://github.com/ImmersiveGames/com.immersive.pooling/releases/tag/v0.2.1) | [package](https://openupm.com/packages/com.immersive.pooling/) |
| `com.immersive.audio` | `0.2.2` | [v0.2.2](https://github.com/ImmersiveGames/com.immersive.audio/releases/tag/v0.2.2) | [package](https://openupm.com/packages/com.immersive.audio/) |
| `com.immersive.framework` | `1.0.2` | [v1.0.2](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.0.2) | [package](https://openupm.com/packages/com.immersive.framework/) |

Preview **`1.1.0-preview.8`** is published to GitHub Releases and OpenUPM. Its
archive is attached to [the GitHub Release](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.1.0-preview.8),
and OpenUPM resolves `.8` as the current preview. It depends on Foundation
`0.2.2`, Logging `0.2.3`, Cinemachine `3.1.7` and Input System `1.19.0`. The
`v1.1.0-preview.1` tag
stopped at signed-archive verification; no GitHub Release or OpenUPM publication
was created for it. Package import/compile and broader Camera/Player validation
remain pending.

### Preview `1.1.0-preview.8` publication record

- Source commit: `f01b0bf1c54ea2cbf8c47aac851a21355323ec83`; annotated tag
  `v1.1.0-preview.8` points to that commit.
- [Signed-release workflow run 38278260074](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/38278260074)
  completed successfully, including `upm pack`, archive content checks, GitHub
  Release upload and OpenUPM publication.
- OpenUPM resolves `1.1.0-preview.8` with repository revision
  `f01b0bf1c54ea2cbf8c47aac851a21355323ec83`. The GitHub Release asset and
  OpenUPM tarball were byte-identical: 1,714,369 bytes, SHA-256
  `6a8b268200251e536b431678acadeee05f0ae2181100a165814af8fef73efc1c`.
- Workflow verification confirmed the expected archive entries and presence
  of `package/.attestation.p7m`. The workflow does not perform an independent
  cryptographic signature-verification command; this record does not claim it
  did.
- Consumer installation validation remains **PENDING** until a Unity
  `6000.5.0f1` project confirms the exact resolved version, import/compilation
  without errors or signature warnings, and Framework initialization.

Registry dependency graph:

```text
com.immersive.framework 1.0.2
├── com.immersive.foundation 0.2.1
└── com.immersive.logging 0.2.2

com.immersive.audio 0.2.2
└── com.immersive.pooling 0.2.1
```

Distribution status: **1.1.0-preview.8 PUBLISHED / PENDING UNITY COMPILE/IMPORT VALIDATION**.

## Current Reset integration QA evidence

On 2026-10-06 the current RESET-035-B extensions were executed in Unity Play Mode. `QA-NEW-002` passed the controlled Activity readiness/rollback and owner-release path with `BaselineRestored`; `QA-NEW-003` passed Route A → B → new A with owner survival, exact lifecycle observations and `BaselineRestored`. Both ended with empty `firstDivergence` and `cleanupIssue`. This closes the integration execution gate represented by those two fixtures without relabeling older historical certifications.

## Current Reset source cut — RESET-035-H legacy Adapter removal

`UnityResetSubjectAdapter`, its independent ID/discovery/registration bridge,
and its Scene Lifecycle binding participant are removed. Resettable owner-aware
Route/Activity transactions remain the only subject registration authority;
ResetComposition, ResetTarget, ResetMembership, ResetRegistry, ResetExecutor
and existing capabilities remain. IF-ADR-035, Public-API, Reset Usage and the
Unreleased changelog record the deliberate breaking change and migration under
IF-GOV-001. Package version remains `1.1.0-preview.8`.

Static consumer inspection found no Adapter API reference or removed Adapter
component GUID in QAFramework, FirstGame or PEGA. QAFramework's one custom
`IUnityResettable` fixture was migrated off its obsolete `ResetParticipantId`
property. FirstGame's pre-existing settings/package-manager edits were
preserved. QAFramework resolves the local package checkout; FirstGame and PEGA
currently resolve registry `1.1.0-preview.8` and therefore do not compile the
candidate source cut.

The user reports Unity validation for this Adapter-removal cut: QAFramework
EditMode **306/306 PASS**, Reset EditMode **69/69 PASS**, `QA-NEW-002` Play Mode
**PASS**, and `QA-NEW-003` Play Mode **PASS**. This is manually reported
evidence; raw logs and an execution SHA were not supplied. FirstGame consumer
validation against an immutable candidate remains **PENDING**. At this
checkpoint PEGA used the registry package noted in the 2026-12-06 record; a
2026-12-07 inspection found its manifest/lock now pin tag v1.3.0, which still
does not import this local working checkout.

### Post-H consumer/import follow-up — 2026-12-07

The existing `planet-devourer` checkout resolves `com.immersive.framework`
from this exact local package path. Its batch import compiled successfully on
2026-12-07 (exit code 0); the existing Minimal Game scene serializes
`Resettable` and `ResetRequestTrigger`, and the inspected sample scene/guide
contain no removed Adapter references. `RESET-USAGE.md` records scenarios 1–8
as manually validated on 2026-10-02, before H, so the import proves
current-source compilation/asset recognition, not post-H runtime behavior.
Current package Reset tests passed 139/139 and a public consumer probe
compiled. The semantic 9-type family still exposes Experimental `Resettable`,
`ResetExecutionResult` and `ResetSelectionResolution` types; keep it
Experimental until that dependency boundary and a post-H runtime consumer
scenario are accepted. PEGA currently pins Framework tag v1.3.0 and does not
import this local checkout; no FirstGame checkout is present in this workspace.

## Current Player state

The Player target architecture is defined by IF-ADR-038 for Actor composition,
physical/spatial authority and Camera Subject identity, plus IF-ADR-024 for
Manager-Provisioned prepared Actor replacement. Scene-Provided authoring validation, transient
resolution and runtime adoption remain implemented; derived evidence and Player
Apply / Rebuild are removed.

```text
Local Player Host
└── ActorMount
    └── PlayerActorRuntimeHost
        ├── PlayerActorDeclaration
        ├── Actor occurrence root / physical state
        ├── ActorCameraSubjectAuthoring / ObservationTransform
        └── optional subordinate visual content
```

Current transaction split:

```text
Join
!= Actor Selection
!= Activity Actor Preparation
!= Physical Materialization
!= Prepared Actor Replacement
```

Current prepared Actor replacement public boundary:

```text
IPlayerSessionScopedAccess.RequestReplacePreparedActor(...)
  Manager-Provisioned V1 only
  same Player Slot / Host / PlayerInput / Session / Activity occurrence
  Actor A Prepared + GameplayReady
    -> release A contextual gameplay
    -> release A occupancy by exact preparation ownership
    -> replace A -> B
    -> establish B gameplay
    -> reconcile readiness
```

Current Player Actor identity boundary:

```text
AUTHORED / UNPREPARED
  PlayerActorDeclaration.actorId = empty

→ physical preparation establishes runtime occurrence identity

IDENTITY ESTABLISHED / PREPARING
  typed PlayerActorDeclaration.ActorId is valid

→ commit

PREPARED / COMMITTED
  physical preparation evidence retained
```

`PlayerActorDeclaration.ActorId` is runtime occurrence identity. It is not a persistent prefab/template identity. Ordinary persistent `ActorDeclaration` identity rules remain separate.

Current Player evidence and authority:

```text
QA-001 Slice 1 — Session / Join                    user-reported PASS 8/8; provenance pending
QA-001 Slice 2 — Leave / Rejoin / Actor occurrence user-reported PASS; provenance pending
QA-001 Slice 3 — Local Multiplayer / Input ownership user-reported PASS; initial cleanup FAIL retained
Full Player aggregate 25/25 and 27/27             dated historical records; not current runners
Manager 14/14; ADR-024 16/16                     dated evidence for earlier boundaries
Route 18/18; Activity 23/23                       dated bounded evidence; full recertification open
```

The QA-001 results are scoped evidence supplied by the user; no raw logs or
immutable Framework SHA were attached. They do not close full Player
recertification or alter maturity. See
[IF-PLAYER-FULL-RECERTIFICATION-2026-10-11](../Reconciliation/IF-PLAYER-FULL-RECERTIFICATION-2026-10-11.md)
for the single current coverage/maturity matrix and remaining gates. Dated counts
remain historical evidence only for the boundaries they executed.

### Histórico supersedido — Player Stable readiness (2026-10-11)

Esta fotografia é histórica e foi supersedida pela decisão Stable delimitada
IF-ADR-046, registrada abaixo e na linha 046 do status atual.

Static audit baseline: Framework `.7` HEAD `039223a39abfbe3bcf1c6f37c2d7764ad60834a8`; QAFramework HEAD `f00676563b5adfdc4c66323234c60a0a733c8217`; FirstGame HEAD `98a0c23ea33f11e721afe80161fe0aba8cb7acc7`. QAFramework and FirstGame resolve the local Framework path without an immutable lock SHA. Slices 1–3 remain user-reported, partial-provenance evidence, not current SHA-bound runs.

Manager-Provisioned Join remains Experimental. Latest user-reported Unity Test Runner result is EditMode **292/292 PASS**, PlayerParticipation **101/101 PASS**, zero failures, with partial provenance and no verified execution-byte association. User-reported I4 evidence is accepted proportionally as a composite: I4 minimal **1/1 PASS**, I4.2 OBSERVABLE **8/8 PASS**, both `BaselineRestored`; the independent I4.2 LEASE lane remains **BLOCKED 3/3** because destroyed-object guards can reject before lease validation. P1 (exact identity tuple captured by the real binder) and P2 (no canonical Join delegation by a stale real port) are not directly demonstrated by tests and remain supported by static review; they are recorded as residual risks, not PASS claims. The composite closes the I4 integration gate; it does not promote Stable or certify the API's full compatibility closure. FirstGame I5 and the QA scenarios have since migrated to `PlayerSessionJoinTrigger`; their user-reported validation remains partial-provenance evidence. See the [canonical Player matrix](../Reconciliation/IF-PLAYER-FULL-RECERTIFICATION-2026-10-11.md), [IF-ADR-046](../ADRs/IF-ADR-046-Stable-Manager-Provisioned-Player-Join-Boundary.md), Amendments 001/002, approved plan v3, and the QAFramework I4 record. Do not promote `IPlayerSessionScopedAccess` or adjacent Actor/Input APIs by association.

### Histórico supersedido — IF-ADR-046 antes da decisão Stable (2026-10-12)

O estado abaixo é preservado como registro histórico e foi supersedido pela
decisão de promoção delimitada Stable em
[IF-ADR-046](../ADRs/IF-ADR-046-STABLE-PROMOTION-DECISION.md), pela Amendment
003 e pela linha 046 do status atual. Não representa a maturidade vigente de
`PlayerSessionJoinTrigger`.

I4 é aceito por evidência composta com ressalvas: EditMode 291/291 (PlayerParticipation 100/100), I4 mínimo 1/1 e I4.2 OBSERVABLE 8/8, os cenários integrados com `BaselineRestored`; resultados reportados pelo usuário com proveniência parcial. I4.2 LEASE permanece BLOCKED 3/3 e P1/P2 não são apresentados como testes diretos: captura exata pelo binder e não delegação do port real obsoleto são sustentadas por revisão estática e permanecem riscos residuais conhecidos. Gatilhos de reabertura estão na [matriz canônica Player](../Reconciliation/IF-PLAYER-FULL-RECERTIFICATION-2026-10-11.md).

I5 foi implementado e a retirada foi registrada no Framework em `ca4b5bf6aea335b4c1816f9860ca3d1b29b0a1fb`. O usuário reportou EditMode 292/292 PASS, PlayerParticipation 101/101, QAFramework IF-ADR-042/043/044 22/22 PASS com cleanup 3/3 `BaselineRestored`, e replay de Slice 1 pós-correção 8/8 `BaselineRestored`; toda essa evidência tem proveniência parcial e não está associada a SHA/log/hash da execução. No FirstGame, o usuário observou Join/Leave/Rejoin funcionais no Local Multiplayer; Character Selection não tem validação manual independente.

Busca estática não encontrou consumidores operacionais das superfícies retiradas em Framework, QAFramework ou FirstGame. PEGA não contém referências legadas nos arquivos de projeto pesquisados, mas resolve `1.1.0-preview.7`, que não contém I3; portanto sua compatibilidade com este candidato não foi validada. O checkout PEGA existe, porém `git status` falha por configuração/estado de worktree inconsistente e não é declarado limpo.

O novo `PlayerSessionJoinTrigger` permanece Experimental. I4.2 LEASE continua BLOCKED 3/3 como histórico; P1/P2 permanecem riscos residuais sustentados por revisão estática. Pela [Amendment 002](../ADRs/IF-ADR-046-AMENDMENT-002-COMPOSITE-PHYSICAL-COMPENSATION-EVIDENCE.md), o gate de compensação física está **ACEITO POR EVIDÊNCIA COMPOSTA**, não como PASS Play Mode integrado. Proveniência vinculada ao candidato, import/compilação e execução FirstGame no mesmo SHA, e a decisão normativa sobre alcançabilidade de falha no commit Session permanecem pendentes. A revisão documental da closure Input System, versão, changelog e migração está concluída para esta API. Consulte a matriz Player e o registro de certificação do QAFramework.

### IF-ADR-046 — decisão de maturidade APPROVED (2026-10-12)

O reexame estático encerrou o gate condicional de falha do commit Session como **INALCANÇÁVEL pela boundary pública válida** nas premissas síncronas Unity descritas na [matriz canônica](../Reconciliation/IF-PLAYER-FULL-RECERTIFICATION-2026-10-11.md#15-if-adr-046--fechamento-da-alcançabilidade-e-preparação-da-decisão-stable-2026-10-12). Nenhuma fixture adicional é exigida; não é uma afirmação absoluta sobre mutações internas forçadas ou execução fora dessas premissas.

I4 e compensação física mantêm seus aceites compostos e ressalvas. O usuário reportou EditMode 292/292, PlayerParticipation 101/101, QA-PLAYER-SESSION-JOIN Slice 1 8/8 `BaselineRestored`, IF-ADR-042/043/044 22/22 e QA-PLAYER-LEAVE-REJOIN-OCCURRENCE PASS. O ZIP fornecido foi examinado e arquivado; o log bruto FirstGame e hashes dos membros foram verificados. Nenhum artefato registra SHA Framework/QA ou timestamp das execuções. HEADs atuais são snapshots de revisão, não proveniência retroativa.

**APPROVED — Player Join Stable.** IF-GOV-001 §§2 e 7 não proíbem uma exceção de evidência limitada à IF-ADR-046 que declare proveniência parcial e aceite risco sem mudar o significado de Stable. A [Amendment 003](../ADRs/IF-ADR-046-AMENDMENT-003-PARTIAL-PROVENANCE-ACCEPTANCE.md) foi aceita pela autoridade responsável e aplica-se somente à closure `PlayerSessionJoinTrigger`. A [decisão](../ADRs/IF-ADR-046-STABLE-PROMOTION-DECISION.md) registra a promoção delimitada. Os artefatos não vinculam as execuções a SHAs ou timestamps; hashes conferidos garantem integridade dos arquivos recebidos. I4 e a compensação física composta permanecem aceitos e não são repetidos.
Foundational Player sample evidence from FIRSTGAME FG-ADR-002 Revision 4 and the 2026-08-31 Scene-Provided reconciliation run:

```text
Getting Started / Scene Player  PROVEN
  LogicalActorsPrepared         READY / PASS
  GameplayReady                 READY / PASS
Player Provisioning             PLAY MODE PROVEN
```

Current sample migration and Play Mode evidence:

```text
Character Selection             IMPLEMENTED / INTEGRATED / MANUAL PLAY MODE PASS
Local Multiplayer               IMPLEMENTED / INTEGRATED / MANUAL PLAY MODE PASS
Character Selection Split Screen IMPLEMENTED / INTEGRATED / MANUAL PLAY MODE PASS
```

`GameplayReady` proves the current contextual gameplay projection over retained prepared Session Players. It does not by itself certify game-owned locomotion, camera composition, concrete gameplay input consumers or Presentation completeness.

## Current ADR status

| ADR | Architecture / package | Technical QA | Current disposition |
|---|---|---|---|
| 001 | ACCEPTED / RECONCILED / IMPLEMENTED | core evidence preserved; Editor startup isolation proven | current |
| 002 | ACCEPTED / RECONCILED / IMPLEMENTED | feature-owned | current |
| 003 | ACCEPTED / RECONCILED / IMPLEMENTED; ADR-023 structural reconciliation current | historical Player aggregate 27/27 + Manager functional 14/14; QA-001 Slices 1–3 user-reported | architecture current; full Player recertification open |
| 005 | ACCEPTED / RECONCILED / IMPLEMENTED | Input Gate / Restart / Pause certified | current |
| 006 | ACCEPTED / RECONCILED / IMPLEMENTED | technical Transition/Loading certified | Game Flow consumer PASS |
| 007 | ACCEPTED / RECONCILED / IMPLEMENTED | readiness policies certified | Game Flow consumer PASS |
| 008 | ACCEPTED / RECONCILED / IMPLEMENTED | feature-owned | persistent composition consumer evidence present |
| 009 | ACCEPTED / RECONCILED / IMPLEMENTED / TECHNICAL QA CERTIFIED | Contribution 3/3 + Visibility 2/2 + lifecycle 16/16 | current post-split contract |
| 010 | ACCEPTED / IMPLEMENTED | feature-owned | current |
| 011 | ACCEPTED / RECONCILED / IMPLEMENTED | readiness/progress certified | consumer proof PASS |
| 012 | ACCEPTED / RECONCILED / IMPLEMENTED | historical Player aggregate 27/27; QA-001 coverage in current recertification report | architecture accepted; current full Player certification open |
| 013 | ACCEPTED / EXPERIMENTAL / IMPLEMENTED / VALIDATED | QA-NEW-005 12/12 PASS post-IF-ADR-040; historical 44/44 retained | consumer gate PASS; maturity remains Experimental |
| 014 | ACCEPTED / IMPLEMENTED; Amendment 001 accepted and Experimental physical recognition implemented | Pre-amendment Project Owner report: QAFramework EditMode 491/491 with zero failures, including the Object Entry host-teardown regression; no raw NUnit XML or execution SHA supplied. Amendment 001 focused EditMode tests are authored but not run. | Amendment implementation's Unity import/compile and EditMode validation are pending; batchmode could not connect to Licensing and UPM resolution failed with `packages.unity.com` ENOTFOUND. No amendment PASS is claimed. PEGA manual consumer evidence for current local recognition is recorded in the 1.2.0 release entry; distributed-artifact installation remains unverified. |
| 015 | ACCEPTED / RECONCILED / IMPLEMENTED | public surface aggregate + Manager functional 14/14 are dated evidence; QA-001 Slices bounded | Observer/commands implemented; Player recertification open |
| 016 | ACCEPTED / IMPLEMENTED | historical Player aggregate 27/27; Slice 1 default-selection path user-reported | policies remain Experimental/current recertification open |
| 017 | ACCEPTED / RECONCILED / IMPLEMENTED | frame-rate matrices certified | current |
| 018 | ACCEPTED / RECONCILED / IMPLEMENTED | persistence/backend certifications | FIRSTGAME usability proof remains feature-owned |
| 019 | ACCEPTED / RECONCILED / IMPLEMENTED | historical aggregate + physical-lifetime certification | architecture closed; current Player recertification open |
| 020 | ACCEPTED / RECONCILED / IMPLEMENTED | ADR020-H + historical aggregate/certification | architecture closed; current Player recertification open |
| 021 | ACCEPTED / RECONCILED / IMPLEMENTED | historical Route 18/18 + Activity 23/23 + aggregate 27/27 | Model B architecture current; Player recertification for current occurrence boundary open |
| 023 | SUPERSEDED by IF-ADR-038; dated certification retained as evidence | Historical Manager/Scene-Provided evidence only | Optional visual-content lifecycle remains; Actor root owns spatial state |
| 024 | ACCEPTED / RECONCILED / IMPLEMENTED — Manager-Provisioned V1 | historical Full Player QA 16/16 including `actor-replace`; not rerun in QA-001 | `RequestReplacePreparedActor(...)` implemented; current replacement recertification open |
| 025 | ACCEPTED / IMPLEMENTATION STATUS OWNED BY PLAYER TRACK | feature-owned | Camera remains outside the Player input contract |
| 032 | SUPERSEDED / HISTORICAL | prior Camera QA/certifications remain historical only | superseded by IF-ADR-038 |
| 038 | ACCEPTED; current Assignment/Output model implemented | Framework EditMode 175/175; Camera Editor 78/78 PASS; QA-NEW-004 Session Camera 9/9 PASS; IF-ADR-039 GameFlow command consumer Play Mode PASS | broader IF-ADR-038 recertification remains separately scoped |
| 039 | ACCEPTED / IMPLEMENTED / TESTED / INTEGRATED / VALIDATED | Framework EditMode 169/169; RouteLifecycle 6/6; Camera 74/74; Route-scoped GameFlow Play Mode PASS | command boundary and migrated consumer proof closed |
| 041 | ACCEPTED / IMPLEMENTED / TESTED / INTEGRATED / VALIDATED | Framework EditMode 169/169; RouteLifecycle observer 6/6; GameFlow `Hub -> A -> B -> A -> C -> B -> Hub` Play Mode PASS | one Route-scoped adapter in `SCN_GameFlow_Basic`; ActivityFlow remains authority |
| 042 | ACCEPTED / IMPLEMENTED / QA CERTIFIED | Dedicated QAFramework Play Mode certification PASS 7/7 on 2026-10-07 with `BaselineRestored`; Local Multiplayer manual consumer validation PASS 2026-10-06; Camera Editor 78/78 PASS (test sources, execution scope recorded separately) | focused SharedGroup gate closed; broader IF-ADR-038 recertification remains open |
| 043 | ACCEPTED / IMPLEMENTED / TESTED / INTEGRATED / VALIDATED | Individual Output participation manually validated; Framework EditMode 175/175, Camera 78/78, PlayerCameraOutputIntegration 3/3, SessionCameraAssignmentRuntime 37/37; focused QAFramework 7/7 PASS on 2026-10-07 with 10/10 monitored frames covered and `BaselineRestored` | focused physical-participation gate closed; broader IF-ADR-038 recertification remains separate |
| 044 | ACCEPTED / IMPLEMENTED / INTEGRATED / VALIDATED | Public occurrence-scoped block/release token, Session-lifetime composition, canonical input adapter projection and Leave cleanup; QAFramework IF-ADR-044 **8/8 PASS** with `BaselineRestored`; `PlayerGameplayAvailabilityBlockTrigger` manually validated in Local Multiplayer on 2026-10-08 for P1/P2 Block/Release, independent ownership, teardown cleanup and Pause composition | current; gameplay turn/active-player cycling remains consumer-owned and outside Framework scope |
| 045 | ACCEPTED / D IMPLEMENTED / D2 STATIC AUDIT COMPLETE / D4-D5 TEST FIXES IMPLEMENTED / D7 PARTIAL QA CERTIFICATION 6/7 / D8 PACKAGE-LEVEL / D9 EDIT MODE RESULTS USER-REPORTED / D10 DOCUMENTS RECONCILED | Persistent Content uses path/name, explicit idempotent migration and path-driven Scene Picker; runtime retains source roots through Session composition before application-lifetime transfer. D7: Prepare/cleanup PASS, scoped migration 4/4 PASS, and six runtime checkpoints PASS including exact unload/root transfer, Route/Activity transitions, and Route A baseline restoration; Session shutdown/release remains BLOCKED, so QAFramework stays 6/7. D8 assigns that internal Session release contract to PACKAGE-LEVEL tests because consumers have no supported shutdown request/result. D9 source adds release-failure aggregation/retry, participant-clear, root-survival and repeated-release assertions. D10 records the user-reported Unity Edit Mode result: 194 passed, 0 failed, 0 ignored; named evidence: `SessionCompositionReleaseTests` PASS, Audio 5/5, `PersistentContentSceneReferenceTests` 12/12. | Implemented, test source, reported execution and Play Mode evidence are distinct; this is not full IF-ADR-045 certification. `FrameworkRuntimeHost.OnDestroy → ReleaseSessionScope` integration remains uncovered. Package transfer Edit Mode regression, other ADR-045 gates, four legacy QA setup references, Standalone/WebGL Player Build validation and independent reproduction of the consumer incident remain pending. Do not change QAFramework 6/7 or rewrite the approved plan; it directs progress records to this tracker. |
| 046 | ACCEPTED — bounded Player Join closure APPROVED Stable; I1/I2/I3 implemented; public entrypoint retirement committed; I4 accepted by composed evidence; physical compensation accepted under Amendment 002; partial provenance expressly accepted under Amendment 003 | Only `PlayerSessionJoinTrigger` and the explicitly listed Join contract closure are Stable; Session/Slot/Actor/Leave/participation/readiness, broad scoped access and the Framework remain at their separately declared maturities | See [Stable-promotion decision](../ADRs/IF-ADR-046-STABLE-PROMOTION-DECISION.md), convergence audit and [canonical Player matrix](../Reconciliation/IF-PLAYER-FULL-RECERTIFICATION-2026-10-11.md). Preserve the accepted residuals and provenance scope recorded there; this bounded decision does not promote adjacent APIs or the Framework. |
| 047 | ACCEPTED — 1.1.0 first official Stable baseline; forward SemVer policy | No Runtime behavior; per-contract maturity unchanged | Stable 1.1.0 publication completed and verified; see the first Stable release readiness section. |
| 048 | ACCEPTED — ordered 1.1.0 Stable readiness roadmap | No Runtime/API behavior; no maturity changes | Phases 1–5 closed for the published 1.1.0 release; see the first Stable release readiness section. |
| 049 | ACCEPTED / EXPERIMENTAL / PUBLISHED in `1.2.0-preview.2` | Project Owner reports 11/11 PASS for `Immersive.Framework.ActorReferences.Editor.Tests` in Unity EditMode. Source `d588e1c481692393360e93962cd587fe60a031d3`, tag `v1.2.0-preview.2`, workflow [#22](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/38998090165) succeeded; Stable promotion job was skipped. [GitHub Release](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.2.0-preview.2) is a prerelease with `com.immersive.framework-1.2.0-preview.2.tgz`, SHA-256 `af3408453bd238f9ed8f0f786419c729eb8cd65fae5f07026b1c1da0e3d816c5`. OpenUPM status: `succeeded`, signed, published version `1.2.0-preview.2`; downloaded registry tarball SHA-256 matches the Release asset. | At preview.2 publication, PEGA consumer integration was pending; current local-source manual recognition evidence is recorded in the 1.2.0 release preparation above, while validation against a distributed candidate remains unverified. See [Actor Occurrence References](../../Guides/Actor-Occurrence-References.md). [Amendment 001](../ADRs/IF-ADR-049-AMENDMENT-001-SCOPED-ON-DEMAND-OCCURRENCE-QUERY.md) (scoped on-demand query role) is **ACCEPTED** 2026-10-31 by the Project Owner; architecture review CLEAR with adjustments A1–A3; [implementation plan v1](../Plans/IF-PLAN-ADR-049-AMENDMENT-001-SCOPED-OCCURRENCE-QUERY.v1.md) **APPROVED** 2026-10-31; Q01 contract clarifications recorded (amendment §8). Q02 **EditMode PASS** (owner-reported 480/480, ActorReferences 28/28). Q03 Public API, guide, metadata coverage and changelog delivered. Manual Play Mode checklist steps 8–11 **PASS** and EditMode **481/481** including metadata coverage, all owner-reported on 2026-11-01. **Q03 evidence complete**; the only open acceptance item is the tested Framework revision, which was not reported (see Q03 closure entry). PEGA consumer validation against a resolved candidate package (Amendment §6.7) remains a separate task. No maturity change. |
| 050 | ACCEPTED — FUTURE ARCHITECTURE; PLAN v1 APPROVED; D00–D08 COMPLETE; FRAMEWORK PREVIEW 1.2.0-preview.3 PUBLISHED | Target accepted 2026-10-17; [contract migration](../Reconciliation/IF-ADR-050-ACCEPTED-TARGET-CONTRACT-MIGRATION-2026-10-17.md) and [reconciliation crosswalk](../Reconciliation/IF-ADR-050-ACTOR-LIFECYCLE-COMPOSITION-RECONCILIATION-2026-10-17.md) recorded. D01 changes only the existing managed visual release order. D02 shifts Player occurrence-ID issuance to physical preparation commit and preserves physical resolver availability semantics; M02 keeps `ActorId` with the logical Actor across root replacement unless an explicit logical switch is requested. Its identity-policy request remains Experimental and non-serialized. D05 adds a task-gated scoped API that targets only the exact current physical Actor; no Stable schema changed. D06 postcommit Gameplay/Camera reprojection, retired-A cleanup and selection recovery proofs are complete. The Project Owner's 2026-10-18 QAFramework EditMode result reports 430/430 passed, 0 failed, including Composition 16/16 and Camera 99/99; this closes D07's focused EditMode acceptance at owner-reported provenance. D08 package, test, publication and authored-data migration gates close at the boundary recorded in the D08 closeout below. | [IF-ADR-050](../ADRs/IF-ADR-050-Actor-Occurrence-Lifecycle-Authority-and-Commit.md) / [IF-SPEC-050](../Specifications/IF-SPEC-050-Actor-Lifecycle-Participation-and-Composition.md) accepted target. [Implementation plan v1](../Plans/IF-PLAN-ADR-050-ACTOR-COMPOSITION-AND-OCCURRENCE-LIFECYCLE.v1.md) is **Approved — implementation task-gated**. [D00 baseline](../Reconciliation/IF-ADR-050-D00-IMPLEMENTATION-BASELINE-2026-10-17.md) completed at `086efe9cd5f5aa3b52d3e0757c4fe2a7c25f617b`. The Project Owner explicitly authorized Framework preview `1.2.0-preview.3` publication on 2026-10-18; this supersedes the earlier hold for that Framework preview only and does not promote Stable contracts. |
| 051 | ACCEPTED — single-Profile architecture; prior G01–G04 implementation has owner-reported 467/467 evidence; current API correction awaits Unity confirmation | IF-ADR-051 now defines `GroupProfile` as the sole Group authoring asset and `GroupId` as its only identity. The prior Unity result applies only to the earlier API shape; no Unity validation was run for this correction. | Framework Core owns explicit runtime Group creation, lifecycle and membership by `ActorId`; PEGA owns its Gangue knowledge and sharing policy. Current API and migration state are recorded in the correction entry below. The approved plan v1 remains historical and unchanged. |

## IF-ADR-049 Amendment 001 — Scoped occurrence query — plan approval and Q01 — 2026-10-31

**Plan approval:** The Project Owner approved [IF-PLAN-ADR-049-A001 v1](../Plans/IF-PLAN-ADR-049-AMENDMENT-001-SCOPED-OCCURRENCE-QUERY.v1.md) on 2026-10-31 as an immutable, implementation task-gated route. Only its status metadata changed on approval. **Exact approved plan SHA-256:** `5FB42393CEB24DE971BBA66D3BB2C76F346FB6005BB8FFB8A89A8DB79A09422A`.

**Q01 — Contract clarifications:** Complete (documentation only). Appended §8 *Clarifications* to [Amendment 001](../ADRs/IF-ADR-049-AMENDMENT-001-SCOPED-ON-DEMAND-OCCURRENCE-QUERY.md). §1–§7 and the accepted decision are unchanged.

- **A1:** §8.1 defines anchor delivery as the `ActorOccurrenceReferenceRuntime` owner pipeline (register/commit/rollback/release), not the scene lifecycle participant. It states one binding path, rejection of a second owner or an unsupported scope, and an unchanged observation binding.
- **A2:** §8.2 adds the plan's `Stale` text for exact selectors, including transient inactivity and compensable scope suspension, and states that `Stale` is not end of life. It narrows §2.5/§7 transient `Unavailable` to non-exact selectors. The resolver is unchanged and M04 stays deferred.
- **A3:** §8.3 ties §2.3.5 to two things: an unconditional anchor unbind on owner rollback/release, and host-teardown invalidation independent of owner release. It also documents the existing Session release ordering.

**Baseline:** Framework `master` at `efed6b2`, package `1.2.0-preview.4`. The source rows in plan §1 were re-read and still match.

**Static evidence:** the diff touches only the amendment (append-only), this tracker and the plan status metadata/README. There are no `Runtime/`, `Editor/` or `Tests/` changes. Doc-only: no Unity compile/import or smoke is required. PEGA was not modified.

**Next eligible task:** Q02 (anchor, owner pipeline, host invalidation and tests) may be issued separately. It has not started.

## IF-ADR-049 Amendment 001 — Scoped occurrence query — Q03 closure — 2026-11-01

**Status: Q03 evidence complete — every result below is owner-reported.** No agent ran Unity, per the plan. The step 9 and step 10 details are in their own entries below and are not repeated here.

| Plan checklist item (§Q03) | Guide step | Result | Evidence (owner-reported, 2026-11-01) |
| --- | --- | --- | --- |
| 1. `ActorOccurrenceReferenceBinding` unchanged | 8 | PASS | In PEGA Play Mode, the existing observer bindings (Activity content P1/P2 bindings and the NPC root bindings) kept working, including NPC perception and GOAP behavior. This is behavioral evidence through the consumers; no bind-moment log was captured. |
| 2. Session anchor | 9 | PASS | `Unavailable` at `Awake` (unbound), `Unavailable` once bound without P1, then `Resolved` `actor-occurrence:3` with owner Session. |
| 3. Route/Activity anchors and a retained C# holder | 10 | PASS | All three holders resolved P1. After the Activity release (F9) and the Route release (F10), the Activity and Route holders returned `Unavailable` with the unbound diagnostic. The Session holder logged no change. |
| 4. Host teardown with a retained C# holder | 11 | PASS | A static plain C# holder retained the Route and Activity queries, each `Resolved` before exit, with no transition requested. Read on `EnteredEditMode` after Play Mode exit, both returned `Unavailable` with the exact diagnostic "Actor occurrence query is not bound to a committed Framework owner." Both readings belong to capture run `6b6c510d`, and no exception was reported. In a second Play Mode session, all three queries resolved P1 again. |

**Why step 11 isolates host invalidation:** on quit or destroy, `FrameworkRuntimeHost` releases only the Session owner (`ReleasePersistentContentScope`). Route and Activity owners are released only by transitions. So for the two retained holders, the unbound diagnostic can come only from `InvalidateQueryAccess`, not from an owner release. A missing capture, a Domain Reload or a holder that was not `Resolved` before exit would be logged as INCONCLUSIVE instead of PASS. The Session anchor was deliberately excluded from this check.

**EditMode:** the Project Owner reports **481/481 passed**. That is the 480 Q02 tests plus `FrameworkApiStatusMetadataTests.ActorOccurrenceQueryContracts_AreExperimentalAndListedInPublicApi`. No NUnit XML was attached.

**Provenance and limitations:**
- All evidence is the Project Owner's report of Unity Console and Test Runner results. No log files, XML or Unity version were attached, and no agent executed or observed these runs.
- The Play Mode steps ran in the PEGA consumer project against the local Framework source checkout, using temporary validation objects only. This is Q03 Unity confirmation, not the Amendment §6.7 PEGA consumer validation against a resolved candidate package.
- **Revision gap:** the plan's Q03 acceptance asks for results "with revision", and no tested revision was reported. Runtime and test sources on `master` are unchanged since Q03 commit `e3ff569` (later merges are tracker-only). However, the local checkout's `master` was observed at `9af647d`, a commit that is not on `origin`, so the exact bytes under test cannot be attributed from here. Q03 is closed in evidence but remains formally open until the Project Owner confirms the revision (for example, the local checkout's commit and clean status) or reruns on a pushed revision.

## IF-ADR-049 Amendment 001 — Scoped occurrence query — Q03 manual step 10 — 2026-11-01

**Status: Step 10 PASS — manual Play Mode validation reported by the Project Owner.** It ran in the PEGA consumer project against the local Framework source, using temporary, isolated demonstration objects. Owner-bound `ActorOccurrenceQueryBinding` anchors were placed in Route content (`MissionRoute.unity`) and Activity content (`MissionActivityContent.unity`, under an existing content root). A small hand-off component passes each anchor's `IActorOccurrenceQuery` to a Session-lifetime probe, which keeps it in a plain C# holder. The probe queries P1 by Player Slot every frame and logs only state changes through the canonical logger. Activity exit and Route exit used the official `ActivityRequestTrigger.ClearActivity` and `RouteRequestTrigger`. PEGA has a single Route, and requesting the active Route is ignored by contract, so the Route exit used a temporary validation `RouteAsset` whose primary scene is the existing empty Result content scene. No Framework Runtime, contract or lifecycle code and no PEGA gameplay was changed.

Owner-reported results:
- **Frame 10:** the Session, Route and Activity holders all resolved P1 as `actor-occurrence:3`.
- **Frame 404:** after F9 (`ClearActivity`), the Activity holder returned `Unavailable` with "Actor occurrence query is not bound to a committed Framework owner." `ClearActivity` completed `Succeeded` at frame 406.
- **Frame 1535:** after F10 (Route exit), the Route holder returned `Unavailable` with the same diagnostic. The Route transition completed `Succeeded` at frame 1538.
- **Session holder:** no state change was logged after either transition. Because the probe logs only changes, this means it stayed `Resolved` on `actor-occurrence:3`.

**Provenance and limitations:** owner-reported Console evidence, with no Framework revision hash, Unity version or log file attached. The Session result is inferred from the absence of a change log rather than from a logged per-frame value. The holder invalidation was observed on the frame the request was submitted, before the transition reported completion. This is consistent with owner release unbinding anchors first. The first attempt placed the Activity anchor as a separate scene root, and it did not appear in Play Mode for a reason that was not confirmed. The Framework collects all Activity content roots, so the anchor was moved under an existing content root. Later Q03 results are in the Q03 closure entry. The temporary PEGA demonstration is to be removed after Q03 manual validation.

## IF-ADR-049 Amendment 001 — Scoped occurrence query — Q03 manual step 9 — 2026-11-01

**Status: Step 9 PASS — manual Play Mode validation reported by the Project Owner.** It was run in the PEGA consumer project, which resolves the Framework from the local checkout (`1.2.0-preview.4` source). The validation used a temporary, isolated demonstration. A root object in PEGA `PersistentContent.unity` carries an `ActorOccurrenceQueryBinding` and a read-only probe. The probe receives the `IActorOccurrenceQuery` by explicit hand-off and queries P1 by Player Slot from `Awake` and then every frame, logging only changes through the canonical logger. No PEGA gameplay, Framework contract or lifecycle code was changed.

Owner-reported results:
- **Frame 3, `Awake`:** `Unavailable`. The anchor was not yet bound; the Session owner had not committed.
- **Frame 5:** `Unavailable`. The anchor was bound, but P1 had no physical occurrence yet.
- **Frame 10:** `Resolved`. Occurrence `actor-occurrence:3`, Player P1, owner Session.

**Provenance:** owner-reported Console evidence. No Framework revision hash, Unity version or log file was attached. Later Q03 results are in the Q03 closure entry. The temporary PEGA demonstration is to be removed after Q03 manual validation and is not part of the Framework.

## IF-ADR-049 Amendment 001 — Scoped occurrence query — Q02 EditMode evidence and Q03 — 2026-10-31

**Q02 EditMode evidence (owner-reported):** after the test corrections were merged (master `7f79130`), the Project Owner reports a Unity EditMode run of **480/480 passed, 0 failed**. This includes `Immersive.Framework.ActorReferences.Editor.Tests` **28/28**, with all 16 `ActorOccurrenceQueryTests`. The report did not include the tested revision hash, an NUnit XML file or the Unity version. This is **EditMode evidence only**: it does not cover Play Mode, the real host composition path, or `FrameworkRuntimeHost` teardown wiring.

**Known limitation (unchanged):** `OwnerRelease_UnbindsAnchorBeforeCompositionCleanup` proves ordering only. Anchors are observed unbound while composition cleanup runs. A real composition-cleanup **failure** was not reproduced, because no deterministic EditMode path exists without a test seam. The guarantee that unbinding does not depend on the cleanup result rests on that ordering plus code review.

**Q03 — Product/API closure (documentation and metadata):**
- `Public-API.md`: new Experimental row for `IActorOccurrenceQuery` and `ActorOccurrenceQueryBinding`. It covers lifetime, hand-off, read-only/no-notification behavior, owner = lifetime only, exact-selector `Stale`, and per-event cost.
- `Guides/Actor-Occurrence-References.md`: a new *Query on demand* section covers observation vs query, anchor authoring, the hand-off example, the semantics including the Amendment §8.2 `Stale` text, Session release ordering, physical ≠ authorization, and cost. The contract paragraph now points to it. Manual validation steps 8–11 are added.
- `FrameworkApiStatusMetadataTests.ActorOccurrenceQueryContracts_AreExperimentalAndListedInPublicApi` checks Experimental metadata and the Public API listing. This is a new test and has not been run in Unity.
- `CHANGELOG.md` *Unreleased* entry. No version change and no package publication.

**Manual confirmation (owner-run, Play Mode)** — all four steps were later reported PASS; see the Q03 closure entry (2026-11-01):
- Guide step 8: binding discovery is unchanged (`OnSceneAvailable` only).
- Step 9: Session anchor is `Unavailable` before commit and `Resolved` after.
- Step 10: Route/Activity anchors bind at commit; a plain C# holder gets `Unavailable` after Activity exit and Route release, while the Session anchor keeps resolving the Session Player.
- Step 11: host-teardown invalidation without owner release.

The new metadata test was later reported passing within EditMode 481/481 (Q03 closure entry). PEGA consumer validation remains a separate step (Amendment §6.7).

## IF-ADR-049 Amendment 001 — Scoped occurrence query — Q02 test corrections — 2026-10-31

**Status:** Q02 remains **PENDING UNITY VALIDATION**. The approved plan is unchanged.

**Owner-reported Unity result (merged Q02, `8c6ea92` via master `3bc5423`):** `Immersive.Framework.ActorReferences.Editor.Tests` ran 27 tests. 25 passed and 2 failed. Both failures were test preparation/isolation defects. Neither was a Runtime defect, and Runtime is unchanged.

- **`OwnerRelease_UnbindsAnchorBeforeCompositionCleanup`:** `TryOpenCompositionContribution` reported "Static Actor composition access is not bound to an active Framework composition." Static owner-registered publications receive composition access from `ActorOccurrenceReferenceSceneLifecycleParticipant.OnSceneAvailable` (`publisher.BindRuntime`), and owner commit alone does not provide it. The test skipped that official step. It now composes the publication root through the participant (as `StaticActivityActorContributionRestoresAdoptedVisualAndRejectsAfterOwnerRelease` does), asserts that the anchor's owner comes from commit and not from the participant, and releases the scene scope at the end.
- **`Query_DoesNotDispatchChangedOrMutateObservedBinding`:** the observer was bound before owner commit and kept its `Unavailable` result, because static commit does not refresh consumers. The test subscribed to `Changed` and then read `observer.Current`, which re-resolves and legitimately dispatched `Available` from the observer's own read. The observer state is now settled before subscribing. No notification is recorded across the queries. A second observer read afterward also dispatches nothing, which proves the queries mutated no observed state.

**Repeat in Unity:** the full `Immersive.Framework.ActorReferences.Editor.Tests` suite (expected 27/27). This covers the two corrected tests and the regression. No PASS is claimed.

## IF-ADR-049 Amendment 001 — Scoped occurrence query — Q02 — 2026-10-31

**Status:** Q02 source and EditMode test deliverables are committed on the plan branch (`claude/project-thread-cpkg1p`). Static checks are complete. The agent did not run Unity import, compile or EditMode execution under the Framework repository validation rule. **PENDING UNITY COMPILE/IMPORT VALIDATION.** Q03 has not started.

**Approved-plan integrity:** `IF-PLAN-ADR-049-AMENDMENT-001-SCOPED-OCCURRENCE-QUERY.v1.md` is unchanged at SHA-256 `5FB42393CEB24DE971BBA66D3BB2C76F346FB6005BB8FFB8A89A8DB79A09422A`.

**Baseline:** `master` at `efed6b2` plus the plan/Q01 documentation commits on the same branch. Package `1.2.0-preview.4`, with no version change.

**Contracts delivered (Experimental):** `IActorOccurrenceQuery.Resolve(ActorOccurrenceReference)` and `ActorOccurrenceQueryBinding`, a component that implements the interface. Unbound queries return `Unavailable`, with the diagnostic "not bound to a committed Framework owner". Bound queries delegate verbatim to the internal `ActorOccurrenceReferenceRuntime.Resolve`. The anchor has no serialized fields, events, owner getter or static access.

**Lifecycle (A1/A3):** `ActorOccurrenceReferenceRuntime.TryRegisterOwnerContent` collects anchors in the existing root pass. It rejects an anchor that another owner has already staged or committed, an anchor under a scope other than Session/Route/Activity, and any anchor after host invalidation. Owners without anchors are unaffected. `TryCommitOwner` binds anchors after the publications are inserted and before owner promotion; if binding fails, it removes the owner's publications and reports failure. `TryRollbackOwner` and `TryReleaseOwner` unbind the owner's anchors first and unconditionally. `InvalidateQueryAccess()` unbinds every anchor without touching publications, consumers, the Player source or owners. `FrameworkRuntimeHost.OnDestroy` and `OnApplicationQuit` call it after the existing release attempts, independently of their result. The Route/Activity/Session callers, the scene lifecycle participant, `ActorOccurrenceReferenceBinding`, `Resolve` and the Actor Group code are unchanged.

**EditMode evidence (new `ActorOccurrenceQueryTests`, 16 tests):** the plan Q02 items 1–14 map as follows.
- Before commit and after rollback; no side effects on an observing binding.
- Reentrancy inside `Changed` and `RefreshAll`.
- Player replacement; transient inactivity (exact `Stale`, Slot `Unavailable`, exact recovers).
- Activity exit preserves the Session Player; ambiguity and exact-owner selection.
- Scope suspension: `Stale` → `Resolved` with the same ID.
- Owner release with a plain C# holder, including after the anchor is destroyed.
- Unbind before composition cleanup. Item 10 is proven by an `[ExecuteAlways]` probe that queries from inside the composition cleanup; see the limitation below.
- Host invalidation without owner release; exact owner equality for Session/Route/Activity.
- Rejection of a second owner and of the Transient scope.
- Scene participant does not bind the anchor.
- Additional: commit failure when a staged anchor is destroyed, and Experimental metadata on both types.

Item 15: `ActorOccurrenceReferenceRuntimeTests` is unchanged and must stay green.

**Limitation (item 10):** no deterministic EditMode path makes Actor composition cleanup fail without a test seam. The test instead proves ordering: every query observed while the composed part is being cleaned up returns `Unavailable`. Unbinding therefore happens before cleanup and does not depend on its result. If the probe never fires in Unity, the test fails explicitly; that would mean cleanup did not disable the part, not that the query is wrong.

**Static evidence:** `git diff --check` is clean. New `.meta` GUIDs are unique. The diff touches only `Runtime/Actors/References/`, the two host teardown files, the new test file and this tracker. The protected files listed above have no diff. There is no static/global access. No new asmdef references (all symbols are in `Immersive.Framework.Runtime` or NUnit/UnityEngine). No C# compiler was available in the agent environment; compilation is unverified.

**Owner validation required:** Unity import/compile, then `Immersive.Framework.ActorReferences.Editor.Tests` in EditMode. Expected: the existing 11 tests plus the 16 new ones, all green. Record the result with the tested revision. No PASS is claimed.

## IF-ADR-051 Actor Groups — plan review and approval — 2026-10-28

**Decision:** Approved — IF-PLAN-ADR-051 v1 is an immutable, implementation task-gated route. The Project Owner requested this review and conditional approval in this turn.

**Exact approved plan SHA-256:** `B400F23AA629A1AE935A3B6043FA837F10029A4382857B226CDB84C6852E5671` for [IF-PLAN-ADR-051 — Actor Groups v1](../Plans/IF-PLAN-ADR-051-ACTOR-GROUPS.v1.md).

**Review:** The plan preserves IF-ADR-051 identity, optional reusable Profiles, membership by logical `ActorId`, independence from physical occurrences, explicit membership mutation, empty Groups, and consumer ownership of gameplay capabilities. It excludes Player Slot↔Group relations and PEGA/GOAP behavior. The identity-domain extension is append-only at values 260 and 270; existing Stable values remain unchanged, and the new Group contracts remain Experimental.

**Identity and lifecycle resolution:** The authored Group Definition is source data whose explicit `GroupId` is the sole Group identity; the live runtime record uses that same ID and is created only by an explicit runtime operation. The optional Group Profile has a separate `GroupProfileId` and does not create or identify a Group. Framework Core runtime authority—not the definition, Profile, or owner value—registers and releases live Groups. Each Group has one immutable exact owner for its lifetime; one owner may own several Groups. `RuntimeContentOwner` supplies the exact Session/Route/Activity scope key only; the Group registry performs release at those existing close authorities. Transient and unknown scopes are explicitly outside v1.

**Gate review:** The four implementation gates are feasible and sequential: G01 identity/authoring/compatibility; G02 runtime creation/access/owner lifecycle; G03 logical Actor membership; G04 product/API closure and owner-run Framework EditMode validation. The entry preflight is a prerequisite, not an additional feature gate. Its first output is the current source/package baseline and confirmation of IF-ADR-050 D02; no IF-ADR-050 D08 or consumer migration is a Group dependency.

**Next eligible task:** entry preflight may be separately issued. No concrete architectural blocker remains to start it. G01 must wait for the preflight result; approval does not authorize batching later gates. This approval changes no Runtime/API code and does not modify PEGA or Planet Devourer.
## IF-ADR-051 — Actor Groups — entry preflight — 2026-10-28

**Status:** Complete — entry evidence recorded; G01 and later gates have not started. The approved plan remains immutable.

**Approved-plan integrity:** `IF-PLAN-ADR-051-ACTOR-GROUPS.v1.md` is Approved/task-gated at SHA-256 `B400F23AA629A1AE935A3B6043FA837F10029A4382857B226CDB84C6852E5671`, matching the approval record above. Its content was not changed during this preflight.

**Framework baseline:** Owner `C:/Projetos/ImmersivePackages/com.immersive.framework`; branch `master`; HEAD `7baf6a336ea98aa6558d06e401791c4015e4181e`; `master...origin/master` with no commit divergence. At entry, the worktree had documentation-only changes: modified `Documentation~/Architecture/Plans/README.md`, `Documentation~/Architecture/README.md`, and this tracker; untracked accepted IF-ADR-051 and approved-plan documents. `Runtime/`, `Editor/`, and `Tests/` had no changes. `package.json` SHA-256 is `BA9E6DEE05B819C81BF7110DCA48C6DF4F0AC43B93E4EFADC789DD89D4C1AB39`; package `com.immersive.framework` is `1.2.0-preview.4`, Unity `6000.5` / `0f1`, with Composition `0.1.0-preview.3`, Foundation `0.2.3`, Logging `0.2.4`, Cinemachine `3.1.7`, and Input System `1.19.0`. This standalone package repository has no `packages-lock.json`.

**IF-ADR-050 dependency:** D02 is recorded **Complete** above. In current source, `PlayerActorPreparationRuntimeContext.TryResolveReplacementActorId` returns the current ID for `PreserveLogicalActor` and creates a different ID for `StartNewLogicalActor`. Group membership can therefore use logical `ActorId`; it must not depend on physical occurrence identity. `ActorId` remains Experimental, and using it does not promote either that contract or Group APIs. The later D08 Actor Profile migration closeout is complete and is not a prerequisite for Groups.

**G01 compatibility evidence:** `FrameworkIdentityDomain` remains Stable with current values ending at `ActorProfile = 250`. `FrameworkIdentityConformanceTests.FrameworkIdentityDomain_PreservesTheCanonicalDomainSetAndValues` pins the complete names and numeric values; `FrameworkIdentityKey` accepts any defined non-`Unspecified` domain. No exhaustive production switch over `FrameworkIdentityDomain` was found. The only additional enum-name assertion found is the Pause test rejecting the retired `InputMode` name. `Public-API.md` classifies the identity primitive as Stable. G01 must append only the approved `Group = 260` and `GroupProfile = 270`, update the exact conformance expectation, keep the new wrappers Experimental, and retain the IF-ADR-047 compatible MINOR release rule.

Read-only known-consumer check for the Stable-domain compatibility question: PEGA is at `main` / `751f61e5c1001f1de24dd8bdcc85ac25fc7bac99`; its Framework manifest is Git and its lock selects Framework `7baf6a336ea98aa6558d06e401791c4015e4181e`. Scans of PEGA `Assets/` and `Packages/` found no direct `FrameworkIdentityDomain` references. PEGA has the pre-existing modified `Assets/PEGA/NPC/PEGA_NPCActorRuntimeBase.prefab`; this preflight did not alter it. Planet Devourer is at clean `main` / `0b0fd21554530f7205e75fb9191946764e7f09e2`; its Framework lock selects `431251f0805ca4e176ec7e898d0276a547fb7e6d`, and scans of its `Assets/` and `Packages/` found no direct references to the enum. Neither consumer was modified. QAFramework resolution was not needed for this Framework identity/authoring gate and was not inspected.

**Result:** No concrete dependency or compatibility blocker prevents issuing G01 as a separate task. The entry preflight is complete; G01 still owns the source/test/API edits and focused compatibility proof. No Runtime, Unity validation, consumer files, or approved-plan content was changed.

## IF-ADR-051 — Actor Groups — G01 — 2026-10-28

**Status:** G01 implementation deliverables were committed on `master` as `c0df08ea`. Static source/package checks completed. Unity import, compile and EditMode execution were not run by the agent under the Framework repository validation rule; the approved plan assigns owner-confirmed focused Unity validation to G04.

**Approved-plan integrity:** The immutable v1 plan remains at SHA-256 `B400F23AA629A1AE935A3B6043FA837F10029A4382857B226CDB84C6852E5671`.

**Execution baseline:** Framework checkout `C:/Projetos/ImmersivePackages/com.immersive.framework`, branch `master`, base commit `7baf6a336ea98aa6558d06e401791c4015e4181e`. All G01 files were transferred byte-for-byte to this checkout. The temporary worktree `C:/Projetos/ImmersivePackages/.worktrees/actor-groups-g01` was removed after verifying its complete change set; its branch was deleted after confirming it had no commits beyond `master`. PEGA and other consumers were not edited.

**Contracts delivered:** `FrameworkIdentityDomain` appends only `Group = 260` and `GroupProfile = 270`; previous entries and numeric values are unchanged. New Experimental `GroupId` and `GroupProfileId` wrappers use separate typed domains and reject invalid constructed values. `GroupDefinitionAsset` authors one explicit `GroupId` and an optional `GroupProfile` reference; its validation accepts no Profile and rejects an assigned Profile with invalid identity. `GroupProfile` has its own explicit `GroupProfileId` and optional game-neutral presentation defaults. Profiles are reusable without merging Group identity. Neither asset auto-generates IDs, serializes membership, creates a runtime Group, or introduces a second Group identity.

**Coverage and API record:** Updated the exact identity-domain conformance expectation and added `ActorGroupAuthoringTests` for typed identity/domain separation, invalid/missing IDs, optional and invalid Profile references, and two definitions sharing one Profile while retaining distinct GroupIds. Added Experimental status/API inventory coverage. `Public-API.md` records the Stable additive domain values under IF-ADR-047's MINOR rule and lists the Group contracts as Experimental.

**Static evidence:** `git diff --check` reported no whitespace errors; the test asmdef parsed as JSON and references the Runtime assembly; a static comparison matched the complete ordered domain-name/value set, including all prior values and the two approved additions; Unity `.meta` GUIDs under `Runtime/` and `Tests/` were unique; the approved-plan hash still matches the approval record. These checks do not establish Unity compilation or test results.

**Independent review:** A read-only review of the G01 source and API diff found no blocking scope or contract issues. It also confirmed that no G02+ runtime, membership, lifecycle, Player Slot relation or gameplay capability was introduced.

**Validation pending:** Owner-run Unity import/compile and focused EditMode execution remain unconfirmed and must be recorded under G04 as specified by the approved plan. No Unity PASS is claimed. The Stable enum addition remains subject to the IF-ADR-047 compatible MINOR release rule; no package release/version change was part of this G01 task.

## IF-ADR-050 implementation entry — D00 — 2026-10-17

**Plan v1:** Approved — implementation task-gated. The plan body is unchanged except for its status; the Plans index reflects the approval.

**D00:** Complete — static source/documentation inventory only. Framework revision: `086efe9cd5f5aa3b52d3e0757c4fe2a7c25f617b`. See [D00 baseline and contract gates](../Reconciliation/IF-ADR-050-D00-IMPLEMENTATION-BASELINE-2026-10-17.md).

The record maps M01–M12 to architectural owners and code paths, classifies Stable/Experimental/Internal contracts, identifies Stable serialized schemas and known consumer assets, fixes the future `com.immersive.framework → com.immersive.composition` dependency boundary, and records future deliverable dependencies, reusable evidence and focused test needs. It confirms the current resolver allocates/drops Player `ActorOccurrenceId` with physical-resolution changes, replacement selection changes before B activation, and release detaches the visual after deactivating the host.

QAFramework resolves Framework from the local package path; `planet-devourer` has Git lock hash `10aeb459df42e27159f375ee6e8c6b154f1ef985`; PEGA resolves registry `1.2.0-preview.2`. All three projects declare Unity `6000.5.0f1`. Their Git HEAD/status could not be read (`git -C` permission denied); manifests, locks and representative serialized assets were readable. No consumer/QA files changed. No Unity, test or QA execution was performed.

**Blockers:** none for D00. Residual traceability limit: external consumer Git revisions unavailable in this environment; this does not establish a consumer validation result. **Next eligible:** D01 as a separately issued task. D02 may be prepared independently. No later deliverable was started.

## IF-ADR-050 implementation entry — D01 — 2026-10-17

**D01:** In progress. `AttachedPlayerActorMaterializationAdapter.TryReleaseMaterialization` now deactivates an owned visual before detaching it from the inactive Actor root, preventing an intervening `OnEnable` before deferred `Destroy`. The Scene-owned release branch remains distinct and does not destroy its borrowed Actor or visual.

Focused evidence source is in `Tests/Editor/Camera/Assignments/ActorOccurrenceOptionalVisualContentTests.cs`: a Play Mode regression records canonical Framework logger events, visual `OnEnable`/`OnDisable`, exact RuntimeContent owner and logical release outcome; an Edit Mode case asserts externally owned Actor and visual survive release. Static compilation exposed ambiguous `Object` references in this test assembly, resolved with an explicit `UnityEngine.Object` alias. `Tests/Editor/Camera/Immersive.Framework.Camera.Editor.Tests.asmdef` references the existing `Immersive.Logging.Runtime` assembly for the logger.

**Validation:** the current `Immersive.Framework.Runtime` and `Immersive.Framework.Camera.Editor.Tests` sources compiled to a disposable output directory with Unity 6000.5.0f1-generated Bee response files and the bundled Mono Roslyn compiler (both exit code 0). Analyzer load warnings remain because this compiler is Roslyn 3.7 while the installed analyzers target 4.x. Unity batch import against a disposable 6000.5.0f1 project returned exit code 1 after setting the project path and before Package Manager resolution; `Library/ScriptAssemblies` remained empty. No EditMode or Play Mode tests ran. `git diff --check` and source review pass. This static compile does not close D01's focused behavior gate or claim deferred `Destroy` as physical-destruction confirmation.

The Project Owner's initial Unity Test Runner result showed `ManagedVisualRelease_DoesNotReactivateVisualWhenDetachingFromInactiveActor` cancelled with `Unexpected assembly reload happened while running tests`. In the corresponding QAFramework `Editor.log`, Unity `6000.5.0f1` reported a successful Tundra script build before the runner failure; `ProjectSettings/EditorSettings.asset` had Enter Play Mode Options enabled with value `0` (normal reload), while this `EnterPlayMode(expectDomainReload: false)` fixture did not configure those options. Commit `13059b24bbd88fe8bb74615875005c29e013616f` corrected the fixture SetUp/UnityTearDown to disable domain and scene reload for its test and restore both original Editor settings.

The Project Owner's subsequent Unity Test Runner screenshot reports **QAFramework EditMode 399/399 passed, 0 failed**; `Immersive.Framework.Camera.Editor.Tests.dll` is green at **88/88**. The named release regression is in that assembly. This is user-reported full-suite evidence that the corrected fixture was imported and the runner completed without the prior reload abort; the screenshot does not show a Unity version, exact Framework source SHA, or per-case detail. **D01: Complete** on its stated acceptance, with the screenshot's provenance limit retained.

**Blockers at this checkpoint:** no D01 code or behavior blocker remained based on the reported run. D02's concrete M02 logical `ActorId` producer/migration contract was still open at this earlier 399/399 checkpoint; its later implementation and validation are recorded below. D03–D08 have not started.

## IF-ADR-050 implementation entry — D02 progress — 2026-10-17

Commit `d526f00d7227985a95dd0bbf6c11508c2ca7664e` implements the M03/M04 Player occurrence-ID source change. `PlayerActorPreparationRuntimeContext` now requests an ID from the Framework Host's shared occurrence sequence when an active Player materialization is committed into its authoritative prepared record. NonPlayer owner publication uses the same sequence. `PlayerActorMaterializationHandle` retains that ID through temporary deactivation/reactivation and clears it only when physical release is marked successful. `PlayerActorPhysicalOccurrence` carries the committed ID; `ActorOccurrenceReferenceRuntime` returns it and no longer creates or caches Player IDs during physical lookup. The existing physical source still requires the exact prepared handle to be Active and the root to be `activeInHierarchy`, so physical resolution remains unavailable while inactive.

The initial `PlayerOccurrenceIdentitySurvivesTemporaryPhysicalUnavailability` Actor References test used a `FakePlayerSource` and a manually assembled physical occurrence, so it did not prove identity retention in the production materialization lifecycle. That claim is superseded by the test-source correction below. The resolver replacement case remains a source-level unit test; it has **not** executed in Unity.

**Static compile evidence:** using the Unity 6000.5.0f1-generated Bee response files already present under QAFramework's Library, with all outputs redirected to a disposable temp directory and the current Runtime reference assembly, these compiled with exit code 0: `Immersive.Framework.Runtime`, `Immersive.Framework.ActorReferences.Editor.Tests` and `Immersive.Framework.Camera.Editor.Tests`. Roslyn 3.7 was used; analyzer response entries were omitted because the installed Unity analyzers require newer Roslyn versions. No QAFramework files were changed. `git diff --check` passed. This proves source/assembly compatibility at the C# compiler boundary only; it is not Unity import or test execution evidence.

**M02 decision and implementation — Project Owner, 2026-10-17:** Framework Core preserves `ActorId` for the same logical Actor across physical-root replacement; only an explicit logical Actor switch issues another ID. `PlayerActorPreparationRuntimeContext.CreateLogicalActorId` is now the issuer for initial preparation and Scene-Provided adoption. `AttachedPlayerActorMaterializationAdapter.TryMaterialize` requires that ID and now creates only its physical `RuntimeContentId`; it no longer mints `ActorId` from the materialization revision, Slot or owner. Prepared physical replacement retains the current ID by default. `PlayerPreparedActorReplacementRequest.IdentityPolicy = StartNewLogicalActor` explicitly creates another logical Actor, including when the selected Profile is unchanged. The pre-preparation `RequestReplaceActorSelection` remains selection-only.

The API addition is Experimental and non-serialized. The existing request constructor signature remains and defaults to `PreserveLogicalActor`; precompiled consumers of this public value type should recompile to consume the expanded struct layout. No Stable schema, `ActorProfileId`, `PlayerSlotId` or `PlayerOccurrenceId` is used to derive Player `ActorId`. Runtime `PlayerActorDeclaration.actorId` assignment remains part of the existing instance materialization/adoption transaction; adoption restores the authored Scene value during release.

**Validation at this checkpoint:** static C# compilation succeeded for `Immersive.Framework.Runtime` and `Immersive.Framework.Camera.Editor.Tests` using the current Framework sources and the QAFramework Unity-generated project/reference set, with outputs redirected to a disposable temporary directory. At that point no Unity import or Editor tests had run; the 399/399 screenshot predated these changes. The focused test and subsequent Unity result are recorded below. D01 is closed as recorded above; D03–D08 have not started.

### D02 test-source correction — 2026-10-17

Removed the synthetic Actor References persistence test because its fake source could preserve a hand-built occurrence ID independently of production. The resolver fixtures now allocate simulated IDs with `ActorOccurrenceIdSequence`. Extended `MaterializationHandleActivationAndReleaseDoNotRequireVisualContent` to exercise the production `PlayerActorMaterializationHandle`: identity is committed only while active, retained through temporary deactivation/reactivation, cannot be reassigned, and is invalidated by terminal physical release. The production query path remains statically traced from `PlayerActorPreparationRuntimeHostModule` through `PlayerActorPreparationRuntimeContext.TryGetCurrentPhysicalActorOccurrence`, which reads that same handle ID and rejects inactive handles/roots.

Recompiled the current `Immersive.Framework.Runtime`, `Immersive.Framework.Camera.Editor.Tests` and `Immersive.Framework.ActorReferences.Editor.Tests` sources with the Unity 6000.5.0f1-generated Bee response files and bundled Mono Roslyn compiler; all exited 0. Actor References test fixtures and the Camera lifecycle test are compiled under their exact assembly names, preserving `InternalsVisibleTo` checks. `git diff --check` passed. No Unity import or Editor test execution was performed. This removes synthetic identity issuance from the modified tests and establishes compile compatibility, but the production preparation-context query and combined resolver behavior still require the focused Unity Editor run before D02 can close.

### D02 M02 logical Actor identity — 2026-10-17

Applied the Project Owner's explicit policy ruling. `ActorId` now has a Framework Core producer independent of physical materialization. Manager-created and Scene-adopted Player Actors use that producer; physical replacements retain the committed `ActorId` unless the caller explicitly selects `StartNewLogicalActor`. The old request constructor continues to mean same logical Actor. IDs remain opaque and retain the existing `player-actor:` diagnostic prefix. No serialized Asset, prefab or authoring field changed, and no consumer project was modified.

Static compilation passed for `Immersive.Framework.Runtime` and `Immersive.Framework.Camera.Editor.Tests`. The first attempted compiler invocations were invalid because the generated QAFramework project references a missing Foundation project file and because the test project initially pointed at the prior runtime assembly; the final invocation replaced those references only in temporary project copies and completed both C# compilations with exit code 0. Neither compile invoked Unity or executed tests. No QAFramework files were changed.

The new focused Camera Editor test verifies the replacement identity policy and the adapter's explicit ActorId input. **At this checkpoint D02 was still open:** the Unity import and focused Editor test had not run against the live package checkout. The user-reported 399/399 run covered the earlier D01 revision only. Its later validation and closure are recorded below; D03 remains unstarted.

### D02 Unity validation and closure — 2026-10-17

**Status: Complete.** The Project Owner's latest Unity Test Runner screenshot reports QAFramework EditMode **400/400 passed**, with **0 failed and 0 cancelled**. `Immersive.Framework.Camera.Editor.Tests.dll` is green at **89/89** and `Immersive.Framework.ActorReferences.Editor.Tests.dll` at **11/11**. The increase from the earlier 399/399 and Camera 88/88 run is consistent with the added `PreparedActorReplacementPreservesLogicalIdentityUnlessExplicitlyChanged` case. The Camera suite also includes `MaterializationHandleActivationAndReleaseDoNotRequireVisualContent`, which exercises committed occurrence identity through activation, temporary deactivation/reactivation and terminal release. The Actor References suite exercises committed publication, replacement, stale exact references, owner scope and Player leave behavior.

Together with the static source trace from `PlayerActorPreparationRuntimeHostModule` through `PlayerActorPreparationRuntimeContext.TryGetCurrentPhysicalActorOccurrence`, the current Unity suite result closes the changed-import and focused-Editor-test gate. This is user-reported working-checkout evidence; the screenshot does not expose the Unity version, Framework SHA, raw per-case results or runner XML, so it is not immutable certification. The current implementation revision recorded for this D02 cut is `f02bacf5a004aeb1f851055c84e4a7a5708017d6`.

**D02: Complete** for its M01–M04 scope and acceptance gate. The M02 replacement identity policy is documented above and committed; the new request policy remains Experimental and non-serialized. No Stable serialized schema was changed. Residual compatibility requirement: precompiled consumers of the expanded public value type must recompile. No concrete D02 blocker remains. D03 is the next eligible independent deliverable under plan v1, but has not started and requires its own task authorization; D04–D08 have not started.

### D03 — generic Composition kernel — 2026-10-17

**Status: Complete — Project Owner reports clean QAFramework import/compile and focused EditMode tests 11/11 passed.** The separate local package repository `com.immersive.composition` has candidate version `0.1.0-preview.1`, current commit `d3524b2e06f2c071a62989cb3c2aec03d767e225`, branch `main` (initial candidate: `f88e7803c224368acb8d5ecbe57554940f784354`). Its runtime assembly has `noEngineReferences: true` and no Framework, Unity, Actor, Player or RuntimeContent references. It contains the generic typed-key/definition/materializer/composer/result-delta contracts, owner priority resolution, dependency validation/order, stale-operation invalidation, explicit acquired/adopted release outcomes, and isolated EditMode test sources. All candidate consumer contracts are documented as Experimental; no serialized schema or Framework dependency is introduced.

**Static evidence:** package manifest and both asmdefs parse as JSON; test asmdef references the Composition runtime and Unity Test Framework directly; all 22 Unity asset GUIDs are unique; runtime-source boundary scan is clean; package `git diff --cached --check` passed before commit. The local environment has `dotnet.exe` but `dotnet --list-sdks` returned no SDK, and no separate C# compiler was available. Unity validation was supplied by the Project Owner as described below.

**Compile correction and result:** the Project Owner reported two `CS1061` errors from the first candidate at `CompositionComposer.cs` lines 891 and 957: the accumulation target is `IList<CompositionIssue>`, which has no `AddRange`. Commit `d3524b2e06f2c071a62989cb3c2aec03d767e225` replaces those calls with explicit iteration and preserves the `IList` contract. The Project Owner subsequently confirmed that everything compiles correctly in the existing QAFramework project. Unity version and raw compiler output were not provided; this is owner-reported import/compile evidence, not an independently run build.

**Project Owner evidence:** the supplied Package Manager screenshot shows `Immersive Composition` version `0.1.0-preview.1` with source `Local`, installed from `C:/Projetos/ImmersivePackages/com.immersive.composition`, in the existing QAFramework project. The Project Owner reported the corrected package compiles successfully. The latest Test Runner screenshot shows QAFramework EditMode **411/411 passed, 0 failed**, with `Immersive.Composition.Editor.Tests.dll` **11/11 passed**. The image does not expose Unity version, package source SHA or raw test XML; this is owner-reported working-project evidence, not immutable candidate certification. In task context, the local package checkout is commit `d3524b2e06f2c071a62989cb3c2aec03d767e225`.

**Test discovery configuration:** added `com.immersive.composition` to the existing `testables` array in `C:/Projetos/QAFramework/Packages/manifest.json`, preserving the existing `com.immersive.framework` entry and dependency declarations. The modified manifest parses as JSON; the later Test Runner screenshot confirms the Composition test assembly is now discovered.

**D03 acceptance:** satisfied for local candidate `0.1.0-preview.1`: package boundary and static checks pass; Project Owner reports QAFramework compile success; focused Composition EditMode suite reports 11/11 passed. No Unity or package source changes are included in this D03 closeout.

**Residual gate and next step:** D04 is the next eligible deliverable but is not started by this update. It must consume a concrete, pinned D03 candidate; the current candidate remains local and has no remote or version tag. D04 requires a separate implementation task authorization. D05–D08 remain unstarted.

### D04 — Framework Base visual integration — 2026-10-17

**Status: Complete — Project Owner reports QAFramework EditMode 417/417 passed with 0 failures.** Framework base revision: `3347b5c57968cc9f7482ab5ea581ebd467faad99`, branch `codex/adr-050-d01-release-safety`; implementation commit `47c00a85`, compile-feedback corrections `3316cbb9` and `ce479981`. Composition dependency is pinned in `package.json` to `0.1.0-preview.1`, candidate repository commit `d3524b2e06f2c071a62989cb3c2aec03d767e225` (`main`). No Composition package source, QAFramework, consumer project, Unity asset, or `Packages/manifest.json` was changed.

| Contract / M-item | Current integration and authority | Maturity / disposition |
|---|---|---|
| Actor Profile Base content and `presentationPrefab` migration — M08 | `ActorProfile.compositionParts`; `ActorCompositionPart`; explicit Editor migration in `ActorProfileVisualContentMigration`; `ActorProfileVisualContentMigrationTests`. Framework translates profile intent into a contribution keyed `visual`; no Runtime fallback reads the legacy field. | `ActorProfile` remains Experimental. The old serialized field is retained with `FormerlySerializedAs` solely as migration input. Stable `SceneProvidedLocalPlayerAuthoring` references and Stable schemas remain untouched. |
| Acquired part materialization, provenance and release — M09/M11 | `ActorCompositionRuntimeBinding.TryCreate`, `ActorCompositionPartMaterializer.PrepareAsync/Apply/Detach/ReleaseAsync`, owned by the Framework adapter at `AttachedPlayerActorMaterializationAdapter.TryMaterialize/TryReleaseMaterialization`; `PlayerActorMaterializationHandle` retains the binding. | Internal Framework integration over Composition's Experimental kernel. RuntimeContent and the Actor producer keep root/logical ownership. Acquired parts are deactivated, detached and released through Composer; adopted parts return `Retained` and are never instantiated or destroyed by the part materializer. |
| Scene-Provided adoption — M08/M11 | `SceneProvidedLocalPlayerCompositionResolver` validates the exact authored child and mount; `PlayerActorPreparationRuntimeContext.TryAdoptScenePlayerActor` registers that exact object with Composer using operation/profile/key/mount provenance. | `SceneProvidedLocalPlayerAuthoring` remains Stable with its serialized fields unchanged. Current D04 Scene-Provided binding intentionally supports only the exact Base `visual` part; additional keyed scene-part bindings are not part of this cut. |
| Authoring diagnostics | `PlayerActorSelectionAuthoringValidator` checks legacy data, valid/unique keys, dependencies, prefab references and forbidden Actor/PlayerInput/RuntimeHost components. Scene validation rejects missing/mismatched mounts. `LocalPlayerProvisioningValidator` cross-checks configured default Actor Profiles against the Manager Host Runtime Prefab mount; Runtime Host Inspector explains the runtime mount constraint. A dynamically selected Profile without an authored default pairing remains checked at materialization. | Editor tooling / Experimental profile diagnostics. No maturity promotion or new validation policy. |

The existing direct visual `Instantiate`/`Destroy` provider was removed from `AttachedPlayerActorMaterializationAdapter`. Empty Base content still creates no Composer and requires no mount. `RuntimeContentRuntime` continues owning the physical Actor root. The migration copies the existing Prefab object reference to key `visual`, clears only the legacy value, preserves the Actor Profile/Prefab GUIDs and leaves Player Slot/default/selected Profile references unchanged. Conflicting or duplicate visual entries are reported without overwriting either reference.

**Evidence produced:** focused test sources cover (a) empty and unmigrated legacy profiles, (b) Manager Base visual placement exactly once, (c) Manager default-profile mount validation with missing/present mount, (d) Composer retaining the exact adopted Scene object without duplication/destruction, and (e) migration idempotency, null content, conflict preservation, GUIDs and default-profile reference preservation. Static checks in this worktree: JSON parsing for `package.json` and affected asmdefs; 1,233 Unity `.meta` GUIDs checked unique; `git diff --check`; source search confirms no Framework runtime direct instantiation/release of `presentationPrefab`.

**Project Owner validation:** the supplied QAFramework Test Runner screenshot reports **417/417 EditMode tests passed, 0 failed**. It shows `Immersive.Composition.Editor.Tests.dll` 11/11, `Immersive.Framework.Authoring.Editor.Tests.dll` 37/37 and `Immersive.Framework.Camera.Editor.Tests.dll` 91/91 green; all other displayed QAFramework assemblies are green as well. The count is consistent with the six D04 Editor test additions relative to the 411-test D03 screenshot. This confirms the corrected source imported/compiled sufficiently for the listed test assemblies to run. The screenshot does not show Unity version, raw test XML or per-case expansion, so this remains user-reported working-project evidence rather than immutable certification.

**Compile feedback and corrections:** the Project Owner reported `CS0246` for `PlayerActorRuntimeHost` in `ActorCompositionProfileContract.cs`; commit `3316cbb9` adds its missing `Immersive.Framework.PlayerParticipation` namespace import. A subsequent compile reported `CS0103` for `SetActorVisualContent` in the Editor fixture; commit `ce479981` shares that helper with both Editor and PlayMode fixtures. The later 417/417 Test Runner result above follows these corrections. Reported `CS0618` warnings in preexisting `FrameworkRuntimeHostControlledStopTests.cs` and QA-IF-ADR-044 consumer code were not changed.

**Compatibility and residual risks:** (1) QAFramework resolves the local Composition candidate `0.1.0-preview.1`, which has no published/tagged distribution. (2) Legacy ActorProfile assets require explicit migration before selection; the retained API getter reads the migrated `visual` entry and is not a fallback provider. The tests cover migration save/idempotency and preserve GUIDs, but the screenshot does not expose individual test names or a fixture loaded from historical YAML. (3) Manager authoring can statically pair only configured default Actor Profiles with the provisioning Host; a Profile selected through a dynamic command has its mount requirement enforced at materialization. (4) Scene-Provided D04 accepts one authored Base `visual`; keyed scene binding is deferred to its separately authorized scope. Composer close retains adopted content; terminal Session Leave may release its containing root under the current IF-ADR-003/020 ownership contract. No Stable serialized contract changed.

**M11 ownership ruling:** successful Scene-Provided admission promotes the physical Host to Session ownership under current IF-ADR-003/020. D04's Composer adoption preserves the exact authored visual and `TryClose` does not destroy or replace it. The Session producer may later destroy the containing root during explicit terminal Leave; this is producer root release, not Composer release of the adopted part. The focused binding test proves the Composer boundary only; existing Session Leave evidence remains the root-release authority.

**Ruling:** Codex did not run Unity or tests because the repository's `AGENTS.md` prohibits it in this workflow. The Project Owner supplied the QAFramework execution evidence above. No material D04 code-boundary or ownership blocker remains. At the D04 checkpoint, D05 was the next eligible deliverable; its subsequent progress is recorded below.

**D04 acceptance:** satisfied for the Framework candidate and local Composition `0.1.0-preview.1` at the evidence boundary recorded above. This historical D04 acceptance does not validate D05.

### D05 — Dynamic in-place keyed recomposition — 2026-10-17

**Status: Complete — Project Owner QAFramework validation accepted 2026-10-17.** Framework base revision: `d9aa6ab578aacc68afd3e6d499aedf44c6962654`, branch `codex/adr-050-d01-release-safety`. Composition base revision: `d3524b2e06f2c071a62989cb3c2aec03d767e225`, branch `main`. The local candidate version is Composition `0.1.0-preview.2`; Framework pins that candidate version. Neither package was published.

Framework adds the Experimental `IPlayerActorCompositionAccess` entry point to the existing Route/Activity-scoped Player Session access. It accepts a request containing `PlayerSlotId`, `PlayerOccurrenceId`, `ActorId` and `ActorOccurrenceId`; opening and each asynchronous mutation validate against the Session-owned, active physical Actor occurrence. Recomposition changes keys in the existing Actor Composer and preserves the same root, declaration, pose and occurrence identity. The integration does not route around Actor Profile Base materialization: Actors with authored parts use their existing Composer, while Actors with no Base parts receive one lazily attached Composer at the same `VisualContentMount`.

The Composition kernel adds external-target guarded set/remove operations that recheck the initiating target and guarded winners in the affected dependency closure after keyed preparation and before/through effects. Once any such guard is observed stale, its owner intent is excluded from winner resolution and overlapping in-flight operations are invalidated; `CloseAsync` remains available for cleanup. The Editor proof suite covers owner precedence, equal-priority conflict, dependency ordering/cycles, independent slow keys, late preparation invalidation, stale guarded intent exclusion (including a later lower-priority owner commit), a guarded dependency winner becoming stale while another owner's preparation is pending, caller cancellation with release of a late acquired part, adopted-resource retention and degraded post-effect failure. The Framework camera test sources cover a same-root visual/dependent-part swap, rejection of a stale logical `ActorId`, successful composition through Session-scoped access for a prepared physical Actor, re-query of the current physical occurrence after commit, persistent invalidation after a previously committed public contribution observes a stale occurrence, occurrence-wide commit notifications and Scene-owned visual restoration.

**Maturity and compatibility:** the new Framework contracts and operations are Experimental; no Stable API or serialized contract changes. `PlayerActorCompositionContribution.CompositionCommitted` intentionally reports every delta for its exact Actor occurrence, including other owners' changes, so listeners can rebind against the authoritative occurrence-wide delta stream. The Framework-facing part descriptor currently materializes Unity prefabs; generic data-only evidence remains in the Composition kernel (`DependencyClosureAppliesPrerequisitesFirstAndAdvancesOneRevision`) and does not introduce Unity into the kernel.

**Validation performed here:** static source review and `git diff --check` passed. JSON parsing passed for Framework `package.json` and Camera Editor test asmdef, plus Composition `package.json` and Runtime/Editor test asmdefs. Unity `.meta` GUIDs are unique across 1,239 Framework and 22 Composition files. Codex did not run Unity, compile, EditMode tests or QA because the package workspace `AGENTS.md` forbids it. The earlier `417/417` screenshot remains D04 evidence only. The Project Owner supplied subsequent QAFramework compile feedback for missing `UnityEngine` import (`CS0246`) and a five-argument `TryCreateScopeContext` call (`CS1501`); both source issues were corrected. The latest user screenshot shows the existing QAFramework Test Runner in EditMode with **427/427 tests green and 0 failures**, including `Immersive.Composition.Editor.Tests.dll` (16) and `Immersive.Framework.Camera.Editor.Tests.dll` (96). This is accepted user-reported validation evidence for D05; it is not release certification.

**D05 acceptance:** satisfied at this evidence boundary; the focused Session-scoped integration and stale-guard regression are included in the user-reported 427/427 EditMode run. D06 is eligible and active. D07–D08 remain unstarted.

### D06 — Guarded physical replacement and Player/Route reconciliation — 2026-10-17

**D06 status: Complete — Project Owner reports QAFramework EditMode 428/428 PASS, Camera 97/97 (2026-10-18).** Framework base revision: `d9aa6ab578aacc68afd3e6d499aedf44c6962654`, branch `codex/adr-050-d01-release-safety`; D06 changes remain in the working tree. The Project Owner's latest QAFramework EditMode screenshot reported 427/427 passed, 0 failed (Composition 16/16; Framework Camera 96/96) for the source before today's focused failure/recovery assertions were added. The subsequent `F:/Download/TestResults_20261017_234855.xml` contained 427 cases, 5 failed and 0 errors; all five shared the activation diagnostic described below. After the guard correction, the Project Owner reran QAFramework EditMode and reported **427/427 passed, 0 failed**. That run validates the preceding source state, not today's new assertions; Unity must reimport and rerun before D06 can close.

The replacement stages B while A remains the last committed binding, prepares Gameplay/occupancy after staging, deactivates A before activating B, revalidates the exact Session/Activity/Slot/Host target, then commits occurrence identity and preparation record before publishing the selected profile. Reentrant selection mutations receive a typed busy result; forced release invalidates commit. Same-Route replacement copies A's root pose and bypasses the shared Route marker gate. Post-deactivation failure is returned as partial/degraded with explicit cleanup evidence, not as rollback success.

**D06 implementation evidence:** `PlayerActorPreparationRuntimeContext.TryReplacePreparedActorCore` stages B, verifies the same preparation/owner/host evidence, invokes the Activity-owned gameplay/occupancy handoff callback, deactivates A, activates B without reapplying Route entry, and updates the physical occurrence/preparation record in the selection commit's pre-publication callback. `PlayerParticipationRuntimeContext.CommitActorSelection` invokes that callback before observer notification. The Camera Editor regression in `Tests/Editor/Camera/ActorCompositionRecompositionTests.cs` now checks that A remains active through handoff preparation, B's `OnEnable` observes A inactive, `ActorId`/PlayerInput/pose are retained under `PreserveLogicalActor`, `ActorOccurrenceId` changes, observers query a coherent committed binding, and a reentrant selection is rejected.

The same regression now also drives `ActivityPlayerActorLifecycleParticipant.TryReplacePreparedActor` through a GameplayReady Activity. It injects an unavailable Gameplay Action Map during selection publication, verifies the committed replacement remains Current when reprojection fails, then restores Gameplay and reconciles readiness. A second replacement unregisters the exact retired Actor Session RuntimeContent handle at commit, verifies `SucceededReplacedCleanupPending` and retained cleanup evidence, restores that handle, and verifies Activity exit/current Actor release retries and clears the retained failure. These are authored regression proofs only; they have not yet run in Unity.

**Validation and remaining proof:** `git diff --check` is clean (Git reports only its existing LF-to-CRLF working-copy notices). Unity compilation and EditMode execution were not run here because the repository `AGENTS.md` prohibits running Unity/tests. The Project Owner-reported `CS1501` at `ActorCompositionRecompositionTests.cs:454` does not reproduce in the current file: it passes four arguments, matching the four-argument `RuntimeContentRuntime.TryCreateScopeContext` signature; if Unity still reports it after package reimport, compare the exact imported file contents. The reported `CS1503` at `PlayerParticipationRuntimeContext.CurrentAssignment.cs:327` was caused by the new `beforePublish` callback preceding `publishChange`; the call now names `publishChange: false`. After the unique ActorProfile fixture IDs, `[ExecuteAlways]` EditMode probe and pre-handoff `ActorId` snapshot fixes, the Project Owner supplied a QAFramework screenshot showing 427/427 green, 0 failed. This confirms the prior source state and is user-reported execution, not immutable certification. Today's added assertions also have not been Unity-compiled or executed.

The current regression source additionally covers stale preparation-token rejection, failed Gameplay handoff preparation retaining active A, private B activation, B that deactivates itself in `OnEnable`, typed degraded failure without profile/revision commit, recovery, and forced physical-owner release during candidate staging. The XML failures all came from applying the new `activeInHierarchy` check to ordinary initial materialization, where existing tests intentionally activate an Actor below an inactive Host root. The check is now limited to `TryActivateReplacement`; initial `TryActivate` preserves its prior behavior. The replacement context also classifies a now-unavailable A as a post-deactivation failure even if owner release occurred during the callback. The Project Owner then reran QAFramework EditMode after this correction and supplied the latest 427/427 screenshot recorded above. The test source checks ordered activation, exact Current after commit, logical `ActorId` retention, new physical occurrence, same PlayerInput and root pose, observer coherence, and reentrant rejection.

The full QAFramework EditMode rerun is reported green after the activation-guard correction. The integrated test source covers postcommit Gameplay reprojection failure/recovery and retired-A cleanup failure/retry; D06 remains open pending a manual EditMode rerun of the updated source and review of Camera-specific postcommit behavior against the D06 proof gate. The existing regression covers transition rejection, typed post-deactivation failure and forced owner invalidation. The Project Owner reported two Unity compile errors because the new assertions called nonexistent `PlayerPreparedActorReplacementResult.ToDiagnosticString()`; both now use the contract's `Message` property, and the Project Owner confirmed that Unity compiles without errors. No separate `[Test]` case was added for that correction: the assertions are part of `SessionScopedCompositionAccessChangesOnlyTheExactCurrentPhysicalActor`. The Project Owner then ran that case; it first stopped at `ArgumentException: Property Count was not found` because NUnit's `Has.Count` reflected on the concrete array returned through `IReadOnlyList`. The assertion now checks the interface's `Count` directly. The latest `F:/Download/TestResults_20261018_002548.xml` reports 426/427 passed, 1 failed; the case then failed on Activity entry because its prior Route-owned Host projection had not been retired. The existing contract requires that owner projection be retired before another Activity/Route occurrence acquires the Slot. The test now explicitly releases the Route projection before entering the Activity, preserving Runtime behavior; rerun is pending, and the D06 postcommit failure/recovery proofs were not reached in this XML run. The fixture has five `[Test]` cases, bringing the Camera Editor test source from 91 to 96. D07 has not started.

**Latest Project Owner validation (2026-10-18):** the supplied QAFramework Test Runner screenshot shows 427/427 tests passed, 0 failed; `Immersive.Framework.Camera.Editor.Tests.dll` reports 96/96. This supersedes the pending rerun above for the source state that includes explicit retirement of the prior Route-owned projection. After that screenshot, a focused test was added to `Tests/Editor/Camera/Assignments/SessionCameraAssignmentRuntimeTests.cs`: `CameraMembershipReconcilesCurrentActorAfterSelectionCommitAndRecoversFromInvalidSubject`. It verifies selection-commit reconciliation to the newly selected Actor, Camera Follow retargeting, removal of the stale Camera subject and Follow target when the new Actor has no explicit Observation Transform, and recovery on a later valid selection. The screenshot predates this test; after Unity reimport, the expected counts are 428 total and 97 Camera tests. D06 remains **In progress** until the Project Owner confirms Unity compile/import and reruns the new case plus QAFramework EditMode. No D07 work has started.

The Project Owner then supplied `F:/Download/TestResults_20261018_003757.xml`: Camera Editor ran 97 cases, with 96 passed and the new membership test failed. Its diagnostic was `RejectedInvalidRequest` because the test attempted a second profile assignment with `TrySelectActorProfile`; the Actor-selection contract requires `TryReplaceActorSelection` once a Slot already has an Actor selection. The test now uses `TryReplaceActorSelection` for both the invalid-subject transition and recovery. This is a test-call correction; no Camera Runtime change was indicated. The correction still requires Unity reimport, focused test execution, and a full QAFramework EditMode rerun before D06 closes.

**D06 acceptance (2026-10-18):** the Project Owner's latest QAFramework Test Runner screenshot shows 428/428 tests green, 0 failed, including Camera 97/97. This run includes the focused selection-replacement/Camera-subject failure-and-recovery test and supersedes the preceding 96/97 XML result and pending-rerun notes. D06 is complete. D07 is now the next active deliverable; D08 remains unstarted.

### D07 — Camera, Scene-Provided and external NonPlayer convergence — 2026-10-18

**Status: Complete — Project Owner Unity EditMode validation accepted (2026-10-18).** Framework base revision is `d9aa6ab578aacc68afd3e6d499aedf44c6962654` on `codex/adr-050-d01-release-safety`; D07 implementation edits remain in the shared working tree.

`ActorOccurrencePublication` now has an optional exact `compositionMount`. A dynamic NonPlayer composition contribution requires this mount to be authored explicitly; no root-mount fallback is used. `ActorOccurrencePublicationScope.TryOpenCompositionContribution` validates the exact publication scope, root, token, owner and committed occurrence, then reuses the existing `ActorCompositionRuntimeBinding` and `ActorCompositionPartMaterializer`. Parts support prefabs and explicit adoption of a producer-owned GameObject. Results and logs retain `ActorId`, `ActorOccurrenceId` and `RuntimeContentOwner`.

Publication unpublish, owner release and permanent scope destruction invalidate the exact target before closing its Composer. A failed close retains its publication record and reports the exact Actor, occurrence and owner. Scope cleanup retry and repeated owner release re-check that same close result; the current Composition kernel closes its context before reporting a failed release and does not expose a second cleanup operation. Framework therefore keeps the receipt pending and never treats a subsequent `NoChange` as proof that the failed release completed. Temporary Scene lifecycle suspension retains the binding for the existing identity-preserving compensation path. Successful Composer cleanup releases acquired parts and retains adopted parts; it does not destroy the producer root.

Camera Observation authoring rejects a target inside the NonPlayer publication mount; Player `PlayerActorRuntimeHost` validates its `presentationMount` through the Actors authoring contract without adding an Actors-to-PlayerParticipation dependency. The Player recomposition regression checks that its root-owned Observation anchor stays exact across a content-only visual swap. The new external NonPlayer regression covers an Activity owner without Player IDs, explicit-mount enforcement, exact publication identity, temporary visual override/restoration, adopted-object retention, producer-root retention and stale operation rejection after owner closure. The authoring regression rejects targets inside both NonPlayer publication and Player presentation mounts. Both Player and NonPlayer `SetPartAsync` now replace only the named key; the regression checks that adding a second key through one contribution preserves the first key.

**Compatibility and maturity:** these APIs remain Experimental; no Stable contract changed. The new serialized mount is optional and existing occurrence publication continues without composition. A producer must assign it before opening a composition contribution. Camera Observation targets previously placed under a Player visual mount or assigned NonPlayer composition mount must move to a stable Actor-root anchor outside that mount. Scene-Provided full-root replacement remains unsupported. Existing evidence reused includes `ActorCompositionRecompositionTests.ClosingVisualOverrideRestoresExactSceneProvidedObject` and `ActorOccurrenceReferenceRuntimeTests.PlayerPhysicalReferenceSurvivesActivityExitAndObservesReplacementAndLeave`; existing exact dynamic publication and scope-compensation tests remain in place.

**Validation:** no Unity import, compile or tests were run by this session, per repository `AGENTS.md`. Static `git diff --check` completed without whitespace errors; all 1,242 package `.meta` GUIDs are unique; repository search found no serialized Framework assets using `ActorOccurrencePublication` or `ActorCameraSubjectAuthoring`. The Project Owner's 2026-10-18 Unity Test Runner screenshot reports **QAFramework EditMode 430/430 passed, 0 failed**, including Camera Editor **99/99**. This supersedes the pre-D07 baseline and the intermediate failures in `TestResults_20261018_011824.xml` and `TestResults_20261018_012256.xml`; the new NonPlayer composition and mount-boundary cases are included in the 99 Camera tests. Evidence is user-reported and the screenshot does not identify an exact Framework SHA or Unity version. D07 is complete. Residual failure boundary: after a Composition close returns failed/degraded, the current kernel cannot retry that close; Framework retains the exact pending receipt and reports it without claiming completion. D08 candidate preparation is the next active work.

### D08 — local package candidates and manual import gate — 2026-10-18

**Status: Candidate artifacts prepared; exact-tarball Unity import and EditMode validation passed; migration disposition pending.** These local archives are not tagged or published; no release decision has been made.

| Package | Source commit | Package version | Local archive | SHA-256 |
|---|---|---|---|---|
| `com.immersive.composition` | `ce2ffe30c392f375a27e74c964cfe0e9b4b36c4a` | `0.1.0-preview.2` | `Candidates/IF-ADR-050-D08-20261018/com.immersive.composition-0.1.0-preview.2.tgz` | `69920dd6715f334bebc2d5b9b31d97b9ff2fd84ee547a7a77ff511607364930d` |
| `com.immersive.framework` | `5f6556d2622300b6b93ba4c40d86d329f0cea397` | `1.2.0-preview.3` | `Candidates/IF-ADR-050-D08-20261018/com.immersive.framework-1.2.0-preview.3.tgz` | `d3f2b5c46a15446fa4cc5e250e2b8782687abe5cb6811b110aa2122dc86f9235` |

Framework `.2` is already a released tag, so D08 advances the local candidate metadata to `.3`; the Framework dependency graph pins Composition `.2`. Both package JSON files were parsed, candidate archives contain their package manifests, runtime/test asmdefs, implementation/tests and documentation, and archive manifests match the recorded names, versions and dependency. `npm pack` produced local tarballs. The Project Owner's 2026-10-18 Package Manager screenshot confirms Composition `0.1.0-preview.2` and Framework `1.2.0-preview.3` installed with Source `Tarball`; QAFramework's manifest and lock point to these archive paths. Unity displays a missing-signature warning for the unsigned local candidates. The Project Owner supplied `F:/Download/TestResults_20261018_014130.xml` (SHA-256 `b7bdca4e74fad518fc4bf1f92f6d8f98d9d1c211abfb0508972b3fd5a0db5210f`): NUnit reports `Passed`, 430/430, 0 failed, 0 skipped, including Composition 16/16 and Camera 99/99. The run started 2026-10-18 04:40:20Z; the XML does not identify Unity version or package hashes. Together with the preceding Package Manager screenshot and the current manifest/lock paths, this is owner-provided EditMode evidence for the candidate tarballs.

Read-only serialized-asset inventory found five QAFramework Actor Profiles with null legacy visual references; FirstGame has five populated legacy visual references plus one null visual; PEGA has two populated legacy visual references. The package already provides the idempotent Editor migration at `Tools/Immersive Framework/Migrate Actor Profile Visual Content`. No consumer assets were modified. QAFramework's `Packages/manifest.json` and `packages-lock.json` now target the two local candidate tarballs by relative path; FirstGame and PEGA profile migration and reimport/reopen evidence remain D08 work.

**Next manual checkpoint in QAFramework:** run `Tools/Immersive Framework/Migrate Actor Profile Visual Content` in the existing project and record its per-asset summary; the five profiles with null legacy visuals should be ignored, with zero invalid/conflict results. Do not tag or publish either package at this checkpoint. D08 remains open until migration results and the populated FirstGame/PEGA asset migration disposition are recorded.

### Framework preview publication authorization — 2026-10-18

The Project Owner explicitly authorized publishing Framework `1.2.0-preview.3`
(`v1.2.0-preview.3`). This supersedes the preceding D08 hold for this Framework
preview only; it does not authorize Stable promotion or close the remaining
consumer migration gate. The authorization is for the existing `package.json`
version and candidate source, not a new `.4` version.

The D08 Framework candidate archive tested in QAFramework is
`com.immersive.framework-1.2.0-preview.3.tgz`, SHA-256
`d3f2b5c46a15446fa4cc5e250e2b8782687abe5cb6811b110aa2122dc86f9235`. The
supplied NUnit XML SHA-256 is
`b7bdca4e74fad518fc4bf1f92f6d8f98d9d1c211abfb0508972b3fd5a0db5210f` and
reports 430/430 passed, including Composition 16/16 and Camera 99/99. The XML
does not contain a Unity version or resolved package hashes. `Runtime/`,
`Tests/`, `package.json` and the release workflow are unchanged between the
archive source commit `5f6556d2622300b6b93ba4c40d86d329f0cea397` and the
pre-release Framework HEAD. The tag-triggered workflow must still rebuild and
verify the signed archive, GitHub Release and OpenUPM bytes; those results are
not inferred from the local tarball test.

Composition is now pushed to
`https://github.com/ImmersiveGames/com.immersive.composition` at
`ce2ffe30c392f375a27e74c964cfe0e9b4b36c4a`, with the immutable package tag
`v0.1.0-preview.2`. Unity Git dependencies must be declared directly in the
consumer project's `Packages/manifest.json`; Framework's package dependency
continues to declare the matching Composition semantic version.

D08 remains **open** for the user-run migration and disposition of populated
Actor Profiles in FirstGame and PEGA. The test result does not certify those
serialized asset migrations. No consumer assets were modified by this release
preparation.

### Framework preview publication result — 2026-10-18

Tag `v1.2.0-preview.3` points to source commit
`56fd7b836804d6602cae568658a526f29a88e8d1`. GitHub Actions run
[#23](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/39099208423)
completed successfully: candidate build/sign, provenance and artifact identity
checks, GitHub Release creation, OpenUPM publication, and registry byte-hash
verification all passed. Stable promotion was skipped, as expected for a
preview.

The [GitHub Release](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.2.0-preview.3)
is a prerelease and contains
`com.immersive.framework-1.2.0-preview.3.tgz` (2,044,017 bytes; SHA-256
`f079dfad9a9a46b596f572a7b5c3de13b83c55f53bdfee496080238eb25fdba1`). The
workflow confirmed the OpenUPM tarball has the same SHA-256. The workflow's
signed-pack/provenance steps are pipeline evidence; independent cryptographic
signature verification is not claimed.

This publication does not close D08. Migration of populated FirstGame and PEGA
Actor Profiles remains unverified and must be recorded separately before
claiming their migrated serialized assets are validated. This publication
result is a post-tag tracker update; the published tag remains at the source
commit above.

### IF-ADR-050 D08 closeout — consumer Actor Profile migration — 2026-10-18

**Status: Complete — package candidate, publication, QAFramework EditMode, and
consumer migration gates have owner-provided evidence.**

| Consumer | Prior serialized inventory | Project Owner migration report | Result |
|---|---|---|---|
| FirstGame | Five populated legacy visuals; one profile without a visual | `migrated='5' unchanged='0' ignored='1' invalid='0' conflicts='0'` | All populated profiles migrated; empty visual ignored. |
| PEGA | Two populated legacy visuals | `migrated='2' unchanged='0' ignored='0' invalid='0' conflicts='0'` | Both populated profiles migrated; no invalid or conflicting asset reported. |

The PEGA Editor log identifies
`ActorProfileVisualContentMigration.MigrateAllMenu` in the installed package
cache. The migration implementation applies serialized changes and calls
`AssetDatabase.SaveAssetIfDirty` for each migrated profile. The per-asset
preservation, conflict, null-content and idempotency cases remain covered by
`ActorProfileVisualContentMigrationTests`. The existing QAFramework candidate
run remains the exact-tarball NUnit result recorded above (430/430 passed,
including Composition 16/16 and Camera 99/99); the successful preview
publication and archive hash are recorded above.

These consumer migration summaries are Project Owner reports, not raw
per-asset diffs. Their logs do not identify a full immutable Framework SHA or
show a separate close/reopen capture, so no such provenance or reopen claim is
made. This is a residual evidence limitation, not a reported migration error.
No Stable API or serialized contract changed; `ActorProfile` migration remains
Experimental. No consumer project or Unity asset was edited by this worktree.

The focused Framework/Composition tests cover same-root content recomposition,
visual migration behavior, owner cleanup, and the Actor occurrence/selection
commit boundaries. No extra PEGA-specific Play Mode scenario was run or is
claimed. D08 closes at the package, test, publication, and authored-data
migration boundary above; this does not certify unrelated PEGA gameplay flows.

## Current Activity content / visibility closure — IF-ADR-009 — 2026-08-30

Current architecture:

```text
ActivityContentContribution
  -> Activity ownership
  -> Local Content Id
  -> Required / Optional
  -> Activity content lifecycle

ActivityVisibilityRule
  -> presentation only
  -> no ownership
  -> no Requiredness
  -> no Activity content lifecycle authority
```

Current post-split QA:

```text
Contribution Authority     3/3  PASS
Visibility Isolation       2/2  PASS
Lifecycle regression      16/16 PASS
------------------------------------
Current post-split evidence 21/21 PASS
```

The lifecycle regression explicitly proves that Visibility membership does not broaden
Contribution ownership. Presentation may change with zero Contribution callbacks, and
Contribution lifecycle may exit while presentation remains visible for another listed
Activity.

The historical ADR-009 `46`-case certification remains dated evidence for the earlier
combined boundary only.

Certification record:

[IF-ADR-009 Contribution / Visibility Technical Certification — 2026-08-30](../Reconciliation/IF-ADR-009-CONTRIBUTION-VISIBILITY-TECHNICAL-CERTIFICATION-2026-08-30.md)

## Current Player scoped closure — IF-ADR-023 / IF-ADR-023A / IF-ADR-024 — 2026-09-02

Current architecture:

```text
Local Player Host composition
  -> reusable PlayerActorRuntimeHost

ActorProfile
  -> Actor occurrence selection/configuration (implemented; optional visual content is subordinate)

PlayerActorDeclaration
  -> authored occurrence ID empty
  -> runtime occurrence identity established by physical preparation
```

Removed current authority:

```text
ActorProfile.LogicalActorHostPrefab
LogicalActorHost
SceneLogicalPlayerActorEvidence
HasLogicalActor
persistent authored PlayerActorDeclaration occurrence IDs
```

`LogicalActorsPrepared` remains semantic readiness terminology.

Current occurrence-identity invariant:

```text
before physical preparation boundary
  typed Player Actor occurrence ActorId unavailable

after identity establishment boundary
  typed PlayerActorDeclaration.ActorId valid

after preparation commit
  retained physical evidence is authoritative
```

Current Scene-Provided Play Mode proof:

```text
LogicalActorsPrepared
  Activity readiness = Ready
  projected = 1
  selected = 1
  prepared = 1
  failed = 0

GameplayReady
  Activity readiness = Ready
  projected = 1
  selected = 1
  prepared = 1
  failed = 0
```

Current Manager-Provisioned prepared replacement invariant:

```text
A Prepared + GameplayReady
  -> release contextual gameplay A
  -> release occupancy A by exact preparation ownership
  -> physical replacement A -> B
  -> canonical gameplay projection B
  -> same Activity occurrence readiness
```

Recoverable pre-commit failures restore A through canonical gameplay projection.
Post-commit gameplay failure keeps B authoritative and reports the committed
degraded state. `Slot.Revision` is mutable revision evidence and is not treated as
immutable Player occurrence identity.

Current ADR-024 integrated proof:

```text
[QA_PLAYER_FULL]
status = Passed
verdict = PLAYER QA CERTIFIED
cases = 16/16
```

Current scoped-access reconciliation:

```text
Route scope     = Route lifecycle ownership
Activity scope  = Activity lifecycle ownership
scene location  != scope authority
```

Current teardown rule:

```text
consumer may die before persistent runtime owner
→ consumer-side binding releases on OnDestroy
→ later owner release tolerates destroyed Unity wrapper
→ diagnostics do not dereference destroyed object
```

Certification and reconciliation records:

- [IF-ADR-023 Player Actor Runtime Technical Certification — 2026-08-29](../Reconciliation/IF-ADR-023-PLAYER-ACTOR-RUNTIME-TECHNICAL-CERTIFICATION-2026-08-29.md)
- [IF-ADR-023A Player Actor Occurrence Identity Boundary — 2026-08-31](../Reconciliation/IF-ADR-023A-PLAYER-ACTOR-OCCURRENCE-IDENTITY-BOUNDARY-2026-08-31.md)
- [IF-ADR-024 Prepared Actor Replacement Technical Certification — 2026-09-02](../Reconciliation/IF-ADR-024-PREPARED-ACTOR-REPLACEMENT-TECHNICAL-CERTIFICATION-2026-09-02.md)

## Current Camera and Actor occurrence target — IF-ADR-038 — 2026-09-30

~~~text
GameApplication startup -> Session Camera Assignment -> Occurrence -> Membership / Subject -> Output
Empty SharedGroup -> Output fallback
~~~

Session Camera authority explicitly activates Assignments. Route and Activity do not
own Assignment state, membership, or Output routing; Join/Leave changes membership
only. SharedGroup retains one occurrence per Assignment/Output and reconciles its
current eligible Actor Subjects into the TargetGroup. The Actor occurrence root owns
Player physical/spatial state and pose; its explicit ObservationTransform owns Camera
observation, and Actor replacement updates Subject evidence while preserving Player
and Camera Occurrence identity. Output, fallback, and PlayerInputManager physical
split-layout ownership remain.

The Player runtime ownership cut and the Session Camera runtime path are present in
source. `FrameworkRuntimeHost` materializes Outputs, creates Assignment occurrences,
integrates Player membership and routes transition coverage through Output fallback.
The assignment runtime supports Session-scoped, Individual and Shared Group modes,
membership/Subject reconciliation, and transactional replacement.

| Cut | Source status | Repository evidence | Remaining gate |
|---|---|---|---|
| CAMERA-038-A — Actor occurrence authority | Implemented in source | Actor-root ownership, optional visual content and explicit Subject authoring; Editor coverage exists | SceneProvided and ManagerProvisioned Unity revalidation |
| CAMERA-038-B — Definition / Assignment / Occurrence | Implemented in source | Definition, Assignment, mode-specific identity and identity/validation coverage exist | Unity import/compile and runtime certification |
| CAMERA-038-C — Outputs / Fallback | Implemented in source | Per-Output state, Fallback coverage and same-occurrence recovery have Editor coverage | Unity runtime certification across multiple Outputs |
| CAMERA-038-D — Zero-Player Session Camera | Targetless/fixed path implemented / validated; explicit Session/world target deferred | QA-NEW-004 current Session-scoped, Player-free continuity certification PASS 9/9 with `BaselineRestored`; FirstGame uses `NoSubject`; same Output/Assignment survives Route/Activity transitions | targetless cut closed; implement explicit world target only for a concrete consumer; broader IF-ADR-038 recertification remains separate |
| CAMERA-038-E — Membership / Subjects | Implemented in source | Current Player/Actor occurrence reconciliation and Subject updates have Editor coverage | Unity Join/Leave/replacement evidence |
| CAMERA-038-F — Individual per Player | Implemented / Integrated / Validated | Manual P1/P2 validation plus Framework EditMode 175/175 / Camera 78/78; IF-ADR-043 focused QAFramework 7/7 PASS proves `0 -> P1 -> P1+P2 -> P2 -> 0 -> P1 -> P1+P2`, exact `PlayerInput.camera`, stable Assignment/Output identity and zero frames without physical coverage | cut closed; broader IF-ADR-038 recertification remains separate |
| CAMERA-038-G — Shared group | Implemented / QA certified; Local Multiplayer consumer validation PASS 2026-10-06 | IF-ADR-042 dedicated QAFramework Play Mode 7/7 PASS on 2026-10-07 with `BaselineRestored`; consumer verified 1-player follow without orbit, 2-player framing, dolly/FOV on separation, and stable Subject under Actor rotation; Camera Editor 78/78 PASS (test suite scope remains distinct from QAFramework result) | focused SharedGroup gate closed; broader IF-ADR-038 recertification and transactional Assignment failure paths remain |
| CAMERA-038-H — Transactional Assignment change | Implemented in source | Candidate replacement, rollback and Output preservation have Editor coverage | Unity failure-path and multi-Output evidence |
| CAMERA-038-I — Remove Presentation / Request / Game Flow ownership | Package code removed | Old Presentation/Request symbols are absent from Runtime/Editor | Migrate and revalidate remaining serialized QA/consumer assets |
| CAMERA-038-J — Authoring / samples / assets | Partial | Getting Started, Local Multiplayer SharedGroup, Character Selection Fixed Follow and Character Selection Multiplayer Split Screen are migrated; the Character Selection samples and Local Multiplayer have manual Play Mode PASS | Migrate remaining consumer/QA assets and complete authoring validation |
| CAMERA-038-K — QA / regressions / documentation cleanup | Partial | Framework EditMode 175/175 and Camera Editor 78/78 PASS; QA-NEW-004 Play Mode 9/9 PASS; IF-ADR-042 SharedGroup 7/7 and IF-ADR-043 physical-participation 7/7 PASS; sample docs record current manual Play Mode evidence | focused SharedGroup and individual-participation QA gates closed; transactional Assignment failure paths and broader IF-ADR-038 recertification remain |

Current Framework EditMode execution is **175/175 PASS**, including Camera Editor
**78/78 PASS**. Manual Play Mode passed for Local Multiplayer SharedGroup,
Character Selection Fixed Follow, Character Selection Multiplayer Split Screen,
and IF-ADR-043 Output participation. QA-NEW-004 now provides current Play Mode
certification for the zero-Player Session-scoped Camera cut at **9/9 PASS** with
`BaselineRestored`. Focused SharedGroup QA is closed. Framework Editor tests cover invalid-candidate preservation/rollback, but Unity validation of transactional Assignment failure paths and broader
IF-ADR-038 recertification, remain pending. Historical Camera certifications stay dated evidence for their exact
former boundaries.

Previous IF-ADR-032 and IF-ADR-029/030 certifications remain historical evidence
for the exact former boundaries; they do not certify IF-ADR-038.

Historical records:

- [IF-ADR-029/030 Camera Composition and Framing Technical Certification — 2026-09-21](../Reconciliation/IF-ADR-029-030-CAMERA-COMPOSITION-FRAMING-TECHNICAL-CERTIFICATION-2026-09-21.md)
- [IF-ADR-030 Local Multiplayer Consumer Unity Proof — 2026-09-20](../Reconciliation/IF-ADR-030-LOCAL-MULTIPLAYER-CONSUMER-UNITY-PROOF-2026-09-20.md)
- [Camera Full Technical Certification — 2026-09-12](../Reconciliation/IF-CAMERA-FULL-TECHNICAL-CERTIFICATION-2026-09-12.md)

## Current Stage B / FIRSTGAME priorities

1. **Player** — Scene Player physical/contextual lifecycle has historical proof through `GameplayReady`; Actor occurrence now owns physical/spatial state and replacement pose. Character Selection and Character Selection Multiplayer Split Screen migration/Play Mode are complete; broader Unity recertification and remaining sample migrations are pending.
2. **Loading / Readiness** — positive Game Flow consumer lane proven; negative/terminal robustness remains QA-owned.
3. **Camera** — IF-ADR-038 is Accepted. Assignment/Occurrence/Fallback runtime cuts A-H remain present; CAMERA-038-L derives `PlayerInput.camera` topology from Individual Assignments. Local Multiplayer SharedGroup, Character Selection Fixed Follow, and Character Selection Multiplayer Split Screen are migrated and have manual Play Mode PASS. IF-ADR-043 physical Output participation passed manual 0/1/2/Leave/Rejoin validation and current automated regressions. Framework EditMode is 175/175 PASS, Camera Editor 78/78 PASS, and QA-NEW-004 Session Camera continuity is 9/9 PASS. Focused SharedGroup QA is closed; transactional Assignment failure paths and broader IF-ADR-038 recertification remain pending.
4. **Pause** — runtime certified; remaining work is consumer authoring/usability only.
5. **Audio** — IF-ADR-040 Audio composition migration validated: EditMode 5/5 + QA-NEW-005 12/12 with `BaselineRestored`; historical 44/44 remains pre-migration evidence. Consumer integration is proven; API maturity promotion is separate.
6. **Progression Save** — real consumer persistence/usability proof remains.
7. **Editor/Product Surface** — continue feature-owned Inspector/workflow evidence under ADR-010.

## Future / deferred contracts

- exact-Slot public Join;
- public Slot/device/InputUser/control-scheme ownership observation;
- device disconnect/reconnect and reassignment semantics;
- heterogeneous per-Slot Host Provisioning;
- Scene-Provided prepared Actor replacement, pending an explicit physical-ownership contract;
- generic respawn/checkpoint/dynamic Spawn beyond ADR-021;
- application-scoped stable-ID resolver;
- Session-scoped frame-rate override;
- persisted frame-rate preference integration;
- advanced BGM simultaneous-source/crossfade semantics unless separately accepted.

`PLAYER-COMMAND-SURFACE-READINESS / DEFERRED` remains a product-availability concern: valid authored commands may be runtime-unbound and must reject without fallback until live scoped access exists.

## Current architecture / reconciliation records

- [IF-ADR-038 — Session Player Camera Assignments and Occurrence Lifecycle](../ADRs/IF-ADR-038-Session-Player-Camera-Assignments-and-Occurrence-Lifecycle.md)
- [IF-ADR-043 — Individual Player Camera Output Physical Participation](../ADRs/IF-ADR-043-Individual-Player-Camera-Output-Physical-Participation.md)
- [IF-ADR-044 — Consumer-Controlled Player Runtime Gameplay Availability](../ADRs/IF-ADR-044-Consumer-Controlled-Player-Runtime-Gameplay-Availability.md)
- [IF-ADR-045 — Persistent Content Scene Reference Must Survive Player Builds](../ADRs/IF-ADR-045-Persistent-Content-Scene-Reference-Player-Builds.md)
- [IF-ADR-041 — Route-Scoped Activity Transition Observation](../ADRs/IF-ADR-041-Route-Scoped-Activity-Transition-Observation.md)

- [IF-ADR-009 — Activity Local Visibility Rules](../ADRs/IF-ADR-009-Activity-Local-Visibility-Rules.md)
- [IF-ADR-015 — Player Provisioning Commands and Consumer Observation Surface](../ADRs/IF-ADR-015-Player-Provisioning-Commands-and-Consumer-Observation-Surface.md)
- [IF-ADR-019 — Session Player Lifetime and Activity Representation Authority](../ADRs/IF-ADR-019-Session-Player-Lifetime-and-Activity-Representation-Authority.md)
- [IF-ADR-020 — Session Player Leave and Resource Release Authority](../ADRs/IF-ADR-020-Session-Player-Leave-and-Resource-Release-Authority.md)
- [IF-ADR-021 — Route Spatial Entry and Activity Explicit Relocation](../ADRs/IF-ADR-021-Activity-Player-Actor-Initial-Placement-Authority.md)
- [IF-ADR-029/030 Camera Composition and Framing Technical Certification — 2026-09-21](../Reconciliation/IF-ADR-029-030-CAMERA-COMPOSITION-FRAMING-TECHNICAL-CERTIFICATION-2026-09-21.md)
- [IF-ADR-030 Local Multiplayer Consumer Unity Proof — 2026-09-20](../Reconciliation/IF-ADR-030-LOCAL-MULTIPLAYER-CONSUMER-UNITY-PROOF-2026-09-20.md)
- [Camera Output Participation and Layout Authority Reconciliation — 2026-09-12](../Reconciliation/IF-CAMERA-OUTPUT-LAYOUT-AUTHORITY-RECONCILIATION-2026-09-12.md)
- [IF-ADR-028 Focused Physical Presentation / PlayerInput Validation — 2026-09-17](../Reconciliation/IF-ADR-028-FOCUSED-VALIDATION-2026-09-17.md)
- [Camera Full Technical Certification — 2026-09-12](../Reconciliation/IF-CAMERA-FULL-TECHNICAL-CERTIFICATION-2026-09-12.md)
- [IF-ADR-026 Shared Camera Technical Certification — 2026-09-09](../Reconciliation/IF-ADR-026-SHARED-CAMERA-TECHNICAL-CERTIFICATION-2026-09-09.md)
- [IF-ADR-023 — Player Actor Runtime Host and Presentation Authority](../ADRs/IF-ADR-023-Player-Actor-Runtime-Host-and-Presentation-Authority.md)
- [IF-ADR-024 — Prepared Actor Replacement Public Contract](../ADRs/IF-ADR-024-Prepared-Actor-Replacement-Public-Contract.md)
- [IF-ADR-009 Contribution / Visibility Technical Certification — 2026-08-30](../Reconciliation/IF-ADR-009-CONTRIBUTION-VISIBILITY-TECHNICAL-CERTIFICATION-2026-08-30.md)
- [Historical Player Aggregate Recertification — 2026-08-24](../Reconciliation/IF-PLAYER-CURRENT-AGGREGATE-RECERTIFICATION-2026-08-24.md)
- [IF-ADR-015B — Player Actor Selection Public Surface Certification — 2026-08-26](../Reconciliation/IF-ADR-015B-Player-Actor-Selection-Public-Surface-Certification-2026-08-26.md)
- [IF-ADR-023 Player Actor Runtime Technical Certification — 2026-08-29](../Reconciliation/IF-ADR-023-PLAYER-ACTOR-RUNTIME-TECHNICAL-CERTIFICATION-2026-08-29.md)
- [IF-ADR-023A Player Actor Occurrence Identity Boundary — 2026-08-31](../Reconciliation/IF-ADR-023A-PLAYER-ACTOR-OCCURRENCE-IDENTITY-BOUNDARY-2026-08-31.md)
- [IF-ADR-024 Prepared Actor Replacement Technical Certification — 2026-09-02](../Reconciliation/IF-ADR-024-PREPARED-ACTOR-REPLACEMENT-TECHNICAL-CERTIFICATION-2026-09-02.md)

## Documentation maintenance

- accepted ADRs remain normative;
- reconciliation records hold dated technical evidence;
- this tracker holds current mutable state, not full execution history;
- FIRSTGAME evidence is consumer/product evidence;
- historical certification counts are preserved rather than rewritten to imply later coverage.

## IF-PLAYER-MATURITY-004 — Public contract maturity

Stable, bounded contracts: PlayerGameplayAvailabilityBlockTrigger, PlayerGameplayAvailabilityBlockToken, PlayerGameplayAvailabilityBlockResult, PlayerGameplayAvailabilityBlockStatus; ISessionCameraAssignmentCommandPort and ISessionCameraAssignmentCommandConsumer.

Still Experimental: IPlayerSessionScopedAccess as a whole, Manager-Provisioned/Session profiles and Actor profiles, SessionCameraAssignmentCommandTrigger, SessionCameraAssignmentAsset, CameraOutputDefinition, and ActorCameraSubjectAuthoring. Availability methods remain callable through the Experimental scoped-access interface. Stable Camera command contracts accept Experimental Assignment assets; their status does not extend to those dependencies.

Evidence boundary: IF-ADR-044 QA 8/8 (BaselineRestored) plus FirstGame manual P1/P2 ownership, teardown and Pause composition; IF-ADR-039 Framework Editor/GameFlow evidence for Activate/Replace/Clear, including invalid-candidate state preservation in Editor tests. These results cover recorded scenarios, not Transition composition for Availability or every Unity Assignment failure topology. SharedGroup IF-ADR-042 QA 7/7 is closed; broader IF-ADR-038 recertification remains open.

Historical QA/consumer runs in QAFramework and FirstGame resolved Framework through a local file: dependency and did not record an immutable Framework SHA. This does not invalidate results for tested behavior. Under IF-GOV-001 §8, routine future records capture the scenario/result, known Unity/package source and version, cleanup, and revision when available. Exact execution identity and additional artifacts are required only by an applicable gate or a candidate-specific claim that depends on them.

## IF-ADR-048 Phase 2 closeout review — 2026-10-14

**Disposition: Phase 2 remains open; do not advance to Phase 3.** The project
workspace rules prohibit this executor from running Unity, NUnit, Play Mode,
smokes or batchmode. This review used the Project Owner's supplied Test Runner
screenshot and terminal lines, static source inspection, package-resolution
inspection and `git diff --check`; no execution result was produced by this
review.

The Project Owner supplied the QAFramework EditMode screenshot showing
**357/357 passed, 0 failed**. It includes the Framework Persistent Content
(24 tests), Route Lifecycle (8), and Progression Save (8) assemblies. The same
reported suite includes both `ActivityCommitAuthorityProjectionTests` and the
three `FrameworkRuntimeHostControlledStopTests` UnityTest cases. This is valid
user-reported evidence for that run, but its screenshot has no raw XML/runner
log, Unity version or source manifest. The later I4.2 OBSERVABLE terminal is
recorded above as user-reported **PASS 8/8**, `cleanup='BaselineRestored'`; it
also lacks Unity version and Framework source identity. No historical LEASE
BLOCKED result is reclassified.

Current working-source identifiers, calculated for a reproducible next run:

- Framework `HEAD`: `861620ca00b662a31d3542ff79b5c1f632d843ee` (dirty working tree).
- Framework manifest SHA-256: `418396ffa4374dd1dd295ca21fd200a1218e43fa05d0207e8373760856516564`
  over 2,049 files under `Runtime/`, `Tests/` and `package.json`; each file is
  SHA-256 hashed, normalized relative paths use `/`, records are sorted by
  ordinal path and hashed as UTF-8/LF `digest  path` lines. This identifies the
  current working snapshot only; it does not retroactively bind the screenshot
  or prior terminals to that snapshot.
- QAFramework `HEAD`: `669b0e93ef63eadb6babd4a76498364f3319ef44` (dirty working
  tree). The seven in-scope QA asset trees have manifest SHA-256
  `80e9bf026f3277bcc6c91fbbfc05edb92e2bc7fda56dd7f2ba36255cf93487fd`
  (383 files, same manifest algorithm). `Packages/manifest.json` SHA-256 is
  `320431e00f9a3d04706b79c5c981b6f4b846d45bb6d937db2fd3af1108690cd8` and
  `Packages/packages-lock.json` SHA-256 is
  `4af5e8592ef6e1cff2e72bde24b65263b4cb5a42ad21ec708663dfec1e08ebe8`;
  Framework resolves through `file:C:/Projetos/ImmersivePackages/com.immersive.framework`.

Static inspection also found these named Phase 2 gaps:

1. The Host shutdown fixtures prove startup, Pause restoration, Route release
   rejection/retry, Persistent Content Session release rejection/retry and
   same-Host ownership. They do not exercise I-04's required single integrated
   shutdown with two joined Session occurrences, Camera Assignment/Output and
   Pause/Input receipts, injected cleanup rejection and retry to baseline.
2. I-05 has two reported-green Activity authority projection NUnit cases, but
   no current-source integrated QA terminal was supplied for the planned
   pre-commit and post-commit Route/Activity failure matrix with owner, result
   and restored-baseline assertions.
3. I-06's Progression Save NUnit suite is present in the screenshot, while the
   Phase 2 matrix still has no QAFramework Stable Store scenario. Static source
   review found no active Save consumer in QAFramework; a fabricated backend
   smoke would not establish behavior of a real consumer implementation.
4. The 357/357 report and supplied QA terminals have not been tied to the
   current Framework/QA manifests above. Candidate-specific execution identity
   remains unproven, and the full working-tree `git diff --check` currently
   reports trailing whitespace in Unity-serialized empty fields and generated
   `.meta` files.

The 357/357 screenshot and supplied scenario terminals are preserved as
user-reported evidence; they are not discarded or promoted beyond their
recorded scope. The current code changes remain implemented, but these gaps
prevent the required reviewed, source-identified Phase 2 exit. Publication
remains **NO-GO**.

## IF-ADR-048 Phase 2 test-gap follow-up — 2026-10-14

**Disposition: Phase 2 remains open / NO-GO.** The Project Owner authorized
creating missing tests and attempting their Unity execution in this session.
No test result is claimed from the attempts below.

Added current-source NUnit coverage:

- I-05: `RouteCommitAuthorityProjectionTests` checks that a pre-commit Route
  failure does not claim destination authority and that a post-commit reveal
  failure projects the committed Route and Activity. These are result/state
  projection tests, not injected lifecycle failures or integrated QA evidence.
- I-04: `ControlledStop_TwoJoinedPlayersCameraAndPause_RetriesSameHostToBaseline`
  joins two QAFramework Session Players, waits for their exact individual
  Camera Assignment/Output and `PlayerInput.camera` bindings, verifies the
  supported Pause/Input binding and pause restoration, injects one Session
  participant release rejection, and checks canonical Leave, cleared physical
  owners, exact Host/root retention and same-Host retry. This covers the
  integrated two-Player shutdown slice; it does not replace the remaining
  per-stage Camera fault matrix or every Activity/Route teardown injection.
- I-06: `JsonStore_ImplementsStableReadWriteDeleteContractWithExactPayload`
  exercises the real JSON implementation through `IProgressionSaveStore` for
  Missing -> Written -> Found -> Deleted -> Missing and exact Binary payload
  preservation. `JsonStore_WriteFailureDoesNotClaimTheSlotWasWritten` checks
  that a real backend write failure is not reported as success. Existing
  payload immutability, value equality, formats and result-code cases remain.
  The concrete JSON adapter is Experimental; these tests do not promote its
  construction API or establish a QA consumer smoke.

Unity execution status: **BLOCKED before compilation/Test Runner**. Both the
batch invocation and the GUI Editor attempt stopped when the Unity Licensing
Client IPC channel `LicenseClient-renat` refused the connection; no focused
test XML/result file was produced. No Unity window was available to control.
The available `dotnet` command has no installed SDK, so it could not provide a
separate C# build result. These are environment blocks, not test failures.
Scoped `git diff --check` completed without whitespace errors and the changed
test asmdef parses as JSON.

Current working-source identity for a subsequent run:

- Framework HEAD `861620ca00b662a31d3542ff79b5c1f632d843ee` (dirty working tree).
- Framework manifest SHA-256 `983fbd4b2b041d29f244e5b0ed22f036b544569eabbef104bb8a26a2c46697ac`
  over 2,051 files under `Runtime/`, `Tests/` and `package.json`, using the
  manifest algorithm recorded in the closeout above.
- QAFramework remains at HEAD `669b0e93ef63eadb6babd4a76498364f3319ef44`
  (dirty working tree); no QAFramework asset or scenario changed in this
  follow-up.

Remaining Phase 2 evidence gaps include I-05's current-source integrated
Route/Activity pre-commit and post-commit failure terminal with owner, result
and restored-baseline assertions; I-06's exact-candidate QA terminal; and
candidate-specific execution provenance. The new I-04 and I-06 tests must run
in Unity before they can be recorded as PASS. Keep Phase 2 and publication
**NO-GO** until those evidence requirements are reviewed; this follow-up does
not close a workpackage or phase.

## IF-ADR-048 Phase 2 user-run validation follow-up — 2026-10-14

The Project Owner supplied a Unity Test Runner screenshot showing **362 passed,
0 failed** in QAFramework EditMode. `FrameworkRuntimeHostControlledStopTests`
shows 4/4 green, including
`ControlledStop_TwoJoinedPlayersCameraAndPause_RetriesSameHostToBaseline`;
the Progression Save assembly also shows 10/10 green. This supersedes the
execution-status statements above that those newly added I-04/I-06 NUnit tests
were still awaiting a Unity run. The integrated I-04 two-Player Camera/Pause
controlled-stop slice is now user-reported **PASS**; its other per-stage
Camera/Leave/Activity/Route failure injections remain outside this test.

The Project Owner also supplied terminal results:

- `QA-NEW-002`: **PASS**, submitted/completed Activity readiness requests,
  pending state proved, release issued, baseline restored, empty
  `firstDivergence` and `cleanupIssue`.
- `QA-NEW-003`: **PASS**, Route A → B → restored A, exact owner survived,
  baseline restored, empty `firstDivergence` and `cleanupIssue`.

These close only the reported Activity-readiness and successful Route
replacement executions. They do not establish the planned integrated
pre-commit and post-commit Route/Activity failure matrix; in particular,
`RouteCommitAuthorityProjectionTests` remains projection coverage rather than
an injected lifecycle-failure terminal. The Progression Save NUnit PASS also
does not substitute for the planned QAFramework Stable Store terminal.

Evidence is user-reported. The screenshot has no raw XML, Unity version or
runner-generated candidate manifest. The QAFramework lock resolves
`com.immersive.framework` through
`file:C:/Projetos/ImmersivePackages/com.immersive.framework`, but the supplied
run itself does not print source identity. No Runtime, Tests, package, QA
asset, Packages or ProjectSettings files were changed after the supplied
results; only this tracker was updated. On that shared-workspace basis, the
run is associated with these current working-byte manifests:

- Framework HEAD `861620ca00b662a31d3542ff79b5c1f632d843ee` (dirty); SHA-256
  `bf507bd7c3c43e4087309694e41d774c95f71b9bb7244eca0d183c18f9946e6d`
  over 2,051 files in `Runtime/`, `Tests/` and `package.json`.
- QAFramework HEAD `669b0e93ef63eadb6babd4a76498364f3319ef44` (dirty); SHA-256
  `6dadfec4fb62edd82fa3bb246b693629a55c104cc19b09f9cf9cebc5fada3060`
  over 711 files in `Assets/`, `Packages/` and `ProjectSettings/`.

The Unity version and raw XML remain unavailable, so these are user-reported
results associated with exact shared-workspace source bytes, not independently
reproduced publication certification. Phase 2 remains **in progress / NO-GO**;
publication remains **NO-GO**.

## IF-ADR-048 Phase 2 post-commit failure regression — 2026-10-14

The Project Owner's previously supplied **362/362 EditMode** screenshot and
`QA-NEW-002` / `QA-NEW-003` terminals remain valid at the source identity
recorded in the preceding section. After those runs, one additional I-05
integration test was authored in
`Tests/Editor/PersistentContent/FrameworkRuntimeHostControlledStopTests.cs`:

- `PostCommitReadinessFailure_RouteStartupActivityRetainsCommittedRouteAndRestoresBaseline`
  starts the real Framework Host on its authored Route/Activity, requests a
  second persisted Route whose Startup Activity materializes a persisted
  Activity-owned content scene with one Required readiness participant, and
  fails that participant only after its occurrence reaches `Preparing`. It
  asserts `FailedCommittedTargetNotReady` with
  `DestinationAuthoritative=true` while the exact target Route and its Startup
  Activity remain current. It then requests the original Route and asserts the
  original Route/Activity, restored active scene, one readiness release
  callback, and unloaded failed Route and Activity content.
- The test changes no Runtime implementation, public API, serialized product
  asset or Stable contract. Its QA-only readiness participant remains
  Experimental; the test does not promote that surface.
- This new test has **not** been compiled or executed in Unity. The earlier
  362-test screenshot does not cover it. The current Framework working source
  is HEAD `861620ca00b662a31d3542ff79b5c1f632d843ee` (dirty), with manifest
  SHA-256 `a8b5ef0a5d622bac672b3352685fa2a82944471d1008eede51747821875d567d`
  over 2,051 files in `Runtime/`, `Tests/` and `package.json`, using the
  manifest procedure recorded above. This is the candidate identity for the
  next run, not an execution identity.

The latest user-reported Save assembly result remains **10/10** and covers the
current NUnit payload/store contract suite, including payload immutability,
real JSON read/write/delete through `IProgressionSaveStore`, backend write
failure and distinct result-code preservation. QAFramework has no active
Progression Save consumer; no fake QA consumer or duplicate runtime smoke was
added. That consumer-level evidence remains absent and must stay distinct from
the package-contract PASS.

`git diff --check -- Tests/Editor/PersistentContent/FrameworkRuntimeHostControlledStopTests.cs`
completed without whitespace errors. No Unity compile/test was run in this
follow-up. I-05 remains open pending this new integration test's Unity result.
The current integrated evidence still does not cover Route pre-commit failure
or a direct Activity-request post-commit failure; the new test covers a Route
request whose Startup Activity fails readiness after Route commit. Phase 2 and
publication remain **in progress / NO-GO**.

## IF-ADR-048 Phase 2 user-run 363-test result and I-05 extension — 2026-10-14

The Project Owner supplied a Unity Test Runner screenshot showing
**QAFramework 363/363 passed, 0 failed**. The screenshot shows
`FrameworkRuntimeHostControlledStopTests` at **5/5 green**, including the
Route Startup Activity post-commit readiness regression described above. This
supersedes the previous statement that the Route integration test had not been
run. The result is user-reported: the screenshot does not include Unity
version, raw runner XML or an execution-generated source manifest, so it is
not candidate-specific release certification.

After that screenshot, the I-05 test was extended and renamed to
`PostCommitReadinessFailure_RouteAndDirectActivityRetainCommittedOwnersAndRestoreBaseline`.
It retains the already-reported Route case and adds a direct Activity request
whose required readiness participant fails after commit, then checks retained
Route/Activity authority and recovery to the exact baseline Activity. The
extension has not yet been compiled or run in Unity; the screenshot does not
cover these new assertions. It changes no Runtime implementation, public API,
serialized product asset or Stable contract.

I-05 remains open pending Unity validation of the extended test and integrated
pre-commit failure evidence. Candidate-specific Phase 2 evidence and the
remaining approved evidence matrix are also outstanding. Phase 2 and
publication remain **in progress / NO-GO**.

## IF-ADR-048 Phase 2 readiness regression diagnosis — 2026-10-14

The Project Owner ran the combined Route + direct Activity version and
reported a failure after 7.220 seconds: the expected Route committed-readiness
error did not appear. The supplied log excerpt contains Host startup and
controlled-stop cleanup only; it does not establish whether the test ever
captured the target readiness participant or issued `FailPreparation`.

The regression was split to preserve the previously reported-green Route test
under its original name and isolate direct Activity failure in a separate
UnityTest. Both cases now enqueue the expected error only immediately before
the corresponding `FailPreparation` call. If the readiness phase is not
reached, the failure assertion reports the loaded scene, participant state
and request task status instead of being masked by an unconsumed expected-log
entry. This is a test-diagnostic correction; it does not change Runtime or
claim that the missing log was caused by a Runtime defect.

These latest test-source changes have only passed scoped static whitespace
validation; they have not been compiled or run in Unity. I-05 remains open,
and Phase 2/publication remain **in progress / NO-GO**.

## IF-ADR-048 Phase 2 follow-up: Activity fixture identity lost on import — 2026-10-14

The Project Owner reran the separated Route Startup Activity integration and
reported that the request faulted before the persisted Activity content scene
loaded (`Scene valid=False`, no readiness participant, `requestStatus=Faulted`).
The supplied direct-Activity log identifies the same fixture failure more
precisely: `RequestActivityAsync` rejected the target because its Activity ID
was missing, and the diagnostic showed the default Activity display name. The
readiness failure was therefore never injected; this output does not show a
Runtime post-commit readiness regression.

The fixture now saves/imports the Activity identity and display name before
assigning the Activity Content Profile, then checks those serialized values
again after profile assignment and a second import. It also verifies the exact
reloaded profile reference and rechecks identity after entering Play Mode,
immediately before each request. These assertions localize any repeated asset
round-trip loss to fixture preparation instead of letting a later request
fault obscure it. No Runtime, public API or Stable contract changed.

This correction has only received static source/diff inspection; Unity compile,
EditMode and PlayMode execution remain pending. Rerun both
`PostCommitReadinessFailure_RouteStartupActivityRetainsCommittedRouteAndRestoresBaseline`
and `PostCommitReadinessFailure_DirectActivityRetainsCommittedOwnerAndRestoresBaseline`.
I-05 remains open; Phase 2 and publication remain **in progress / NO-GO**.

## IF-ADR-048 Phase 2 follow-up: direct Activity recovery release count — 2026-10-14

The Project Owner reran the two post-commit readiness tests and reported one
remaining failure: the direct Activity test expected two readiness release
callbacks but observed one. Its trace confirms the intended behavior: the
failed target Activity was occurrence 2, the recovery request restored the
baseline Activity, and that operation released one Activity-owned scene. This
test has one failed committed Activity occurrence; the Route variant is a
separate test and its callback counter is not shared.

The stale direct-test assertion was corrected from two callbacks to one and
its diagnostic now refers to the single occurrence. The Project Owner then
supplied a Unity Test Runner screenshot showing **QAFramework 364/364 passed,
0 failed**, with `FrameworkRuntimeHostControlledStopTests` at **6/6 green**;
both the direct Activity and Route Startup Activity post-commit tests appear
green. This supersedes the pending-rerun status above. The result is
user-reported evidence; the screenshot does not include Unity version, raw
runner XML or a source manifest/hash for the execution.

No Runtime or Stable contract changed in the assertion correction. The two
post-commit regressions are now user-validated, but I-05 remains open for its
other recorded integration evidence. Phase 2 and publication remain **in
progress / NO-GO**.

## IF-ADR-048 I-05 Route pre-commit projection follow-up — 2026-10-14

The preceding 364/364 screenshot remains user-reported evidence for the source
that existed before this follow-up. It does not cover the changes below.

Static tracing of `RouteLifecycleRuntime.StartRouteAsync` found a pre-commit
partial outcome: the current Activity can be cleared before Scene Lifecycle
rejects an unavailable target Primary Scene. The canonical Route remains the
previous Route, but the Host previously kept its pre-request Activity snapshot
because it projected Route results only on success or when the destination
Route was authoritative. This left Host state stale relative to the live
GameFlow authority.

The Host now projects the current `RouteLifecycleStartResult` after a
non-authoritative Route result when the exact previous Route remains live. The
new integration regression,
`RoutePrimarySceneUnavailableBeforeCommit_ProjectsRetainedRouteAndCanRestoreActivity`,
uses a valid Route identity with an unavailable Primary Scene, asserts the
failed destination is not authoritative, checks that Host state matches the
retained Route and cleared Activity, verifies the primary scene and Transition
Gate, then restores the baseline Activity through the same Host.

This is a scoped Runtime state-projection correction and integrated test for
the observed partial Route outcome; it does not add blanket rollback or alter
Stable API. The test and correction have not been compiled or run in Unity.
`git diff --check` passed for the changed Runtime and test files. Current
Framework working-source manifest SHA-256 at that checkpoint was
`7b340c1753191fde554e56e088eb2e7fcea9ee20d253cc3a58e734df1275b092` over
2,051 files under `Runtime/`, `Tests/` and `package.json`; it identifies the
source before the subsequently reported Unity run and follow-up below, not an
execution identity.

I-05 remains open pending Unity validation of this pre-commit regression and
review of the remaining applicable failure paths. Phase 2 and publication
remain **in progress / NO-GO**.

### User-run follow-up — unavailable Route diagnostic log — 2026-10-14

The Project Owner ran
`RoutePrimarySceneUnavailableBeforeCommit_ProjectsRetainedRouteAndCanRestoreActivity`.
The failure was an unconsumed Unity `Error` log emitted for the deliberately
unavailable target Primary Scene, rather than a reported assertion about Route
or Activity ownership. The same log exposed a diagnostics defect: for a
non-authoritative `FailedInvalidConfig` result, the Host labeled the rejected
target Route as `currentRoute`, even though the previous Route remained the
live authority.

The regression now expects the specific Scene Composition error and also
requires its structured fields to identify the retained `host-stop.route` as
current. Route request summary and diagnostic fields now project current Route,
Activity and readiness from the Host's canonical state. For non-authoritative
outcomes, `previousRoute` is taken from that retained state; authoritative
results continue to report the previous Route carried by their lifecycle
result. No lifecycle policy or public API changed.

Static `git diff --check HEAD` passed for the changed Runtime, state and test
files. The 2,051-file Runtime/Tests/package manifest for this updated source is
`be660ae6cbfd643f4b39b52e8cde6ed9d427f100744bef779ec182639dd02ce9`.
Unity compilation and rerun remain pending; no PASS is claimed. I-05, Phase 2
and release remain **in progress / NO-GO**.

### User-run follow-up — retained Activity projection remained stale — 2026-10-14

The Project Owner reran the unavailable-Route regression. The expected error
log was consumed and correctly reported `host-stop.route` as current, but the
test then found `Host.State.CurrentActivity` still pointing to `Host Stop
Activity` after the runtime had cleared it. The trace shows the clear/release
completed before the target Primary Scene composition failed.

`RouteLifecycleRuntime.StartRouteAsync` now updates its retained Route result
immediately after the previous Activity clear completes. When Game Flow sees
that the target Route did not start, it refreshes its flow-context projection
from the Route Lifecycle owner. The regression also checks that the retained
Route result and Host state both expose the baseline Route with no current
Activity, then verifies recovery to the baseline Activity.

`git diff --check HEAD` passed for the changed Runtime and test files. The
2,051-file Runtime/Tests/package manifest for this source is
`1aeb4fef20539a4cb163f2f606787481e4efceaf68c8926ab1ad13725ec1d178`.
Unity compilation and rerun remain pending; I-05, Phase 2 and release remain
**in progress / NO-GO**.

### User-run validation — Route pre-commit projection — 2026-10-14

The Project Owner supplied a Unity Test Runner screenshot showing **QAFramework
365/365 passed, 0 failed**. It shows `Immersive.Framework.PersistentContent.Editor.Tests.dll`
at 28/28 and `FrameworkRuntimeHostControlledStopTests` at **7/7**, including
the unavailable-Route pre-commit regression and the two post-commit readiness
recovery cases. This resolves the reported assertion failure for that run and
supersedes the prior pending-rerun status for these integrated regressions.

The result is user-reported from the screenshot. It does not include Unity
version, raw NUnit XML or a runner-generated source fingerprint. The Framework
working-source manifest remains
`1aeb4fef20539a4cb163f2f606787481e4efceaf68c8926ab1ad13725ec1d178` over 2,051
Runtime/Tests/package files; the screenshot itself does not bind the run to
that fingerprint. Record the three I-05 integration cases as user-reported
PASS, but keep I-05/Phase 2 open for source-identified certification and the
remaining readiness evidence review. Release remains **NO-GO**.

## IF-ADR-048 Phase 2 closure — composed evidence accepted — 2026-10-14

**Disposition: Phase 2 CLOSED; proceed to Phase 3 entry preparation.** The
Project Owner directed that behavior already exercised by complementary
component, integration and QA scenario proofs be accepted compositionally;
one bespoke test is not required when the combined evidence covers the same
contract boundary and recovery outcome. This disposition supersedes earlier
tracker notes that kept Phase 2 open solely for a separately named test or
because evidence was split across focused suites.

The Project Owner supplied the Unity Test Runner screenshot showing
**QAFramework 365/365 passed, 0 failed**. It includes all displayed Editor
assemblies, including Persistent Content **28/28** and
`FrameworkRuntimeHostControlledStopTests` **7/7**. The latter covers startup
and controlled stop, retained roots, same-Host release retry, two joined
players with Camera/Pause cleanup, post-commit direct Activity and Route
readiness failures, and pre-commit unavailable Route recovery. These results
compose with the previously supplied component suite and QA scenario evidence
recorded in this tracker for Player/Session, Pause/Input, Camera, Route and
Activity behavior. The Progression Save suite is **10/10** for its Stable
`IProgressionSaveStore` payload/result contract. QAFramework has no active
Progression Save consumer, so a fabricated consumer smoke is not required.

The composite evidence is accepted at its reported scope; no additional
Phase 2-specific test remains to be requested. The historical IF-ADR-046 I4.2
LEASE result remains **BLOCKED 0/3** and is not relabeled PASS: it is outside
the accepted Stable Join claim and does not block this phase. Accepted bounded
residuals remain: terminal Unity callbacks are best-effort; asynchronous
GameFlow has no arbitrary timeout; partial Route outcomes can be legitimate;
Progression Save guarantees remain within the Stable store/payload boundary;
Experimental APIs and evidence do not promote or enlarge Stable contracts.

The 365/365 result is user-reported against QAFramework's local `file:` package
resolution. The Framework source manifest associated with the run in the
preceding checkpoint is
`1aeb4fef20539a4cb163f2f606787481e4efceaf68c8926ab1ad13725ec1d178` over 2,051
Runtime/Tests/package files. Subsequent local cleanup changed only whitespace
in Unity `.meta` files; it did not change Runtime or test source. This closes
operational integrity but does **not** certify an immutable release candidate
or exact distributed artifact.

Phase 3 is the next gate. Its entry action is to review and freeze the current
mission source as a clean Git revision, then complete the Stable contract to
test/consumer matrix for QAFramework, FirstGame and PEGA. The current package
tree is still dirty, so no candidate SHA is claimed and no candidate-specific
recertification has begun. The generated `obj/Debug` outputs discovered during
preparation have been removed from the candidate index and workspace.
Phase 4 exact-artifact consumer validation and Phase 5 release GO remain
pending; publication stays **NO-GO**. No Unity execution was performed in this
documentation update.

## Phase 3 — candidate recertification — 2026-10-14

The approved Stable inventory remains the 107 Runtime types reconciled in
Phase 1. The Project Owner supplied the QAFramework Test Runner result after
the candidate SHA was provided. It shows **365/365 passed**, including
Persistent Content 28/28, Host Admission 6/6, Host Controlled Stop 7/7,
Player Participation 106/106, Progression Save 10/10 and Identity 19/19. The
QAFramework manifest and lock resolve the Framework from the local package
checkout. At intake, this checkout was clean at the frozen SHA above. The
screenshot has no raw NUnit XML or embedded SHA; this is user-reported
candidate evidence linked by the requested exact revision and local dependency.

The supplied QA terminals report **PASS** and `BaselineRestored` for IF-ADR-042
(6/6), IF-ADR-043 (7/7), IF-ADR-044 (8/8), IF-ADR-046 I4 Minimal (1/1), and
IF-ADR-046 I4.2 Observable (8/8). Previously supplied Player Session Join and
Leave/rejoin evidence is accepted compositionally with the Player Participation
suite. The separate I4.2 LEASE result remains Experimental and BLOCKED; it is
not included in the Stable claim.

The matrix records the evidence and boundary without requiring a bespoke test
where complementary package and scenario results establish the same guarantee.

| Workpackage / guarantee group | Candidate evidence supplied | Phase 3 disposition |
|---|---|---|
| I-01 — Scene Lifecycle participant ledger / Persistent Content | `SessionCompositionReleaseTests` and Host startup/shutdown/retry; Persistent Content 28/28 and Host group 7/7. | **PASS** — retained scope, receipts and retry asserted by candidate Editor run. |
| I-02 — scoped release, Availability and physical receipts | Player Participation 106/106, Pause suite green, IF-ADR-044 8/8 and supplied Join/Leave composition. | **PASS** — scoped ownership, release and baseline evidence; artifact consumers remain Phase 4. |
| I-03 — Host admission, bootstrap and controlled stop | Host Admission 6/6 and `FrameworkRuntimeHostControlledStopTests` 7/7. | **PASS** — startup, retained ownership, failure and same-Host retry. |
| I-04 — player, Camera, Activity and Route teardown | Host two-Player/Camera/Pause cleanup test within 7/7; Camera, Pause and Player Participation suites; IF-ADR-043 7/7. | **PASS** — receipt release and baseline restoration covered compositionally. |
| I-05 — GameFlow partial failure and recovery | Three Host integration cases within 7/7 cover pre-commit Route failure, post-commit readiness failure and direct Activity readiness failure. | **PASS** — committed authority retention and recovery; legitimate partial Route outcomes preserved. |
| I-06 — Progression Save payload/store contract | Progression Save Editor 10/10; no active QAFramework Save consumer exists. | **PASS** — payload/store scope; consumer smoke is N/A. |
| I-07 — identity and maturity metadata | Identity Editor 19/19; accepted Stable inventory and API status conformance checks from Phase 1. | **PASS** — no Experimental promotion or serialized schema drift claimed. |
| I-08 — Observer/Command migration and Provisioning gate audit | IF-ADR-042 6/6, IF-ADR-043 7/7, IF-ADR-044 8/8, IF-ADR-046 I4 Minimal 1/1 and I4.2 Observable 8/8; supplied Player Session evidence. | **PASS within declared Stable scope** — I4.2 LEASE remains Experimental/BLOCKED and excluded. |

### Consumer resolution and Phase 4 evidence route

| Consumer | Unity | Current Framework resolution | Candidate evidence required |
|---|---|---|---|
| QAFramework | `6000.5.0f1` | Persisted manifest/lock use the local Framework checkout, whose `HEAD` is candidate commit `a0d4f809fea5c0d7781e2161024eb3c0bcc532fd`; `Runtime/` and `Tests/` match that commit. | 365/365 Editor tests were user-reported against this source. This supplies candidate-source QA evidence; exact tarball was not retained in QAFramework. |
| FirstGame (`planet-devourer`) | `6000.5.0f1` | After the temporary validation, the persisted workspace manifest/lock have been restored to their prior package resolution. | Project Owner reports temporary Preview 11 tarball installation/import/compile with no errors, followed by restoration of the normal Git package reference. The transient lock was not retained. |
| PEGA | `6000.5.0f1` | Saved package files are inaccessible to this task; Project Owner reports restoration of its normal Git package reference. | Project Owner reports temporary installation/import/compile of the same Preview 11 tarball with no errors. The transient lock was not retained. |

The tested source revision is `e98b530a961bd4d5c9795398a2ff42096a4ea95d`.
Package metadata now advances to the unused prerelease `1.1.0-preview.11` for
Phase 4; the published preview remains `.8`. GitHub run 17 rejected immutable
tag `.9` before starting any job because `runner.temp` appeared in job-level
`env`. Run 18 for immutable tag `.10` resolved and installed Unity UPM CLI
`v9.34.0`, but its version command returned `v9.34.0(x64)` and the workflow's
strict string comparison stopped before packing/signing. Neither run produced
an artifact or GitHub Release. The workflow now scopes temporary paths to
step-level contexts and validates the exact semantic version with an optional
architecture suffix. The prerelease workflow's `publish` job remains excluded
for versions containing `-`. Phase 4 still requires the exact signed artifact
installed/imported/compiled in QAFramework, FirstGame and PEGA, with targeted
QA and matching SHA-256. Phase 5 still required explicit release GO for the
exact stable version, source SHA and artifact hash at this checkpoint. The
Project Owner subsequently approved Stable `v1.1.0` on 2026-10-14; the current
release execution is tracked in the current-status section above.

### Phase 4 candidate build — 2026-10-14

The Project Owner authorized pushing the exact immutable tag
`v1.1.0-preview.11`. It points to source commit
`a0d4f809fea5c0d7781e2161024eb3c0bcc532fd`. GitHub Actions run [#19](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/38617237048)
completed with conclusion `success`: package metadata and installed UPM CLI
were verified, pack/sign completed, candidate and provenance verification
passed, and the candidate was uploaded. Uploaded artifact
`signed-upm-candidate-v1.1.0-preview.11-38617237048-attempt-1` has GitHub
artifact digest `sha256:1f6833f1f95a39de3721fb7fef86e9f0f3d007b60532bb13db1edc81f345cff7`.
The promotion job was skipped. This establishes a reproducible candidate
artifact, not consumer certification or stable publication; independent
cryptographic signature verification is not inferred from the workflow step.

At this candidate-build checkpoint, the exact-artifact consumer import was
still outstanding, so Phase 4 remained **in progress / NO-GO**. The subsequent
consumer-validation closeout below supersedes that intermediate disposition.

### Consumer resolution reconciliation — 2026-10-14

The Project Owner clarified that QAFramework uses the local `.11` source
checkout, while FirstGame and PEGA remain on published `.8` because `.11` has
not been published. The Project Owner also directed that already-passing
gameplay smokes not be repeated because the candidate changes do not alter
Runtime, test or consumer-script behavior. The source diff confirms there are
no changes under `Runtime/` or `Tests/` between the Phase 3 frozen SHA and
candidate commit; existing composed evidence is retained.

Read-only inspection confirms QAFramework's manifest/lock still select the
local Framework checkout (metadata `.11`) and FirstGame's manifest/lock select
published registry `.8`. PEGA's saved package files are inaccessible to this
task; its `.8` resolution is Project Owner-reported. These expected version
states are not yet proof that all three consumers resolved the exact `.11`
Actions artifact. No consumer projects were modified and no Unity tests or
smokes were run. To close Phase 4 without redundant gameplay execution, record
the candidate `.tgz` provenance/hash and its exact resolution/import in each
consumer, reusing the existing composed QA evidence. Phase 4 remains **in
progress** until that artifact identity is established for the required
projects.

### Phase 4 consumer validation closeout — 2026-10-14

The Project Owner reports that the same Preview 11 candidate tarball was
temporarily installed in both Git-based consumer projects and Unity imported
and compiled them without errors. After that validation, the tarball changes
were discarded and both projects were returned to their normal Git package
references. The current manifests therefore represent the restored state,
not the transient candidate validation state. The transient Unity locks and
raw import logs were not retained; this consumer evidence is explicitly
owner-reported.

The evidence is accepted compositionally: candidate workflow run #19 binds
the signed archive to commit `a0d4f809fea5c0d7781e2161024eb3c0bcc532fd`;
QAFramework's 365/365 Editor result was run against that same source, and the
candidate `Runtime/` and `Tests/` are unchanged; both Git-based consumers
reported clean import/compile of the Preview 11 tarball. No gameplay smoke or
Editor test was repeated. On that evidence, Phase 4 is **closed**. Phase 5
was **pending / NO-GO** at this checkpoint. The Project Owner subsequently
approved Stable `v1.1.0` on 2026-10-14; the current release execution is
tracked in the current-status section above.

## IF-ADR-050 ActorProfile Base-part serialization follow-up — plan approval — 2026-10-18

**Status:** Supplemental plan v1 approved — implementation task-gated. The Project Owner selected one ScriptableObject per Base content part, approved the serialization/migration specification in IF-SPEC-050 §3.4, and authorized implementation with “implemente”. This is a separate serialization follow-up; the original IF-ADR-050 D08 closeout remains complete and is not reopened.

**Plan:** [ActorProfile Base Content Part Assets and Migration v1](../Plans/IF-PLAN-ADR-050-ACTOR-PROFILE-PART-ASSETS.v1.md). The plan body is now a stable route. Progress, source revisions and validation results belong here.

**Compatibility gate:** inline serialized values cannot be converted to object references by a field rename. Keep the old inline/legacy shape as explicit migration input, out of Runtime materialization, until identified consumer assets have migrated. Verify the generated asset references before clearing source fields. Preserve ActorProfile and existing Prefab GUIDs; each generated part asset receives a new GUID.

## IF-ADR-050 ActorProfile Base Content Part assets — implementation — 2026-10-18

**Plan:** v1 approved — implementation task-gated. This execution covers T1–T5 in the Framework checkout and stops at the owner-run QAFramework Unity validation gate. T6 consumer migration, legacy-field removal, package version changes and publication have not started.

**Baseline captured before source edits:** Framework branch `master`, HEAD `c6636561581cd4eb49e918d163f73712e64c1bcf`. The initial working tree already contained documentation edits in `Public-API.md`, IF-SPEC-050, this Tracker, `Player-Usage.md`, both READMEs, plus the proposed part-asset plan and Actor Composition guide. Those pre-existing edits were preserved. This Tracker entry records the baseline after the source edit began; the exact pre-edit Git state was captured at task start but was not written into the Tracker before editing.

The Framework package metadata remains `1.2.0-preview.3` and its existing dependency remains `com.immersive.composition` `0.1.0-preview.2`. The Composition checkout was read at `ce2ffe30c392f375a27e74c964cfe0e9b4b36c4a` on `main`; no Composition files, dependency declarations or package versions were changed. No consumer project, QAFramework asset, package release or tag was changed.

An earlier uncommitted implementation snapshot was bound by SHA-256 manifest `a793c14417b4c7762d9d8a2e21db538bb89508209f7aee6c5ec03eaaaa6c0de6` over 2,350 files under `Runtime/`, `Editor/`, `Tests/` and `package.json`. Later source edits mean this digest does not identify the current working tree. The supplied QAFramework screenshot does not expose a source revision or package hash that could bind its run to a manifest.

| Task | Source and evidence produced | Current status |
|---|---|---|
| T1 — part asset/profile schema | Added internal `Runtime/Actors/ActorCompositionPartAsset.cs`; `ActorProfile` now serializes ordered `baseContentParts` references and retains `compositionParts`/`legacyPresentationPrefab` only as migration input. Added serialization/share/no-auto-conversion tests in `Tests/Editor/CameraAuthoring/ActorProfileCompositionPartAssetTests.cs`. | Owner-reported full EditMode suite is green; exact source resolution and serialized-instance inspection remain unverified. |
| T2 — one Runtime binding and validation | `ActorCompositionProfileContract` validates the referenced asset set and rejects legacy-only data. `ActorCompositionRuntimeBinding.TryCreate` converts the assets to the existing Composer descriptors. Manager/Scene-Provided validators and preparation paths now inspect `BaseContentParts`; the old inline list is not a Runtime materialization path. | Owner-reported full EditMode suite is green; exact source resolution remains unverified. |
| T3 — Inspector and guidance | `ActorProfileEditor` shows the ordered asset list, creates and assigns a part under an editable profile-scoped `Assets/` folder, and describes sharing. Updated Actor Composition, Player Usage and Public API maturity text. | Inspector behavior has not been visually confirmed in the supplied evidence. |
| T4 — explicit serialized migration | Reused `ActorProfileVisualContentMigration`; it validates inline dependencies/prefabs, merges equal legacy+inline visual values, writes deterministic per-profile assets, reuses only exact partial outputs, saves/verifies references before clearing input, blocks paths outside editable `Assets/`, and attempts rollback on failure. Expanded migration tests for order/dependencies, conflicts, invalid inputs, path blocking, sharing and partial output. | Owner-reported full EditMode suite is green; migration result and persisted asset/reference inspection remain pending. |
| T5 — fixture conversion and validation gate | Camera/recomposition and optional-visual fixtures now build part assets; added rejection coverage for the no-fallback rule. | Owner-reported QAFramework screenshot shows 441/441 tests green; package provenance and individual test names are not visible. |

**Maturity and compatibility:** `ActorProfile` remains Experimental under IF-GOV-001; `ActorCompositionPartAsset` is internal and introduces no public C# API. Stable schemas such as `GameApplicationAsset`, `RouteAsset` and `ActivityAsset` are untouched. Existing profiles with inline or legacy data are rejected by Runtime until explicitly migrated; there is no fallback. The prior visual-only D08 migration results do not migrate the new per-part asset references. Keep the old fields and migration reader until the identified consumers report successful migration.

**Static checks:** `git diff --check` produced no whitespace errors. This session did not run Unity compile/import, tests, Play Mode, smoke or batchmode, as required by repository instructions. The Project Owner's screenshots report a green EditMode run and local package versions; the Framework checkout path/revision is not identified, so the run is not yet bound to this exact source tree.

**Remaining manual validation:** inspect the Actor Profile migration result, ordered part references and generated assets in the project that owns the profiles, then save/reopen and rerun migration to confirm `Unchanged` without duplicates. QAFramework has no legacy Base-content data to exercise on its current durable profiles; the PEGA consumer assets remain inline and PEGA currently resolves the registry package. Do not create a clean Unity project.

**Next eligible gate:** bind the QAFramework run to the visible Framework checkout/revision, then complete and record the serialized asset migration inspection. T6's consumer migration remains unstarted until those results are reviewed. D08 remains closed; no field removal or release is authorized by this record.

### QAFramework validation evidence — 2026-10-18

The Project Owner supplied a Unity Test Runner screenshot for QAFramework showing
**441 tests passed, 0 failed and 0 ignored**. The visible assemblies include
`Immersive.Framework.Authoring.Editor.Tests.dll` (47 tests) and
`Immersive.Framework.Camera.Editor.Tests.dll` (100 tests), both green. This is
owner-reported full EditMode evidence for the current QAFramework session and
supersedes the earlier “NOT RUN” state for the test-run portion of T5.

The QAFramework `Packages/manifest.json` and `Packages/packages-lock.json`
resolve both `com.immersive.framework` and `com.immersive.composition` from
`C:/Projetos/ImmersivePackages/...` with source `local`. The Package Manager
screenshot shows Framework `1.2.0-preview.3` and Composition `0.1.0-preview.2`;
`ProjectSettings/ProjectVersion.txt` identifies Unity `6000.5.0f1`. The local
Framework checkout is on `master` at HEAD
`c6636561581cd4eb49e918d163f73712e64c1bcf`, with uncommitted implementation
changes present. Thus the project path/version are confirmed and match the
working checkout, but the screenshots do not fingerprint the exact working
tree contents loaded at test time. The test result remains **PASS —
owner-reported against the local package; exact source snapshot not fingerprinted**.

Read-only inspection after the Project Owner's migration logs found the
serialized results persisted. In PEGA, the two ActorProfiles now each reference
one generated `00_visual.asset`; in `planet-devourer`, all five sample
ActorProfiles each reference one generated `00_visual.asset`. All seven profile
references resolve to generated ScriptableObject assets, each asset has key
`visual`, the original prefab GUID, and an empty dependency list. All seven
profiles have `compositionParts: []` and `legacyPresentationPrefab: null`. The
extra FirstGame `MinimalGame/PlayerProfiles/FG_FirstPersonActorProfile.asset`
has no content and remains without a part, matching the reported `ignored=1`.
This agrees with the supplied first-run results: PEGA `migrated=2`; FirstGame
`migrated=5, ignored=1`; both have zero invalid/conflict/blocked results.

Both consumer manifests and lockfiles now resolve Framework and Composition
from `C:/Projetos/ImmersivePackages/...` as local packages. The Unity log stack
path also identifies the local Framework migration source. The current
Framework checkout remains on `master` at HEAD
`c6636561581cd4eb49e918d163f73712e64c1bcf` with uncommitted implementation
changes. The existing registry/Git tag `v1.2.0-preview.3` lacks
`Runtime/Actors/ActorCompositionPartAsset.cs`; do not restore that old package
after migration unless a newer compatible package is published. No consumer
files were edited by this session and no Unity operation was run by Codex.

| Gate | Result | Evidence boundary / remaining action |
|---|---|---|
| QAFramework full EditMode suite | **PASS — owner-reported** | Screenshot: 441/441 green, 0 failures, 0 ignored. Manifest/lock confirm local Framework + Composition paths; Framework is `1.2.0-preview.3`, Composition `0.1.0-preview.2`, Unity `6000.5.0f1`. Local Framework HEAD is `c6636561581c` with implementation changes in the working tree; exact test-time source fingerprint is unavailable. |
| T5 focused fixture tests | **PASS within reported suite, conditional on Framework checkout resolution** | Authoring and Camera assemblies are green (47 and 100 tests). Test groups are collapsed, so individual names are not visible. |
| T4 migration tests | **PASS within owner-reported full EditMode run, exact test names not visible** | QAFramework uses the local migration-capable checkout; all 441 tests are green. No migration-bearing durable QAFramework profile exists for an end-to-end asset conversion check. |
| T6 FirstGame/PEGA consumer migration | **Complete — owner-run migration and serialized asset audit** | Owner logs: PEGA 2 migrated; FirstGame 5 migrated and 1 ignored; no invalid/conflict/blocked. Static inspection confirms seven generated assets and seven resolving profile references, with legacy lists cleared. The full 441-test suite includes `Migration_ConvertsLegacyReferenceToPartAssetAndIsIdempotent`, which verifies the second invocation returns `Unchanged`; no separate consumer menu rerun was performed or claimed. |

T5's code and automated-test validation is accepted on the supplied screenshot
against the QAFramework local package path. T6 migration was performed by the
Project Owner in FirstGame and PEGA. The supplied logs, current local package
manifests and on-disk reference audit satisfy the consumer migration gate; the
idempotency behavior is covered by the passing focused Editor test. The
serialization follow-up gate is **closed**. The legacy reader/fields remain in
the Framework during the compatibility window; field removal, version changes
and publication require their separate decisions. No consumer project was
modified by this session.

**Next eligible action:** none for the ActorProfile Base-part serialization follow-up. The known consumers are migrated and the gate is closed independently of release. Keep both consumers on a Framework source/version that contains `ActorCompositionPartAsset`; reverting to the old `v1.2.0-preview.3` tag would leave the new serialized references unsupported. Any field removal or package publication remains a separate, explicitly authorized release task. D08 remains closed; no consumer files were modified by this session and no release was made.

## Signed OpenUPM distribution — Composition auto-install — 2026-10-18

This v3 entry is the initial checkpoint before the v4 package/consumer normalization and later successful release reruns. Its status and next-action statements below are historical; use the current v4 checkpoint for present state.

**Plan:** [Signed OpenUPM Distribution v3](../Plans/IF-PLAN-OPENUPM-SIGNED-DISTRIBUTION.v3.md) is **Accepted — immutable**. On 2026-10-18 the Project Owner selected signed OpenUPM as the installation route to preserve Framework's transitive dependency on Composition. This authorizes package-by-package execution; it does not authorize a batch release.

| Evidence | Current state |
|---|---|
| Framework baseline | `master`, HEAD `c6636561581cd4eb49e918d163f73712e64c1bcf`, with uncommitted ActorProfile part-asset implementation and documentation changes. Package version is `1.2.0-preview.3`; its manifest declares Composition `0.1.0-preview.2`. |
| Composition baseline | `main`, HEAD `ce2ffe30c392f375a27e74c964cfe0e9b4b36c4a`, clean. Package version/tag is `0.1.0-preview.2`. GitHub Releases currently has no Composition release; its local package source is not yet a signed OpenUPM artifact. |
| Framework preview distribution | GitHub Release `v1.2.0-preview.3` exists with signed archive `com.immersive.framework-1.2.0-preview.3.tgz`, SHA-256 `f079dfad9a9a46b596f572a7b5c3de13b83c55f53bdfee496080238eb25fdba1`. This immutable tag predates `ActorCompositionPartAsset.cs`. |
| Test evidence | Owner-reported QAFramework EditMode screenshot: 441/441 passed, 0 failed, 0 ignored; manifest/lock resolve both local package directories and Unity is `6000.5.0f1`. The screenshots do not fingerprint every working-tree file, so bind the release candidate to a reviewed source commit and rerun/confirm the relevant Unity validation before tagging. |

**Distribution decision:** use immutable, signed GitHub Release tags consumed by OpenUPM. Keep existing default branches (`master` for Framework, `main` for Composition and the other package repositories); branch names are not the install/version authority. The package version in the tagged commit, immutable tag, signed release asset and OpenUPM registry entry must agree. Do not rewrite history, move existing tags, or create no-op releases for unaffected packages.

**Next compatible candidate sequence:** publish Composition `0.1.0-preview.3` first; after OpenUPM confirms that exact signed version is installable, prepare Framework `1.2.0-preview.4` with `com.immersive.composition: 0.1.0-preview.3`. Framework `.4` must contain the current ActorProfile per-part asset changes so consumers do not revert to `.3`, which lacks that serialized type. These versions are plan targets only; no package metadata, workflow, tag or release was changed in this update.

**External gates:** The accepted v2 signing-secret allowlist names only five repositories and does not include Composition; whether the live organization secret scope has since changed is unverified. Composition has no signed-release workflow, and its OpenUPM `githubRelease` metadata is not confirmed. Complete those gates before its tag. The Framework candidate must then be tested against the exact reviewed source and a consumer manifest declaring Framework only; confirm UPM installs Composition transitively and records the expected versions in `packages-lock.json`.

**Scope boundary:** this update changes architecture/release documentation only. No runtime/API, package metadata, dependency, Unity asset, workflow, tag, consumer project or QAFramework file was changed. Unity, tests and release workflows were not run by Codex.

**Next eligible action:** prepare and review Composition's package-scoped signed-release workflow plus its OpenUPM metadata change; stop before tagging until the signing-secret scope and OpenUPM metadata are confirmed. Then release Composition before preparing the Framework `.4` candidate.

## Signed package and consumer normalization v4 — 2026-10-18

**Plan:** [Signed OpenUPM Distribution v4](../Plans/IF-PLAN-OPENUPM-SIGNED-DISTRIBUTION.v4.md) is **Approved — implementation task-gated** by the Project Owner's instruction to normalize all Immersive packages and the two consuming projects. It supersedes v3, expands scope to Face System and the PEGA / planet-devourer manifests, and preserves v3 as the prior stable reference. The approved project rule is minimum SemVer in `Packages/manifest.json`, exact resolved version/source in Unity-generated `packages-lock.json`, and Package Manager for updates.

### Repository inventory and current default-branch evidence

The local and GitHub default-branch refs were compared before changes. All six `com.immersive.*` repositories and Face System matched their local base revisions; no worktree was created.

| Package | Default branch and resulting source | Current distribution state |
|---|---|---|
| Audio | `main`, `481f5e01a26f158118ff475230910944aba676ef` | Existing signed `0.2.4` release and OpenUPM metadata retained; no no-op release. |
| Foundation | `main`, `86b5e17d69ffa72b302f323628ec494362702f42` | Existing signed `0.2.3` release and OpenUPM metadata retained. |
| Logging | `main`, `fe19eff32faea98a8f1005ba060ffd1babdbcadb` | Existing signed `0.2.4` release and OpenUPM metadata retained. |
| Pooling | `main`, `8befe28927408a2fb9883ef56dd7d0d294275305` | Existing signed `0.2.3` release and OpenUPM metadata retained. |
| Composition | `main`, commit `ef577765d0b565a020f3e98f6e5eaae681333c29`, tag `v0.1.0-preview.3` | The first signed-release attempt failed at signing; its later rerun published [the signed GitHub Release](https://github.com/ImmersiveGames/com.immersive.composition/releases/tag/v0.1.0-preview.3), asset SHA-256 `ff79d45acacf9d8c60cb53e71290b48cc355f2c1764022e190d8e347b24abb20`. OpenUPM listing/installability is not confirmed. |
| Framework | `master`, current source HEAD `431251f0805ca4e176ec7e898d0276a547fb7e6d`, package candidate `1.2.0-preview.4` | Package metadata declares Composition `.3`, Foundation `.2.3` and Logging `.2.4`; current source contains the ActorProfile part-asset implementation. `.4` is not tagged or released. Owner-reported QAFramework results are documented below; the screenshot does not fingerprint its source snapshot. |
| Face System | `main`, commit `66c0ae7d977466ec98abed1bb9703c9ec2bf6266`, tag `v1.1.0` | The first signed-release attempt failed at signing; its later rerun published [the signed GitHub Release](https://github.com/ImmersiveGames/com.immersivegames.face-system/releases/tag/v1.1.0), asset SHA-256 `b59e6b6a5208c6876e5e9659f28cf00de44c9efa706136d4da4ee32db4632492`. OpenUPM listing/installability is not confirmed. |

The GitHub organization also contains `com.immersivegames.docs`. It is a documentation framework repository: its README describes document methodology and it has no root `package.json`; it is not a Unity UPM package and is outside the package release inventory.

### OpenUPM index and signing gates

PR [openupm/openupm#7097](https://github.com/openupm/openupm/pull/7097) was merged into `master` as merge commit `fac1ef3dd172dd78da9f6e68a42151348f9be6cb`. The resulting entries use `githubRelease` for Composition (`0.1.0-preview.3`, archive prefix `com.immersive.composition-`) and Face System (`1.1.0`, prefix `com.immersivegames.face-system-`). GitHub Releases and signed assets now exist for both versions. Registry listing and installation remain unverified; an index merge and GitHub Release alone do not prove that OpenUPM has finished importing a version.

The first tag-triggered signing attempts for Composition and Face System failed before archive creation because credentials were unavailable to those repositories. Subsequent workflow runs succeeded and produced the releases listed above. The earlier failure records are historical and no longer describe current GitHub Release state. OpenUPM import status still requires a registry-level check.

### Consumer state, compatibility and validation boundary

The Project Owner reports pushing changes to the consuming projects. Their current package resolutions differ:

| Consumer | Framework source | Composition source | Consequence |
|---|---|---|---|
| QAFramework | Unpinned Git URL; lock resolves `431251f0805ca4e176ec7e898d0276a547fb7e6d` | Unpinned Git URL; lock resolves `ef577765d0b565a020f3e98f6e5eaae681333c29` | Resolves the current Framework and Composition source commits when its lock is refreshed. |
| planet-devourer (FirstGame) | Unpinned Git URL; lock resolves `431251f0805ca4e176ec7e898d0276a547fb7e6d` | Unpinned Git URL; lock resolves `ef577765d0b565a020f3e98f6e5eaae681333c29` | Manifest and lock already target current Framework `master` and Composition commits. No Framework directory was present under `Library/PackageCache` during this inspection, so materialization/import in the existing Unity project still needs confirmation. |
| PEGA | Manifest now requests the Framework Git default branch; lock still records registry `1.1.0` until Unity resolves the source change | Unpinned Git URL; lock still resolves `ef577765d0b565a020f3e98f6e5eaae681333c29` | Manifest correction is applied, but the installed package remains on the old registry resolution until Package Manager refreshes it. The Git source currently declares `1.2.0-preview.4`. |

For Git dependencies without a ref, UPM selects the repository's default branch only when it resolves or updates the package; `packages-lock.json` retains the exact commit until refreshed through Package Manager. The Framework repository's default branch is `master`. PEGA's manifest now requests that Git source, but its existing lockfile still records registry `1.1.0` until Unity resolves the changed manifest. A lock entry records a selected source/commit but does not by itself prove that the package is materialized in `Library/PackageCache` or imported by the open Unity project. Do not hand-edit lockfiles; preserve migrated ActorProfile assets.

The Project Owner QAFramework screenshot reports 441/441 EditMode tests passed against the loaded Framework and Composition packages. It does not show package commit hashes, so it is not an immutable-source fingerprint for the current Framework `master` candidate. This documentation update did not run Unity or consumer tests. The exact installed commits in each consumer are recorded by their lockfiles above; a new owner-run Unity import/test is still the evidence needed to bind validation to a chosen package snapshot.

### Residual gates and next eligible action

1. Verify OpenUPM lists Composition `.3` and Face System `1.1.0` and resolves those exact versions.
2. Bind owner-run Unity import and EditMode evidence to Framework candidate `master` at `431251f0805ca4e176ec7e898d0276a547fb7e6d`; only then prepare the signed `.4` release.
3. Refresh packages in PEGA's existing Unity project and verify Package Manager reports Framework `1.2.0-preview.4` from Git; its lockfile currently remains on registry `1.1.0` until that resolution occurs.
4. Once Framework `.4` and Composition `.3` are available from OpenUPM, decide whether consumers remain on default-branch Git sources or move to registry SemVer. Any lockfile refresh must happen inside the existing Unity projects through Package Manager.

**Current state:** Signed GitHub Releases exist for Composition `.3` and Face System `1.1.0`; OpenUPM availability is unverified. Framework `.4` is an unreleased `master` candidate. QAFramework and planet-devourer have the Framework and Composition Git dependencies recorded in their manifests; FirstGame's lock selects current Framework `.4`, but local package materialization/import was not confirmed. PEGA's manifest now also requests Framework Git `master`; its Package Manager resolution is pending, and its lockfile still records the previous registry `1.1.0` until refresh.

### IF-ADR-050 — public occurrence composition access follow-up — 2026-10-19

**Status:** Source implementation and focused Editor regressions authored; Unity import/compile/test validation remains with the Project Owner. The new Experimental `PlayerActorCompositionAccess` is discovered and bound through existing Route/Activity Player Session scope ownership, then released with that exact scope. Static owner-registered NonPlayer content opens through its exact `ActorOccurrencePublication`; dynamic publication still requires the existing Scope/token path. Both paths reuse the existing per-occurrence Composer and return its operation status, occurrence identity, owner/revision where provided, and issue diagnostics.

Player coverage is authored in `PlayerActorCompositionAccessTests.PlayerCompositionAccessForwardsOnlyWhileItsScopedBindingIsCurrent`. Static Activity NonPlayer coverage is authored in `ActorOccurrenceReferenceRuntimeTests.StaticActivityActorContributionRestoresAdoptedVisualAndRejectsAfterOwnerRelease`; it checks the adopted baseline, `visual` override/removal, stable root/occurrence and stale rejection after owner release. These tests were not run because this task does not execute Unity. No consumer project, including PEGA, was modified; Framework remains the local `1.2.0-preview.4` source candidate with no release or tag.

**Next gate:** owner-run Unity package import/compile and the focused Player Participation plus Actor References Editor tests, followed by the practical PEGA integration requested by the Project Owner. That consumer integration is separate work.

## IF-ADR-051 — Actor Groups — G02 — 2026-10-28

**Status:** G02 source implementation and static evidence are complete on `master`. G03 and G04 have not started. The approved v1 plan remains unchanged at SHA-256 `B400F23AA629A1AE935A3B6043FA837F10029A4382857B226CDB84C6852E5671`.

**G01 consolidation:** G01 contracts and authoring changes are committed on `master` as `c0df08ea` (`feat(actors): add group identity authoring`). No G01 scope changes were made during G02.

**Contracts delivered:** The Session-host-owned `ActorGroupRuntime` maintains live Group records keyed solely by `GroupId`. `ActorGroupAccessBinding` is discovered from explicitly materialized owner roots and becomes available only after owner commit. It supports explicit creation from `GroupDefinitionAsset` or a supplied dynamic `GroupId` with an optional reusable `GroupProfile`, plus lookup returning `ActorGroupSnapshot`. Asset loading does not create a Group. Duplicate live IDs, invalid identities/profiles, unavailable access and unsupported scopes return diagnostics. A Group remains live without members; G02 adds no membership representation.

**Ownership and lifecycle:** Every Group record stores exactly one `RuntimeContentOwner`; each owner may own multiple Groups. Access bindings and Groups are registered and committed with Session Persistent Content roots, Route roots and Activity roots. Rollback removes a failed target registration; exact owner release unbinds its access components and deletes only its Groups. Session stop, application quit and host destruction route through idempotent Session cleanup. The Group runtime owns release; `RuntimeContentOwner` supplies only exact owner/scope evidence.

**Coverage authored:** `ActorGroupRuntimeTests` covers explicit creation paths, definition/runtime separation, invalid identity and Profile, cross-owner duplicate identity, same-owner multiple Groups, exact-owner isolation (including same RouteId with different definition tokens), empty-Group lifetime, owner mismatch, unsupported Transient scope, and Session/Route/Activity close hooks. The tests were not executed by the agent under the Framework Unity-validation rule.

**Static evidence:** `git diff --check` on the G02 Runtime, Tests and IF-ADR-051 tracker changes reported no whitespace errors. The accepted ADR and plan were added unchanged to keep tracker links resolvable; the complete commit check flags trailing whitespace already present in those artifacts, and the plan hash still matches approval. The Actors Editor test asmdef parses as JSON; Unity `.meta` GUIDs under `Runtime/` and `Tests/` are unique; source review confirmed the Group runtime does not depend on `ActorId`, `ActorOccurrenceId`, Player Slots, GOAP or consumer code. The independent read-only G02 review found no blocking or high-severity issue.

**Validation and deferred work:** No Unity import, compile, EditMode, Play Mode, smoke or batchmode operation was run. Owner-run Unity import/compile and focused EditMode execution remain assigned to G04. The Public API inventory and canonical Actor Groups guide remain G04 work. G03 membership, G04 documentation/Unity validation, Player Slot relations and gameplay capabilities remain unimplemented.

## IF-ADR-051 — Actor Groups — G03 — 2026-10-28

**Status:** G03 membership source and test deliverables are implemented on `master` and passed independent read-only review. G04 has not started. The approved v1 plan remains unchanged at SHA-256 `B400F23AA629A1AE935A3B6043FA837F10029A4382857B226CDB84C6852E5671`.

**Execution baseline:** Framework checkout `C:/Projetos/ImmersivePackages/com.immersive.framework`, branch `master`, base commit `de2450cb` (G02). The approved ADR and plan were not changed. The pre-existing IF-ADR-050 D08 status edit in this tracker was preserved and is outside the G03 commit.

**Contracts delivered:** `ActorGroupRuntime` now stores membership as a many-to-many relation between live `GroupId` records and logical `ActorId` values, with reverse indexing for Actor-to-Group queries. `ActorGroupAccessBinding` exposes explicit `TryJoinGroup`, `TryLeaveGroup`, `TryIsMember`, `TryGetMembers`, and `TryGetGroupsForActor` operations. Mutations require a committed access binding, valid identities, and a live Group; repeated joins/leaves are idempotent. No Actor occurrence, Player Slot, Profile, or gameplay state is required. The Framework does not impose consumer admission or permanence policy.

**Query and lifecycle behavior:** Member and Group snapshots are defensive read-only copies scoped to one requested Group or Actor. Callers provide a maximum result count; an oversized result fails with a diagnostic and no partial list. Snapshots are deterministically ordered by stable identity text. Leaving the final membership edge preserves the Group. Exact owner release removes only its Groups and the corresponding reverse-index edges, preserving memberships in other owners' Groups.

**Coverage authored:** `ActorGroupMembershipTests` covers many-to-many membership without Actor occurrences, independent leave, Group survival after the last member leaves, preserved logical ID versus a distinct ID, exact-owner cleanup across shared Actor membership, invalid/unavailable identities, idempotent joins/leaves, bounded snapshot rejection for both query directions, and read-only snapshot behavior. IF-ADR-050 D02 source/tests remain the evidence for replacement identity policy; G03 does not duplicate or alter replacement mechanics.

**Static evidence and review:** `git diff --check` reported no whitespace errors. The approved plan SHA-256 still matches. The Actors Editor test assembly definition parses as JSON, the new `.meta` GUID is unique across `Runtime/` and `Tests/`, and the G03 runtime/tests contain no Player Slot, GOAP, PEGA, or Planet Devourer integration. An independent read-only review found no blocking issue in contract fidelity, membership index consistency, owner cleanup, or scope.

**Validation boundary:** The tests were authored but not run. No Unity import, compile, EditMode, Play Mode, smoke, batchmode, consumer project, Public API inventory, or canonical guide was changed or executed. G04 still owns owner-run Unity import/compile and focused EditMode validation, plus the API inventory and Actor Groups guide. Player Slot associations and consumer gameplay capabilities remain out of scope.

### IF-ADR-051 — EditMode feedback corrections — 2026-10-29

**Status:** Corrections to two Actor Groups-related EditMode test failures reported after G03; G04 remains open and Unity confirmation is pending.

**Root causes and corrections:** `CreateGroup_FromDefinition_UsesDefinitionGroupIdWithoutInstantiatingOnAssetLoad` asserted that the pre-commit access diagnostic contained `bound`, but the current `ActorGroupAccessBinding` correctly reports that access is unavailable until its Framework owner is committed. The test now asserts both `unavailable` and `committed`; Runtime behavior is unchanged. `ActorGroupIdentityAndAuthoringContracts_AreExperimentalAndListedInPublicApi` used `Single` over the entire Public API row, so exact names mentioned in descriptive cells matched both the contract entry and another row's prose. The selector now matches the first table cell, where contract names are inventoried, and retains `Single` to detect duplicate actual entries.

**Static evidence:** Each of `GroupId`, `GroupProfileId`, `GroupDefinitionAsset` and `GroupProfile` has exactly one Public API first-cell entry. `git diff --check` is clean and the approved IF-PLAN-ADR-051 v1 SHA-256 remains `B400F23AA629A1AE935A3B6043FA837F10029A4382857B226CDB84C6852E5671`. No Runtime, Public API content, ADR, plan, or consumer code changed.

**Validation boundary:** The project-reported Unity failures were not rerun by the agent. These corrections have static evidence only; the responsible project owner must rerun the focused EditMode tests and confirm the Unity result. G04 is not complete.

## IF-ADR-051 — Actor Groups — G04 — 2026-10-29

**Status:** G04 complete. The approved implementation plan remains unchanged at SHA-256 `B400F23AA629A1AE935A3B6043FA837F10029A4382857B226CDB84C6852E5671`.

**Product/API closure:** `Documentation~/API/Public-API.md` inventories the Experimental runtime snapshot and scoped access binding alongside Group identity and authoring contracts. The canonical [Actor Groups guide](../../Guides/Actor-Groups.md) documents authoring, supported Session/Route/Activity owner scopes, post-commit access, Group creation and lookup, many-to-many `ActorId` membership, bounded read-only queries, owner teardown, consumer-owned authorization, and deferred Player Slot/gameplay capabilities. The guide clarifies that owner scope determines Group creation/release lifetime but does not partition access to the Session registry. The accepted ADR's implementation coverage now reflects the delivered contracts without changing its architectural decisions.

**Owner-reported Unity evidence:** The Project Owner reports that the Unity Test Runner passed **467 EditMode tests with 0 failures** at Framework source commit `17a1794e`. The reported scope includes `ActorGroupRuntimeTests`, `ActorGroupMembershipTests`, and `FrameworkApiStatusMetadataTests`. This evidence is attributed to the Project Owner; Codex did not run Unity. The source and test files are unchanged from the reported revision; this G04 closure changes documentation and tracker records only.

**Static evidence:** Reviewed the Public API inventory, status metadata, guide, accepted ADR and runtime contracts against one another. `git diff --check` and documentation-link checks are recorded with the G04 closure commit; the approved plan hash remains unchanged. No Runtime, test, package, PEGA, Planet Devourer or plan file was changed.

**Disposition:** G04 acceptance is satisfied by the owner-reported Unity run and the completed documentation/API reconciliation. No G04 blocker remains. Player Slot associations, persistence across Sessions and consumer-specific capabilities remain deferred as defined by IF-ADR-051.

## IF-ADR-051 — single Group Profile correction — 2026-10-29

**Status:** Framework source, affected tests and current API/architecture documentation now follow the definitive single-asset decision. No Unity validation was run for this correction; the previous owner-reported 467/467 result belongs to the earlier API and does not validate these edits.

**Contracts:** `GroupProfile` now stores the sole `GroupId` plus optional presentation. `GroupDefinitionAsset`, `GroupProfileId` and the unused `FrameworkIdentityDomain.GroupProfile = 270` enum member were removed. `ActorGroupAccessBinding` explicitly creates from a `GroupProfile` or from a dynamic `GroupId`; its snapshot, registry, exact owner lifecycle and membership indexes are unchanged. The approved implementation plan v1 remains an immutable historical record; this correction follows the current ADR decision.

**Consumer migration:** PEGA membership and knowledge components now serialize `GroupProfile` references and convert them to `GroupId` before calling the Framework membership/query APIs. The existing `PEGAGangGroupDefinition.asset` was renamed to `PEGAGangGroupProfile.asset`, retaining asset GUID `687bff7f733a4fc29ac00e12b44aef60` and `GroupId` `pega.gang.larapios`; its script reference now targets the existing GroupProfile class GUID. Scene and prefab serialized field names were updated, and `FormerlySerializedAs` protects the prior field data. The currently locked PEGA PackageCache still contains commit `29ff3b8d1d240b918b6936985ec61f828ca5e290` with the previous API, so Package Manager must resolve a Framework source containing this correction before Unity import/compile can validate PEGA.

**Static evidence:** API inventory, Actor Groups guide, IF-ADR-051 and Unreleased changelog describe the single-asset contract. Framework authoring/runtime/membership tests were updated but not run. No package version was changed, published or pushed.

**Next validation:** Resolve the corrected Framework source in PEGA via Package Manager, then import/compile both projects and run the focused Framework EditMode suites plus the PEGA Play Mode behavior checks in Unity. Confirm the migrated asset and references in Inspector; no Codex Unity validation is claimed.

## Framework 1.2.0-preview.4 publication — 2026-11-01

**Release baseline and scope:** The previous published preview was [Framework `1.2.0-preview.3`](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.2.0-preview.3), whose annotated tag peels to commit `56fd7b836804d6602cae568658a526f29a88e8d1`; its package archive SHA-256 is `f079dfad9a9a46b596f572a7b5c3de13b83c55f53bdfee496080238eb25fdba1`. The previous tracker entry's `0300d7d...` source hash was incorrect and is corrected here. At pre-release validation, no `v1.2.0-preview.4` tag or Release existed. The package declares Composition `0.1.0-preview.3`, Foundation `0.2.3` and Logging `0.2.4`. Since `.3`, `master` contained 41 commits touching 85 files (`6,885` insertions, `218` deletions): Actor Profile part assets/migration; Actor Group identity, runtime, membership and authoring; Actor occurrence query/lifecycle; Player Actor composition access; and their APIs, guides, ADRs, plans, tracker and tests. The release commit added the Object Entry occurrence query API, tests/docs and reconciled release notes. The pre-release `master` baseline was `7355bdc6e2bd232ea08cce9da8c1224e3458f9d2`.

**QA placement and dependency:** ADR-001 assigns deterministic isolated contracts to package/NUnit tests and real Framework lifecycle certification to QAFramework. The query tests remain in the existing Framework EditMode assemblies; no QAFramework scene, runner, or fixture was added. The Project Owner reports that QAFramework Unity `6000.5.0f1` passed **491/491 EditMode tests with zero failures**, including `StableObjectBindingHostTeardownTests.OccurrenceQuery_FrameworkHostDestroyUnbindsPreviouslyHandedOffInterface`. The QAFramework manifest marks `com.immersive.framework` testable and resolves it from `file:C:/Projetos/ImmersivePackages/com.immersive.framework`; its lock records Framework as local and Composition `0.1.0-preview.3` at Git commit `ef577765d0b565a020f3e98f6e5eaae681333c29`. The supplied result has no NUnit XML or execution-time source SHA, so this remains owner-reported evidence scoped to the local source path and named regression, not an independently reproduced or immutable-run record. Codex did not execute Unity. The QAFramework repository has a user-owned `ProjectSettings/EditorSettings.asset` diff which was not modified or included in this package release.

**Coverage and owner-reported result:** `StableObjectBindingTests` covers invalid, unavailable, resolved and ambiguous results; Route and Activity selectors; pre-commit availability; Activity rollback/release; query-owner rollback/release while the target owner remains live; destroyed targets without binding pruning; and destroyed query anchors before commit. `StableObjectBindingHostTeardownTests.OccurrenceQuery_FrameworkHostDestroyUnbindsPreviouslyHandedOffInterface` enters Play Mode with domain and scene reload disabled, isolates automatic Framework startup, and restores both Editor settings during teardown. It destroys the real host GameObject, verifies the retained query is unavailable while the occurrence binding remains resolvable, and exits Play Mode during cleanup. The Project Owner reports this test and the full 491-test EditMode suite passed. The existing Reset reload test checks that the same logical reference resolves the old occurrence, becomes unavailable on release, and resolves the new physical occurrence after reload. `FrameworkApiStatusMetadataTests.ObjectEntryOccurrenceQueryContracts_AreExperimentalAndListedInPublicApi` checks all four public query/result contracts. A non-friend consumer probe compiles against only public Framework contracts.

**Codex static validation:** Standalone Roslyn compilation using QAFramework Unity 6000.5 compiler inputs succeeded for Framework Runtime and the updated `Immersive.Framework.Reset.Editor.Tests` assembly including the teardown test. Earlier static checks for this candidate also compiled `Immersive.Framework.Identity.Editor.Tests` and a non-friend public consumer probe. `git diff --check` passed. This is distinct from the Project Owner's 491/491 Unity report; Codex did not run Unity or independently reproduce that result.

**Publication:** Completed on 2026-11-01 through the official tag workflow. Release commit and tag target are `5fed722bd77f09b1f769a30c2e7739c085d3ca94`; annotated tag object is `3c91dd3ec323fad7d03b422abe658ccc7a9e583d`. Remote `master` and `v1.2.0-preview.4^{commit}` resolve to the release commit. [Workflow run 24](https://github.com/ImmersiveGames/com.immersive.framework/actions/runs/41358894445) completed successfully: **Build immutable signed candidate** and **Publish signed preview candidate** passed; stable promotion was skipped as expected for a preview.

**Artifact traceability:** The published archive `com.immersive.framework-1.2.0-preview.4.tgz` is 2,150,857 bytes with SHA-256 `3b40e39da56379d2849e04a52e983daec4ead36f156cb19f6df7c47b9486f775`; Unity UPM CLI `v9.36.0` built it. Workflow artifact ID `13103924685` (ZIP SHA-256 `e580148db82b351b2e490706d4b8e67848ee07b2be9d4c21150d77ebbec8e7de`) contains the provenance record and candidate archive. The archive inspection found 2,591 package entries, the Object Entry query API, guide and host-teardown test, package identity/dependencies matching the tagged source, non-empty `.attestation.p7m`, and zero forbidden development entries. The archive digest matches provenance and the [GitHub Release asset](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.2.0-preview.4).

**OpenUPM verification:** The Release is `prerelease=true`, `draft=false`. The publish job reported `OPENUPM_SIGNED=true`, published `com.immersive.framework@1.2.0-preview.4`, and passed its registry tarball checksum comparison. An independent download from `https://package.openupm.com/com.immersive.framework/-/com.immersive.framework-1.2.0-preview.4.tgz` returned the same SHA-256 `3b40e39da56379d2849e04a52e983daec4ead36f156cb19f6df7c47b9486f775`. OpenUPM metadata selects `trackingMode: githubRelease` and the `com.immersive.framework-` asset prefix.

**Attestation limit and post-tag record:** The workflow required a non-empty `.attestation.p7m`, and OpenUPM reports the package as signed; the workflow does not independently cryptographically verify that attestation, so no such verification is claimed. This publication record is a mutable `master` update made after the release tag and is not part of the immutable preview.4 archive. PEGA and other consumer projects were not changed for this publication.

## Object Entry Inspector authoring — 2026-11-02

**Source implementation:** Added the identity-only `ObjectEntryIdReference`
serialization transport and one shared Editor identity field for it and
`StableObjectReference`. The field accepts text entry/paste and provides a
picker whose transient authoring index derives suggestions from
Route primary/additional scenes, Activity content-profile scenes and prefab
templates. The selector persists only `ObjectEntryId.Value.Value`; the optional
Route/Activity resolution owner remains unchanged when identity is entered,
pasted or selected. The index does not restrict authoring: valid IDs outside
its discovered candidates remain manually enterable.
The architecture decision and authoring guidance are recorded in
[IF-ADR-014](../ADRs/IF-ADR-014-Authored-Definition-and-Stable-Identity-Authority.md),
[Object Entry Occurrence Queries](../../Guides/Object-Entry-Occurrence-Queries.md)
and [Reset Usage](../../Guides/Reset-Usage.md).

**Static evidence:** Source inspection confirms unloaded configured scenes are
opened through Editor preview scenes and closed after inspection; prefab
contents are unloaded after inspection; IDs are read from existing
`ObjectEntryDeclaration` components; owner fields are not modified by identity
entry, paste or selection; and missing/invalid/unindexed values are reported
without automatic replacement. No persistent catalog, runtime identity
authority, lifecycle or occurrence-resolution change was added.

**Validation pending:** Unity package import/compile, manual entry/paste of a
valid ID that is not indexed, picker selection from a scene that is closed in
the Hierarchy, owner-preservation interaction, prefab-template labeling, and
serialized persistence after saving/reopening remain manual checks. Measure
the synchronous full-prefab discovery refresh in a representative large
project before treating its authoring cost as known.
No Unity build, Editor test, Play Mode or batchmode was run in this cut.

## IF-ADR-014 Amendment 001 — Physical Object Entry recognition — 2026-11-03

**Acceptance and API review:** The Project Owner accepted Amendment 001 on
2026-11-03 before functional implementation. The API review resolved the
optional Experimental `IObjectEntryRecognitionQuery.Recognize(Collider)`
contract on the existing `ObjectEntryOccurrenceQueryBinding`, with
`ObjectEntryRecognitionResult` and `ObjectEntryRecognitionStatus`. The existing
`IObjectEntryOccurrenceQuery.Resolve(StableObjectReference)` contract and
owner/transaction lifecycle remain unchanged. See the [amendment](../ADRs/IF-ADR-014-AMENDMENT-001-PHYSICAL-OBJECT-ENTRY-RECOGNITION.md).

**Source and focused coverage:** Recognition uses the nearest declaration in
the supplied Collider's ancestor chain and checks the existing committed
registry for its exact declaration GameObject. Duplicate records under the
same owner and the same ID/root under multiple owners are ambiguous; a same-ID
binding on another root under another owner does not interfere with the exact
candidate. Tests cover no/invalid declaration, descendant colliders, differing
roots and owners, duplicate bindings, commit/rollback/release, independent
anchor/target lifetimes, destroyed/null candidates, no query-side mutation,
existing `Resolve` ambiguity and Experimental metadata.

**Post-implementation contract review:** An independent static review of the
full diff returned **CLEAR** for API/authority fit, exact-root selection,
commit/lifetime behavior, ambiguity rules and preservation of the existing
query. It is architecture/source evidence only, not compilation or runtime QA.

**Validation status:** The focused Unity EditMode test run could not start:
Unity `6000.5.0f1` batchmode reported a Licensing IPC connection refusal, and
UPM could not resolve required packages because `packages.unity.com` returned
`ENOTFOUND`; no NUnit XML was produced. No Unity import, compile, EditMode PASS,
Play Mode result, package version bump or publication is claimed. Manual Unity
validation remains:
import and compile the package; run the focused tests and applicable suite;
recognize a Collider under committed content; then confirm `Unavailable` after
releasing the query anchor and independently after releasing the target owner.
A separate Roslyn attempt using the available generated response file was
inconclusive: it omitted current Runtime source files and did not include the
resolved Composition/Audio assemblies, so it is not counted as compile evidence.

## IF-ADR-014 Amendment 002 — Object Entry Composition B1 / B2 — 2026-11-05

**B1:** `ObjectEntryCompositionProfile`, `ObjectEntryCompositionAuthoring`, Inspectors, and 10 focused Edit Mode tests merged through [Framework PR #19](https://github.com/ImmersiveGames/com.immersive.framework/pull/19). The Project Owner supplied a QAFramework Unity Test Runner screenshot reporting **511/511 Edit Mode tests passed, 0 failed**, including **10/10** in `ObjectEntryCompositionAuthoringTests`. This is visual, owner-reported QA evidence, not a source-fingerprinted test artifact. It supports package compilation/test assembly discovery and the listed Edit Mode tests, but **not** Inspector visual certification, Play Mode lifecycle or physical materialization.

**B2 implementation:** Framework PR #21 was merged at `2f4da6d8c3bf16613bf474b7988bf28515139563`. The Framework owns one optional Composer per exact committed `StableObjectBinding` record. Preflight validates explicit authoring before commit; activation occurs after owner commit. The Unity materializer installs prefab-backed children under the declaration root and preserves `ObjectEntryId`. Release invalidates writes, closes/reconciles acquired resources, retains the same owner record on unresolved cleanup, and gates existing Activity/Route scene release. Post-commit composition failure is represented as a committed destination failure. Synchronous host teardown invalidates writes and logs unresolved cleanup as best-effort. No changes were made to `com.immersive.composition`, Actor composition or query/recognition authorities. No consumer-facing composition write API was added.

Package Edit Mode tests cover no opt-in, precommit invalid-profile rejection, postcommit materialization/root identity/readmission guard, adopted-resource retention, failed physical cleanup followed by retry, and multi-root activation recovery while the first root's cleanup remains pending. The existing Host controlled-stop fixture authors a composed Route Object Entry and asserts that its capability is removed while the exact root, ID and Primary Scene remain live for the same-Host release retry. QAFramework PR #1 was merged at `73b2cfe2f911d63424ef7c6528a71456135ca404`; its IF-ADR-014 scenario covers Activity Restart/readmission to a new physical root, Activity release during Route replacement, and Route replacement. Its witness records the owner Scene before moving roots to DontDestroyOnLoad.

**Post-merge follow-up:** final static contract review found that a Unity callback could reparent the protected Object Entry root under an acquired part during cleanup. Framework PR #22 contains commit `65d52918e07bcc4b75d8e59811fd03fe9b847e2a`, adding an exact-root destruction guard, tracking staging immediately, rejecting live resources without provenance, and strengthening retry/adoption tests. Follow-up commit `707f61b0b48eb60a59572eecf058a25e323720b2` permits bounded retry after a verified protected-root `DetachFailed` close, without reopening Composer or treating arbitrary `Faulted` outcomes as recoverable. These commits followed the initial PR #21 merge; their integration is tracked separately in PR #22.

The post-commit cleanup path now completes non-physical Activity exit work and removes the logical Runtime Content scope, while retaining the exact owner binding and Activity scene ledger receipt until retry closes the Composer and confirms destruction. A later Activity request or Route/controlled stop retries the binding, then releases Actor occurrence/Group registrations and deferred Activity scenes in order. Route replacement has a binding cleanup barrier before physical Route content release in both the active-Activity and no-Activity branches. New GameFlow committed-failure classification is gated by the B2-specific composition marker, preserving existing Actor and generic finalization classifications.

**Remaining scope:** B2 composes the authored profile at owner admission and removes it at owner release. Public live contribution access to add/replace/remove parts while an occurrence stays active remains a later cut (C); Session admission, dynamic spawning, and consumer/PEGA gameplay are excluded. The accepted architectural authority remains [IF-ADR-014 Amendment 002](../ADRs/IF-ADR-014-AMENDMENT-002-OBJECT-ENTRY-PHYSICAL-COMPOSITION.md); its implementation route is [IF-PLAN-014 B2](../Plans/IF-PLAN-014-OBJECT-ENTRY-COMPOSITION-B2-RUNTIME-INTEGRATION.md).

**B2 validation — Project Owner execution, 2026-11-05:** after the protected-root and bounded-retry follow-ups, the Project Owner supplied a Unity 6 Test Runner screenshot of **518/518 Edit Mode PASS, 0 failures** across the Framework/QAFramework test assemblies, superseding the earlier 514/517 run. This includes the previously failing Actor Group, Host controlled-stop, Host teardown, and acquired-part cleanup retry paths; no individual case-specific XML was supplied. A separate Unity Console transcript shows `[IF-ADR-014-DEMO] status='Passed' cases='10/10'`, with positive exact-root/declaration/identity evidence, confirmed acquired-part destruction before Activity/Route scene unload, new-physical-occurrence readmission after Activity Restart, and successful Replacement Route loading. The console also contains non-blocking CS0618/CS0067 compiler warnings and `CompletedWithWarnings` on restart because no reset subjects were present (`blockingIssues='0'`). This is **owner-observed Unity compile/import and full Edit Mode + scenario Play Mode validation** on the B2 checkout, not execution by Codex. The user supplied screenshot and raw Console transcript in the project conversation; neither is a machine-readable NUnit report or source-commit-fingerprinted artifact. No untested Session/dynamic-spawn/live-contribution capability is certified. **B2 is technically validated for its exercised Route/Activity scope**; post-merge integration is tracked by Framework PR #22 and QAFramework PR #2.

## IF-ADR-014 Amendment 003 C1 — exact occurrence composition access — 2026-11-05

Authority: [IF-ADR-014 Amendment 003](../ADRs/IF-ADR-014-AMENDMENT-003-DYNAMIC-OBJECT-ENTRY-COMPOSITION.md); route: [IF-PLAN-014 C](../Plans/IF-PLAN-014-C-DYNAMIC-OBJECT-ENTRY-COMPOSITION.md).

**Implementation:** C1 is implemented on the authorized Framework branch. ObjectEntryCompositionAuthoring adds a default-off Allow Runtime Contributions opt-in and permits profileless composition access only when opted in. The existing StableObjectBindingRegistry grants access after exact owner commit and, when a Profile exists, successful Base activation. Grants and handles capture the exact binding and context slot; profileless Composer creation is lazy on first open. Each open creates an independent empty Composer contribution. C1 does not expose part mutation or materialize content; CloseAsync closes only the consumer intent. Framework owner release remains the physical cleanup authority. The com.immersive.composition kernel, Actor composition and Player selection authority are unchanged.

**Focused coverage and prior Unity results:** C1 regressions cover default-off/profileless opt-in, grant timing, context replacement, pending release, independent coexisting handles, sibling activation and preservation of B2/Actor behavior. Earlier Unity 6000.5.0f1 Edit Mode runs reported StableObjectBindingTests 60/60, ObjectEntryCompositionAuthoringTests 13/13, and ActorGroupRuntimeTests 12/12. Those results preceded the final added assertion that closes the old handle again after the replacement context opens.

**Latest Project Owner validation (2026-11-06):** the QAFramework Unity Test Runner screenshot shows **538/538 Edit Mode PASS, 0 failed, 0 ignored**, including the added C1 stale-close assertion in the current discovered test set. The separate IF-ADR-014 Play Mode Console transcript ends with `[IF-ADR-014-DEMO] status='Passed' cases='10/10'`, reporting exact-root and ObjectEntryId preservation, acquired-part destruction before Activity/Route scene unload, and Activity Restart readmission. This Play Mode result is **B2 regression coverage**, not a direct Play Mode certification of C1's new grant API. The Activity Restart result is `CompletedWithWarnings` with `blockingIssues='0'`, `clearStatus='Succeeded'` and `reentryStatus='Succeeded'`. These artifacts are Project Owner-provided visual/console evidence, **without NUnit XML or verified execution SHA fingerprint**. Earlier native Unity Editor crash (exit -536870911) and Test Runner `EditModeRunTask` NullReferenceException (exit 3) are prior execution failures superseded by the later green Test Runner screenshot for run outcome, but their root causes were not independently established.

**C1 source review — post-commit sibling failure:** `StableObjectBindingRegistry.ActivateOwnerCompositionsAsync` can publish a profileless dynamic grant before another Object Entry's Base activation fails. Both Activity and Route consume the resulting issue as a **post-commit degraded outcome**, not automatic target-owner rollback (`ActivityFlowRuntime.Transaction` marks target readiness blocked; `RouteLifecycleRuntime` reports `WithPostCommitCompositionFailure`). A grant for the independent, exact committed binding can therefore remain valid while the owner remains committed; this matches Amendment 003's **per-binding** grant criterion and does **not** authorize gameplay readiness. When the owner actually releases, rolls back or the Host invalidates access, C1 invalidates grants before cleanup. **Residual for C3:** integration tests must prove the full failed-activation/compensation/teardown transition and enforce any desired consumer-readiness gate outside the composition grant. Do not advertise dynamic part mutation before that lifecycle gate is proven. The PR's Unity evidence does not establish an exact checkout SHA or certify C2/C3/C4.

## IF-ADR-014 Amendment 003 C2 — dynamic part mutation — 2026-11-06

Authority: [IF-ADR-014 Amendment 003](../ADRs/IF-ADR-014-AMENDMENT-003-DYNAMIC-OBJECT-ENTRY-COMPOSITION.md); route: [IF-PLAN-014 C](../Plans/IF-PLAN-014-C-DYNAMIC-OBJECT-ENTRY-COMPOSITION.md).

**Implemented:** the C1 Framework contribution now exposes Experimental single-part `SetPartAsync`, `RemovePartAsync` and intent-only `CloseAsync`. `ObjectEntryCompositionPartDefinition` snapshots key/prefab/dependency data. The operation result preserves kernel status, revision, changed keys, diagnostics and `EffectsMayHaveApplied`, including `Degraded`. Each operation rechecks the grant, exact binding, owner/context slot, opt-in and contribution handle. One Composer and the existing Acquired materializer remain owned by the exact Object Entry runtime binding. Per-part validation is shared with Profile validation while dynamic dependencies are left for Composer graph resolution. No Composition package, Actor Composition, Player selection, PEGA, QAFramework or planet-devourer files are changed.

**Tests authored:** 19 focused Edit Mode cases cover add/replace/remove, root and identity preservation, independent contributions, priority winner and tie, Base restoration, cross-contribution dependencies, missing/cyclic dependencies, hidden ties revealed by Remove/Close, stale re-admission, pending owner release, cancellation, preparation/release failures, callback-time grant invalidation, asynchronous callback-flow reuse, scene-object rejection, invalid keys/prefabs and nested Actor/Object Entry authority. Existing C1 and B2 regressions remain in the affected `StableObjectBindingTests` fixture. The Project Owner's later Unity Test Runner screenshot reports **558/558 Edit Mode PASS, 0 failed, 0 ignored**, including the C2 tests and the revised deterministic TearDown fixture. This is visual full-suite evidence, not an NUnit XML report or a verified executable/source SHA fingerprint.

**Static verification:** `git diff --check` passed. The independent architectural-contract review returned **CLEAR** after corrections for hierarchy guarding, inherited asynchronous scope and Acquired cleanup. Codex did not execute Unity. The owner-observed **558/558 Edit Mode PASS** demonstrates a successful Test Runner run after the fixture fix; C2-specific Play Mode, physical lifecycle, smoke and batchmode evidence remain absent. The earlier TearDown `MissingReferenceException` originated in a static `OnDisable` callback accessing destroyed Unity objects during unordered `[TearDown]`; C2 commits `b1a03a24` and `f148c768` consolidated cleanup before object destruction. That exception is not present in the later passing screenshot.

**Lifecycle gap carried into C3:** the resolved Composition implementation releases per-key gates and removes the operation from its active-operation set before awaiting pending asynchronous materializer release. C2 preserves existing owner release/retry barriers but does not consolidate that race. The C3 implementation below adds a Framework-owned exact-runtime task drain; Unity validation is still pending, so the dynamic API remains Experimental and is not production-certified.

**Delivery state:** the C2 branch `codex/if-adr-014-c2-dynamic-part-mutation` is reviewed through [Framework PR #26](https://github.com/ImmersiveGames/com.immersive.framework/pull/26), implementation commit `e9b7a314`, fixture fixes `b1a03a24` and `f148c768`. **Edit Mode tested by the Project Owner (558/558 visual evidence); full C2 runtime lifecycle / Play Mode integration remains unvalidated** until C3/C4. Integration status is tracked by PR #26; the dynamic API remains Experimental and not production-ready. No release or tag is part of C2.

## IF-ADR-014 Amendment 003 C3 — lifecycle, cancellation and cleanup recovery — 2026-11-06

Authority: accepted [IF-ADR-014 Amendment 003](../ADRs/IF-ADR-014-AMENDMENT-003-DYNAMIC-OBJECT-ENTRY-COMPOSITION.md); execution: [IF-PLAN-014 C](../Plans/IF-PLAN-014-C-DYNAMIC-OBJECT-ENTRY-COMPOSITION.md). Branch: `codex/if-adr-014-c3-lifecycle-cleanup`, based on Framework `master` at `668fbad64486d7ca35041afaa52055866546414a`. The installed Composition package inspected for this cut is `com.immersive.composition@0.1.0-preview.3`, fingerprint `ef577765d0b565a020f3e98f6e5eaae681333c29`.

**Root cause and ordering:** `CompositionComposer.ExecuteOperationCoreAsync` releases operation gates and removes the operation from its active set before `ExecuteOperationAsync` awaits `ReleasePendingAsync` and the materializer's asynchronous `ReleaseAsync`. The Framework previously waited only on Composer close/reconciliation, so it could begin releasing an owner while a dynamic operation still owned pending cleanup.

```text
Before C3:
dynamic operation: prepare/apply → release Composer gate + leave active set → await async resource release → return result
owner release:                                                      close → reconcile → remove owner / scene may release
                                                                        ↑ race window

C3 owner release:
revoke grants → block/cancel → await exact-runtime task ledger → close → reconcile acquired resources → remove exact owner record
```

**Implementation:** `ObjectEntryCompositionRuntimeBinding` now registers each dynamic Set/Remove/contribution-Close task before invoking Composition, links consumer cancellation, and retains the task through the complete materializer wrapper/finally. Owner release publishes one flight on the exact `OwnerBindings` record before cancellation callbacks can reenter, drains each binding runtime, closes and reconciles, and removes only the same registration after confirmed cleanup. Failed cleanup keeps the owner record for retry. No Composer/kernel, public contract, Activity/Route owner, or scene-retention boundary was changed.

Controlled `FrameworkRuntimeHost.StopAsync` now closes admission, persistently fences dynamic grants (including a lazily created registry), requests cancellation, and then awaits admitted Host work. The fence invalidates all existing grants before invoking cancellation and leaves Base activation and read-only query access intact. Existing Activity/Route release and scene barriers remain responsible for physical release.

**Abrupt teardown decision:** the independent pre-edit review found that `OnDestroy` and `OnApplicationQuit` cannot await Route/Activity release or prevent an external unload from racing asynchronous Unity destruction. The Project Owner explicitly accepted this bounded limitation on **2026-11-06**. Those callbacks synchronously invalidate grants and request cancellation; cleanup completion and physical destruction remain **unconfirmed** there. Controlled Stop still requires an awaited drain and confirmed acquired-resource cleanup. This limit is documented and does not claim cleanup success.

**Regressions authored:** eight new deterministic Edit Mode cases cover release during preparation cleanup, consumer cancellation concurrent with owner release, post-commit asynchronous replacement release, multiple independent operations, `OnEnable` re-entry, repeated/reentrant release during `OnDisable`, consumer `CloseAsync` re-entry during `OnDisable`, and Host Stop before lazy registry construction followed by a denied late grant. Gated unit cases use `TaskCompletionSource`, fail if a task completes before the expected checkpoint, and unblock/drain in `finally`; the Host integration fixtures open their gates in Unity teardown before awaiting in-flight lifecycle work. The existing Controlled Stop integration case holds an admitted Host lease and pending dynamic destruction; it verifies exact-owner release has begun while the Remove remains gated. The Host teardown integration case exercises real Play Mode `OnDestroy` with a pending dynamic mutation. Existing C1/C2 tests retain exact-handle, partial-result, cleanup-retry, root-preservation, lazy Composer and Base Profile coverage. The Project Owner later supplied a QAFramework Unity Test Runner screenshot showing **566/566 Edit Mode tests green**, including the C3 tests and existing Controlled Stop/Host teardown fixtures. This is owner-observed visual evidence, without NUnit XML or source-SHA fingerprint; it does **not** replace C4 integrated dynamic Play Mode certification.

**Latest Project Owner validation (2026-11-06):** the QAFramework Unity Test Runner screenshot reports **566/566 Edit Mode PASS**, all displayed test assemblies green, including `Immersive.Framework.Reset.Editor.Tests.dll` **138/138**, `PersistentContent.Editor.Tests.dll` **28/28**, and `Immersive.Composition.Editor.Tests.dll` **16/16**. The increase from the pre-C3 **558/558** baseline matches the eight added C3 regression cases. During the first owner-run C3 tests, four cancellation-plus-stale cases (and the equivalent Controlled Stop expectation) expected `Cancelled` but the installed Composition kernel correctly returned `StaleOperation` when the target guard had been invalidated. Commit `4647f0b0` aligned only those test expectations, preserving `EffectsMayHaveApplied == false`, exact cleanup/drain assertions and the separate consumer-only `Cancelled` coverage. The latest 566/566 screenshot follows that fix. This evidence is **visual and owner-provided**, without NUnit XML or an immutable tested-source SHA; Codex did not run Unity. The C3 architectural/static review was **CLEAR**, and `git diff --check` passed. [Framework PR #27](https://github.com/ImmersiveGames/com.immersive.framework/pull/27) is the integration record, with implementation commit `2b5de992` and test-correction commit `4647f0b0`. **C3 is Edit Mode tested; C4 actual integrated dynamic-consumer Play Mode validation remains pending.** The bounded abrupt-teardown limitation remains as accepted; no release, Stable promotion or full production certification is claimed.

## IF-ADR-014 Amendment 003 C4 — integrated dynamic composition Play Mode — 2026-11-06

**Authority and integration:** accepted [IF-ADR-014 Amendment 003](../ADRs/IF-ADR-014-AMENDMENT-003-DYNAMIC-OBJECT-ENTRY-COMPOSITION.md); C1 Framework PR #25 (merge `296b37ef`), C2 Framework PR #26 (merge `668fbad6`), C3 Framework PR #27 (merge `2bf0560b88e35168c159e52240e498e3cb363fcc`). C4 QAFramework [PR #3](https://github.com/rinnocenti/QAFramework/pull/3) merged into `main` at `ce9ed9f141a1d5d53cd320d7e0e40281f367bdc5`. No changes to Framework runtime, Composition kernel, Actor Composition, or gameplay were needed during C4.

**C4 owner-run Unity execution: PASS 21/21 (2026-11-06).** The Project Owner supplied a complete Unity Console transcript of 21 distinct C4 cases, all `pass='True'`, with exactly one final `[IF-ADR-014-C4] status='Passed' cases='21/21' executed='21' diagnostic=''`. Setup reported `setup='Prepared' scenes='4'` and Framework boot for `IF-ADR-014 C4 Dynamic Composition Certification` succeeded. Cases cover plain Object Entry without Composer opt-in, Profile-only Base without dynamic grant, profileless Set/Replace/Remove, Base override and restoration, independent intent close, priority winner, highest-priority and hidden-tie rejection without effects, cross-contribution/missing dependency, read-only recognition/occurrence query, Activity mutation, Activity Restart/readmission with old handles `Stale`, new grant materialization and Route replacement.

**Physical cleanup evidence:** the Activity Restart released its old acquired part with its original owner Scene still loaded, root/declaration/ID intact and different physical root on readmission; restart returned `CompletedWithWarnings` for `SucceededNoSubjects`, with `clearStatus='Succeeded'`, `reentryStatus='Succeeded'`, `blockingIssues='0'`. Before Route replacement, the C4 scenario recorded **8 live Route parts and 1 live current Activity part** tied to their exact owner scenes; after successful replacement all 9 were physically destroyed, with witness evidence `sceneLoadedAtDestroy=True`, exact root and declaration intact, and both original scenes unloaded. The scenario's final retained-root cleanup reported `remaining='0'`. Grant/handle mutation after release returned `Stale` with no effects. These facts support the tested owner/scene cleanup guarantee; do not generalize to arbitrary scheduling.

**Complementary evidence:** C3 Framework integration has a separate Project Owner Unity Edit Mode screenshot **566/566 PASS** after the `Stale`/ `Cancelled` test-semantics fix (Reset **138/138**, PersistentContent **28/28**, Composition **16/16**); B2 has independent **10/10 Play Mode PASS**. Controlled Stop awaited drain and abrupt Host teardown are addressed by the named C3 tests rather than a separate C4 consumer case. The 566/566 run is evidence of the discovered C3 suite, not an exact per-case NUnit XML report. The Project Owner-accepted abrupt teardown limitation remains: `OnDestroy`/`OnApplicationQuit` invalidate grants and request cancellation synchronously, but **physical cleanup confirmation is unavailable** there.

**Evidence provenance:** Project Owner-provided Console transcript and Test Runner screenshot in the project conversation; not immutable artifacts in the repo and not linked to an exact tested checkout SHA or machine-readable NUnit XML. The QAFramework README records the declared Unity `6000.5.0f1`, C4 source baseline, Framework `2bf0560b` and installed Composition `0.1.0-preview.3` as configuration references, **not verified runtime hash fingerprints**. Source review of QAFramework C4 was CLEAR, with generator corrections through `1e287992` before owner execution; the QA PR was merged after the owner-provided 21/21 transcript.

**Certification decision:** **IF-ADR-014 Amendment 003 is technically validated for its defined Route/Activity C4 Play Mode scenario**, supported by C1–C3 Edit Mode and B2 regression evidence. C1–C4 are implemented and integrated. The public API remains **Experimental**; no automatic Stable promotion, package release, claim of universal production readiness, Session/dynamic spawn support, supported Player build/platform certification or teardown-abrupt cleanup completion. Those require separate scope and approval.

## IF-ADR-049 implementation follow-up — physical Actor recognition — 2026-11-10

**Implementation record:** the current source adds Experimental `IActorOccurrenceRecognitionQuery.Recognize(Collider)` to the existing owner-bound `ActorOccurrenceQueryBinding`. Recognition uses the existing committed Player and NonPlayer occurrence authorities, the candidate's nearest valid `ActorDeclaration`, and exact declaration-root matching. It returns typed `ActorOccurrence` evidence with explicit `Invalid`, `Unrecognized`, `Resolved`, `Unavailable` and `Ambiguous` outcomes. It does not add a registry, candidate discovery, visibility evaluation, mutation, or gameplay authorization.

**Documentation and coverage:** [Public API](../../API/Public-API.md) lists the interface/result/status; [Actor Occurrence References](../../Guides/Actor-Occurrence-References.md) documents authority, outcomes and manual scenarios; [CHANGELOG](../../../CHANGELOG.md) records the change under 1.2.0. Focused Editor test cases are authored in `ActorOccurrenceQueryTests` and metadata coverage is added to `FrameworkApiStatusMetadataTests`; neither suite was run. The Project Owner reports the consumer path was manually exercised in PEGA against the local Framework package; this does not change Experimental maturity.

**Status and limits:** this note records the implementation state only. It does not amend or reinterpret the accepted IF-ADR-049 contract, grant architecture acceptance to a new decision, change API maturity or certify behavior beyond the reported PEGA consumer scenario. PEGA consumer use is owner-confirmed manual evidence with no captured Git revision or execution logs. Focused Edit Mode tests were not run. This earlier implementation commit did not update `package.json`, create a version, tag, release or publish a package.

## Session Actor selection button authoring validation — 2026-11-30

**Scope and decision:** the PEGA Framework 1.3.0 report is treated as an authoring example; PEGA was not modified. The gap is that open-scene validation did not inspect Button persistent UnityEvent targets, expected trigger listeners, or the order of Join, Actor selection and Activity Request. The cut adds read-only Editor validation and guidance using existing components and report types. It changes no public contract, serialized schema, runtime owner/lifecycle, or gameplay behavior, so no ADR or maturity transition is required.

**Contract and maturity audit:** `PlayerSessionJoinTrigger`, `LocalPlayerProvisioningConsumerScope`, and the bounded Join request/outcome boundary remain Stable under IF-ADR-046. The broader `LocalPlayerProvisioningAuthoring`, Session profile/configuration, `ActorProfile`, Player Session selection commands, and `PlayerParticipationRequirementLevel` (including `LogicalActorsPrepared`) remain Experimental; `ActivityAsset` serialized data has its separate Stable schema status. IF-ADR-046 Amendment 004 adds a Stable behavior guarantee from 1.3.0 for one bounded composed Manager-Provisioned flow, but does not promote those underlying APIs or general Activity preparation. This implementation changes none of these statuses. It preserves Session selection during Entry and leaves Actor materialization to the later Activity's existing preparation requirement.

**Implementation:** `PlayerSelectionFlowAuthoringValidator` is invoked by the open-scene branch of `FrameworkAuthoringValidator`, so Project Settings > Framework > Game Application > Advanced / Diagnostics > **Run Model Readiness Check** now checks loaded scene Buttons that contain or invoke an Actor selection command. It reports malformed Join/selection/Activity trigger configuration, expected-but-missing persistent listeners, missing Activity requests on a Join-plus-selection button, order errors, and references to triggers owned by another Button. A trigger referenced from multiple Buttons is retained as valid and receives an informational confirmation; the Model Readiness view now displays informational findings. Standalone Activity buttons without selection intent remain outside these checks. Actor Profiles use the existing profile validator.

**Edit Mode evidence:** Unity **6000.6.10f1**, temporary test project `D:\Projetos\ImmersivePackages\_tmp_if_selection_authoring_66a39ebafb3a4e59bd7e8b432ef51749`, with `com.immersive.framework` resolved directly from this checkout. NUnit results: `PlayerSelectionFlowAuthoringValidatorTests` **8/8 PASS** (`TestResults-PlayerSelection-final.xml`), `PlayerSessionJoinTriggerTests` **17/17 PASS**, `PlayerSessionJoinBindingTests` **11/11 PASS**, and `FrameworkApiStatusMetadataTests` **11/11 PASS**; **47/47** across the four focused suites. The selection suite covers valid ordered flow, missing listener, missing Activity request, unexpected and intentionally shared targets, missing Actor Profile, order error, and ignoring unrelated standalone Activity buttons. Current SHA-256 fingerprints: validator `5DD4C3F1548B5F8A8850375287DE6B1DC58797F3EB1E1C46B353DEF9426C0EE8`; selection tests `ACD648F982C3F66730F1B20E9C9631A79CA06E6ED8C0E0F4D975AAFFE5D20133`; Settings provider `65EE50FD6027B134E352D4784B4B022C3EA741BA80974B561D4ACF5A38802BCE`; `FrameworkAuthoringValidator` `5E12D6CB02BF7CC712B224DEA52A7EBC433A577656CBA7CA6DC82697166CAACF`.

| Dimension | Closeout |
|---|---|
| Implemented | **PASS** — read-only Editor checks, Model Readiness display, and authoring guidance are present in this checkout. |
| Tested | **PASS** — the four focused Edit Mode suites passed 47/47 against the local package path. |
| Integrated | **NOT ASSESSED** — PEGA was not changed or rerun; the reported PEGA case remains the motivating consumer observation. |
| Validated | **CONDITIONAL** — required valid/invalid cases pass and existing boundaries/maturities were reviewed; loaded-scene traversal/UI invocation lack a dedicated integration test and the full Framework suite was not run. |

**Limits and remaining evidence:** this validates persistent Inspector-authored UnityEvent calls. It cannot infer author intent for every shared target or inspect runtime-only `AddListener` subscriptions; cross-Button sharing is deliberately advisory. The shared-target note follows existing validation-mode policy and informational findings may be suppressed in Release mode. Scene enumeration and its Model Readiness UI wiring were source-reviewed but not separately exercised by a test fixture. The complete Framework suite, Play Mode, Player build, and PEGA consumer rerun were not executed. The change remains on local branch `codex/player-selection-authoring-validation-2026-11-30` at base `f111385928ff3482faa8036cca65e8238d31145b`; the checkout contains unrelated pre-existing user edits. No commit, push, release, or package-version change was made.
