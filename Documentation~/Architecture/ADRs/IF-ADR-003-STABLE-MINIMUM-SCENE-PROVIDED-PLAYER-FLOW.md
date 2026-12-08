# IF-ADR-003 — Stable minimum Scene-Provided local Player flow

Status: **Accepted** · 2026-11-28 · Project Owner authorized the bounded promotion.

From 1.3.0, the minimum Scene-Provided setup has a Stable behavior
guarantee for one pre-authored Local Player Host and Actor. The session
uses Scene-Provided provisioning with one supported Slot. The candidate
uses `OnActivityEnter`, references that Slot and its Actor Profile, and
already contains its exact Actor inside the Host mount. Both Activities
belong to the same Route, project that explicit Slot and require logical
Actor preparation.

1. On initial Activity entry, the Framework admits the Slot and adopts
   the existing Host and Actor instances.
2. A successful switch to the second Activity retains those instances
   and the Host's joined Session state. Activity-scoped evidence can be
   released and reprojected. The original author's `HasActiveAdmission`
   may be false after the switch and does not express Session retention.
3. Successful controlled Session stop releases both physical instances.

The guarantee does not extend to manual admission, cross-Route retention,
explicit Leave, replacement, multiplayer, gameplay input or camera
presentation. The underlying authoring types and timing options keep
their existing maturity outside this behavior. No runtime or serialized
format change is required.

## Evidence

The local 1.3.0 candidate ran in a disposable Unity `6000.6.10f1` project.
The Play Mode CLI exited 0. The authored Host and Actor IDs recorded before
bootstrap (571) matched the adopted objects (949) and the retained objects
after the second Activity committed (1281–1293). Controlled stop completed
and released both objects (1393–1394).

Play Mode log SHA-256:
`039E0834DBB850415E2BA445DEDA3C64FA35AD24C7CB672FBD6064AD4A612F39`.
