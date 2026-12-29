using GrappleGame.Architecture.Attributes;
using GrappleGame.Features.Player;
using UnityEngine;

namespace GrappleGame.Features.Level
{
	/// <summary>
	/// Триггерная зона, которая один раз при входе гасит часть скорости игрока.
	/// На притяжение крюком не влияет.
	/// </summary>
	public sealed class AccelerationResetZone : MonoBehaviour
	{
		[Label("Потеря скорости при входе")]
		[Range(0f, 1f)]
		[Tooltip("Доля скорости, которая гасится при входе. 0,4 — минус 40%.")]
		[SerializeField] float _velocityLoss = 0.5f;

		public float VelocityLoss => _velocityLoss;

		void OnTriggerEnter(Collider other)
		{
			var body = other.attachedRigidbody;
			if (body == null || body.GetComponent<PlayerController>() == null)
			{
				return;
			}

			body.linearVelocity *= Mathf.Clamp01(1f - _velocityLoss);
		}
	}
}
