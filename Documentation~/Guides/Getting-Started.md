# Getting Started

This guide creates the smallest navigable Framework application. It does not require a Player; Route and Activity navigation can be authoritative before Player admission.

## Requirements and installation

Use the Unity and dependency versions listed in the [package README](../../README.md). Install `com.immersive.framework` through the documented package source, then let Unity import the package before authoring assets.

## Create the application

1. Open **Project Settings > Immersive Framework**. Create or assign the **Active Game Application** and confirm that **Performance > Frame Rate** has a valid policy. Assign a **Logging Config** if you want to customize logging. The Framework has default logging settings.
2. Create or reuse a `RouteAsset`, assign it as the application's **Startup Route**, and assign a primary scene that can load in the active Build Profile. Add a **Startup Activity** only if the Route should open one automatically.
3. Create a Persistent Content Scene from `File > New Scene > Immersive Persistent Content`. Save it as a game-owned `.unity` scene and assign it to **Game Application > Persistent Content > Content Scene**. Add or enable that scene in the active Build Profile Scene List using the Game Application Inspector.
4. In **Game Application > Camera Session**, assign a valid Camera Output prefab even if Player Session is disabled. Configure its Unity Camera, Cinemachine Brain, and persistent fallback rig. Run **Apply/Rebuild** on the fallback's Camera Rig Composer and save the prefab with the generated `CinemachineCamera` reference. See [Camera](Camera-Usage.md).
5. Run the Game Application Inspector validation. In Framework `1.2.3`, also check **Boot Status** in Project Settings; it reports an unmaterialized fallback before startup. This extra check is not present in `1.2.2`.
6. Open the primary scene and enter Play Mode. Confirm that the Framework started and committed the Startup Route without blocking issues.

The Persistent Content template is a starting composition. It does not create, save, assign or add a consumer scene to the Build Profile automatically.

## Add navigation

Use the application’s Startup Route for the initial Route request. To navigate later, add a `RouteRequestTrigger` or `ActivityRequestTrigger` to an active scene and connect its public request method to a UnityEvent or UI Button. A Route transition uses the destination Route’s authored Startup Activity. An Activity request changes or clears the current Activity within the current Route.

A Route does not require an admitted Player. If an Activity requires Player readiness and that evidence is unavailable, navigation can still commit while the Activity reports `NotReady` and its gameplay gates remain closed.

See [Game Flow](Game-Flow.md) for the ownership model and runtime behavior.

## Add gameplay features

After the navigation path works, add only the domains the game needs:

- [Player Participation](Player-Usage.md) for a scene-authored Local Player or the experimental manager-provisioned workflow;
- [Camera](Camera-Usage.md) for gameplay camera assignments and additional Outputs;
- [Input and Pause](Pause-Usage.md) for a Player Pause action or authored Pause UI.

Validate Player participation, gameplay camera assignments and Pause separately from the minimum application boot.

## Samples

This package has no consumer `Samples~` directory. FIRSTGAME and QAFramework provide separate consumer and technical evidence; neither is an installed sample contract. Use package implementation and linked architecture decisions for supported contracts.

## Related

- [Framework Usage](Framework-Usage.md) — cross-cutting authoring principles.
- [Persistent Content Scene Template](Persistent-Content-Scene-Template.md)
- [Public API Reference](../API/Public-API.md)
