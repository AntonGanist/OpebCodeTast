using GrappleGame.Architecture.Attributes;
using UnityEngine;

namespace GrappleGame.Features.Level
{
	public enum RotationMode
	{
		PingPong = 0,
		Continuous = 1
	}

	/// <summary>
	/// Кинематическая платформа, вращающаяся вокруг выбранной оси.
	/// Режим «туда-обратно» задаёт угол, «непрерывно» — постоянное вращение.
	/// По платформе нельзя скользить и за неё нельзя цепляться крюком.
	/// </summary>
	[RequireComponent(typeof(Rigidbody))]
	public sealed class RotatingPlatform : MonoBehaviour
	{
		[Header("Вращение")]
		[Label("Ось вращения")]
		[SerializeField] Vector3 _axis = Vector3.up;

		[Label("Режим вращения")]
		[Tooltip("PingPong — качание на заданный угол, Continuous — непрерывное вращение.")]
		[SerializeField] RotationMode _mode = RotationMode.PingPong;

		[Label("Угол качания, °")]
		[Tooltip("Используется в режиме PingPong.")]
		[SerializeField] float _angle = 90f;

		[Label("Скорость вращения, °/с")]
		[SerializeField] float _speed = 45f;

		Rigidbody _body;
		Quaternion _startRotation;
		Vector3 _axisNormalized;
		float _phase;

		void Awake()
		{
			_body = GetComponent<Rigidbody>();
			_startRotation = transform.rotation;
			_axisNormalized = _axis.sqrMagnitude > 0.0001f ? _axis.normalized : Vector3.up;
		}

		void FixedUpdate()
		{
			if (_body == null)
			{
				return;
			}

			var step = Mathf.Max(0f, _speed) * Time.fixedDeltaTime;

			if (_mode == RotationMode.Continuous)
			{
				_body.MoveRotation(_body.rotation * Quaternion.AngleAxis(step, _axisNormalized));
				return;
			}

			if (_angle <= 0f)
			{
				return;
			}

			_phase += step;
			var angle = Mathf.PingPong(_phase, _angle);
			var target = _startRotation * Quaternion.AngleAxis(angle, _axisNormalized);
			_body.MoveRotation(target);
		}
	}
}
