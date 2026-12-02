# Activity Scene Activation (Experimental)

The Activity scene activation option is an Experimental authoring contract.
Existing Activity Content Profile entries default to `ActivateOnLoad`.

## Public types

| Type | Role |
| --- | --- |
| `ActivityContentSceneActivationPolicy` | Serialized policy: `ActivateOnLoad` or `ActivateAfterActivityCommit`. |
| `ActivityContentActivationRoot` | Component marking the single top-level content root held inactive until the Activity commit boundary. |

The policy is authored in the Activity Content Profile Inspector. Its serialized
entry field is Framework-owned; `ActivityContentSceneEntry` does not expose a
public setter or getter for this Experimental option.

## Staged scene requirements

For `ActivateAfterActivityCommit`, the scene must have exactly one root
GameObject. Put `ActivityContentActivationRoot` on that root, author it inactive,
and place the scene's gameplay objects below it. Profile validation, Model
Readiness, and the player-build validator check this shape.

Unity's global `SceneManager.sceneLoaded` event still occurs before Activity
commit. Application listeners must not perform gameplay work for a staged scene
until its activation root is active. See the [Activity Scene Composition
guide](../Guides/Activity-Scene-Composition.md) and [IF-ADR-052](../Architecture/ADRs/IF-ADR-052-Activity-Scene-Activation-Staging.md).
