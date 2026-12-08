# Scene Lifecycle Events

`SceneLifecycleEvents` is the Inspector bridge for callbacks emitted by the
official `SceneLifecycleRuntime`. Add it to any object in a scene managed by
the framework, then connect `Available` and `Releasing` to explicit UnityEvent
receivers.

The component does not subscribe to `SceneManager`, poll, resolve a runtime
host, or create an independent lifecycle. Zero receivers are valid. Its
Advanced / Debug section exposes the last event and counters.

Each loaded instance receives `Available` at most once until it receives
`Releasing`; therefore an idempotent availability notification does not invoke
the callback again. Exceptions thrown by a receiver reject the lifecycle with
an explicit diagnostic.

For typed Route-local callbacks, use the Stable `RouteContentContribution` and
`RouteContentBehaviour` / `IRouteContentLifecycleReceiver` contracts. For typed
Activity-local callbacks, use the Stable `ActivityContentContribution` and
`ActivityContentBehaviour` / `IActivityContentLifecycleReceiver` contracts.
`RouteContentLifecycleEvents` and `ActivityContentLifecycleEvents` remain
Experimental UnityEvent bridges. `ActivityVisibilityRule` is Stable under [IF-ADR-009 Amendment 002](../Architecture/ADRs/IF-ADR-009-AMENDMENT-002-STABLE-ACTIVITY-VISIBILITY-BOUNDARY.md); it remains presentation-only and does not imply Activity content ownership. The Stable additions are intended for the next eligible 1.x MINOR after 1.2.3; the published 1.2.3 package does not include them. Route Activity transition observation has two Stable registration options:
the Route content contribution hierarchy and the independent binding below.

## Route content ownership and callbacks

`RouteContentContribution` may be placed in the active Route's Primary Scene or
in an execution-ready Additional Scene declared by that Route's
`RouteContentProfileAsset`. The Framework discovers contributions only from
loaded roots in that Route composition. A loaded scene not declared in the
composition is not searched, even when one of its contributions references the
same Route asset. Each contribution must reference the exact `RouteAsset` whose
composition contains its scene. Additional scene entries need a scene and an
explicit content ID to be execution-ready.

The contribution owns the callback boundary for its GameObject hierarchy; it
does not make scene ownership implicit. `localContentId` is descriptive
identity and does not decide Route dispatch. See [IF-ADR-041 Amendment 002](../Architecture/ADRs/IF-ADR-041-AMENDMENT-002-STABLE-ROUTE-CONTENT-LIFECYCLE.md).

## Activity content ownership and callbacks

`ActivityContentContribution` establishes explicit ownership for one `ActivityAsset`. Assign its `localContentId` explicitly; GameObject names and hierarchy paths are diagnostic only. `LocalContentId` trims surrounding whitespace, compares normalized text ordinally and has an invalid default. `LocalContentScopeKind.SceneAuthored` classifies this authoring path. `FrameworkContentRequiredness` keeps the serialized values Optional=0 and Required=10; for Activity contributions, invalid Required configuration may reject before commit while invalid Optional configuration is diagnostic and non-blocking.

Place `ActivityContentLifecycleEvents`, a custom `ActivityContentBehaviour`, or a component implementing `IActivityContentLifecycleReceiver` on the contribution object or beneath it. The receiver gets an Entered or Exited `ActivityContentLifecycleContext` with the Activity transition context and contribution root. The UnityEvent bridge exposes callbacks without context parameters; derive from `ActivityContentBehaviour` or implement the interface when callback code needs that context.

For a committed Activity change, lifecycle processing exits the previous Activity contribution, runs Activity lifecycle participants, applies target visibility rules, and then enters the target Activity contribution. Visibility remains presentation-only and never creates Activity content ownership. See [IF-ADR-009 — Activity Local Visibility Rules](../Architecture/ADRs/IF-ADR-009-Activity-Local-Visibility-Rules.md).

## Hierarchy and scope

Scene, Route and Activity authoring components may be placed directly on an
explicit loaded scene root or on any of its descendants, including inactive
objects. Hierarchy is only an authoring organization choice: Route and Activity
assets, and each `localContentId`, remain explicit.

Discovery starts exclusively from loaded roots supplied by the Framework; it
does not perform a global lookup. Route-local content bindings are filtered by
their assigned Route, while Activity adapters are filtered by their assigned
Activity. The Route Activity observer binding inherits the active Route scope
from composition and does not declare a local-content identity. A callback
receiver is dispatched only within its owning scope.


## Route Activity transition observer

RouteActivityTransitionObserverBinding is a Stable marker component for Route-scoped Activity transition observation. Place it beneath a root loaded by the active Route composition, then place IRouteActivityTransitionObserver components on the marker object or its descendants. This registration path does not require RouteContentContribution; that component is also Stable for Route-local content ownership and callbacks, and remains a second supported discovery path.

The Framework discovers the marker only through the active Route composition roots. Hierarchy membership controls registration; disabling the marker or observer or deactivating a descendant GameObject does not unregister it. Observers receive committed transitions after Activity content Exit/Enter callbacks and before outgoing Activity release. Route clear reports a null CurrentActivity before Route composition release, and failed pre-commit transitions produce no callback. The callback cannot control Activity Flow.

The binding, context, observer interface and Route contribution discovery path are Stable. The package verifies scope isolation, inactive descendants, overlap deduplication, lifecycle ordering, pre-commit failure, release and exception isolation. The GameFlow consumer imports the binding in both the Basic and Basic_Readiness scenes. See [Game Flow](Game-Flow.md#route-activity-transition-observation), [IF-ADR-041 Amendment 001](../Architecture/ADRs/IF-ADR-041-AMENDMENT-001-STABLE-OBSERVER-REGISTRATION.md) and [Amendment 002](../Architecture/ADRs/IF-ADR-041-AMENDMENT-002-STABLE-ROUTE-CONTENT-LIFECYCLE.md).
