using System;
using System.Collections.Generic;
using Immersive.Framework.Actors;
using Immersive.Framework.PlayerSlots;
using Immersive.Framework.RuntimeContent;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Immersive.Framework.PlayerParticipation.Tests
{
    public sealed class PlayerGameplayInputReaderTests
    {
        private sealed class ReaderBinding
        {
            internal GameObject ActorObject;
            internal PlayerActorDeclaration Actor;
            internal PlayerGameplayInputReader Reader;
            internal PlayerInput PlayerInput;
            internal InputActionMap GameplayMap;
            internal PlayerGameplayInputBindingToken Token;
            internal PlayerGameplayInputBindingToken CurrentToken;
            internal bool Ready = true;
            internal PlayerGameplayInputAvailability Availability =
                PlayerGameplayInputAvailability.Allowed;
        }

        private readonly List<GameObject> _gameObjects = new();
        private readonly List<UnityEngine.Object> _assets = new();
        private readonly List<Gamepad> _gamepads = new();

        private InputActionAsset _authoredActions;
        private InputActionReference _moveReference;
        private InputActionReference _jumpReference;
        private InputActionReference _uiMoveReference;
        private Gamepad _gamepad;
        private ReaderBinding _binding;

        [SetUp]
        public void SetUp()
        {
            _gamepad = InputSystem.AddDevice<Gamepad>();
            _gamepads.Add(_gamepad);
            _authoredActions = CreateActions();
            _moveReference = CreateReference(
                _authoredActions.FindAction("Gameplay/Move", true));
            _jumpReference = CreateReference(
                _authoredActions.FindAction("Gameplay/Jump", true));
            _uiMoveReference = CreateReference(
                _authoredActions.FindAction("UI/Move", true));

            InputActionAsset runtimeActions = CloneActions(_authoredActions);
            PlayerInput playerInput = CreatePlayerInput(runtimeActions, _gamepad);
            _binding = CreateBinding(
                playerInput,
                PlayerSlotId.Player1,
                "session.reader.tests",
                1);
            Bind(_binding, CreateToken("session.reader.tests", PlayerSlotId.Player1, 1, 1));
        }

        [TearDown]
        public void TearDown()
        {
            for (int index = _gameObjects.Count - 1; index >= 0; index--)
            {
                if (_gameObjects[index] != null)
                    UnityEngine.Object.DestroyImmediate(_gameObjects[index]);
            }

            for (int index = _assets.Count - 1; index >= 0; index--)
            {
                if (_assets[index] != null)
                    UnityEngine.Object.DestroyImmediate(_assets[index]);
            }

            for (int index = _gamepads.Count - 1; index >= 0; index--)
            {
                if (_gamepads[index] != null && _gamepads[index].added)
                    InputSystem.RemoveDevice(_gamepads[index]);
            }

            InputSystem.Update();
        }

        [Test]
        public void ActionResolution_UsesTheExactCurrentPlayerInputAssetByGuid()
        {
            InputAction runtimeAction = _binding.PlayerInput.actions.FindAction(
                _moveReference.action.id.ToString(), false);

            Assert.That(runtimeAction, Is.Not.Null);
            Assert.That(runtimeAction, Is.Not.SameAs(_moveReference.action));
            Assert.That(PlayerGameplayInputReader.TryResolveRuntimeActionIdentity(
                _binding.PlayerInput.actions,
                _binding.GameplayMap,
                _moveReference,
                out InputAction resolved,
                out string issue), Is.True, issue);
            Assert.That(resolved, Is.SameAs(runtimeAction));
        }

        [Test]
        public void ActionResolution_RejectsSameNameWithDifferentGuid()
        {
            InputActionAsset otherAsset = CreateActions();
            InputAction otherMove = otherAsset.FindAction("Gameplay/Move", true);
            InputActionReference otherReference = CreateReference(otherMove);

            Assert.That(otherMove.name, Is.EqualTo(_moveReference.action.name));
            Assert.That(otherMove.id, Is.Not.EqualTo(_moveReference.action.id));
            Assert.That(PlayerGameplayInputReader.TryResolveRuntimeActionIdentity(
                _binding.PlayerInput.actions,
                _binding.GameplayMap,
                otherReference,
                out InputAction resolved,
                out string issue), Is.False);
            Assert.That(resolved, Is.Null);
            Assert.That(issue, Does.Contain("name fallback is not used"));
        }

        [Test]
        public void ActionResolution_RejectsAnActionOutsideTheCurrentGameplayMap()
        {
            Assert.That(PlayerGameplayInputReader.TryResolveRuntimeActionIdentity(
                _binding.PlayerInput.actions,
                _binding.GameplayMap,
                _uiMoveReference,
                out InputAction resolved,
                out string issue), Is.False);
            Assert.That(resolved, Is.Null);
            Assert.That(issue, Does.Contain("not part of the current gameplay Action Map"));
        }

        [Test]
        public void FourReadMethods_ReadValuesAndButtonEdgesFromCurrentRuntimeActions()
        {
            InputAction runtimeMove = _binding.PlayerInput.actions.FindAction(
                _moveReference.action.id.ToString(), false);
            Assert.That(runtimeMove.controls.Count,
                Is.GreaterThan(0), "The current runtime action should bind to the synthetic gamepad.");
            Assert.That(runtimeMove.enabled, Is.True);

            Assert.That(_binding.Reader.TryReadValue(
                _moveReference,
                out Vector2 move), Is.True, _binding.Reader.Diagnostic);
            Assert.That(move, Is.EqualTo(default(Vector2)));
            Assert.That(_binding.Reader.TryIsPressed(
                _jumpReference,
                out bool isPressed), Is.True, _binding.Reader.Diagnostic);
            Assert.That(isPressed, Is.False);
            Assert.That(_binding.Reader.TryWasPressedThisFrame(
                _jumpReference,
                out bool wasPressed), Is.True, _binding.Reader.Diagnostic);
            Assert.That(wasPressed, Is.False);

            Assert.That(_binding.Reader.TryWasReleasedThisFrame(
                _jumpReference,
                out bool wasReleased), Is.True, _binding.Reader.Diagnostic);
            Assert.That(wasReleased, Is.False);
        }

        [Test]
        public void ReadMethods_FailClosedForTypeMismatchAndDisabledAction()
        {
            Assert.That(_binding.Reader.TryReadValue(
                _moveReference,
                out int wrongType), Is.False);
            Assert.That(wrongType, Is.EqualTo(default(int)));
            Assert.That(_binding.Reader.Diagnostic,
                Does.Contain("could not be read as 'Int32'"));

            InputAction runtimeJump = _binding.PlayerInput.actions.FindAction(
                _jumpReference.action.id.ToString(), false);
            runtimeJump.Disable();

            Assert.That(_binding.Reader.TryIsPressed(
                _jumpReference,
                out bool isPressed), Is.False);
            Assert.That(isPressed, Is.False);
            Assert.That(_binding.Reader.Diagnostic,
                Does.Contain("is not enabled"));
        }

        [Test]
        public void Reads_FailClosedWhenUnboundNotReadyBlockedOrReaderDisabled()
        {
            var unboundObject = Track(new GameObject("Unbound Gameplay Reader"));
            PlayerGameplayInputReader unbound =
                unboundObject.AddComponent<PlayerGameplayInputReader>();
            Assert.That(unbound.TryIsPressed(_jumpReference, out bool unboundPressed), Is.False);
            Assert.That(unboundPressed, Is.False);

            _binding.Ready = false;
            Assert.That(_binding.Reader.TryIsPressed(
                _jumpReference,
                out bool notReadyPressed), Is.False);
            Assert.That(notReadyPressed, Is.False);

            _binding.Ready = true;
            _binding.Availability = PlayerGameplayInputAvailability.BlockedByGate;
            Assert.That(_binding.Reader.TryIsPressed(
                _jumpReference,
                out bool blockedPressed), Is.False);
            Assert.That(blockedPressed, Is.False);

            _binding.Availability = PlayerGameplayInputAvailability.Allowed;
            _binding.Reader.enabled = false;
            Assert.That(_binding.Reader.TryIsPressed(
                _jumpReference,
                out bool disabledPressed), Is.False);
            Assert.That(disabledPressed, Is.False);
        }

        [Test]
        public void ChangedCurrentBindingToken_MakesTheOldReaderFailClosed()
        {
            _binding.CurrentToken = CreateToken(
                "session.reader.tests",
                PlayerSlotId.Player1,
                assignmentSequence: 2,
                bindingRevision: 2,
                activityId: "activity.reader.replaced");

            Assert.That(_binding.Reader.HasCurrentGameplayBinding, Is.False);
            Assert.That(_binding.Reader.RuntimeGameplayAvailable, Is.False);
            Assert.That(_binding.Reader.RuntimeGameplayAvailability,
                Is.EqualTo(PlayerGameplayInputAvailability.Unknown));
            Assert.That(_binding.Reader.TryIsPressed(
                _jumpReference,
                out bool isPressed), Is.False);
            Assert.That(isPressed, Is.False);
        }

        [Test]
        public void ActivityUnbindAndRebind_ClearsTheOldActionCache()
        {
            Assert.That(_binding.Reader.TryReadValue(
                _moveReference,
                out Vector2 _), Is.True, _binding.Reader.Diagnostic);
            Assert.That(GetCachedAction(_binding.Reader, _moveReference.action.id),
                Is.SameAs(_binding.PlayerInput.actions.FindAction(
                    _moveReference.action.id.ToString(), false)));

            _binding.Reader.ReleaseRuntimeBinding("Activity ended.");
            Assert.That(_binding.Reader.TryIsPressed(
                _jumpReference,
                out bool releasedPressed), Is.False);
            Assert.That(releasedPressed, Is.False);

            InputActionAsset nextActions = CloneActions(_authoredActions);
            PlayerInput nextPlayerInput = CreatePlayerInput(nextActions, _gamepad);
            _binding.PlayerInput = nextPlayerInput;
            _binding.GameplayMap = nextActions.FindActionMap("Gameplay", true);
            _binding.Actor.BindPlayerInputEvidence(nextPlayerInput);

            PlayerGameplayInputBindingToken nextToken = CreateToken(
                "session.reader.tests",
                PlayerSlotId.Player1,
                assignmentSequence: 2,
                bindingRevision: 2,
                activityId: "activity.reader.next");
            Bind(_binding, nextToken);

            Assert.That(_binding.Reader.BindingRevision, Is.EqualTo(3));
            Assert.That(_binding.Reader.CurrentBindingToken, Is.EqualTo(nextToken));
            Assert.That(GetCachedAction(_binding.Reader, _moveReference.action.id), Is.Null);
            Assert.That(_binding.Reader.TryReadValue(
                _moveReference,
                out Vector2 _), Is.True, _binding.Reader.Diagnostic);
            Assert.That(GetCachedAction(_binding.Reader, _moveReference.action.id),
                Is.SameAs(nextPlayerInput.actions.FindAction(
                    _moveReference.action.id.ToString(), false)));
        }

        [Test]
        public void TwoReaders_ReadOnlyTheirExactPlayerInputActionInstance()
        {
            Gamepad secondGamepad = InputSystem.AddDevice<Gamepad>();
            _gamepads.Add(secondGamepad);
            InputActionAsset secondActions = CloneActions(_authoredActions);
            PlayerInput secondPlayerInput = CreatePlayerInput(
                secondActions,
                secondGamepad);

            var secondBinding = CreateBinding(
                secondPlayerInput,
                PlayerSlotId.Player2,
                "session.reader.tests",
                2);
            Bind(secondBinding, CreateToken(
                "session.reader.tests",
                PlayerSlotId.Player2,
                assignmentSequence: 2,
                bindingRevision: 1));

            Assert.That(_binding.Reader.TryReadValue(
                _moveReference,
                out Vector2 _), Is.True, _binding.Reader.Diagnostic);
            Assert.That(secondBinding.Reader.TryReadValue(
                _moveReference,
                out Vector2 _), Is.True, secondBinding.Reader.Diagnostic);
            InputAction firstRuntimeMove = GetCachedAction(
                _binding.Reader,
                _moveReference.action.id);
            InputAction secondRuntimeMove = GetCachedAction(
                secondBinding.Reader,
                _moveReference.action.id);

            Assert.That(firstRuntimeMove,
                Is.SameAs(_binding.PlayerInput.actions.FindAction(
                    _moveReference.action.id.ToString(), false)));
            Assert.That(secondRuntimeMove,
                Is.SameAs(secondPlayerInput.actions.FindAction(
                    _moveReference.action.id.ToString(), false)));
            Assert.That(firstRuntimeMove.controls[0].device, Is.SameAs(_gamepad));
            Assert.That(secondRuntimeMove.controls[0].device, Is.SameAs(secondGamepad));

            Assert.That(_binding.Reader.TryIsPressed(
                _jumpReference,
                out bool firstPressed), Is.True, _binding.Reader.Diagnostic);
            Assert.That(secondBinding.Reader.TryIsPressed(
                _jumpReference,
                out bool secondPressed), Is.True, secondBinding.Reader.Diagnostic);
            Assert.That(firstPressed, Is.False);
            Assert.That(secondPressed, Is.False);
        }

        private InputActionAsset CreateActions()
        {
            InputActionAsset asset =
                ScriptableObject.CreateInstance<InputActionAsset>();
            _assets.Add(asset);

            var gameplay = new InputActionMap("Gameplay");
            gameplay.AddAction(
                "Move",
                InputActionType.Value,
                "<Gamepad>/leftStick");
            gameplay.AddAction(
                "Jump",
                InputActionType.Button,
                "<Gamepad>/buttonSouth");
            asset.AddActionMap(gameplay);

            var ui = new InputActionMap("UI");
            ui.AddAction(
                "Move",
                InputActionType.Value,
                "<Gamepad>/rightStick");
            asset.AddActionMap(ui);
            return asset;
        }

        private InputActionAsset CloneActions(InputActionAsset source)
        {
            InputActionAsset clone = InputActionAsset.FromJson(source.ToJson());
            _assets.Add(clone);
            return clone;
        }

        private InputActionReference CreateReference(InputAction action)
        {
            InputActionReference reference = InputActionReference.Create(action);
            _assets.Add(reference);
            return reference;
        }

        private PlayerInput CreatePlayerInput(
            InputActionAsset actions,
            Gamepad gamepad)
        {
            GameObject playerObject = Track(new GameObject("Reader PlayerInput"));
            playerObject.SetActive(false);
            PlayerInput playerInput = playerObject.AddComponent<PlayerInput>();
            playerInput.actions = actions;
            playerInput.defaultActionMap = "Gameplay";
            playerObject.SetActive(true);
            SetField(playerInput, "m_InputActive", true);
            actions.devices = new InputDevice[] { gamepad };

            InputActionMap gameplay = actions.FindActionMap("Gameplay", true);
            if (!gameplay.enabled)
                gameplay.Enable();

            return playerInput;
        }

        private ReaderBinding CreateBinding(
            PlayerInput playerInput,
            PlayerSlotId playerSlotId,
            string sessionContextId,
            int actorSequence)
        {
            GameObject actorObject = Track(new GameObject("Reader Logical Actor"));
            PlayerActorDeclaration actor =
                actorObject.AddComponent<PlayerActorDeclaration>();
            actor.BindPlayerInputEvidence(playerInput);
            PlayerGameplayInputReader reader =
                actorObject.AddComponent<PlayerGameplayInputReader>();

            return new ReaderBinding
            {
                ActorObject = actorObject,
                Actor = actor,
                Reader = reader,
                PlayerInput = playerInput,
                GameplayMap = playerInput.actions.FindActionMap("Gameplay", true),
                Token = CreateToken(
                    sessionContextId,
                    playerSlotId,
                    actorSequence,
                    bindingRevision: 1),
                CurrentToken = CreateToken(
                    sessionContextId,
                    playerSlotId,
                    actorSequence,
                    bindingRevision: 1)
            };
        }

        private static void Bind(
            ReaderBinding binding,
            PlayerGameplayInputBindingToken token)
        {
            binding.Token = token;
            binding.CurrentToken = token;
            Assert.That(binding.Reader.TryBindRuntime(
                null,
                binding.Actor,
                binding.PlayerInput,
                binding.GameplayMap,
                resolvedReaderCount: 1,
                token,
                _ => binding.Ready,
                _ => binding.Availability,
                _ => binding.CurrentToken,
                out string issue), Is.True, issue);
        }

        private static PlayerGameplayInputBindingToken CreateToken(
            string sessionContextId,
            PlayerSlotId playerSlotId,
            int assignmentSequence,
            int bindingRevision,
            string activityId = "activity.reader.current")
        {
            RuntimeContentOwner owner = RuntimeContentOwner.Activity(
                activityId,
                "Reader Test Activity",
                RuntimeDefinitionToken.MintAnonymous());
            PlayerHostBindingIdentity hostIdentity =
                new PlayerHostBindingIdentity(
                    sessionContextId,
                    assignmentSequence);
            var assignment = new PlayerSlotAssignmentToken(
                sessionContextId,
                playerSlotId,
                assignmentSequence,
                assignmentRevision: 1,
                hostIdentity);
            var preparation = new PlayerActorPreparationToken(
                sessionContextId,
                playerSlotId,
                new ActorProfileId("actor-profile.reader-tests"),
                selectionRevision: 1,
                new ActorId($"actor.reader.{assignmentSequence}"),
                RuntimeContentIdentity.From(owner, "reader-test-content"),
                materializationRevision: 1,
                correlationRevision: assignmentSequence);

            return new PlayerGameplayInputBindingToken(
                sessionContextId,
                owner,
                playerSlotId,
                assignment,
                hostIdentity,
                preparation,
                bindingRevision);
        }

        private GameObject Track(GameObject gameObject)
        {
            _gameObjects.Add(gameObject);
            return gameObject;
        }

        private static void SetField(object target, string name, object value)
        {
            var field = target.GetType().GetField(
                name,
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, $"Expected field '{name}'.");
            field.SetValue(target, value);
        }

        private static InputAction GetCachedAction(
            PlayerGameplayInputReader reader,
            Guid actionId)
        {
            var field = typeof(PlayerGameplayInputReader).GetField(
                "_resolvedActions",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            var cache = (Dictionary<Guid, InputAction>)field.GetValue(reader);
            return cache.TryGetValue(actionId, out InputAction action)
                ? action
                : null;
        }
    }
}
