# Activity Scene Composition

An Activity Content Profile declares scenes owned by one Activity. Its scenes
are loaded additively. Each entry also controls release on Activity changes and
when the scene's gameplay objects become active.

## Activation policy

`ActivateOnLoad` is the default and preserves existing profile behavior. Unity
activates the scene while it loads, so a `GameplayReady` Activity with a
seamless transition is rejected when the operation would load one of these
scenes. Choose `Fade` or `FadeWithLoading` when that presentation is desired.

`ActivateAfterActivityCommit` is an Experimental opt-in for seamless Activity
transitions. The scene must contain exactly one top-level GameObject. Add
`ActivityContentActivationRoot` to it and author that root inactive. Put all
gameplay objects and Activity scene content below this root. Use the profile's
**Validate** action or Framework Model Readiness validation to check the scene.
The Framework Player Build validator rejects staged entries that do not meet
this root contract.

For staged scenes, the Framework loads the scene additively while the root is
inactive and does not send Framework `SceneAvailable` callbacks during target
preparation. After Activity authority commits, the previous Activity exits and
the target Activity participants enter. The Framework then sends `SceneAvailable`
while the content root is still inactive. If those callbacks succeed, it
activates the root and runs Activity Content visibility and Enter callbacks.

Unity still raises the global `SceneManager.sceneLoaded` event before the
Activity commit. Application code subscribed to that event must check that a
staged scene's `ActivityContentActivationRoot` is active before performing
gameplay work.

If `SceneAvailable` rejects a staged scene after commit, the root remains
inactive and the Framework suppresses Activity Content visibility and Enter
callbacks for that scene. The target Activity remains committed with a
post-commit composition/readiness issue; the previous Activity is not restored
as authority.

## Release policy

| Policy | Activity changes | Route change |
| --- | --- | --- |
| `ReleaseOnActivityChange` (default) | Releases the previous Activity's tracked scene after target content enters. A staged target that fails before commit is unloaded during rollback. | Releases all Activity-owned scenes. |
| `KeepOnActivityChange` | Keeps the tracked scene loaded across Activity changes. If a staged target fails before commit, it remains loaded but inactive. | Force-releases the retained scene. |

When a staged scene was activated successfully and kept, its root remains active
while retained. Release policy controls scene lifetime; activation policy
controls its initial activation point.

## Ownership boundary

Route primary and additional scenes are composed at Route lifetime. The current
Route Content Profile has no dynamic acquire/release API for areas that enter
and leave during a Route. Do not represent those areas as Activities; dynamic
Route-owned area streaming requires a separate contract and failure policy.
