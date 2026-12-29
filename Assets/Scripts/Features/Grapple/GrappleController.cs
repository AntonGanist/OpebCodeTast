using GrappleGame.Architecture.Configs;
using GrappleGame.Architecture.Core;
using GrappleGame.Architecture.Input;
using UnityEngine;
using Zenject;

namespace GrappleGame.Features.Grapple
{
	/// <summary>
	/// Два независимых крюка (ЛКМ — левая рука, ПКМ — правая).
	/// Луч из камеры цепляется за объекты с GrappleAnchor или GrapplePullable.
	/// По умолчанию игрок просто висит на тросе; E подтягивает к якорю,
	/// Q вытравливает трос. Притягиваемый предмет летит к игроку сам.
	/// После отпускания у каждого крюка запускается собственное время перезарядки.
	/// </summary>
	public sealed class GrappleController : MonoBehaviour
	{
		[SerializeField] Camera _camera;
		[SerializeField] Transform _hookOrigin;
		[SerializeField] LineRenderer _leftRope;
		[SerializeField] LineRenderer _rightRope;

		GrappleConfig _config;
		IInputHandler _input;
		IEventBus _eventBus;
		Rigidbody _rigidbody;

		HookState _left;
		HookState _right;
		bool _lastAimValid;
		bool _subscribed;
		bool _pullHeld;
		bool _lowerHeld;
		float _pullAmount;

		public bool HasAnyHook => (_left != null && _left.Attached) || (_right != null && _right.Attached);

		/// <summary>Игрок подтягивается: зажат E, есть зацеп и крюк не ослаблен.</summary>
		public bool IsPulling => _pullHeld && HasAnyHook && !_lowerHeld;

		/// <summary>Крюк ослаблен: зажата Q и есть зацеп (трос вытравливается).</summary>
		public bool IsLowering => _lowerHeld && HasAnyHook;

		/// <summary>Текущая доля подтягивания 0..1: плавно нарастает и спадает по кривой.</summary>
		public float PullAmount => _pullAmount;

		[Inject]
		public void Construct(GrappleConfig config, IInputHandler input, IEventBus eventBus)
		{
			_config = config;
			_input = input;
			_eventBus = eventBus;
			Subscribe();
		}

		void Awake()
		{
			_rigidbody = GetComponent<Rigidbody>();
			if (_camera == null)
			{
				_camera = GetComponentInChildren<Camera>();
			}

			if (_hookOrigin == null && _camera != null)
			{
				_hookOrigin = _camera.transform;
			}

			_left = new HookState(0, _leftRope);
			_right = new HookState(1, _rightRope);
			HideRope(_left);
			HideRope(_right);
		}

		void OnEnable()
		{
			Subscribe();
		}

		void Start()
		{
			Subscribe();
		}

		void OnDisable()
		{
			Unsubscribe();
			ReleaseAll();
			_pullHeld = false;
			_lowerHeld = false;
			_pullAmount = 0f;
		}

		void OnDestroy()
		{
			Unsubscribe();
		}

		void Subscribe()
		{
			if (_subscribed || _input == null)
			{
				return;
			}

			_subscribed = true;
			_input.HookLeftHeld += OnHookLeftHeld;
			_input.HookRightHeld += OnHookRightHeld;
			_input.BoostHeld += OnPullHeld;
			_input.LowerHeld += OnLowerHeld;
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
				_input.HookLeftHeld -= OnHookLeftHeld;
				_input.HookRightHeld -= OnHookRightHeld;
				_input.BoostHeld -= OnPullHeld;
				_input.LowerHeld -= OnLowerHeld;
			}
		}

		void OnHookLeftHeld(bool held)
		{
			HandleHook(_left, held);
		}

		void OnHookRightHeld(bool held)
		{
			HandleHook(_right, held);
		}

		void OnPullHeld(bool held)
		{
			_pullHeld = held;
		}

