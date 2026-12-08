# IF-ADR-041 — Stable Route-scoped Activity transition observation

Status: **Accepted** · 2026-11-28 · Project Owner authorized the promotion.

From 1.3.0, `IRouteActivityTransitionObserver` and
`RouteActivityTransitionContext` provide a Stable read-only contract.
Each eligible observer in the active Route composition receives one
notification for a committed Activity transition. The context carries the
previous and current Activity asset references and the originating source
and reason. Either reference can be null at initial entry or final clear.

Delivery follows the Route content lifetime. The final Activity clear can
be observed before Route release. Released content receives no further
notifications. These observations convey committed state. Activity request
authority and runtime implementation remain with the Framework.

## Evidence

Unity `6000.6.10f1` ran the local 1.3.0 candidate in the disposable
consumer. The focused Edit Mode suite passed **6/6**, covering contextual
payload, delivery after Activity content callbacks and owner release.
Play Mode exited 0 and observed startup, precisely one matching A-to-B
callback with source and reason, and final clear during controlled stop.
The scenario separately checked that B was the committed Activity.

- NUnit XML SHA-256: `25CAD0555770D567178679F33D7DF8574EA2315971EECF83A2133288C2F1A578`.
- Play Mode log SHA-256: `4FC710B334756BAF065537E71044337F1E7BEF112EF8640C33F88DE1471851C7`.
