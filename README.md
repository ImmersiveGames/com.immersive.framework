# Immersive Framework

`com.immersive.framework` is the official Unity package for building an
Immersive Games application around explicit application, Session, Route and
Activity lifecycles.

`1.1.0` remains the first official Stable compatibility baseline.
`1.2.3` is the latest published Stable package in the `1.2.x` line; Stable
releases in this line follow
SemVer for contracts explicitly classified Stable, and the package version
does not promote Experimental or Internal surfaces. Versions before 1.1.0,
including 1.0.2 and `1.1.0-preview.*`, are historical records and carry no
generic migration obligation to this baseline. See
[IF-ADR-047](Documentation~/Architecture/ADRs/IF-ADR-047-Initial-Stable-Baseline-and-Versioning-Policy.md)
and [IF-GOV-001](Documentation~/Architecture/Governance/IF-GOV-001-API-MATURITY-AND-VALIDATION-GOVERNANCE.md).
Release evidence and any remaining gates are recorded in the
[framework tracker](Documentation~/Architecture/Tracking/IF-TRACK-Framework.md).

The package provides runtime authorities, designer-facing authoring surfaces,
Editor workflows, diagnostics and validation. It consumes the technical
`com.immersive.foundation` and `com.immersive.logging` packages instead of
reimplementing their primitives.

## Requirements

- Published `1.2.2` and `1.2.3` require Unity
  `6000.6.10f1` or newer and declare Unity UI (`com.unity.ugui` `2.6.0`)
  for the loading surface.
- Framework `1.2.0` requires Unity `6000.5.0f1` or newer and declares
  Composition `0.1.0-preview.3`, Foundation
  `0.2.3`, Logging `0.2.4`, Cinemachine `3.1.7`, and Input System `1.19.0`.
  Composition remains a prerelease dependency; composition-dependent API
  contracts remain Experimental.

There is no support or validation matrix for earlier Unity versions.

## Installation

Configure OpenUPM once in `Packages/manifest.json`, using the `com.immersive`
scope, then declare the Framework package:

```json
{
  "scopedRegistries": [
    {
      "name": "OpenUPM",
      "url": "https://package.openupm.com",
      "scopes": ["com.immersive"]
    }
  ],
  "dependencies": {
    "com.immersive.framework": "1.2.3"
  }
}
```

