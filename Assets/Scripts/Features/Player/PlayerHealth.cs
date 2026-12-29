using GrappleGame.Architecture.Configs;
using GrappleGame.Architecture.Core;
using UnityEngine;
using Zenject;

namespace GrappleGame.Features.Player
{
	/// <summary>
	/// Здоровье игрока. Монстры наносят урон при касании, после удара
	/// действует короткая неуязвимость. Ноль здоровья — обычная смерть
	/// с возрождением на старте (время уровня продолжает идти).
	/// </summary>
	public sealed class PlayerHealth : MonoBehaviour
	{
		PlayerConfig _config;
		IEventBus _eventBus;
		PlayerRespawner _respawner;
		System.IDisposable _respawnSubscription;

		int _current = 1;
		float _nextDamageTime;

		public int Current => _current;
		public int Max => _config != null ? Mathf.Max(1, _config.MaxHealth) : 1;
		public bool IsInvulnerable => Time.time < _nextDamageTime;

		[Inject]
		public void Construct(PlayerConfig config, IEventBus eventBus, PlayerRespawner respawner)
		{
			_config = config;
			_eventBus = eventBus;
			_respawner = respawner;
		}

		void Start()
		{
			ResetHealth();
			_respawnSubscription = _eventBus?.Subscribe<PlayerRespawnedEvent>(_ => ResetHealth());
		}

		void OnDestroy()
		{
			_respawnSubscription?.Dispose();
			_respawnSubscription = null;
		}

		public void ApplyDamage(int amount)
		{
			if (amount <= 0 || _config == null)
			{
				return;
			}

			if (_respawner != null && _respawner.IsDead)
			{
				return;
			}

			if (IsInvulnerable)
			{
				return;
			}

			_nextDamageTime = Time.time + Mathf.Max(0f, _config.HitInvulnerability);
			_current = Mathf.Max(0, _current - amount);

			_eventBus?.Publish(new PlayerHealthChangedEvent(_current, Max));
			_eventBus?.Publish(new PlayerDamagedEvent(amount));

			if (_current <= 0)
			{
				_respawner?.Kill();
			}
		}

		public void ResetHealth()
		{
			_current = Max;
			// Короткая защита после возрождения, чтобы не умереть повторно
			// от монстра, рядом с которым появился игрок.
			_nextDamageTime = Time.time + 0.5f;
			_eventBus?.Publish(new PlayerHealthChangedEvent(_current, Max));
		}
	}
}
