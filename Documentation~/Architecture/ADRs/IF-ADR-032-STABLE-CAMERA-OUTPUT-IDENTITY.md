# IF-ADR-032 — Stable physical Camera Output identity

Status: **Accepted** · 2026-11-28 · Project Owner authorized the bounded promotion.

From 1.3.0, a saved `CameraOutputDefinition` preserves its authored identity
and projects that identity through `CameraOutputId`. The exact asset reference
remains definition authority. The ID is a canonical nonzero lowercase GUID in
N format. Invalid values cannot be projected, and a Camera Session rejects
duplicate Output IDs even when the definitions are separate assets.

The promotion preserves the existing asset format and validation behavior.
Output assignment, split-screen and camera targeting retain their individual
contracts and maturity. This adds a Stable commitment under the MINOR rule of
IF-ADR-047.

Unity `6000.6.10f1` ran two Editor CLI processes against the local 1.3.0
candidate. One saved the definition asset. The other reopened it, checked the
same ID, rejected empty, zero, uppercase and malformed inputs, rejected
duplicate IDs from distinct definitions, and accepted distinct IDs. Both
processes exited 0. The verification log SHA-256 is
`A5318D3397658D3B6B93234E65DA176D41E4D69A57D50794F8C5B79C75C8F67A`.