		void OnLowerHeld(bool held)
		{
			_lowerHeld = held;
		}

		void HandleHook(HookState hook, bool held)
		{
			if (Time.timeScale <= 0f)
			{
				return;
			}

			if (held)
			{
				TryAttach(hook);
			}
			else
			{
				Detach(hook);
			}
		}

		void Update()
		{
			if (_config == null || _camera == null)
			{
				return;
			}

			var delta = Time.deltaTime;
			TickCooldown(_left, delta);
			TickCooldown(_right, delta);
			RefreshAnchors();
			UpdateAimIndicator();
			UpdateRopeVisual(_left);
			UpdateRopeVisual(_right);
		}

		void FixedUpdate()
		{
			if (_config == null || _rigidbody == null)
			{
				return;
			}

			TickPull(Time.fixedDeltaTime);
			RefreshAnchors();
			ApplyPull(_left, Time.fixedDeltaTime);
			ApplyPull(_right, Time.fixedDeltaTime);
		}

		/// <summary>
		/// Держит точку зацепа актуальной и отцепляет крюк, если цель
		/// уничтожена или выключена (например, убитый монстр).
		/// </summary>
		void RefreshAnchors()
		{
			RefreshAnchor(_left);
			RefreshAnchor(_right);
		}

		void RefreshAnchor(HookState hook)
		{
			if (hook == null || !hook.Attached)
			{
				return;
			}

			var target = hook.AnchorTransform;
			if (target == null || !target.gameObject.activeInHierarchy)
			{
				Detach(hook);
				return;
			}

			if (hook.Pullable != null)
			{
				hook.Anchor = hook.Pullable.transform.TransformPoint(hook.AnchorLocal);
			}
		}

		void TickPull(float deltaTime)
		{
			var target = _pullHeld && HasAnyHook && !_lowerHeld ? 1f : 0f;
			if (Mathf.Approximately(_pullAmount, target))
			{
				_pullAmount = target;
				return;
			}

			var duration = _config != null ? Mathf.Max(0.01f, _config.PullRampDuration) : 0.01f;
			_pullAmount = Mathf.MoveTowards(_pullAmount, target, deltaTime / duration);
		}

		/// <summary>Готовность крюка: 1 — можно стрелять, 0 — только началась перезарядка.</summary>
		public float GetCooldown01(int slot)
		{
			var hook = GetHook(slot);
			if (hook == null || _config == null || _config.HookCooldown <= 0f)
			{
				return 1f;
			}

			return Mathf.Clamp01(1f - hook.CooldownRemaining / _config.HookCooldown);
		}

		public bool IsHookAttached(int slot)
		{
			var hook = GetHook(slot);
			return hook != null && hook.Attached;
		}

		HookState GetHook(int slot)
		{
			return slot == 0 ? _left : _right;
		}

		static void TickCooldown(HookState hook, float deltaTime)
		{
			if (hook == null || hook.CooldownRemaining <= 0f)
			{
				return;
			}

			hook.CooldownRemaining = Mathf.Max(0f, hook.CooldownRemaining - deltaTime);
		}

		void TryAttach(HookState hook)
		{
			if (hook == null || hook.Attached || hook.CooldownRemaining > 0f)
			{
				return;
			}

			var ray = new Ray(_camera.transform.position, _camera.transform.forward);
			if (Physics.Raycast(ray, out var hit, _config.MaxRange, _config.RayMask, QueryTriggerInteraction.Ignore))
			{
				var anchor = hit.collider.GetComponentInParent<GrappleAnchor>();
				var pullable = hit.collider.GetComponentInParent<GrapplePullable>();
				if (anchor == null && pullable == null)
				{
					_eventBus?.Publish(new HookMissedEvent(hook.Slot));
					return;
				}

				hook.Attached = true;
				hook.Pullable = pullable;
				hook.AnchorTransform = pullable != null ? pullable.transform : anchor.transform;
				hook.AnchorLocal = pullable != null
						? pullable.transform.InverseTransformPoint(hit.point)
						: Vector3.zero;
				hook.Anchor = hit.point;
				hook.ReelLength = Mathf.Max(
					_config.MinRopeLength,
					Vector3.Distance(GetHookWorldPosition(hook), hit.point));
				ShowRope(hook);
				_eventBus?.Publish(new HookAttachedEvent(hook.Slot));
			}
			else
			{
				// Промах не запускает перезарядку: крюк остаётся готовым.
				_eventBus?.Publish(new HookMissedEvent(hook.Slot));
			}
		}

