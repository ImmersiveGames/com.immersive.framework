# IF-ADR-014 — Stable scoped Object Entry occurrence query

Status: **Accepted** · 2026-11-28 · Project Owner authorized the bounded promotion.

From 1.3.0, the read-only `IObjectEntryOccurrenceQuery.Resolve` behavior is
Stable for scene-authored Object Entries and committed Route or Activity
query owners. The query owner controls the lifetime of the binding.

- An invalid reference returns `InvalidReference`.
- A valid reference returns `Unavailable` before the relevant commit, when
  there is no live matching occurrence, or after the query owner is released.
- One available committed match returns `Resolved` with its exact physical
  root. Multiple matching occurrences return `Ambiguous`; a valid exact
  Route or Activity selector can disambiguate a matching owner.
- Controlled owner rollback or release makes a retained query unavailable
  even when its former target remains live under a different owner.

Resolution observes committed state at the time of the call. It does not
mutate bindings or transfer ownership. The underlying types retain their
existing maturity outside this scope. Recognition by Collider, dynamic
composition, Reset operations and abrupt physical cleanup are outside the
promotion. No runtime or serialized format change is required.

## Evidence

Unity `6000.6.10f1` ran against the local 1.3.0 candidate based on
`cad0929a`. The StableObjectBinding Edit Mode filter passed **89/89**,
including component tests for ambiguity, exact owner selection, Activity
rollback/release, and release of the query owner while the target remains.
NUnit XML SHA-256:
`EC3A5225E0772472986C2B5E7E4C65E97076AB000679BF58B9D052F2455B388C`.

The disposable consumer Play Mode run exited 0. An exact Route selector
resolved the committed scene root, a default reference returned
`InvalidReference`, and the retained interface returned `Unavailable`
after controlled Route release. The test exercised Activity-specific states
in the Edit Mode suite. The Play Mode run covered the Route path.
Play Mode log SHA-256:
`64211D19FB647366C7F0631AC5DE139F2F12BEA6F5B5CB8376FCF4CF3E93D30D`.
