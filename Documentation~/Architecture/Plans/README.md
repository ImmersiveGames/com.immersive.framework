# Plans

Current work and next actions live on the mutable tracker:

- [IF-TRACK-Framework](../Tracking/IF-TRACK-Framework.md)

Approved API maturity route — staged execution; each Stable promotion remains decision-gated:

- [1.x API Maturity and 2.0 Readiness v1](IF-PLAN-1X-API-MATURITY-AND-2.0-READINESS.v1.md)

Active immutable distribution plan:

- [OpenUPM Signed Distribution v2](IF-PLAN-OPENUPM-SIGNED-DISTRIBUTION.v2.md)
- [OpenUPM Signed Distribution — implementation plan](IF-PLAN-OPENUPM-SIGNED-DISTRIBUTION-IMPLEMENTATION-2026-09-24.md)

Proposed master stabilization route — analysis/review only; implementation is
blocked until explicit integrated-plan approval:

- [IF-ADR-048 — 1.1.0 Stable Readiness Master Plan v1](IF-PLAN-ADR-048-STABLE-READINESS.v1.md)
- [IF-ADR-048 — Gate A integrated review record v1](IF-GATE-A-ADR-048-STABLE-READINESS-REVIEW.v1.md) — historical preparation record; superseded by approved v2
- [IF-ADR-048 — Gate A integrated plan approval v2](IF-GATE-A-ADR-048-STABLE-READINESS-REVIEW.v2.md) — GO for exact plan blob `628f64b2878cdad9fbf8d89392e8e39725b6fe3a`; Phase 2 remains open

Approved delivery route for the accepted IF-ADR-050 Actor architecture — **implementation task-gated**; D00 is complete and every later deliverable requires its own task:

- [IF-PLAN-ADR-050 — Actor Composition and Occurrence Lifecycle v1](IF-PLAN-ADR-050-ACTOR-COMPOSITION-AND-OCCURRENCE-LIFECYCLE.v1.md)

Accepted architecture implementation route (implementation pending):

- [IF-ADR-045 — Runtime-Safe Scene References v1](IF-PLAN-ADR-045-RUNTIME-SAFE-SCENE-REFERENCES.v1.md)

Approved route for the accepted IF-ADR-051 Actor Groups — **implementation task-gated**; consult the Framework tracker for current gate status:

- [IF-PLAN-ADR-051 — Actor Groups v1](IF-PLAN-ADR-051-ACTOR-GROUPS.v1.md)

Approved route for the accepted IF-ADR-049 Amendment 001 — **implementation task-gated**; consult the Framework tracker for current gate status:

- [IF-PLAN-ADR-049-A001 — Scoped On-Demand Actor Occurrence Query v1](IF-PLAN-ADR-049-AMENDMENT-001-SCOPED-OCCURRENCE-QUERY.v1.md)

Approved convergence route; execution remains task-gated:

- [IF-ADR-046 — Stable Manager-Provisioned Player Join Boundary v3](IF-PLAN-ADR-046-STABLE-MANAGER-PROVISIONED-PLAYER-JOIN.v3.md)

Superseded historical routes retained for traceability:

- [IF-ADR-046 — Stable Manager-Provisioned Player Join Boundary v2](IF-PLAN-ADR-046-STABLE-MANAGER-PROVISIONED-PLAYER-JOIN.v2.md)
- [IF-ADR-046 — Stable Manager-Provisioned Player Join Boundary v1](IF-PLAN-ADR-046-STABLE-MANAGER-PROVISIONED-PLAYER-JOIN.v1.md)

Superseded distribution plan and execution record:

- [OpenUPM Public Package Distribution v1](IF-PLAN-OPENUPM-PUBLIC-DISTRIBUTION.v1.md)
- [OpenUPM Public Package Distribution — implementation plan](IF-PLAN-OPENUPM-PUBLIC-DISTRIBUTION-IMPLEMENTATION-2026-09-24.md)

This plan defines the approved cross-repository distribution route. Execution
progress remains owned by the Tracker and does not mutate the plan body.

Files in this directory that explicitly identify themselves as
`Historical / Superseded` are retained only as execution history and must not
guide current implementation. Closed/superseded planning records should migrate
to `Architecture/Archive/Plans` when touched for repository topology cleanup.

Canonical current authority remains:

```text
ADRs      -> decisions
Tracker   -> current status and next work
Guides    -> current usage
Archive   -> historical records
```

The proposed IF-ADR-048 master plan organizes operational investigations and
later certification. It does not replace the ADR or tracker, close a readiness
phase, or authorize implementation.