		void Detach(HookState hook)
		{
			if (hook == null || !hook.Attached)
			{
				return;
			}

			hook.Attached = false;
			hook.Pullable = null;
			hook.AnchorTransform = null;
			hook.CooldownRemaining = _config != null ? Mathf.Max(0f, _config.HookCooldown) : 0f;
			HideRope(hook);
			_eventBus?.Publish(new HookDetachedEvent(hook.Slot));
		}

		public void ReleaseAll()
		{
			Detach(_left);
			Detach(_right);
		}

		void ApplyPull(HookState hook, float deltaTime)
		{
			if (hook == null || !hook.Attached)
			{
				return;
			}

			if (hook.Pullable != null)
			{
				ApplyObjectPull(hook, deltaTime);
				return;
			}

			var center = _rigidbody.worldCenterOfMass;
			var toAnchor = hook.Anchor - center;
			var distance = toAnchor.magnitude;
			if (distance < 0.3f)
			{
				return;
			}

			var direction = toAnchor / distance;

			if (_lowerHeld)
			{
				// Q: трос линейно вытравливается, притяжение к якорю отключено.
				// Игрок опускается, а ограничитель троса не даёт обогнать
				// вытравливаемую длину.
				var maxLength = Mathf.Max(_config.MinRopeLength, _config.MaxRange);
				hook.ReelLength = Mathf.MoveTowards(
					hook.ReelLength,
					maxLength,
					Mathf.Max(0f, _config.LowerSpeed) * deltaTime);
				ApplyRopeLimit(direction, distance, hook.ReelLength, true);
				return;
			}

			if (!_pullHeld)
			{
				// База: крюк держит, но не тянет. Трос работает как жёсткая верёвка.
				ApplyRopeLimit(direction, distance, hook.ReelLength, true);
				return;
			}

			var strength = _config.EvaluatePullStrength(_pullAmount);

			hook.ReelLength = Mathf.MoveTowards(
				hook.ReelLength,
				_config.MinRopeLength,
				_config.ReelSpeed * strength * deltaTime);

			var extension = Mathf.Max(0f, distance - hook.ReelLength);
			var acceleration = (_config.PullAcceleration + extension * _config.RopeStiffness) * strength;

			_rigidbody.AddForce(direction * acceleration, ForceMode.Acceleration);

			ApplyRopeLimit(direction, distance, hook.ReelLength, false);
		}

		void ApplyRopeLimit(Vector3 direction, float distance, float reelLength, bool hard)
		{
			var extension = Mathf.Max(0f, distance - reelLength);
			if (extension <= 0.01f)
			{
				return;
			}

			// Гасим только скорость, направленную ОТ якоря (растяжение троса).
			// Скорость к якорю — это подтягивание, её трогать нельзя.
			var radialSpeed = Vector3.Dot(_rigidbody.linearVelocity, direction);
			if (radialSpeed >= 0f)
			{
				return;
			}

			// При простом висении трос нерастяжим, иначе игрок медленно сползает.
			var damping = hard ? 1f : Mathf.Clamp01(_config.RopeConstraint);
			_rigidbody.AddForce(
				direction * (-radialSpeed * damping),
				ForceMode.VelocityChange);
		}