This manifest selects Stable package version `1.2.3`, published through
[GitHub Releases](https://github.com/ImmersiveGames/com.immersive.framework/releases/tag/v1.2.3)
and [OpenUPM](https://openupm.com/packages/com.immersive.framework/). Package
Manager does not replace it automatically with another channel or a newer Git
branch.

Version `1.2.0` includes the experimental Actor Group and Actor composition
surfaces, Actor occurrence references / queries / physical recognition, and
Object Entry identity, recognition and optional composition. The C3 Edit Mode
and C4 Play Mode results recorded for Object Entry are limited to their stated
source and Route / Activity scenario; they do not certify the exact `1.2.3`
release. The Project Owner confirms the recognition path was run and
proven in PEGA using the local Framework package. Existing `1.1.0`
`CameraRigComposer` rigs were also exercised with Preview, Save Configuration
and Apply/Rebuild. The Editor recognition test suite was not run. See the
[changelog](CHANGELOG.md), [Public API](Documentation~/API/Public-API.md)
and [framework tracker](Documentation~/Architecture/Tracking/IF-TRACK-Framework.md)
for exact maturity and validation boundaries. Abrupt Host teardown does not
confirm asynchronous physical cleanup.

Earlier package releases remain in the [changelog](CHANGELOG.md) as history;
versions before `1.1.0` are not migration baselines for the Stable contract.

For Framework development from Git, Unity cannot resolve custom-package SemVer
dependencies to Git packages. Add Framework and each custom package it
depends on as direct Git dependencies in the project's existing
`Packages/manifest.json`. The following example lists the custom dependencies
declared by Framework `1.2.3`:

```json
{
  "dependencies": {
    "com.immersive.framework": "https://github.com/ImmersiveGames/com.immersive.framework",
    "com.immersive.composition": "https://github.com/ImmersiveGames/com.immersive.composition.git",
    "com.immersive.foundation": "https://github.com/ImmersiveGames/com.immersive.foundation.git",
    "com.immersive.logging": "https://github.com/ImmersiveGames/com.immersive.logging.git"
  }
}
```

These URLs select the repositories' default branches because no tag/ref is
specified. `Packages/packages-lock.json` still pins the resolved commit hashes;
Unity does not continuously follow branch updates. Refresh a package through
Package Manager to resolve a newer commit. Do not hand-edit the lockfile.

For a registry installation, declare Framework only and let it resolve
Composition transitively. The Framework package declares Composition's minimum
SemVer, so do not add a second Composition source in that setup:

```json
{
  "scopedRegistries": [
    {
      "name": "OpenUPM",
      "url": "https://package.openupm.com",
      "scopes": ["com.immersive"]
    }
  ],
  "dependencies": {
    "com.immersive.framework": "1.2.3"
  }
}
```

`Packages/packages-lock.json` records the exact resolved graph; update it
through Package Manager, not by hand. The Project Owner's QAFramework EditMode
result and FirstGame / PEGA Actor Profile migrations are recorded in the
[Framework tracker](Documentation~/Architecture/Tracking/IF-TRACK-Framework.md#if-adr-050-d08-closeout--consumer-actor-profile-migration--2026-10-18).
For the new Base-part and runtime contribution model, see the
[Actor Composition Usage guide](Documentation~/Guides/Actor-Composition-Usage.md).

## Getting started

Start with the [Framework Getting Started guide](Documentation~/Guides/Getting-Started.md)
for the consumer setup path, then use the [documentation index](Documentation~/README.md)
to find the canonical guide for each domain.

## Product surfaces

| Area | Primary authoring surface | Runtime responsibility |
|---|---|---|
| Application | `GameApplicationAsset`, Project Settings and Persistent Content Scene Template | bootstrap, persistent content, Session creation and scoped framework runtime |
| Game Flow | `RouteAsset`, `ActivityAsset`, request triggers and content profiles | Route/Activity transitions, content contribution, visibility and lifecycle |
| Readiness and Loading | readiness participants, loading policies and loading surface adapters | commit/readiness gates, progress, interruption and terminal failure evidence |
| Player | `PlayerSessionProfile`, Slot/Actor profiles, Local Player and Scene-Provided authoring | Join/Leave, Actor selection, physical preparation, relocation and scoped observation |
| Camera | Session Camera Assignments, Camera Definitions, Outputs and `CameraRigComposer` | Assignment/Occurrence lifetime, membership and Subject resolution, transactional replacement and Output/Fallback application |
| Input and Pause | `PlayerPauseInput`, `UnityPlayerInputGateAdapter`, pause triggers and presentation adapters; optional Experimental `PlayerGameplayInputReader` | logical Gate evaluation and physical Gameplay Action Map projection, Activity-scoped gameplay reads, pause ownership and resident/activity presentation |
| Transition | transition policies and explicit effect adapters | transition planning, gating, effects and continuity |
| Reset | reset subjects/participants, Object Reset, Cycle Reset and Activity Restart triggers | scoped reset registration and explicit execution |
| Object Entries | `ObjectEntryDeclaration`, `ObjectEntryIdReference` and `StableObjectReference` Inspector authoring | logical identity entry and picker suggestions stay separate from optional owner selection, current physical occurrence queries and caller-supplied Collider recognition |
| Progression Save | `ProgressionSaveProfile` and backend adapter contract | save orchestration with built-in JSON or a game/third-party backend |
| Audio | Route/Activity BGM authoring and `FrameworkBgmDirector` | optional integration with `com.immersive.audio` |
| Scene integration | Scene Lifecycle Events and explicit Unity adapters | scoped load/unload callbacks without a parallel lifecycle authority |
| Diagnostics | validation modes, focused diagnostics and runtime evidence | projects existing authority; never creates a hidden command path |

### Application and Game Flow

The application owns Session setup; Routes own navigation scopes and Activities
own contextual gameplay. See the [Game Flow guide](Documentation~/Guides/Game-Flow.md)
for their transitions and lifetime rules.

### Player and local multiplayer

Use the [Player Usage guide](Documentation~/Guides/Player-Usage.md) for
Scene-Provided and Manager-Provisioned paths, Actor ownership, and maturity limits.
See [Activity Readiness](Documentation~/Guides/Activity-Readiness.md) for readiness.

### Camera

For the current Session Assignment model and its migration/validation status, see
[Camera Usage](Documentation~/Guides/Camera-Usage.md) and the
[curated Public API Reference](Documentation~/API/Public-API.md#camera).

### Persistence, reset and optional integrations

Progression Save supports a built-in transactional JSON backend and an explicit
backend adapter contract for game-owned or third-party persistence. There is no
silent backend fallback.

Reset authoring covers direct Object Reset, grouped reset, Route/Activity cycle
reset and Activity restart over scoped reset registration/execution.

The Audio module is optional and integrates Route/Activity BGM intent with
`com.immersive.audio`. Logging guidance uses the separate
`com.immersive.logging` package.

## Persistent Content Scene Template

See [Persistent Content Scene Template](Documentation~/Guides/Persistent-Content-Scene-Template.md).

## API maturity

Package version and API maturity are separate. Maturity is declared per
surface with `FrameworkApiStatusAttribute`:

- `Stable`: supported consumer contract; breaking changes require an explicit
  architecture and migration decision;
- `Experimental`: usable for controlled development, without compatibility
  guarantees;
- `Internal`: framework implementation detail;
- `DevelopmentTooling`: Editor, QA or diagnostic tooling rather than game API;
- `Deferred` and `Removed`: outside the active consumer baseline.

Do not treat a stable package version as promotion of every Experimental type.
See [API Maturity and Validation Governance](Documentation~/Architecture/Governance/IF-GOV-001-API-MATURITY-AND-VALIDATION-GOVERNANCE.md).
Compatibility begins at the approved 1.1.0 baseline; earlier releases do not
create a migration obligation to it. The release decision and SemVer rules are
in [IF-ADR-047](Documentation~/Architecture/ADRs/IF-ADR-047-Initial-Stable-Baseline-and-Versioning-Policy.md).

## Validation status

The repository contains package-local Unity Test Framework assemblies and the
documentation records focused QAFramework and FIRSTGAME evidence. Certification
is scoped and dated: an older passing matrix is not evidence for later cuts.

Validation is boundary-specific. The current tracker records completed Player,
Game Flow, Pause/Input, Reset and focused Camera evidence separately from the
remaining gates. For example, IF-ADR-042 SharedGroup has focused QA and consumer
evidence, IF-ADR-043 physical Output participation has focused QA and consumer
evidence, while broader IF-ADR-038 recertification remains open. IF-ADR-044 has
runtime QA evidence and a Local Multiplayer manual consumer validation; package
import/compile and other gate combinations remain separate. See the tracker for
the dated evidence and exact scope.

Always validate package import/compile and the relevant Play Mode or smoke lanes
in the consuming Unity project before promoting a game build.

## Documentation

- [Documentation index](Documentation~/README.md) — canonical usage guide map, API reference and architecture navigation.
- [Getting Started](Documentation~/Guides/Getting-Started.md)
- [Curated Public API Reference](Documentation~/API/Public-API.md)
- [Current Framework tracker](Documentation~/Architecture/Tracking/IF-TRACK-Framework.md)
- [Changelog](CHANGELOG.md)

QAFramework owns synthetic technical validation. FIRSTGAME and consumer samples
own real-game integration and usability proof. Consumer assets and the legacy
Base/NewScripts architecture do not belong in this package.

## License

Licensed under the [MIT License](LICENSE.md).
