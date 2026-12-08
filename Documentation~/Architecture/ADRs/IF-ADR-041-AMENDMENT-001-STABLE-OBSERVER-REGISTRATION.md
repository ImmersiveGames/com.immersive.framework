# IF-ADR-041 Amendment 001 — Independent Observer Registration Boundary

Status: **Accepted; implemented and Stable in current source as of 2026-12-07**
Superseded in part by [IF-ADR-041 Amendment 002 — Stable Route Content Lifecycle](IF-ADR-041-AMENDMENT-002-STABLE-ROUTE-CONTENT-LIFECYCLE.md), which adds the RouteContentContribution callback and observer-discovery path to the Stable surface. Amendment 001 remains authoritative for the independent binding boundary.
Accepted: **2026-12-07**
Decision authority: **Project Owner**
Amends: [IF-ADR-041 — Route-Scoped Activity Transition Observation](IF-ADR-041-Route-Scoped-Activity-Transition-Observation.md)
Approved plan: [1.x API Maturity and 2.0 Readiness](../Plans/IF-PLAN-1X-API-MATURITY-AND-2.0-READINESS.v1.md)

## Context

The existing observer implementation discovers IRouteActivityTransitionObserver beneath RouteContentContribution. RouteContentContribution also owns Experimental local-content identity, scope, requiredness, and Route binding/release behavior. Promoting the observer while that component is its only discovery boundary would make the Stable observer setup depend on a wider Experimental contract.

At this amendment's acceptance, the Project Owner selected a restricted registration boundary and Route-local content contribution remained Experimental. Amendment 002 later expands that decision after closing its own dependency and validation gates.

## Decision

Add RouteActivityTransitionObserverBinding as an explicit marker component under the already composed Route-owned scene roots. The marker defines the subtree from which Route Activity transition observers are discovered. Its association with the active Route comes from the Framework's explicit Route composition scope; it has no serialized local-content identity, requiredness, or Route field.

The target Stable consumer contract contains:

- RouteActivityTransitionObserverBinding as the explicit observer discovery boundary.
- RouteActivityTransitionContext as immutable previous/current Activity and source/reason facts.
- IRouteActivityTransitionObserver as the read-only committed-transition callback.

At acceptance, this amendment selected the Stable target and left source metadata Experimental until current-source tests, metadata validation, and consumer import evidence passed. Those gates subsequently closed on 2026-12-07; the three declarations are now Stable as recorded below.

## Stable behavior target

- The Framework discovers bindings only beneath the loaded roots supplied by the current Route composition. It performs no global scene scan.
- Observers on a binding component or its descendants receive one callback for each committed Activity transition while the Route composition is active. Discovery follows hierarchy membership: disabling the binding or observer, or deactivating a descendant GameObject, does not unregister it. Remove the binding/observer or release Route composition to stop callbacks.
- Notification follows Activity content Exit/Enter callbacks and precedes outgoing Activity content release. On Route clear, CurrentActivity is null before Route composition release. On initial Activity entry, PreviousActivity is null.
- Failed or uncommitted Activity transitions produce no callback.
- The callback is observational. It cannot request, veto, defer, or roll back Activity Flow.
- The same observer instance discovered through overlapping/nested registrations is notified once for that dispatch. An observer exception is isolated and does not block later observers.

The existing RouteContentContribution discovery path remains available for its current Experimental consumers. It does not establish the Stable observer guarantee by itself. If one observer is found by both paths, per-dispatch deduplication prevents duplicate delivery.

## Compatibility and consumer migration

Adding RouteActivityTransitionObserverBinding is additive and introduces no serialized fields. Existing scenes using RouteContentContribution retain their current Experimental behavior. A consumer seeking the bounded observer contract adds RouteActivityTransitionObserverBinding beneath its Route-owned composition root, then places its observer component on that GameObject or a descendant.

The `planet-devourer` package lock resolves this checkout. RouteActivityTransitionObserverBinding is serialized alongside the existing RouteContentContribution and GameFlowCameraAssignmentAdapter in SCN_GameFlow_Basic and SCN_GameFlow_Basic_Readiness; the existing content contribution is preserved for its Experimental local-content role.

## Implementation and evidence state

The package source has the independent marker and discovers its subtree from active Route composition before traversing the legacy Experimental contribution path. On 2026-12-07, the observer binding/context/interface were promoted to Stable after the focused observer suite passed 13/13, the RouteLifecycle Editor assembly passed 17/17, FrameworkApiStatusMetadataTests passed 13/13, and the current consumer imported and serialized the binding in both GameFlow sample scenes. Unity consumer batch import/compile exited 0 with no C# errors.

Historical 8/8 focused observer and 12/12 RouteLifecycle results predate the independent registration path and do not certify it. Current evidence is: [focused observer 13/13](../../../../_codex_validation/route-observer-binding-20261207/RouteActivityTransitionObserverTests-final.xml), [RouteLifecycle 17/17](../../../../_codex_validation/route-observer-binding-20261207/RouteLifecycle-assembly-final.xml), [metadata 13/13](../../../../_codex_validation/route-observer-binding-20261207/FrameworkApiStatusMetadataTests-final.xml), and [consumer import/compile exit 0](../../../../_codex_validation/route-observer-binding-20261207/planet-devourer-import-final.log). No Player build or consumer Play Mode session was run.

## Completed validation and maturity promotion

- [x] Add focused coverage for binding-only discovery without RouteContentContribution, explicit Route-scope isolation, inactive descendants, nested/overlapping bindings, deduplication against the legacy path, committed ordering, clear-to-null, post-release discovery, pre-commit failure, and observer exception isolation.
- [x] Run current-source focused observer (13/13), RouteLifecycle assembly (17/17) and metadata tests (13/13).
- Run the RouteLifecycle Editor assembly and FrameworkApiStatusMetadataTests against the exact source revision.
- [x] Import the package from its local checkout and serialize the binding in the two GameFlow consumer scenes; Unity batch import/compile exited 0.
- [x] Align the Stable member boundary with Public-API, Game Flow, Scene Lifecycle, tracker and the next eligible 1.x MINOR release note.
- [x] Promote exactly RouteActivityTransitionObserverBinding, RouteActivityTransitionContext and IRouteActivityTransitionObserver to Stable; preserve RouteContentContribution and its local-content contracts as Experimental.

No Session, Player, Route content lifecycle, loading, transition authority, global event bus, or Framework 2.0 migration contract is changed by this amendment.
