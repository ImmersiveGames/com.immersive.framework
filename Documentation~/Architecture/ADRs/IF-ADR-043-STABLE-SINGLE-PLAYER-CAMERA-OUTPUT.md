# IF-ADR-043 — Stable individual Camera Output for one local Player

Status: **Accepted** · 2026-11-28 · Project Owner authorized the bounded promotion.

From 1.3.0, the minimum Manager-Provisioned setup with one local Slot
supports a Stable physical camera participation sequence. At startup the
Game Application configures one Output with a materialized fallback and
one IndividualPerPlayer Assignment with explicit Slot membership and
Slot-to-Output mapping. The proof uses a materialized fixed rig with
NoSubject targeting.

1. Before admission, the Output presents its fallback.
2. After successful Join and individual occurrence presentation,
   `PlayerInput.camera` references the exact Unity Camera authored on the mapped Output.
3. After successful Leave, the Framework releases the Player Host and its
   individual occurrence. The same Output presents its fallback again.

The guarantee covers the resulting state at each step. Frame timing,
Shared Group, split-screen, target following, Assignment replacement and
failure recovery remain outside its scope. The Assignment asset and its
broader authoring APIs retain their existing maturity.

## Evidence

Unity `6000.6.10f1` ran the local 1.3.0 candidate in a disposable project.
The Play Mode CLI exited 0. It recorded startup fallback (line 512),
accepted Join (575), the exact Output reference on PlayerInput (682), and
successful Leave with physical release and fallback on the same Output
(755). The probe checked Framework presentation state and the Unity Camera
reference. Rendered pixels and framing were outside the check. The Editor
logged a separate Unity Search initialization exception.

Play Mode log SHA-256:
`E7D1EC868FE6C657E2D285114588518CA2CD8F5584CAE523682FD7D9278529FF`.
