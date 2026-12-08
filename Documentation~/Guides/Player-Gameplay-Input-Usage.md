# Player Gameplay Input Usage

Status: **Experimental.** `PlayerGameplayInputReader` and its Actor-local gameplay read contract do not carry Stable compatibility guarantees.

## Reuse the Local Player's Input Actions asset

Use the Input Actions asset already assigned to the exact Local Player `PlayerInput`. It owns the action and keyboard/gamepad binding definitions for that Player. Do not create a new asset or Action Map for each gameplay feature. Add an action or binding to the shared asset only when the feature needs one that is not already defined.

The Framework Gate has a different responsibility. The logical Gate evaluates whether gameplay is blocked; the `UnityPlayerInputGateAdapter` projects that decision onto the explicitly configured Gameplay Action Map by changing its enabled posture. The adapter does not define actions or bindings. Keep the adapter on the admitted Local Player Host, targeting that Host's exact `PlayerInput` and its existing Gameplay Action Map. Do not enable or disable the map from game feature code.

## Read actions through the Actor reader

`PlayerGameplayInputReader` is an optional endpoint in the current Actor hierarchy. The Framework binds it to the current Activity gameplay occurrence. Add it only when game code needs generic gameplay action reads. Keep each serialized `InputActionReference` on the game component that consumes the input, and assign it from the existing Input Actions asset's Gameplay Action Map.

The reference supplies stable action identity. At runtime the reader resolves that identity against the exact current `PlayerInput.actions` instance and verifies that the action belongs to the bound Gameplay Action Map. It does not read the authored action object directly, search by action name, own `PlayerInput`, or change Action Map posture.

For example, a game component can hold the references and ask the reader for current values:

```csharp
using UnityEngine;
using UnityEngine.InputSystem;
using Immersive.Framework.PlayerParticipation;

public sealed class CharacterGameplayInput : MonoBehaviour
{
    [SerializeField] private PlayerGameplayInputReader inputReader;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;

    private void Update()
    {
        if (inputReader != null &&
            inputReader.TryReadValue(moveAction, out Vector2 move))
        {
            ApplyMove(move);
        }

        if (inputReader != null &&
            inputReader.TryWasPressedThisFrame(jumpAction, out bool pressed) &&
            pressed)
        {
            Jump();
        }
    }

    private void ApplyMove(Vector2 move) { }
    private void Jump() { }
}
```

Use `TryReadValue<TValue>`, `TryIsPressed`, `TryWasPressedThisFrame` or `TryWasReleasedThisFrame` as appropriate. A `false` return means the read was unavailable or invalid; handle it as no usable gameplay input for that call. The reader is bound and released with the current Activity gameplay occurrence, so do not cache or bypass its runtime action resolution.

Do not poll `Keyboard.current` or `Gamepad.current`, access `PlayerInput.actions` or `InputActionReference.action` in game feature code, add a second `PlayerInput` or Gate Adapter, or change the Framework-owned Action Map posture. For the separate Pause input path, see [Input and Pause](Pause-Usage.md).

## Maturity

This reader is Experimental. Its public C# visibility does not make it a Stable or certified contract. Keep consumers isolated behind their game-owned input components and verify the current package's API status before relying on it.
