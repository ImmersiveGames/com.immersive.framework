# IF-ADR-006 Amendment 001 — Stable Loading Progress Value

Status: **Accepted**  
Accepted: **2026-12-07**  
Amends: [IF-ADR-006 — Loading, Transition, Persistence and Diagnostics](IF-ADR-006-Loading-Transition-Persistence-and-Diagnostics.md)  
Related: [IF-ADR-011 — Participant-Aware Activity Readiness Loading Progress](IF-ADR-011-Participant-Aware-Activity-Readiness-Loading-Progress.md), IF-ADR-047

## Context

The 1.x maturity review found one independent value contract inside the broader
Experimental Loading surface family. `LoadingProgress` is a Unity-independent,
immutable scalar. It has no serialized fields and does not own a UI, adapter,
readiness source or lifecycle. Stabilizing this value does not require stabilizing
the surrounding Loading feature.

## Decision

`LoadingProgress` is Stable for the next eligible 1.x MINOR after 1.2.3.

The value is finite and normalized in the inclusive range `0..1`. The constructor
and `FromNormalized` reject non-finite and out-of-range input with
`ArgumentOutOfRangeException`. `FromPercent` converts a finite `0..100` percentage
to the normalized range and rejects invalid values. `PercentRounded` rounds to the
nearest integer with midpoint values away from zero. `Zero` and `Complete` represent
0 and 1; value equality and hash code use the normalized value.

This contract represents a scalar only. It does not guarantee that any Loading
adapter exists, supports progress, displays a progress bar, receives a determinate
value, or reaches successful completion. Activity readiness progress and terminal
Loading behavior remain governed by IF-ADR-011 and the Experimental Loading runtime.

## Exclusions

- LoadingSurfacePolicy, LoadingSurfaceAction, LoadingSurfaceResultStatus,
  LoadingSurfaceRequest, LoadingSurfaceResult, LoadingSurfaceAdapterEvidence,
  ILoadingSurfaceAdapter, ILoadingSurfaceProgressPresentationAdapter and
  UnityLoadingSurfaceAdapter remain Experimental.
- IAsyncLoadingSurfaceAdapter remains a separate Experimental extension.
- No GameApplication field, loading policy, readiness behavior, runtime host path,
  UI dependency or serialized data is added or promoted by this amendment.

## Compatibility and evidence

This adds one Stable public value contract for the next eligible 1.x MINOR. It does
not change package version `1.2.3` or any serialized schema. Current-source
Unity EditMode boundary tests and a consumer compile against the local package are
recorded in the 1.x maturity ledger and Framework tracker. No Player build or
product-specific progress presentation is claimed.

Breaking changes after the Stable release must follow IF-ADR-047 and include an
explicit migration decision.