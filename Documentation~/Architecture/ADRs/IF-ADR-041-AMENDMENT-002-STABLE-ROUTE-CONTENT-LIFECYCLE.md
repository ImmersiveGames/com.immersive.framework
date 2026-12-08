# IF-ADR-041 Amendment 002 — Stable Route Content Lifecycle

Status: **Accepted**  
Accepted: **2026-12-07**  
Amends: [IF-ADR-041 — Route-Scoped Activity Transition Observation](IF-ADR-041-Route-Scoped-Activity-Transition-Observation.md) and its [Amendment 001](IF-ADR-041-AMENDMENT-001-STABLE-OBSERVER-REGISTRATION.md)  
Depends on: IF-ADR-009 Amendment 001, IF-ADR-040, IF-ADR-047

## Context

IF-ADR-041 Amendment 001 made the independent `RouteActivityTransitionObserverBinding` path Stable while keeping legacy Route contribution traversal Experimental. The optional Route BGM authoring component inherits `RouteContentBehaviour` and receives lifecycle callbacks through `RouteContentContribution`. The Project Owner authorized stabilizing this preceding Route lifecycle dependency so the optional BGM contract can be Stable.

## Decision

The following public contracts are Stable from the next eligible 1.x MINOR after 1.2.3:

- `RouteContentContribution`
- `RouteContentBehaviour`
- `IRouteContentLifecycleReceiver`
- `RouteContentLifecycleContext`
- `RouteContentLifecyclePhase`

The existing serialized fields `route`, `localContentId` and `requiredness` retain their names, values and meaning. The contribution is discovered from Framework-supplied active Route composition roots and is bound only to its explicitly assigned Route. These roots may come from the Route Primary Scene or an execution-ready Additional Scene declared by its Route Content Profile. A loaded scene outside the active composition is not searched, even if a contribution in it references the same Route asset. `TryGetLocalContentId` reports an explicitly authored normalized identity; the runtime callback dispatcher does not require the ID to be present. `Requiredness` is declarative Route metadata: Route lifecycle dispatch does not reject a Route or enforce Required/Optional based on missing or invalid Route contributions.

On a Route change, receivers under matching contributions receive an immutable context identifying the current, previous and next Route, contribution root, phase, source and reason. Enter dispatch is parent-first; Exit dispatch is child-first. Inactive/disabled descendants are included. The base class updates context and active state before invoking its protected hook. Receiver exceptions are logged and isolated so remaining callbacks continue. No-op/same-Route dispatch is skipped.

`RouteActivityTransitionObserverBinding` remains the independent explicit Route composition registration path. The existing Route contribution path remains a supported Stable discovery path for `IRouteActivityTransitionObserver`; overlapping paths continue to deduplicate an observer within one committed Activity transition.

## Exclusions

- `RouteContentLifecycleEvents` remains Experimental; its Inspector UnityEvent bridge is not included.
- Route scene loading/release, visibility, Activity Flow ownership and generic content materialization are not promoted.
- Route requiredness does not gain enforcement in this amendment. The shared `FrameworkContentRequiredness` values are Stable under IF-ADR-009 Amendment 001, while their behavior remains defined by each owner.
- This amendment does not change callback order relative to the canonical Route/Activity lifecycle or make callbacks an authority over either lifecycle.

## Compatibility and evidence

This is an additive Stable contract declaration for the next eligible 1.x MINOR; it does not publish a package or change package version. Preserve existing component identity and serialized fields. The current-source route lifecycle and metadata suite evidence, including the new RouteContentRuntime callback-order/context, inactive-descendant and exception-isolation cases, is recorded in the maturity plan and tracker. Historical Route and observer certifications remain limited to their original revisions and scenarios.

Breaking changes after the Stable release must follow IF-ADR-047 and include an explicit migration decision.

