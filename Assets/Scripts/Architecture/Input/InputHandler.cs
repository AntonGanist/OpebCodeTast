using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace GrappleGame.Architecture.Input
{
	/// <summary>
	/// Подписывается на события Input System и транслирует их подписчикам.
	/// Создаётся в ProjectContext один раз на всю игру.
	/// </summary>
	public sealed class InputHandler : IInputHandler, IInitializable, IDisposable
	{
		readonly InputActionAsset _asset;

		InputActionMap _map;
		InputAction _move;
		InputAction _look;
		InputAction _jump;
		InputAction _hookLeft;
		InputAction _hookRight;
		InputAction _boost;
		InputAction _lower;
		InputAction _pause;

		bool _initialized;
		bool _enabled;

		public event Action<Vector2> MoveChanged;
		public event Action<Vector2> LookChanged;
		public event Action JumpPerformed;
		public event Action<bool> HookLeftHeld;
		public event Action<bool> HookRightHeld;
		public event Action<bool> BoostHeld;
		public event Action<bool> LowerHeld;
		public event Action PausePerformed;

		public bool IsReady => _initialized && _enabled;

		public InputHandler(InputActionAsset asset)
		{
			_asset = asset;
		}

		public void Initialize()
		{
			if (_asset == null)
			{
				Debug.LogError("InputHandler: GameInput.inputactions не назначен в ProjectInstaller.");
				return;
			}

			_map = _asset.FindActionMap("Player", false);
			if (_map == null)
			{
				Debug.LogError("InputHandler: в GameInput.inputactions нет карты 'Player'.");
				return;
			}

			_move = _map.FindAction("Move", false);
			_look = _map.FindAction("Look", false);
			_jump = _map.FindAction("Jump", false);
			_hookLeft = _map.FindAction("HookLeft", false);
			_hookRight = _map.FindAction("HookRight", false);
			_boost = _map.FindAction("Boost", false);
			_lower = _map.FindAction("Lower", false);
			_pause = _map.FindAction("Pause", false);

			Subscribe();
			_initialized = true;
			Enable();
		}

		public void Enable()
		{
			if (_map == null || _enabled)
			{
				return;
			}

			_enabled = true;
			_map.Enable();
		}

		public void Disable()
		{
			if (!_enabled)
			{
				return;
			}

			_enabled = false;
			_map?.Disable();

			// Сбрасываем зажатые состояния, чтобы после выключения ввода
			// не остались «залипшие» крюки или движение.
			MoveChanged?.Invoke(Vector2.zero);
			HookLeftHeld?.Invoke(false);
			HookRightHeld?.Invoke(false);
			BoostHeld?.Invoke(false);
			LowerHeld?.Invoke(false);
		}

		public void SwitchToGameplayMap()
		{
			Enable();
		}

		public void SwitchToUIMap()
		{
			Disable();
		}

		public void Dispose()
		{
			Disable();
			Unsubscribe();
		}

		void Subscribe()
		{
			if (_move != null)
			{
				_move.performed += OnMovePerformed;
				_move.canceled += OnMoveCanceled;
			}

			if (_look != null)
			{
				_look.performed += OnLookPerformed;
				_look.canceled += OnLookCanceled;
			}

			if (_jump != null)
			{
				_jump.performed += OnJumpPerformed;
			}

			if (_hookLeft != null)
			{
				_hookLeft.started += OnHookLeftStarted;
				_hookLeft.canceled += OnHookLeftCanceled;
			}

			if (_hookRight != null)
			{
				_hookRight.started += OnHookRightStarted;
				_hookRight.canceled += OnHookRightCanceled;
			}

			if (_boost != null)
			{
				_boost.started += OnBoostStarted;
				_boost.canceled += OnBoostCanceled;
			}

			if (_lower != null)
			{
				_lower.started += OnLowerStarted;
				_lower.canceled += OnLowerCanceled;
			}

			if (_pause != null)
			{
				_pause.performed += OnPausePerformed;
			}
		}

		void Unsubscribe()
		{
			if (_move != null)
			{
				_move.performed -= OnMovePerformed;
				_move.canceled -= OnMoveCanceled;
			}

			if (_look != null)
			{
				_look.performed -= OnLookPerformed;
				_look.canceled -= OnLookCanceled;
			}

			if (_jump != null)
			{
				_jump.performed -= OnJumpPerformed;
			}

			if (_hookLeft != null)
			{
				_hookLeft.started -= OnHookLeftStarted;
				_hookLeft.canceled -= OnHookLeftCanceled;
			}

			if (_hookRight != null)
			{
				_hookRight.started -= OnHookRightStarted;
				_hookRight.canceled -= OnHookRightCanceled;
			}

			if (_boost != null)
			{
				_boost.started -= OnBoostStarted;
				_boost.canceled -= OnBoostCanceled;
			}

			if (_lower != null)
			{
				_lower.started -= OnLowerStarted;
				_lower.canceled -= OnLowerCanceled;
			}

			if (_pause != null)
			{
				_pause.performed -= OnPausePerformed;
			}
		}

		void OnMovePerformed(InputAction.CallbackContext context) => MoveChanged?.Invoke(context.ReadValue<Vector2>());

		void OnMoveCanceled(InputAction.CallbackContext context) => MoveChanged?.Invoke(Vector2.zero);

		void OnLookPerformed(InputAction.CallbackContext context) => LookChanged?.Invoke(context.ReadValue<Vector2>());

		void OnLookCanceled(InputAction.CallbackContext context) => LookChanged?.Invoke(Vector2.zero);

		void OnJumpPerformed(InputAction.CallbackContext context) => JumpPerformed?.Invoke();

		void OnHookLeftStarted(InputAction.CallbackContext context) => HookLeftHeld?.Invoke(true);

		void OnHookLeftCanceled(InputAction.CallbackContext context) => HookLeftHeld?.Invoke(false);

		void OnHookRightStarted(InputAction.CallbackContext context) => HookRightHeld?.Invoke(true);

		void OnHookRightCanceled(InputAction.CallbackContext context) => HookRightHeld?.Invoke(false);

		void OnBoostStarted(InputAction.CallbackContext context) => BoostHeld?.Invoke(true);

		void OnBoostCanceled(InputAction.CallbackContext context) => BoostHeld?.Invoke(false);

		void OnLowerStarted(InputAction.CallbackContext context) => LowerHeld?.Invoke(true);

		void OnLowerCanceled(InputAction.CallbackContext context) => LowerHeld?.Invoke(false);

		void OnPausePerformed(InputAction.CallbackContext context) => PausePerformed?.Invoke();
	}
}
