using GrappleGame.Architecture.Core;
using GrappleGame.Architecture.Input;
using GrappleGame.Features.Level;
using GrappleGame.Features.Player;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace GrappleGame.Features.UI
{
	/// <summary>Пауза по Esc: остановка времени, курсор, кнопки навигации.</summary>
	public sealed class PauseController : MonoBehaviour
	{
		[SerializeField] GameObject _pausePanel;
		[SerializeField] Button _resumeButton;
		[SerializeField] Button _restartButton;
		[SerializeField] Button _menuButton;

		IInputHandler _input;
		SceneService _scenes;
		PlayerLook _playerLook;
		GameplayController _gameplay;
		IEventBus _eventBus;

		bool _paused;
		bool _subscribed;

		[Inject]
		public void Construct(
			IInputHandler input,
			SceneService scenes,
			PlayerLook playerLook,
			GameplayController gameplay,
			IEventBus eventBus)
		{
			_input = input;
			_scenes = scenes;
			_playerLook = playerLook;
			_gameplay = gameplay;
			_eventBus = eventBus;
			Subscribe();
		}

		void OnEnable()
		{
			Subscribe();
		}

		void OnDisable()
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
			_input.PausePerformed += OnPausePerformed;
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
				_input.PausePerformed -= OnPausePerformed;
			}
		}

		void Start()
		{
			if (_pausePanel != null)
			{
				_pausePanel.SetActive(false);
			}

			_resumeButton?.onClick.AddListener(Resume);
			_restartButton?.onClick.AddListener(() => _scenes.RestartLevel());
			_menuButton?.onClick.AddListener(() => _scenes.LoadMainMenu());
		}

		void OnPausePerformed()
		{
			if (_gameplay != null && _gameplay.Completed)
			{
				return;
			}

			Toggle();
		}

		public void Toggle()
		{
			if (_paused)
			{
				Resume();
			}
			else
			{
				Pause();
			}
		}

		public void Pause()
		{
			if (_paused)
			{
				return;
			}

			_paused = true;
			Time.timeScale = 0f;

			if (_pausePanel != null)
			{
				_pausePanel.SetActive(true);
			}

			_playerLook?.SetCursorLocked(false);
			_eventBus?.Publish(new GamePausedEvent(true));
		}

		public void Resume()
		{
			if (!_paused)
			{
				return;
			}

			_paused = false;
			Time.timeScale = 1f;

			if (_pausePanel != null)
			{
				_pausePanel.SetActive(false);
			}

			_playerLook?.SetCursorLocked(true);
			_eventBus?.Publish(new GamePausedEvent(false));
		}

		void OnDestroy()
		{
			Unsubscribe();
			Time.timeScale = 1f;
		}
	}
}
