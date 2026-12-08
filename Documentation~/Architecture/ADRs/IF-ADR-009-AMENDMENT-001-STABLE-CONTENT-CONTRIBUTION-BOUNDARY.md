# IF-ADR-009 Amendment 001 — Stable Activity Content Contribution Boundary

Status: **Accepted**  
Accepted: **2026-12-07**  
Amends: [IF-ADR-009 — Activity Local Visibility Rules](IF-ADR-009-Activity-Local-Visibility-Rules.md)  
Related: IF-ADR-041 Amendment 002, IF-ADR-013 Amendment 001, IF-ADR-047

## Context

The accepted IF-ADR-009 decision already separates Activity-owned content from presentation visibility. The 1.x maturity review found that the optional Audio BGM authoring component inherits `ActivityContentBehaviour` and participates through `ActivityContentContribution`. Stabilizing that consumer requires a dependency-closed, scene-authored Activity content contract and stable local identity/requiredness values.

The Project Owner explicitly authorized promoting the preceding contracts to Stable so the optional BGM contract can be promoted. This amendment accepts that exact boundary; it does not promote Activity visibility, readiness, general content execution, or UnityEvent adapters.

## Decision

The following public contracts are Stable from the next eligible 1.x MINOR after 1.2.3:

- `ActivityContentContribution`
- `ActivityContentBehaviour`
- `IActivityContentLifecycleReceiver`
- `ActivityContentLifecycleContext`
- `ActivityContentLifecyclePhase`
- `LocalContentId`
- `LocalContentScopeKind`
- `FrameworkContentRequiredness`

`ActivityContentContribution` retains its serialized `activity`, `localContentId` and `requiredness` fields and their current meaning. Local IDs are explicit; object names and hierarchy paths are never identity fallbacks. `LocalContentId` normalizes through `FrameworkIdentityValue`, has the Local identity domain, compares normalized text ordinally, and has an invalid default value. `LocalContentScopeKind` retains `Unknown = 0` and `SceneAuthored = 10`. `FrameworkContentRequiredness` retains `Optional = 0` and `Required = 10`.

ActivityFlow discovers contributions only from Framework-supplied loaded scene roots. A valid Required contribution may reject Activity entry before commit; an invalid Optional contribution is non-blocking. Enter receivers run parent-first and Exit receivers child-first, including inactive/disabled descendants. Each receiver exception is logged and isolated so dispatch continues. `ActivityContentBehaviour` records its context and active state before invoking its protected callback. The context is immutable and carries the owning Activity, previous/next Activity, contribution root, phase, source and reason.

`FrameworkContentRequiredness` is a stable value vocabulary only. Each owning contract defines its interpretation. This amendment does not grant its Required/Optional behavior to unrelated Experimental content APIs.

## Exclusions

- `ActivityContentLifecycleEvents` remains Experimental. Its Inspector UnityEvent bridge and serialized callback configuration are not part of this contract.
- `LocalContentIdentity` remains Experimental because its broader scope/owner composition depends on Experimental `FrameworkContentScope`; it is not returned by the Stable Activity contracts.
- Activity visibility, readiness, Activity content execution participants and visibility ordering outside the accepted IF-ADR-009 split are unchanged.
- No ActivityFlow authority, transition veto, scene discovery, or content release authority is added.

## Compatibility and evidence

This is an additive Stable contract declaration for the next eligible 1.x MINOR; it does not publish a package or change package version. Preserve the existing serialized field names, values and component identity. The accepted 2026-08-30 post-split certification remains scoped to its recorded package revision (21/21 total, including 3 Contribution Authority and 16 lifecycle cases). Current-source identity, callback and metadata tests are recorded in the 1.x maturity plan and tracker; the evidence is not generalized to Activity visibility or other content systems.

Breaking changes after the Stable release must follow IF-ADR-047 and include an explicit migration decision.

