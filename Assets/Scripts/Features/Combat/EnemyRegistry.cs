using GrappleGame.Architecture.Core;
using UnityEngine;
using Zenject;

namespace GrappleGame.Features.Combat
{
	/// <summary>
	/// Запоминает стартовое состояние монстров и возвращает их после смерти игрока,
	/// чтобы обязательные убийства нельзя было обойти ценой одной смерти.
	/// </summary>
	public sealed class EnemyRegistry : MonoBehaviour
	{
		IEventBus _eventBus;
		EnemyState[] _enemies;
		System.IDisposable _respawnSubscription;

		[Inject]
		public void Construct(IEventBus eventBus)
		{
			_eventBus = eventBus;
		}

		void Start()
		{
			var found = Object.FindObjectsByType<GrappleEnemy>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			_enemies = new EnemyState[found.Length];
			for (var i = 0; i < found.Length; i++)
			{
				_enemies[i] = new EnemyState(found[i]);
			}

			_respawnSubscription = _eventBus?.Subscribe<PlayerRespawnedEvent>(_ => RestoreAll());
		}

		void OnDestroy()
		{
			_respawnSubscription?.Dispose();
			_respawnSubscription = null;
		}

		public void RestoreAll()
		{
			if (_enemies == null)
			{
				return;
			}

			for (var i = 0; i < _enemies.Length; i++)
			{
				_enemies[i].Enemy?.Restore(_enemies[i].Position, _enemies[i].Rotation);
			}
		}

		readonly struct EnemyState
		{
			public readonly GrappleEnemy Enemy;
			public readonly Vector3 Position;
			public readonly Quaternion Rotation;

			public EnemyState(GrappleEnemy enemy)
			{
				Enemy = enemy;
				Position = enemy != null ? enemy.transform.position : Vector3.zero;
				Rotation = enemy != null ? enemy.transform.rotation : Quaternion.identity;
			}
		}
	}
}
