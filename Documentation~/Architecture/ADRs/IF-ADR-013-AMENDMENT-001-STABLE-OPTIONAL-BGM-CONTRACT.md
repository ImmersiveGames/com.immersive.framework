# IF-ADR-013 Amendment 001 — Stable Optional Audio BGM Contract

Status: **Accepted**  
Accepted: **2026-12-07**  
Amends: [IF-ADR-013 — Optional Audio BGM Adapter](IF-ADR-013-Optional-Audio-BGM-Adapter.md)  
Depends on: IF-ADR-009 Amendment 001, IF-ADR-041 Amendment 002, IF-ADR-047

## Context

IF-ADR-013 already defines an implemented optional adapter that separates Framework Route/Activity intent from physical playback owned by `com.immersive.audio`. Its technical QA and three consumer records establish bounded feature evidence, while the 1.x API review found that its authoring components inherit Experimental Activity/Route lifecycle contracts. The Project Owner authorized stabilizing those preceding contracts and the resulting BGM boundary.

## Decision

The optional BGM contracts below are Stable from the next eligible 1.x MINOR after 1.2.3, when the `Immersive.Framework.Audio` assembly is available:

- `RouteBgmAuthoring`, `ActivityBgmAuthoring`, `FrameworkBgmDirector`
- `FrameworkBgmRoutePolicy`, `FrameworkBgmActivityPolicy`
- `FrameworkBgmOperationResult`, `FrameworkBgmOperation`, `FrameworkBgmOperationOutcome`

The Audio assembly remains optional; Framework Core does not require `com.immersive.audio`. The assembly version define now uses `0.2.4`, the lowest provider version exercised by the current-source composition suite and consumer import evidence. The Stable BGM integration contract requires that provider boundary. Route/Activity authoring keeps its current serialized cue, policy, owner and migration-version fields.

Route and Activity are independent BGM intent publishers. The Stable surface preserves the current policies, explicit `Set`/`Clear`/`Refresh` operations, stale-clear rejection, sticky confirmed presentation, and operation outcome vocabulary. Owner exit or No Request does not itself stop or restore a cue. `FrameworkBgmOperationResult.IsProviderConfirmed` only reports the provider-confirmed outcome represented by `Applied` or `Released`; it is not proof of physical audibility or a guarantee of transition completion time.

Consumers compose `FrameworkBgmDirector` with an explicitly configured `AudioRuntimeHost` under the required lifetime and rely on Framework Scene Lifecycle for binding. The Framework owns logical intent and its provider-confirmed result; the provider owns physical playback and transition execution.

## Exclusions

- Audio remains optional and outside Framework Core startup requirements.
- Physical playback, audibility, fades, crossfade shape, duration, timing, latency, platform output and provider internals are not Stable Framework guarantees.
- `FrameworkBgmDirectorSceneLifecycleParticipant`, the internal consumer attachment contract and Editor validation/Inspector details are not public Stable APIs.
- This amendment does not add automatic restore/stop on Route/Activity exit, a global Audio manager, a BGM Profile, or Route-to-Activity asset references.

## Compatibility and evidence

This is an additive Stable contract declaration for the next eligible 1.x MINOR; it does not publish a package or change package version. Existing serialized component data and Route policy migration behavior must remain readable. Current-source `FrameworkBgmDirectorCompositionTests` run against provider v0.2.4, the `planet-devourer` import evidence, and the historical QA-NEW-005 12/12 record plus Game Flow, Minimal Game and Player Provisioning contexts are recorded in the maturity plan and tracker with their individual limits. The current-source suite verifies composition/injection and retained presentation on scene release; it is not physical fade/crossfade timing certification.

Breaking changes after the Stable release must follow IF-ADR-047 and include an explicit migration decision.

