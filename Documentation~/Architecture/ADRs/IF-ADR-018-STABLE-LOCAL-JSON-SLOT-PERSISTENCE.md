# IF-ADR-018 — Stable local JSON slot persistence

Status: **Accepted** · 2026-11-28 · Project Owner authorized the bounded promotion.

From 1.3.0, the built-in local JSON backend provides a Stable persistence
behavior through `IProgressionSaveStore` for sequential access to the same
valid storage root and backend identity. A successful write is visible to a
new store instance, including in a subsequent process. Reading returns the
same record metadata and payload. After successful deletion, subsequent
reads report `Missing`.

This decision covers sequential, successful operations with the same backend
version. The concrete construction and catalog APIs, file layout, cross-version
format migration, concurrent processes, crash recovery, autosave and gameplay
snapshotting retain their prior scope and maturity. No runtime logic or file
format changes are required.

## Evidence

Unity `6000.6.10f1` ran against the local 1.3.0 candidate based on
`cad0929a`. ProgressionSave Edit Mode passed **10/10**, including the
exact-payload contract and a failed-write case. A separate CLI process wrote
one slot; a second process reopened the same root, checked record equality
and exact bytes, deleted the slot, and verified `Missing` on a fresh store
instance. Both CLI processes exited 0.

- NUnit XML SHA-256: `AC6628B1B304CAEA27BD236BB2E45BD87164A444E63A287DEBB48CB67ED73875`.
- Write log SHA-256: `6725DC630DA04560E2D70F4EEDE761C9FC4722A59CDA9200878596DED6B22E11`.
- Reopen log SHA-256: `7CED6017F1D99D931ED9698EE58B1F408E674F851F948F9D036EDB9CD5D72E0F`.
