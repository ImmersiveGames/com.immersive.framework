# IF-ADR-046 Amendment 004 — Minimum composed local Player flow

Status: **Accepted** · 2026-11-28 · Project Owner authorized the bounded promotion.

## Decision

From Framework 1.3.0, the minimum Manager-Provisioned flow below is a Stable
behavior contract. The original IF-ADR-046 Join outcome remains a guarantee of
technical Session admission and Host commit. Actor preparation is a separate
step in the supported flow.

### Supported setup and guarantees

1. A valid boot composition has one Manager-Provisioned Supported Slot with
   joining open and a manager bridge limit of one. Its Slot resolves the
   configured default Player Actor Profile. The authored Actor prefab has a
   canonical runtime host and an explicit visual mount. The profile supplies
   one Base content part keyed `visual` with a valid prefab.
2. After the Route is committed and its Join trigger is bound, a valid
   single-device Join request commits one local Host. The active Activity
   projects joined Slots and requests logical Actor preparation.
3. The Framework prepares the selected Actor under the Host's Actor Mount
   and instantiates the authored visual part under its Visual Content Mount.
4. A successful controlled Session stop releases the Host, Actor and visual
   owned by that occurrence. This guarantee concerns controlled shutdown.

The guarantee applies to the observable result of this authored setup. The
profile types, component members, data formats and internal calls keep their
existing maturity outside that guarantee. Session/Slot APIs, general Actor
composition and dynamic contributions, Activity readiness APIs, multiplayer,
gameplay input, camera assignments, forced teardown and failure recovery are
outside this decision. Boot completion and scoped Join binding can occur at
different times. An unbound Join request can return `RejectedUnavailable`.

The promotion changes the compatibility commitment and leaves runtime code
and serialized formats unchanged. Apply MINOR versioning per IF-ADR-047.

## Evidence

On 2026-11-28 a disposable Unity `6000.6.10f1` project resolved Framework
`1.2.3` from OpenUPM (tag source `cad0929a`). Unity CLI Play Mode exited 0.
The focused log recorded boot (line 571), public Join `Joined / Admitted`
(611), Actor visual materialization (694), and successful controlled stop
with physical release (794–795). The probe observed binding and invoked
controlled stop via diagnostic reflection. This is execution evidence for
the scenario, without a public shutdown API commitment. The Editor also
logged a Unity Search initialization exception that did not prevent the
scenario from completing. No Player build was generated.

- Log `manager-123-play-bound.log` SHA-256:
  `EE301E2946C70EAD6F026540D9210EDB0B57662D23E4A6714310EF1983910237`.
- Consumer `packages-lock.json` SHA-256 at review:
  `07A3AF296CB89B8BAA8927500047EA2682BB078F81BB520972024C488333855F`.

The evidence establishes the scenario against the 1.2.3 artifact. Publication
and artifact verification for 1.3.0 are separate release steps.
