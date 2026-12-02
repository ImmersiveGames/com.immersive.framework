# IF-ADR-035 — Stable direct Object active-state Reset

Status: **Accepted** · 2026-11-28 · Project Owner authorized the bounded promotion.

From 1.3.0, a bound `ResetRequestTrigger` with an Object / Direct target
can restore an explicitly authored `activeSelf` baseline under a
`Resettable` registered in the current Route. In the supported setup the
subject has one `UnityGameObjectActiveResetParticipant`. It targets an
object inside the subject boundary and automatic baseline capture is off.

A successful request restores that target's authored active state without
resetting another subject. An unregistered target is rejected before the
capability runs. A registration from a different current context is
rejected by the same direct target resolution contract.

This guarantee covers the named behavior. The underlying authoring types
retain their existing maturity for other configurations. Composition,
stable-reference addressing, whole Route/Activity reset, and other
capabilities remain outside the promotion. Runtime and serialized formats
are unchanged.

## Evidence

Unity `6000.6.10f1` ran against the local 1.3.0 candidate based on
`cad0929a`. All 18 ResetTargetResolver Edit Mode tests passed, including
rejection of unregistered targets and other-context registrations. The
disposable Play Mode run exited 0. It restored the registered target,
preserved a neighboring control, and rejected an unregistered target
without changing the checked objects. The Editor logged a separate Unity
Search initialization exception.

- NUnit XML SHA-256: `5AE08AF5315E8946A6BF73B7BAC77D1B711531AE3AECF86CC58D25B1A00984D0`.
- Play Mode log SHA-256: `80A6D428E97C150DC5A4776203F5C5AD5D95554A756F2A43642F8F53B236FC62`.
