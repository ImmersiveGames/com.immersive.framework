# IF-ADR-009 Amendment 002 — Stable Activity Visibility Boundary

Status: **Accepted**  
Accepted: **2026-12-07**  
Amends: [IF-ADR-009 — Activity Local Visibility Rules](IF-ADR-009-Activity-Local-Visibility-Rules.md)  
Related: [IF-ADR-009 Amendment 001 — Stable Activity Content Contribution Boundary](IF-ADR-009-AMENDMENT-001-STABLE-CONTENT-CONTRIBUTION-BOUNDARY.md), IF-ADR-047

## Context

IF-ADR-009 already separates Activity-owned content from Activity-conditioned
presentation. The 1.x maturity review found that the visibility rule has a bounded,
scene-authored surface and no dependency on the Experimental content lifecycle or
readiness authorities. Current-source policy, serialization and consumer-import
evidence closed the remaining promotion gates.

## Decision

The following contracts are Stable for the next eligible 1.x MINOR after 1.2.3:

- `ActivityVisibilityRule`
- `ActivityVisibilityEvaluation`
- `ActivityVisibilityMatchMode`
- `ActivityVisibilityNoActivePolicy`

`ActivityVisibilityRule` evaluates an explicit, non-empty list of valid Activity
assets. A listed match uses exact asset reference identity. Match mode selects
whether that match shows or hides the rule GameObject. When no Activity is active,
the no-active policy selects the desired GameObject state. `DesiredVisibility` is
the value applied by Framework runtime; `IsActivityVisible` reports visibility only
when a valid active Activity exists.

The serialized field names remain `activities`, `matchMode` and
`noActiveActivityPolicy`. Enum values remain `VisibleWhenAnyListedActivityIsActive`
= 0, `HiddenWhenAnyListedActivityIsActive` = 1, `Hidden` = 0 and `Visible` = 1.
`Activities` exposes a read-only view of the configured list. The view cannot be
cast back to the serialized array or mutated through `IList<ActivityAsset>`; Unity
Inspector authoring and serialization remain the write path.

Framework discovers the rule only inside its supplied Route/Activity composition
scope, including inactive descendants, and changes only the rule GameObject's
active state. A Rule may be Route-owned or externally owned. It does not assign
Activity ownership, Local Content Id, Requiredness, readiness, transition outcome,
content lifecycle, scene-loading authority or restoration policy.

An empty list, null entry, invalid Activity identity, repeated reference, duplicate
stable Activity ID, or unsupported enum value invalidates the rule. Invalid rules
remain diagnostic, ignored and non-mutating; they do not increment Required-invalid
contribution state and never block an Activity transition.

## Exclusions

- `ActivityContentContribution` and its Required/Optional and lifecycle guarantees
  remain governed by Amendment 001.
- `ActivityContentLifecycleEvents` and `RouteContentLifecycleEvents` remain
  Experimental UnityEvent bridges.
- Activity readiness, content execution participants, generic content contracts,
  and Player gameplay input remain at their separately declared maturities.
- No GameObject ownership, scene inference, global discovery or new visibility
  authority is added.

## Compatibility and evidence

This is an additive Stable contract declaration for the next eligible 1.x MINOR; it
does not publish or change package version `1.2.3`. Existing field names and enum
integer values are preserved. A non-serialized cached read-only wrapper backs the
`Activities` getter; it adds no asset data and does not change the stored schema.
Consumers that previously relied on mutating the Experimental getter by casting it
to `ActivityAsset[]` must use Unity authoring/serialization instead.

Current-source Unity EditMode evidence and public consumer import are recorded in
the 1.x maturity ledger and Framework tracker. The focused suite covers match and
no-active policies, malformed rules, enum values, serialized fields, immutable list
access, inactive-object rediscovery, non-mutating invalid behavior and non-blocking
invalid configuration. The consumer probe compiles the four Stable declarations
from outside Framework's friend assemblies. This does not claim Player-build or
product-specific gameplay validation.

Breaking changes after the Stable release must follow IF-ADR-047 and include an
explicit migration decision.