		void ApplyObjectPull(HookState hook, float deltaTime)
		{
			if (_lowerHeld)
			{
				// Ослабленный крюк не тянет предмет: он просто висит на тросе.
				return;
			}

			var body = hook.Pullable != null ? hook.Pullable.Body : null;
			if (body == null || body.isKinematic)
			{
				return;
			}

			var playerCenter = _rigidbody.worldCenterOfMass;
			var objectCenter = body.worldCenterOfMass;
			var toPlayer = playerCenter - objectCenter;
			var distance = toPlayer.magnitude;

			// Дистанция остановки может быть переопределена у предмета:
			// ящику достаточно 2.5 м, а монстра нужно подтащить вплотную.
			var stopDistance = hook.Pullable.StopDistance >= 0f
				? hook.Pullable.StopDistance
				: _config.ObjectStopDistance;

			if (distance <= Mathf.Max(0.1f, stopDistance))
			{
				return;
			}

			var direction = toPlayer / distance;
			var maxSpeed = Mathf.Max(0.1f, _config.ObjectMaxSpeed);
			var speedToward = Vector3.Dot(body.linearVelocity, direction);
			if (speedToward >= maxSpeed)
			{
				return;
			}

			// Притягиваемые предметы тянутся всегда, независимо от E.
			var acceleration = Mathf.Max(0f, _config.ObjectPullAcceleration);
			var add = Mathf.Min(
				acceleration,
				(maxSpeed - speedToward) / Mathf.Max(0.0001f, deltaTime));

			if (add > 0f)
			{
				body.AddForce(direction * add, ForceMode.Acceleration);
			}
		}

		void UpdateAimIndicator()
		{
			var ray = new Ray(_camera.transform.position, _camera.transform.forward);
			var valid = Physics.Raycast(
					ray,
					out var hit,
					_config.MaxRange,
					_config.RayMask,
					QueryTriggerInteraction.Ignore)
				&& (hit.collider.GetComponentInParent<GrappleAnchor>() != null
					|| hit.collider.GetComponentInParent<GrapplePullable>() != null);

			if (valid == _lastAimValid)
			{
				return;
			}

			_lastAimValid = valid;
			_eventBus?.Publish(new GrappleAimChangedEvent(valid));
		}

		void UpdateRopeVisual(HookState hook)
		{
			if (hook == null || hook.Rope == null)
			{
				return;
			}

			if (!hook.Attached)
			{
				return;
			}

			hook.Rope.enabled = true;
			hook.Rope.positionCount = 2;
			hook.Rope.SetPosition(0, GetHookWorldPosition(hook));
			hook.Rope.SetPosition(1, hook.Anchor);
		}

		Vector3 GetHookWorldPosition(HookState hook)
		{
			if (_hookOrigin == null)
			{
				return transform.position + Vector3.up * 1.5f;
			}

			// Левый крюк вылетает из левой руки, правый — из правой.
			var side = hook != null && hook.Slot == 0 ? -0.28f : 0.28f;
			return _hookOrigin.position
				   + _hookOrigin.right * side
				   - _hookOrigin.up * 0.22f
				   + _hookOrigin.forward * 0.25f;
		}

		static void ShowRope(HookState hook)
		{
			if (hook?.Rope != null)
			{
				hook.Rope.enabled = true;
			}
		}

		static void HideRope(HookState hook)
		{
			if (hook?.Rope != null)
			{
				hook.Rope.enabled = false;
			}
		}

		sealed class HookState
		{
			public readonly int Slot;
			public readonly LineRenderer Rope;
			public bool Attached;
			public Vector3 Anchor;
			public Vector3 AnchorLocal;
			public Transform AnchorTransform;
			public GrapplePullable Pullable;
			public float ReelLength;
			public float CooldownRemaining;

			public HookState(int slot, LineRenderer rope)
			{
				Slot = slot;
				Rope = rope;
			}
		}
	}
}
