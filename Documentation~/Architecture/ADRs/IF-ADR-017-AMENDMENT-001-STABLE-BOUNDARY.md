# IF-ADR-017 Amendment 001 — Accepted Stable Authoring Boundary

Status: **Accepted — Project Owner approved 2026-12-06**
Date: 2026-12-06
Related decision: [IF-ADR-017 — Application Frame Rate Project Authority](IF-ADR-017-Application-Frame-Rate-Project-Authority.md)
Related plan: [IF-PLAN-1X-API-MATURITY-AND-2.0-READINESS.v1](../Plans/IF-PLAN-1X-API-MATURITY-AND-2.0-READINESS.v1.md)

This accepted amendment changes the maturity of ApplicationFrameRatePolicy and ApplicationFrameRateMode to Stable. ApplicationFrameRateApplicationResult and ApplicationFrameRateApplicationStatus remain Experimental. The package version remains 1.2.3; the new Stable contract is scheduled for the next eligible MINOR release.

## Decision

The following Project Settings authoring contract is Stable in the current source:

- **ApplicationFrameRatePolicy**
- **ApplicationFrameRateMode**

Keep **ApplicationFrameRateApplicationResult** and **ApplicationFrameRateApplicationStatus** Experimental. Although declared public, current consumers have no public route to obtain a result: **FrameworkRuntimeHost** and **ApplicationFrameRatePolicyApplier** are Internal, **LastFrameRateApplicationResult** is internal, and the result constructor is internal. If typed runtime diagnostics are needed by consumers, define and review a separate public access path before stabilizing those diagnostic declarations.

Keep **ApplicationFrameRatePolicyApplier** Internal.

## Stable consumer contract

### Authoring and serialization

**ImmersiveFrameworkSettingsAsset.FrameRatePolicy** is the single Project Settings authority. **GameApplicationAsset** does not own, override, or provide fallback Frame Rate configuration.

The serialized policy fields and new-policy defaults are:

| Serialized field | Default | Meaning |
|---|---:|---|
| mode | UseUnityDefaults (0) | Selects the project-level pacing behavior. |
| targetFrameRate | 60 | Used by TargetFrameRate. |
| vSyncCount | 1 | Used by VerticalSync; valid range is 1–4. |

The field names, defaults and authored meanings above are Stable serialization guarantees from the first package MINOR release that includes this amendment.

The policy exposes **Mode**, **TargetFrameRate**, **VSyncCount** and **TryValidate(out string issue)**. TryValidate does not mutate Unity state. It rejects undefined enum values, rejects TargetFrameRate when its target is not positive, and rejects VerticalSync when its count is outside 1–4. Fields unused by the selected mode are retained as authored data and do not affect that mode's application.

### Runtime behavior

The project policy is validated during boot configuration and passed explicitly through bootstrap to the application runtime host. The host applies it at the beginning of startup before Game Flow scene work.

| Mode | Required active value | Unity values after successful application |
|---|---|---|
| UseUnityDefaults | None | Preserve the current Application.targetFrameRate and QualitySettings.vSyncCount. |
| TargetFrameRate | targetFrameRate > 0 | Set Application.targetFrameRate to the authored target and QualitySettings.vSyncCount to 0. |
| VerticalSync | vSyncCount in 1–4 | Set Application.targetFrameRate to -1 and QualitySettings.vSyncCount to the authored count. |

An invalid required policy blocks framework boot. Validation completes before either Unity pacing value is mutated; invalid input never partially applies. The Framework does not silently normalize an invalid value or select another mode.

When VerticalSync is selected on Android, iOS (IPhonePlayer) or tvOS, the current implementation applies the Unity values and emits an explicit platform-limited warning because those platforms control pacing through Application.targetFrameRate. This is a limitation diagnostic, not a guarantee about physical refresh cadence. No mobile Player execution is included in the current evidence below.

Session overrides, Preferences persistence, per-Route or per-Activity policies, adaptive frame pacing, thermal management, XR refresh-rate authority, quality presets, counters and benchmarking remain outside this boundary.

## Diagnostic declarations intentionally excluded

ApplicationFrameRateApplicationStatus and ApplicationFrameRateApplicationResult currently describe internal host diagnostics. Their current result fields include requested, previous and applied values plus status projections. In the implementation, RequestedTargetFrameRate and RequestedVSyncCount reflect the raw serialized policy fields even when a field is inactive for the selected mode; AppliedTargetFrameRate and AppliedVSyncCount reflect effective Unity values.

it is not included in the Stable authoring contract

## Current-source evidence — 2026-12-06

Validation used Unity 6000.6.10f1 in CLI batch mode and the existing validation project whose package manifest resolves com.immersive.framework directly to this checkout.

- Immersive.Framework.Performance.Editor.Tests: **15/15 PASS**. Coverage includes policy defaults and validation, both runtime application modes, defaults preservation, invalid/unknown rejection without partial mutation, no-change behavior, host-creation rejection, and platform-limited result projections.
- FrameworkRuntimeHostControlledStopTests: **9/9 PASS** as a current host lifecycle regression. The existing fixture starts and stops the host with the default UseUnityDefaults policy; this class does not independently assert a target-FPS boot application.
- FrameworkApiStatusMetadataTests: **12/12 PASS** after the promotion. The new regression verifies Stable metadata/Public-API rows for Policy + Mode and Experimental metadata/Public-API rows for Result + Status.
- The focused suite exercises the current Editor platform and constructs synthetic Android result projections. It does not run an Android, iOS, or tvOS Player.
- Source review confirms the complete authority path: ImmersiveFrameworkSettingsAsset.FrameRatePolicy → FrameworkBootValidator → explicit bootstrap argument → host application at startup. Source review also confirms GameApplicationAsset has no Frame Rate authority.
- The focused suite verifies invalid policy rejection during host creation. The current suite does not contain an end-to-end test that boots the full Project Settings/Framework/Game Flow path with a non-default target FPS.
- IF-ADR-017's ADR017-A5 record of 13/13 per mode on 2026-08-11 predates the source import dated 2026-09-23. It remains historical certification, not current-source proof.

Artifacts:

- [Focused policy XML](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-policy-current.xml)
- [Host lifecycle regression XML](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-host-current.xml)
- [Accepted maturity metadata XML](../../../../_codex_validation/player-gameplay-input-read-allocations/cli-player-participation-suite/FrameRate-accepted-maturity-current.xml)

## Accepted contract and release follow-up

- The Project Owner accepted the exact two-type authoring boundary and serialized field guarantees on 2026-12-06.
- No typed public diagnostics API is included. Result/status remain Experimental until a separate public access path and contract are accepted.
- Evidence limitation accepted with this boundary: no end-to-end non-default target-FPS boot test or Android/iOS/tvOS Player run is claimed. The tested policy application matrix and source-reconciled boot path are recorded above.
- The two authoring declarations, Public-API, guide, tracker and Unreleased changelog entry are aligned in this source revision. The addition belongs in the next eligible MINOR after 1.2.3.
- The Stable baseline remains 1.1.0; this amendment introduces no 2.0 migration or break.
