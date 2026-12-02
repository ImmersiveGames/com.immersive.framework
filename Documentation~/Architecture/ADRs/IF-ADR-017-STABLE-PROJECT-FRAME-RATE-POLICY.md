# IF-ADR-017 — Stable project Frame Rate policy

Status: **Accepted** · 2026-11-28 · Project Owner authorized promotion after the focused CLI proof.

The Stable contract from 1.3.0 preserves the project policy's serialized
values and applies its validated intent at Framework boot:

| Mode | Authored validity | Unity settings |
| --- | --- | --- |
| Use Unity Defaults (0) | Always valid | Preserve current target frame rate and VSync. |
| Target Frame Rate (10) | Target greater than zero | Set the target and set VSync to 0. |
| Vertical Sync (20) | VSync interval from 1 through 4 | Set the target to -1 and apply the interval. |

Unknown modes are invalid. Unity and the platform determine actual frame
pacing. Internal applier and result types keep their existing maturity.
This decision preserves the runtime implementation and asset schema.

## Evidence

On Unity `6000.6.10f1`, six CLI executions on the local 1.3.0 candidate
saved and reopened one policy per mode and observed real Framework boot.
All exited 0. Against preboot baseline `(47, 2)`, the observed target/VSync
pairs were `(47, 2)`, `(73, 0)` and `(-1, 3)`, respectively. The authoring
probe rejected unknown mode, zero target and VSync intervals 0 and 5. It
also accepted every interval from 1 through 4. The proof covers Windows
Editor execution and the values assigned to Unity, without an FPS or
Player-build claim.
