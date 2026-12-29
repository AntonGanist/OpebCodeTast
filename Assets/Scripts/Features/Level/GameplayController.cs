using GrappleGame.Architecture.Core;
using UnityEngine;
using Zenject;

namespace GrappleGame.Features.Level
{
	/// <summary>
	/// Состояние прохождения уровня: таймер, смерти, финиш.
	/// </summary>
	public sealed class GameplayController : MonoBehaviour
	{
		IEventBus _eventBus;
		Player.PlayerController _player;
		Player.PlayerLook _look;
		Player.PlayerRespawner _respawner;
		Grapple.GrappleController _grapple;
		Rigidbody _playerBody;

		float _elapsed;
		int _deaths;
		System.IDisposable _deathSubscription;

		public bool Completed { get; private set; }
		public float Elapsed => _elapsed;
		public int Deaths => _deaths;

		[Inject]
		public void Construct(
			IEventBus eventBus,
			Player.PlayerController player,
			Player.PlayerLook look,
			Player.PlayerRespawner respawner,
			Grapple.GrappleController grapple)
		{
			_eventBus = eventBus;
			_player = player;
			_look = look;
			_respawner = respawner;
			_grapple = grapple;
			_playerBody = player != null ? player.GetComponent<Rigidbody>() : null;
		}

		void Start()
		{
			if (_eventBus != null)
			{
				_deathSubscription = _eventBus.Subscribe<PlayerDiedEvent>(_ => _deaths++);
			}
		}

		void OnDestroy()
		{
			_deathSubscription?.Dispose();
			_deathSubscription = null;
		}

		void Update()
		{
			if (!Completed)
			{
				_elapsed += Time.deltaTime;
			}
		}

		public void CompleteLevel()
		{
			if (Completed)
			{
				return;
			}

			Completed = true;

			if (_grapple != null)
			{
				_grapple.ReleaseAll();
				_grapple.enabled = false;
			}

			if (_respawner != null)
			{
				_respawner.enabled = false;
			}

			if (_player != null)
			{
				_player.enabled = false;
			}

			// OnDisable у PlayerLook возвращает курсор, чтобы кнопки победы были доступны.
			if (_look != null)
			{
				_look.enabled = false;
			}

			if (_playerBody != null)
			{
				_playerBody.linearVelocity = Vector3.zero;
				_playerBody.angularVelocity = Vector3.zero;
				_playerBody.isKinematic = true;
			}

			_eventBus?.Publish(new LevelCompletedEvent(_elapsed, _deaths));
		}
	}
}
