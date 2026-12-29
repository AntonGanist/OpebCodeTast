using GrappleGame.Architecture.Attributes;
using UnityEngine;

namespace GrappleGame.Features.Player
{
	/// <summary>
	/// Текущее направление гравитации игрока. Зоны гравитации задают новое
	/// направление, а игрок плавно разворачивается «ногами» к новой поверхности.
	/// После выхода из зоны направление сохраняется.
	/// </summary>
	public sealed class PlayerGravity : MonoBehaviour
	{
		[Label("Скорость разворота, °/с")]
		[Tooltip("Как быстро игрок поворачивается к новому направлению гравитации.")]
		[SerializeField] float _turnSpeed = 200f;

		Vector3 _up = Vector3.up;
		Vector3 _targetUp = Vector3.up;

		/// <summary>Текущая сглаженная ось «вверх» игрока.</summary>
		public Vector3 Up => _up;

		/// <summary>Направление, к которому стремится ось «вверх».</summary>
		public Vector3 TargetUp => _targetUp;

		public void SetGravityDirection(Vector3 gravityDirection)
		{
			if (gravityDirection.sqrMagnitude < 0.0001f)
			{
				return;
			}

			_targetUp = (-gravityDirection).normalized;
		}

		public void SetGravityUp(Vector3 up)
		{
			if (up.sqrMagnitude < 0.0001f)
			{
				return;
			}

			_targetUp = up.normalized;
		}

		/// <summary>Мгновенно возвращает обычную гравитацию (используется при респавне).</summary>
		public void ResetToDefault()
		{
			_up = Vector3.up;
			_targetUp = Vector3.up;
		}

		void LateUpdate()
		{
			var delta = Time.deltaTime;
			if (delta <= 0f)
			{
				return;
			}

			if ((_up - _targetUp).sqrMagnitude > 0.000001f)
			{
				_up = Vector3.RotateTowards(
						_up,
						_targetUp,
						Mathf.Deg2Rad * Mathf.Max(1f, _turnSpeed) * delta,
						0f)
					.normalized;
			}
			else
			{
				_up = _targetUp;
			}

			var currentUp = transform.up;
			if ((currentUp - _up).sqrMagnitude > 0.0000001f)
			{
				var deltaRotation = Quaternion.FromToRotation(currentUp, _up);
				transform.rotation = deltaRotation * transform.rotation;
			}
		}
	}
}
