# IF-ADR-052 — Activity Scene Activation Staging

Status: **Accepted**
Accepted: 2026-12-01
Related: [IF-ADR-006](IF-ADR-006-Loading-Transition-Persistence-and-Diagnostics.md), [IF-ADR-007](IF-ADR-007-Activity-Entry-Readiness-and-Reveal-Gating.md), [IF-ADR-040](IF-ADR-040-Scene-Composition-Binding-Model.md)

Experimental API surface: [Activity Scene Activation](../../API/Activity-Scene-Activation.md).

## Context

Activity scene composition currently loads an additive scene through Unity's
normal activation path and immediately notifies Framework scene-lifecycle
participants. For `GameplayReady` Activities, Game Flow rejects a seamless
transition with scene effects because the target could become active during
pre-commit preparation. This is a conservative Framework policy, not a Unity
requirement that Activity transitions use a fade.

The game needs Route transitions to choose their own fade presentation and
Activity transitions to remain seamless by default. A staged Activity scene
must be prepared while the current Activity remains authoritative, with target
gameplay content kept inactive until the target Activity commits.

## Decision

1. Activity scene activation is an explicit authoring policy. The default
   `ActivateOnLoad` preserves existing serialized profiles and runtime behavior.
   `ActivateAfterActivityCommit` is an opt-in Experimental policy.
2. A staged scene has exactly one top-level GameObject, marked with
   `ActivityContentActivationRoot`, and that root is authored inactive. All
   gameplay content for the scene is below that root.
3. The Framework loads staged scenes additively without issuing Framework
   `SceneAvailable` callbacks. It keeps the Activity operation-plan visibility
   and the existing candidate preparation before commit, but those preparations
   do not activate the authored content root.
4. After Activity authority commits, previous Activity content and participants
   exit, and target Activity participants enter, the Framework calls
   `SceneAvailable` for each staged scene while its root is inactive. Only after
   those callbacks succeed does it activate the root. Activity Content
   visibility and Enter callbacks then run through their existing transaction
   phase.
5. If post-commit Framework availability fails, the root remains inactive,
   previously completed Framework participant binds receive the existing
   release compensation, and Activity Content visibility/Enter callbacks for
   that scene are suppressed. A participant that rejects availability remains
   responsible for cleaning up any side effects from its own rejected callback.
   The target Activity remains committed and is reported as having a
   post-commit composition/readiness issue; authority is not silently rolled
   back.
6. `GameplayReady` plus `Seamless` continues to reject new scene loads that
   activate during pre-commit preparation. Staged loads do not require visual
   occlusion. `Fade` and `FadeWithLoading` remain presentation choices and do
   not change scene ownership, readiness, or activation policy.
7. The existing content release policy remains authoritative. The default
   `ReleaseOnActivityChange` unloads the previous Activity's scene after target
   Activity content has entered. `KeepOnActivityChange` retains a tracked scene
   across Activity changes, including a pre-commit rollback, until Route cleanup
   force-releases Activity-owned scenes. Route changes always release them.

## Unity event boundary

The inactive root prevents the ordinary Unity `Awake`/`OnEnable` lifecycle for
its children until activation. Unity still completes `LoadSceneAsync` and raises
global [`SceneManager.sceneLoaded`](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SceneManagement.SceneManager-sceneLoaded.html)
for a staged scene before Activity commit.
Application listeners on that event must not perform gameplay actions for a
staged Activity scene until its `ActivityContentActivationRoot` is active. This
ADR does not claim to suppress Unity's global scene-load event or arbitrary
application callbacks.

The Framework does not use
[`allowSceneActivation = false`](https://docs.unity3d.com/6000.6/Documentation/ScriptReference/AsyncOperation-allowSceneActivation.html)
as its staging mechanism. Unity holds a load at progress 0.9 while activation is disallowed,
keeps `isDone` false, and stalls later asynchronous scene operations in the
queue. That prevents preparing multiple Activity scenes and can block rollback
unloads while the gate is held. A single inactive authored root preserves
additive loading and unloading without holding that queue.

See the [Activity Scene Composition guide](../../Guides/Activity-Scene-Composition.md)
for authoring and lifecycle usage.

## Ownership and scope

Activity scene composition owns scenes declared by the target Activity profile.
This decision does not turn Activities into world areas and does not change
Route scene composition. A world area that streams in or out during one Route
needs a Route-owned acquire/release contract and ledger; the current
`RouteContentProfile` remains composition-time authoring, not a dynamic area
streaming API. That work is deferred until there is a concrete consumer and
failure contract. No global scene or memory manager is introduced.

## Consequences

- Existing profiles use `ActivateOnLoad` because the new serialized enum value
  zero preserves current behavior.
- Staged profiles must pass Activity Content Profile validation. Validation
  opens the authored scene as a preview and checks the single inactive root;
  Model Readiness reports it and the Framework player-build validator rejects
  staged profiles that fail the check.
- A malformed staged scene may already have run Unity load callbacks before the
  runtime can diagnose it. Authoring/model-readiness validation is therefore a
  required gate for content using this Experimental option.
- Post-commit activation failure cannot restore the previous Activity as
  authority. It is represented as committed but not ready, consistent with the
  existing transaction rule for post-commit failures.
- Route-owned world-area streaming remains a separate future contract.

## Alternatives considered

- **Require Fade for every Activity scene transition.** Rejected because fade
  is a game presentation preference and does not provide the desired seamless
  Activity transition.
- **Hold `allowSceneActivation` until commit.** Rejected for this increment
  because it blocks the Unity async-operation queue, preventing safe multi-scene
  preparation and potentially delaying unload rollback.
- **Add a global scene manager or make areas into Activities.** Rejected because
  current Activity ownership is already explicit and Route-owned areas need a
  different lifecycle contract.

## Acceptance and implementation boundary

Accepted 2026-12-01 for the bounded Experimental Activity scene activation
option. It does not promote the new API to Stable, change Route fade policy, add
dynamic Route area streaming, or alter readiness semantics. Implementation and
Unity execution evidence remain subject to the Framework closeout gate.
