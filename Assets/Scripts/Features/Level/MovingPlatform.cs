using GrappleGame.Architecture.Attributes;
using UnityEngine;

namespace GrappleGame.Features.Level
{
	/// <summary>
	/// Кинематическая платформа, которая едет по маршруту из точек.
	/// По ней нельзя скользить и за неё нельзя цепляться крюком:
	/// для этого к платформе добавляются дочерние объекты.
	/// </summary>
	[RequireComponent(typeof(Rigidbody))]
	public sealed class MovingPlatform : MonoBehaviour
	{
		[Header("Маршрут")]
		[Label("Точки маршрута (локальные смещения)")]
		[SerializeField] Vector3[] _points;

		[Label("Скорость движения, м/с")]
		[SerializeField] float _speed = 2f;

		[Label("Пауза в точке, с")]
		[SerializeField] float _pause = 0.5f;

		[Label("Движение по кругу")]
		[Tooltip("Выключено — платформа едет туда и обратно.")]
		[SerializeField] bool _loop;

		Rigidbody _body;
		Vector3[] _worldPoints;
		int _index;
		int _direction = 1;
		float _wait;

		void Awake()
		{
			_body = GetComponent<Rigidbody>();

			var origin = transform.position;
			if (_points == null || _points.Length == 0)
			{
				_worldPoints = new[] { origin };
			}
			else
			{
				_worldPoints = new Vector3[_points.Length];
				for (var i = 0; i < _points.Length; i++)
				{
					_worldPoints[i] = origin + _points[i];
				}
			}

			_index = 0;
		}

		void FixedUpdate()
		{
			if (_body == null || _worldPoints == null || _worldPoints.Length < 2)
			{
				return;
			}

			if (_wait > 0f)
			{
				_wait -= Time.fixedDeltaTime;
				return;
			}

			var target = _worldPoints[_index];
			var position = Vector3.MoveTowards(_body.position, target, _speed * Time.fixedDeltaTime);
			_body.MovePosition(position);

			if ((position - target).sqrMagnitude <= 0.0001f)
			{
				_wait = Mathf.Max(0f, _pause);
				Advance();
			}
		}

		void Advance()
		{
			if (_loop)
			{
				_index = (_index + 1) % _worldPoints.Length;
				return;
			}

			if (_index + _direction >= _worldPoints.Length || _index + _direction < 0)
			{
				_direction = -_direction;
			}

			_index += _direction;
		}
	}
}
