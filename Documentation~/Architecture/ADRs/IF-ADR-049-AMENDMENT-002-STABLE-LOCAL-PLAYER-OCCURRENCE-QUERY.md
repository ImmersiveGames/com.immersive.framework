# IF-ADR-049 Amendment 002 — Stable local Player occurrence query

Status: **Accepted** · 2026-11-28 · Project Owner authorized the bounded promotion.

## Decision

From Framework 1.3.0, a consumer that receives `IActorOccurrenceQuery` from
a committed Route content owner can rely on the following behavior for the
[minimum composed local Player flow](IF-ADR-046-AMENDMENT-004-MINIMUM-COMPOSED-PLAYER-FLOW.md).

- `Resolve(ForPlayerSlot(slot))` returns `Unavailable` when the Slot has no
  available committed physical Actor, and `Resolved` for its current Actor.
- An exact selector made with `ForOccurrence` resolves that same occurrence
  while it is physically available. When the committed Actor for the Slot is
  replaced, the Slot selector resolves the replacement and the exact previous
  selector returns `Stale` while the query is bound. Stale is a point-in-time
  observation and may also represent temporary physical unavailability.
- After controlled release of the query owner, a retained interface returns
  `Unavailable` without throwing. The consumer does not own the Actor or its
  physical lifetime.

This is a Stable compatibility commitment for the named behavior and the
selectors and results it uses in that setup. The underlying types retain their
existing maturity for their broader responsibilities, including ActorId queries,
recognition by Collider, other authoring scopes and observer callbacks.
No serialization or runtime implementation changes are required.

## Evidence

Unity `6000.6.10f1` resolved the local 1.3.0 candidate based on `cad0929a`.
The 26 existing ActorOccurrenceQuery Edit Mode tests passed, including
replacement with a controlled Player source and retained-query owner release.
NUnit XML SHA-256:
`EDEC1C5AEE6F8ADECBAA59401005DBE3C5493F67A9772619A85C2ACE36776A1A`.

The disposable consumer Play Mode run exited 0. It queried before Join,
resolved the actual prepared Actor by Slot and exact selector, and observed
the retained query become unavailable after controlled owner release.
Replacement was exercised in Edit Mode. The Editor recorded a Unity Search
startup exception separately from the observed Framework result.
Play Mode log SHA-256:
`F9DEE97AA461E60A46B114B6F7D930BEAD5326871F302C5442585F21A4C91521`.
