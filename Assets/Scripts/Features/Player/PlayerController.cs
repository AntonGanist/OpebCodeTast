using GrappleGame.Architecture.Configs;
using GrappleGame.Architecture.Input;
using GrappleGame.Features.Grapple;
using UnityEngine;
using Zenject;

namespace GrappleGame.Features.Player
{
	/// <summary>
	/// Движение на Rigidbody относительно текущего направления гравитации:
	/// разгон, скольжение, прыжок. Ввод приходит событиями из <see cref="IInputHandler"/>,
	/// без опроса клавиш в Update.
	/// </summary>
	[RequireComponent(typeof(Rigidbody))]
	public sealed class PlayerController : MonoBehaviour
	{
		[SerializeField] Rigidbody _rigidbody;
		[SerializeField] CapsuleCollider _capsule;

		PlayerConfig _config;
		IInputHandler _input;
		GrappleController _grapple;
		PlayerGravity _gravity;

		bool _grounded;
		bool _jumpQueued;
		bool _subscribed;
		float _nextJumpTime;
		Vector2 _move;

		public Rigidbody Body => _rigidbody;
		public bool IsGrounded => _grounded;
		public Vector3 Up => _gravity != null ? _gravity.Up : Vector3.up;

		[Inject]
		public void Construct(PlayerConfig config, IInputHandler input)
		{
			_config = config;
			_input = input;
			ApplyConfig();
			Subscribe();
		}

		void Awake()
		{
			if (_rigidbody == null)
			{
				_rigidbody = GetComponent<Rigidbody>();
			}

			if (_capsule == null)
			{
				_capsule = GetComponent<CapsuleCollider>();
			}

			_grapple = GetComponent<GrappleController>();
			_gravity = GetComponent<PlayerGravity>();
		}

		void Start()
		{
			ApplyConfig();
			Subscribe();
		}

		void OnEnable()
		{
			_jumpQueued = false;
			_grounded = false;
			_move = Vector2.zero;
			Subscribe();
		}

		void OnDisable()
		{
			Unsubscribe();
		}

		void OnDestroy()
		{
			Unsubscribe();
		}

		void ApplyConfig()
		{
			if (_config == null)
			{
				return;
			}

			if (_rigidbody != null)
			{
				_rigidbody.mass = Mathf.Max(0.1f, _config.Mass);

				// Гравитацию считаем сами, чтобы её направление могли менять зоны.
				_rigidbody.useGravity = false;
			}

			if (_capsule != null)
			{
				_capsule.height = Mathf.Max(_config.Radius * 2f, _config.Height);
				_capsule.radius = Mathf.Max(0.05f, _config.Radius);
			}
		}

		void Subscribe()
		{
			if (_subscribed || _input == null)
			{
				return;
			}

			_subscribed = true;
			_input.MoveChanged += OnMoveChanged;
			_input.JumpPerformed += OnJumpPerformed;
		}

		void Unsubscribe()
		{
			if (!_subscribed)
			{
				return;
			}

			_subscribed = false;

			if (_input != null)
			{
				_input.MoveChanged -= OnMoveChanged;
				_input.JumpPerformed -= OnJumpPerformed;
			}

			_move = Vector2.zero;
			_jumpQueued = false;
		}

		void OnMoveChanged(Vector2 value)
		{
			_move = value;
		}

		void OnJumpPerformed()
		{
			if (Time.timeScale > 0f)
			{
				_jumpQueued = true;
			}
		}

		void FixedUpdate()
		{
			if (_config == null || _rigidbody == null)
			{
				return;
			}

			var delta = Time.fixedDeltaTime;
			var up = Up;
			CheckGround(up);

			var velocity = _rigidbody.linearVelocity;
			var vertical = Vector3.Dot(velocity, up);
			var horizontal = velocity - up * vertical;

			var move = _move;
			if (move.sqrMagnitude > 1f)
			{
				move.Normalize();
			}

			var forward = Vector3.ProjectOnPlane(transform.forward, up);
			if (forward.sqrMagnitude < 0.0001f)
			{
				forward = Vector3.Cross(up, Vector3.forward);
			}

			if (forward.sqrMagnitude < 0.0001f)
			{
				forward = Vector3.forward;
			}

			forward.Normalize();

			var right = Vector3.ProjectOnPlane(transform.right, up);
			if (right.sqrMagnitude < 0.0001f)
			{
				right = Vector3.Cross(forward, up);
			}

			right.Normalize();

			var wish = forward * move.y + right * move.x;
			var hooked = _grapple != null && _grapple.HasAnyHook;
			var maxSpeed = _config.MaxSpeed;
			if (hooked)
			{
				maxSpeed *= 1.6f;
			}

			var acceleration = _grounded ? _config.MoveAcceleration : _config.MoveAcceleration * _config.AirControl;
			if (move.sqrMagnitude > 0.01f)
			{
				horizontal = Vector3.MoveTowards(horizontal, wish * maxSpeed, acceleration * delta);
			}
			else if (_grounded)
			{
				horizontal = Vector3.MoveTowards(horizontal, Vector3.zero, _config.GroundBrake * delta);
			}

			// На крюке не ограничиваем импульс: качели должны разгонять игрока.
			if (!hooked && horizontal.magnitude > maxSpeed)
			{
				horizontal = horizontal.normalized * maxSpeed;
			}

			if (_jumpQueued && _grounded && Time.time >= _nextJumpTime)
			{
				vertical = CalculateJumpSpeed();
				_grounded = false;
				_nextJumpTime = Time.time + 0.15f;
			}

			_jumpQueued = false;

			_rigidbody.linearVelocity = horizontal + up * vertical;

			if (!_grounded)
			{
				var gravity = Mathf.Abs(Physics.gravity.y) * Mathf.Max(0.01f, _config.GravityMultiplier);
				_rigidbody.AddForce(-up * gravity, ForceMode.Acceleration);

				var fall = Vector3.Dot(_rigidbody.linearVelocity, up);
				if (fall < -_config.TerminalVelocity)
				{
					var corrected = _rigidbody.linearVelocity;
					corrected += up * (-_config.TerminalVelocity - fall);
					_rigidbody.linearVelocity = corrected;
				}
			}
		}

		float CalculateJumpSpeed()
		{
			var gravity = Mathf.Abs(Physics.gravity.y) * Mathf.Max(0.01f, _config.GravityMultiplier);
			return Mathf.Sqrt(2f * gravity * Mathf.Max(0f, _config.JumpHeight));
		}

		void CheckGround(Vector3 up)
		{
			if (_capsule == null)
			{
				_grounded = false;
				return;
			}

			var center = transform.TransformPoint(_capsule.center);
			var radius = Mathf.Max(0.05f, _capsule.radius - 0.03f);
			var distance = _capsule.height * 0.5f - radius + 0.12f;

			_grounded = Physics.SphereCast(
				center,
				radius,
				-up,
				out _,
				distance,
				_config.GroundMask,
				QueryTriggerInteraction.Ignore);
		}
	}
}
