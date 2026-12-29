using GrappleGame.Architecture.Attributes;
using GrappleGame.Features.Player;
using UnityEngine;

namespace GrappleGame.Features.Level
{
	/// <summary>
	/// Триггерная зона, задающая новое направление гравитации игрока.
	/// Работает последняя зона, в которую вошёл игрок; после выхода
	/// направление гравитации сохраняется.
	/// </summary>
	public sealed class GravityZone : MonoBehaviour
	{
		[Label("Направление гравитации")]
		[Tooltip("Мировое направление притяжения. Игрок встаёт ногами в противоположную сторону.")]
		[SerializeField] Vector3 _gravityDirection = Vector3.down;

		public Vector3 GravityDirection => _gravityDirection;

		void OnTriggerEnter(Collider other)
		{
			var gravity = other.GetComponentInParent<PlayerGravity>();
			if (gravity == null)
			{
				return;
			}

			gravity.SetGravityDirection(_gravityDirection);
		}
	}
}
