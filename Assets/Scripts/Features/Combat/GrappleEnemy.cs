using GrappleGame.Architecture.Configs;
using GrappleGame.Features.Player;
using UnityEngine;

namespace GrappleGame.Features.Combat
{
	public enum EnemyKind
	{
		Small,
		Heavy
	}

	/// <summary>
	/// Стационарный монстр. На низкой скорости касание отнимает здоровье игрока,
	/// а на скорости выше порога монстр погибает сам. Мелкий тип дополнительно
	/// имеет <see cref="Grapple.GrapplePullable"/> и летит к игроку при зацепе,
	/// толстый — <see cref="Grapple.GrappleAnchor"/> и сам является точкой зацепа.
	/// </summary>
	public sealed class GrappleEnemy : MonoBehaviour
	{
		[SerializeField] EnemyConfig _config;
		[SerializeField] EnemyKind _kind = EnemyKind.Small;
		[SerializeField] float _killSpeedOverride = -1f;
		[SerializeField] int _damageOverride = -1;
		[SerializeField] Rigidbody _body;

		public EnemyKind Kind => _kind;
		public bool IsDead { get; private set; }

		public float KillSpeed => _killSpeedOverride >= 0f
			? _killSpeedOverride
			: _config != null ? Mathf.Max(0f, _config.KillSpeed) : 12f;

		public int ContactDamage => _damageOverride >= 0
			? _damageOverride
			: _config != null ? Mathf.Max(0, _config.ContactDamage) : 1;

		void Awake()
		{
			if (_body == null)
			{
				_body = GetComponent<Rigidbody>();
			}
		}

		void OnCollisionEnter(Collision collision)
		{
			HandleContact(collision, true);
		}

		void OnCollisionStay(Collision collision)
		{
			HandleContact(collision, false);
		}

		void HandleContact(Collision collision, bool canKill)
		{
			if (IsDead || collision == null)
			{
				return;
			}

			var player = collision.collider != null
				? collision.collider.GetComponentInParent<PlayerController>()
				: null;
			if (player == null)
			{
				return;
			}

			// Быстрый удар убивает монстра вместо урона игроку.
			if (canKill && collision.relativeVelocity.magnitude >= KillSpeed)
			{
				Die();
				return;
			}

			var health = player.GetComponent<PlayerHealth>();
			health?.ApplyDamage(ContactDamage);
		}

		/// <summary>Мгновенная смерть. Объект выключается до восстановления на уровне.</summary>
		public void Die()
		{
			if (IsDead)
			{
				return;
			}

			IsDead = true;
			gameObject.SetActive(false);
		}

		/// <summary>Возврат монстра после смерти игрока.</summary>
		public void Restore(Vector3 position, Quaternion rotation)
		{
			IsDead = false;
			gameObject.SetActive(true);
			transform.SetPositionAndRotation(position, rotation);

			if (_body != null)
			{
				_body.linearVelocity = Vector3.zero;
				_body.angularVelocity = Vector3.zero;
			}
		}
	}
}
