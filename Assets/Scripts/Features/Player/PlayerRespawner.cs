using System.Collections;
using GrappleGame.Architecture.Configs;
using GrappleGame.Architecture.Core;
using UnityEngine;
using Zenject;

namespace GrappleGame.Features.Player
{
	/// <summary>
	/// Смерть от kill-зон и монстров, возврат на точку возрождения.
	/// Падение ниже уровня само по себе больше не убивает.
	/// </summary>
	[RequireComponent(typeof(PlayerController))]
	public sealed class PlayerRespawner : MonoBehaviour
	{
		[SerializeField] Rigidbody _rigidbody;
		[SerializeField] PlayerController _controller;
		[SerializeField] PlayerGravity _gravity;
		[SerializeField] Grapple.GrappleController _grapple;

		PlayerConfig _config;
		IEventBus _eventBus;
		RespawnPoint _respawnPoint;

		bool _dead;
		int _deaths;
		Coroutine _respawnRoutine;

		public bool IsDead => _dead;
		public int Deaths => _deaths;

		[Inject]
		public void Construct(PlayerConfig config, IEventBus eventBus, RespawnPoint respawnPoint)
		{
			_config = config;
			_eventBus = eventBus;
			_respawnPoint = respawnPoint;
		}

		void Awake()
		{
			if (_rigidbody == null)
			{
				_rigidbody = GetComponent<Rigidbody>();
			}

			if (_controller == null)
			{
				_controller = GetComponent<PlayerController>();
			}

			if (_grapple == null)
			{
				_grapple = GetComponent<Grapple.GrappleController>();
			}

			if (_gravity == null)
			{
				_gravity = GetComponent<PlayerGravity>();
			}
		}

		public void Kill()
		{
			if (_dead)
			{
				return;
			}

			_dead = true;
			_deaths++;

			if (_grapple != null)
			{
				_grapple.ReleaseAll();
				_grapple.enabled = false;
			}

			if (_controller != null)
			{
				_controller.enabled = false;
			}

			if (_rigidbody != null)
			{
				_rigidbody.linearVelocity = Vector3.zero;
				_rigidbody.angularVelocity = Vector3.zero;
				_rigidbody.isKinematic = true;
			}

			_eventBus?.Publish(new PlayerDiedEvent(transform.position));

			if (isActiveAndEnabled)
			{
				_respawnRoutine = StartCoroutine(RespawnRoutine());
			}
		}

		IEnumerator RespawnRoutine()
		{
			yield return new WaitForSeconds(_config != null ? _config.RespawnDelay : 0.7f);

			var point = _respawnPoint != null ? _respawnPoint.transform : null;
			if (point != null)
			{
				transform.SetPositionAndRotation(point.position, point.rotation);
			}

			_gravity?.ResetToDefault();

			if (_rigidbody != null)
			{
				_rigidbody.isKinematic = false;
				_rigidbody.linearVelocity = Vector3.zero;
				_rigidbody.angularVelocity = Vector3.zero;
			}

			if (_controller != null)
			{
				_controller.enabled = true;
			}

			if (_grapple != null)
			{
				_grapple.enabled = true;
			}

			_dead = false;
			_respawnRoutine = null;
			_eventBus?.Publish(new PlayerRespawnedEvent(transform.position));
		}

		void OnDisable()
		{
			if (_respawnRoutine != null)
			{
				StopCoroutine(_respawnRoutine);
				_respawnRoutine = null;
			}
		}
	}
}
