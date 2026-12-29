using GrappleGame.Architecture.Configs;
using GrappleGame.Architecture.Core;
using GrappleGame.Architecture.Input;
using UnityEngine;
using Zenject;

namespace GrappleGame.Features.Player
{
	/// <summary>
	/// Обзор мышью. Поворот по рысканью применяется к корню игрока,
	/// по тангажу — к камере. Дельта приходит событием из <see cref="IInputHandler"/>.
	/// </summary>
	public sealed class PlayerLook : MonoBehaviour
	{
		[SerializeField] Transform _cameraTransform;

		CameraConfig _config;
		GameSettingsService _settings;
		IInputHandler _input;

		float _pitch;
		Vector2 _lookDelta;
		bool _subscribed;

		[Inject]
		public void Construct(CameraConfig config, GameSettingsService settings, IInputHandler input)
		{
			_config = config;
			_settings = settings;
			_input = input;
			Subscribe();
		}

		void Awake()
		{
			if (_cameraTransform == null)
			{
				var cam = GetComponentInChildren<Camera>();
				_cameraTransform = cam != null ? cam.transform : null;
			}
		}

		void OnEnable()
		{
			LockCursor();
			Subscribe();
		}

		void Start()
		{
			Subscribe();
		}

		void OnDisable()
		{
			Unsubscribe();
			_lookDelta = Vector2.zero;
			UnlockCursor();
		}

		void OnDestroy()
		{
			Unsubscribe();
		}

		void Subscribe()
		{
			if (_subscribed || _input == null)
			{
				return;
			}

			_subscribed = true;
			_input.LookChanged += OnLookChanged;
		}

		void Unsubscribe()
		{
			if (!_subscribed)
			{
				return;
			}

			_subscribed = false;

			if (_input != null)
			{
				_input.LookChanged -= OnLookChanged;
			}
		}

		void OnLookChanged(Vector2 delta)
		{
			_lookDelta += delta;
		}

		void Update()
		{
			if (_config == null || _cameraTransform == null || Time.timeScale <= 0f)
			{
				_lookDelta = Vector2.zero;
				return;
			}

			if (_lookDelta.sqrMagnitude < 0.000001f)
			{
				return;
			}

			var sensitivity = _config.MouseSensitivity * _settings.SensitivityMultiplier;
			var yawDelta = _lookDelta.x * sensitivity;
			var pitchDelta = _lookDelta.y * sensitivity;
			_lookDelta = Vector2.zero;

			transform.Rotate(0f, yawDelta, 0f, Space.Self);

			_pitch = Mathf.Clamp(_pitch - pitchDelta, _config.MinPitch, _config.MaxPitch);
			_cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
		}

		public void LockCursor()
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}

		public void UnlockCursor()
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}

		public void SetCursorLocked(bool locked)
		{
			if (locked)
			{
				LockCursor();
			}
			else
			{
				UnlockCursor();
			}
		}
	}
}
