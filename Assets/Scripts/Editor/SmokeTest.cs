using System.Reflection;
using GrappleGame.Architecture.Configs;
using GrappleGame.Architecture.Core;
using GrappleGame.Architecture.Input;
using GrappleGame.Features.Combat;
using GrappleGame.Features.Grapple;
using GrappleGame.Features.Level;
using GrappleGame.Features.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Object = UnityEngine.Object;

namespace GrappleGame.EditorTools
{
	/// <summary>
	/// Автоматический смоук-тест в Play Mode.
	/// Режим 0: открыть уровень, подождать 5 секунд, проверить Zenject и игрока.
	/// Режим 1: открыть меню, нажать "играть" через SceneService, дождаться уровня.
	/// Режим 2: уровень + зацеп крюком + смерть/респавн.
	/// Режим 3: гравитационная зона (разворот на потолок) и зона сброса скорости.
	/// Режим 4: ослабление крюка по Q и притягивание предметов.
	/// Режим 5: здоровье, урон монстров, смерть врагов, барьер и восстановление.
	/// Запуск только из batch-режима.
	/// </summary>
	[InitializeOnLoad]
	public static class SmokeTest
	{
		const string PendingKey = "GG.Smoke.Pending";
		const string ModeKey = "GG.Smoke.Mode";
		const string PhaseKey = "GG.Smoke.Phase";
		const string InitKey = "GG.Smoke.Init";
		const string StartKey = "GG.Smoke.Start";
		const string ErrorsKey = "GG.Smoke.Errors";
		const string DetailsKey = "GG.Smoke.Details";
		const string GrappleYKey = "GG.Smoke.GrappleY";
		const string PullYKey = "GG.Smoke.PullY";
		const string PullReelKey = "GG.Smoke.PullReel";
		const string PullLoweringKey = "GG.Smoke.PullLowering";
		const string PullDistanceKey = "GG.Smoke.PullDistance";

		static SmokeTest()
		{
			if (!SessionState.GetBool(PendingKey, false))
			{
				return;
			}

			Debug.Log("[SMOKE] static ctor, pending, phase=" + SessionState.GetInt(PhaseKey, 0));
			Application.logMessageReceived += OnLog;
			EditorApplication.update += Update;
		}

		static void SetPhase(int phase)
		{
			Debug.Log("[SMOKE] phase -> " + phase);
			SessionState.SetInt(PhaseKey, phase);
		}

		public static void Run()
		{
			StartTest(EditorPaths.LevelScene, 0);
		}

		public static void RunFlow()
		{
			StartTest(EditorPaths.MenuScene, 1);
		}

		public static void RunMechanics()
		{
			StartTest(EditorPaths.LevelScene, 2);
		}

		public static void RunZones()
		{
			StartTest(EditorPaths.LevelScene, 3);
		}

		public static void RunPull()
		{
			StartTest(EditorPaths.LevelScene, 4);
		}

		public static void RunCombat()
		{
			StartTest(EditorPaths.LevelScene, 5);
		}

		static float _nextLogTime;

		static void StartTest(string scenePath, int mode)
		{
			Debug.Log($"[SMOKE] start scene={scenePath} mode={mode}");
			SessionState.SetBool(PendingKey, true);
			SessionState.SetInt(ModeKey, mode);
			SetPhase(0);
			SessionState.SetFloat(InitKey, (float)EditorApplication.timeSinceStartup);
			SessionState.SetInt(ErrorsKey, 0);
			SessionState.SetString(DetailsKey, string.Empty);

			EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
			EditorApplication.isPlaying = true;
		}

		static void OnLog(string condition, string stackTrace, LogType type)
		{
			if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert)
			{
				return;
			}

			var count = SessionState.GetInt(ErrorsKey, 0) + 1;
			SessionState.SetInt(ErrorsKey, count);
			if (count == 1)
			{
				SessionState.SetString(DetailsKey, condition + "\n" + stackTrace);
			}
		}

		static void Update()
		{
			try
			{
				UpdateInternal();
			}
			catch (System.Exception exception)
			{
				Fail("Исключение в смоук-тесте: " + exception);
			}
		}

		static void UpdateInternal()
		{
			var now = EditorApplication.timeSinceStartup;
			var phase = SessionState.GetInt(PhaseKey, 0);
			var mode = SessionState.GetInt(ModeKey, 0);

			if (phase != 2 && phase != 3
				&& now - SessionState.GetFloat(InitKey, (float)now) > 120f)
			{
				Fail($"Смоук-тест завис на фазе {phase} дольше 120 секунд.");
				return;
			}

			if (phase == 0)
			{
				if (EditorApplication.isPlaying)
				{
					SessionState.SetFloat(StartKey, (float)now);
					SetPhase(mode == 0 ? 1 : mode == 1 ? 4 : mode == 2 ? 11 : mode == 3 ? 20 : mode == 4 ? 30 : 40);
				}
				else if (now - SessionState.GetFloat(InitKey, (float)now) > 30f)
				{
					Fail("Play Mode не запустился за 30 секунд.");
				}

				return;
			}

			if (phase == 1)
			{
				if (!EditorApplication.isPlaying)
				{
					Fail("Play Mode завершился неожиданно.");
					return;
				}

				if (now - SessionState.GetFloat(StartKey, (float)now) < 5f)
				{
					return;
				}

				if (!CheckBasic(out var message))
				{
					Fail(message);
				}
				else
				{
					Succeed(message);
				}

				return;
			}

			if (phase == 4)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 3f)
				{
					return;
				}

				var scenes = ProjectContext.Instance.Container.Resolve<SceneService>();
				if (scenes == null)
				{
					Fail("Не удалось получить SceneService из ProjectContext.");
					return;
				}

				scenes.LoadLevel();
				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(5);
				return;
			}

			if (phase == 5)
			{
				if (SceneManager.GetActiveScene().name == SceneNames.Level)
				{
					SessionState.SetFloat(StartKey, (float)now);
					SetPhase(6);
					return;
				}

				if (now - SessionState.GetFloat(StartKey, (float)now) > 20f)
				{
					Fail("Переход меню -> загрузка -> уровень не произошёл за 20 секунд.");
				}

				return;
			}

			if (phase == 6)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 4f)
				{
					return;
				}

				FinishBasic();
				return;
			}

			if (phase == 11)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 5f)
				{
					return;
				}

				if (!CheckBasic(out var message))
				{
					Fail(message);
					return;
				}

				if (!TryAttachHook(out var attachError))
				{
					Fail(attachError);
					return;
				}

				// Тяга включается только по E. Эмулируем зажатую клавишу,
				// иначе игрок просто повиснет на тросе и не поднимется.
				var input = ProjectContext.Instance.Container.Resolve<IInputHandler>();
				var pull = GetBoolEvent(input, "BoostHeld");
				if (pull == null)
				{
					Fail("Событие BoostHeld не найдено у InputHandler.");
					return;
				}

				pull(true);

				var player = Object.FindFirstObjectByType<PlayerController>();
				SessionState.SetFloat(GrappleYKey, player != null ? player.transform.position.y : 0f);
				SessionState.SetFloat(StartKey, (float)now);
				_nextLogTime = 0f;
				SetPhase(12);
				return;
			}

			if (phase == 12)
			{
				LogGrappleState(now);

				if (now - SessionState.GetFloat(StartKey, (float)now) < 4f)
				{
					return;
				}

				var player = Object.FindFirstObjectByType<PlayerController>();
				var grapple = Object.FindFirstObjectByType<GrappleController>();
				var startY = SessionState.GetFloat(GrappleYKey, 0f);
				var rise = player != null ? player.transform.position.y - startY : 0f;

				GetBoolEvent(
					ProjectContext.Instance.Container.Resolve<IInputHandler>(),
					"BoostHeld")?.Invoke(false);

				if (player == null || grapple == null || rise < 0.25f)
				{
					Fail($"Крюк не подтянул игрока: rise={rise:F2}.");
					return;
				}

				grapple.ReleaseAll();

				if (grapple.GetCooldown01(0) > 0.5f)
				{
					Fail($"Перезарядка крюка не началась после отпускания: {grapple.GetCooldown01(0):F2}.");
					return;
				}

				SessionState.SetFloat(GrappleYKey, rise);

				var respawner = Object.FindFirstObjectByType<PlayerRespawner>();
				if (respawner == null)
				{
					Fail("На уровне не найден PlayerRespawner.");
					return;
				}

				respawner.Kill();
				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(13);
				return;
			}

			if (phase == 13)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 2.5f)
				{
					return;
				}

				var respawner = Object.FindFirstObjectByType<PlayerRespawner>();
				var spawn = Object.FindFirstObjectByType<RespawnPoint>();
				var player = Object.FindFirstObjectByType<PlayerController>();
				var grapple = Object.FindFirstObjectByType<GrappleController>();
				var rise = SessionState.GetFloat(GrappleYKey, 0f);

				if (respawner == null || spawn == null || player == null || grapple == null)
				{
					Fail("Не найдены компоненты респавна.");
					return;
				}

				if (grapple.GetCooldown01(0) < 0.9f)
				{
					Fail($"Крюк не перезарядился за 2,5 секунды: {grapple.GetCooldown01(0):F2}.");
					return;
				}

				var distance = Vector3.Distance(player.transform.position, spawn.transform.position);
				if (respawner.IsDead || respawner.Deaths < 1 || distance > 1.5f)
				{
					Fail($"Респавн не сработал: dead={respawner.IsDead} deaths={respawner.Deaths} dist={distance:F2}.");
					return;
				}

				if (!CheckBasic(out var message))
				{
					Fail(message);
					return;
				}

				Succeed(message + $" grappleRise={rise:F2} respawnDist={distance:F2} deaths={respawner.Deaths}");
			}

			if (phase == 20)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 4f)
				{
					return;
				}

				var player = Object.FindFirstObjectByType<PlayerController>();
				var body = player != null ? player.Body : null;
				if (player == null || body == null)
				{
					Fail("Не найден игрок для проверки гравитационной зоны.");
					return;
				}

				body.isKinematic = false;
				body.linearVelocity = Vector3.zero;
				body.angularVelocity = Vector3.zero;
				body.position = new Vector3(14f, 1.2f, 0f);
				Physics.SyncTransforms();

				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(21);
				return;
			}

			if (phase == 21)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 3f)
				{
					return;
				}

				var errors = SessionState.GetInt(ErrorsKey, 0);
				var details = SessionState.GetString(DetailsKey, string.Empty);
				if (errors > 0)
				{
					Fail("Ошибки во время проверки зон:\n" + details);
					return;
				}

				var gravity = Object.FindFirstObjectByType<PlayerGravity>();
				var player = Object.FindFirstObjectByType<PlayerController>();
				var acceleration = Object.FindFirstObjectByType<AccelerationResetZone>();

				if (gravity == null || player == null)
				{
					Fail("Не найдены PlayerGravity или PlayerController.");
					return;
				}

				if (gravity.TargetUp.y > -0.9f)
				{
					Fail($"Гравитационная зона не сработала: targetUp={gravity.TargetUp}.");
					return;
				}

				var height = player.transform.position.y;
				if (height < 4.5f)
				{
					Fail($"Игрок не поднялся к потолку: y={height:F2}.");
					return;
				}

				if (gravity.Up.y > -0.9f)
				{
					Fail($"Игрок не развернулся: up={gravity.Up}.");
					return;
				}

				if (acceleration == null)
				{
					Fail("На уровне нет AccelerationResetZone.");
					return;
				}

				var body = player.Body;
				if (body == null)
				{
					Fail("У игрока нет Rigidbody.");
					return;
				}

				// Проверяем зону сброса скорости в контролируемых условиях.
				gravity.ResetToDefault();
				player.enabled = false;
				body.isKinematic = false;
				body.linearVelocity = Vector3.zero;
				body.angularVelocity = Vector3.zero;
				body.rotation = Quaternion.identity;
				body.position = new Vector3(0f, 9.2f, 57.5f);
				Physics.SyncTransforms();
				body.linearVelocity = new Vector3(0f, 0f, 8f);

				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(22);
				return;
			}

			if (phase == 22)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 0.6f)
				{
					return;
				}

				var errors = SessionState.GetInt(ErrorsKey, 0);
				var details = SessionState.GetString(DetailsKey, string.Empty);
				if (errors > 0)
				{
					Fail("Ошибки во время проверки зоны скорости:\n" + details);
					return;
				}

				var player = Object.FindFirstObjectByType<PlayerController>();
				var gravity = Object.FindFirstObjectByType<PlayerGravity>();
				var body = player != null ? player.Body : null;
				if (player == null || gravity == null || body == null)
				{
					Fail("Не найдены компоненты для проверки зоны скорости.");
					return;
				}

				var speed = body.linearVelocity.magnitude;
				if (speed > 6f)
				{
					Fail($"Зона не погасила скорость: speed={speed:F2}.");
					return;
				}

				var input = ProjectContext.Instance.Container.Resolve<IInputHandler>();
				var config = ProjectContext.Instance.Container.Resolve<GrappleConfig>();
				var grapple = Object.FindFirstObjectByType<GrappleController>();
				if (input == null || config == null || grapple == null)
				{
					Fail("Не найдены InputHandler, GrappleConfig или GrappleController.");
					return;
				}

				if (config.PullStrength <= 0f)
				{
					Fail($"Сила подтягивания в конфиге должна быть больше нуля: {config.PullStrength:F2}.");
					return;
				}

				var pullStart = config.EvaluatePullStrength(0f);
				var pullMid = config.EvaluatePullStrength(0.5f);
				var pullEnd = config.EvaluatePullStrength(1f);
				if (Mathf.Abs(pullStart) > 0.02f
					|| pullMid <= pullStart + 0.02f
					|| pullMid >= pullEnd - 0.02f
					|| Mathf.Abs(pullEnd - config.PullStrength) > 0.02f)
				{
					Fail($"Кривая подтягивания не сглаживает разгон: start={pullStart:F2} mid={pullMid:F2} end={pullEnd:F2}.");
					return;
				}

				var boostEvent = input.GetType().GetField("BoostHeld", BindingFlags.Instance | BindingFlags.NonPublic);
				var boostDelegate = boostEvent != null ? boostEvent.GetValue(input) as System.Action<bool> : null;
				if (boostDelegate == null)
				{
					Fail("Событие BoostHeld не найдено у InputHandler.");
					return;
				}

				var leftField = typeof(GrappleController).GetField("_left", BindingFlags.Instance | BindingFlags.NonPublic);
				var left = leftField?.GetValue(grapple);
				var attachedField = left?.GetType().GetField("Attached", BindingFlags.Instance | BindingFlags.Public);
				if (attachedField == null)
				{
					Fail("Не удалось получить состояние крюка для проверки подтягивания.");
					return;
				}

				var wasAttached = (bool)attachedField.GetValue(left);
				attachedField.SetValue(left, true);
				boostDelegate(true);
				var pulling = grapple.IsPulling;
				boostDelegate(false);
				var idle = grapple.IsPulling;
				attachedField.SetValue(left, wasAttached);

				if (!pulling || idle)
				{
					Fail($"Подтягивание по E не работает: pulling={pulling} idle={idle}.");
					return;
				}

				Succeed($"velocityAfter={speed:F2} pull={config.PullStrength:F2} mid={pullMid:F2}");
			}

			if (phase == 30)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 5f)
				{
					return;
				}

				if (!CheckBasic(out var message))
				{
					Fail(message);
					return;
				}

				var player = Object.FindFirstObjectByType<PlayerController>();
				var body = player != null ? player.Body : null;
				var grapple = Object.FindFirstObjectByType<GrappleController>();
				if (player == null || body == null || grapple == null)
				{
					Fail("Не найдены игрок или крюки для проверки Q.");
					return;
				}

				// Подвешиваем игрока в воздухе под якорем: так видно опускание по Q.
				player.enabled = false;
				grapple.ReleaseAll();
				body.isKinematic = false;
				body.useGravity = true;
				body.linearVelocity = Vector3.zero;
				body.angularVelocity = Vector3.zero;
				body.rotation = Quaternion.identity;
				body.position = new Vector3(0.3f, 4f, 27f);
				player.transform.SetPositionAndRotation(new Vector3(0.3f, 4f, 27f), Quaternion.identity);
				Physics.SyncTransforms();

				if (!TryAttachHook(out var attachError))
				{
					Fail(attachError);
					return;
				}

				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(31);
				return;
			}

			if (phase == 31)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 1.2f)
				{
					return;
				}

				var player = Object.FindFirstObjectByType<PlayerController>();
				var grapple = Object.FindFirstObjectByType<GrappleController>();
				var input = ProjectContext.Instance.Container.Resolve<IInputHandler>();
				var hook = GetLeftHook(grapple);
				if (player == null || grapple == null || input == null || hook == null)
				{
					Fail("Не найдены компоненты для проверки Q.");
					return;
				}

				SessionState.SetFloat(PullYKey, player.transform.position.y);
				SessionState.SetFloat(PullReelKey, GetHookReel(hook));

				var lower = GetBoolEvent(input, "LowerHeld");
				if (lower == null)
				{
					Fail("Событие LowerHeld не найдено у InputHandler.");
					return;
				}

				lower(true);
				SessionState.SetBool(PullLoweringKey, grapple.IsLowering);
				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(32);
				return;
			}

			if (phase == 32)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 1.2f)
				{
					return;
				}

				var input = ProjectContext.Instance.Container.Resolve<IInputHandler>();
				var player = Object.FindFirstObjectByType<PlayerController>();
				var grapple = Object.FindFirstObjectByType<GrappleController>();
				var hook = GetLeftHook(grapple);
				var lower = GetBoolEvent(input, "LowerHeld");
				if (input == null || player == null || grapple == null || hook == null || lower == null)
				{
					Fail("Не найдены компоненты для проверки Q.");
					return;
				}

				lower(false);

				var lowering = SessionState.GetBool(PullLoweringKey, false);
				var yBefore = SessionState.GetFloat(PullYKey, 0f);
				var yAfter = player.transform.position.y;
				var reelBefore = SessionState.GetFloat(PullReelKey, 0f);
				var reelAfter = GetHookReel(hook);

				if (!lowering || yAfter > yBefore - 1f || reelAfter < reelBefore + 1f)
				{
					Fail($"Q не опускает игрока: lowering={lowering} y={yBefore:F2}->{yAfter:F2} reel={reelBefore:F2}->{reelAfter:F2}.");
					return;
				}

				var crate = FindCrate();

				var body = player.Body;
				if (crate == null || body == null || crate.Body == null)
				{
					Fail("На уровне нет притягиваемого предмета.");
					return;
				}

				grapple.ReleaseAll();

				body.isKinematic = true;
				body.useGravity = false;
				body.linearVelocity = Vector3.zero;
				body.angularVelocity = Vector3.zero;
				body.position = new Vector3(-4f, 1.1f, 4.5f);
				player.transform.SetPositionAndRotation(new Vector3(-4f, 1.1f, 4.5f), Quaternion.identity);
				Physics.SyncTransforms();

				var attachedField = hook.GetType().GetField("Attached", BindingFlags.Instance | BindingFlags.Public);
				var pullableField = hook.GetType().GetField("Pullable", BindingFlags.Instance | BindingFlags.Public);
				var anchorField = hook.GetType().GetField("Anchor", BindingFlags.Instance | BindingFlags.Public);
				var anchorLocalField = hook.GetType().GetField("AnchorLocal", BindingFlags.Instance | BindingFlags.Public);
				var anchorTransformField = hook.GetType().GetField("AnchorTransform", BindingFlags.Instance | BindingFlags.Public);
				var reelField = hook.GetType().GetField("ReelLength", BindingFlags.Instance | BindingFlags.Public);
				if (attachedField == null || pullableField == null || anchorField == null
					|| anchorLocalField == null || anchorTransformField == null || reelField == null)
				{
					Fail("Не удалось подготовить крюк для проверки предмета.");
					return;
				}

				attachedField.SetValue(hook, true);
				pullableField.SetValue(hook, crate);
				anchorTransformField.SetValue(hook, crate.transform);
				anchorLocalField.SetValue(hook, Vector3.zero);
				anchorField.SetValue(hook, crate.transform.position);
				reelField.SetValue(hook, Vector3.Distance(player.transform.position, crate.transform.position));

				SessionState.SetFloat(
					PullDistanceKey,
					Vector3.Distance(crate.Body.worldCenterOfMass, body.worldCenterOfMass));
				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(33);
				return;
			}

			if (phase == 33)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 1f)
				{
					return;
				}

				var errors = SessionState.GetInt(ErrorsKey, 0);
				var details = SessionState.GetString(DetailsKey, string.Empty);
				if (errors > 0)
				{
					Fail("Ошибки во время проверки предмета:\n" + details);
					return;
				}

				var player = Object.FindFirstObjectByType<PlayerController>();
				var crate = FindCrate();

				var body = player != null ? player.Body : null;
				if (crate == null || body == null || crate.Body == null)
				{
					Fail("Не найдены предмет или игрок для проверки притяжения.");
					return;
				}

				var distanceBefore = SessionState.GetFloat(PullDistanceKey, 0f);
				var distanceAfter = Vector3.Distance(crate.Body.worldCenterOfMass, body.worldCenterOfMass);
				if (distanceAfter > distanceBefore - 1f)
				{
					Fail($"Предмет не притянулся: distance={distanceBefore:F2}->{distanceAfter:F2}.");
					return;
				}

				Succeed($"crateDistance={distanceBefore:F2}->{distanceAfter:F2}");
			}

			if (phase == 40)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 5f)
				{
					return;
				}

				if (!CheckBasic(out var message))
				{
					Fail(message);
					return;
				}

				var health = Object.FindFirstObjectByType<PlayerHealth>();
				var gate = Object.FindFirstObjectByType<KillGate>();
				var enemies = Object.FindObjectsByType<GrappleEnemy>(FindObjectsInactive.Include, FindObjectsSortMode.None);
				if (health == null || gate == null || enemies == null || enemies.Length < 3)
				{
					Fail($"Не найдены здоровье, барьер или монстры: health={(health != null)} gate={(gate != null)} enemies={(enemies != null ? enemies.Length : 0)}.");
					return;
				}

				if (health.Max < 2 || health.Current != health.Max)
				{
					Fail($"Здоровье на старте неверно: {health.Current}/{health.Max}.");
					return;
				}

				if (gate.IsOpen)
				{
					Fail("Барьер открыт, хотя монстры живы.");
					return;
				}

				var maxHealth = health.Max;
				health.ApplyDamage(1);
				var afterFirst = health.Current;
				health.ApplyDamage(1);
				var afterSecond = health.Current;
				if (afterFirst != maxHealth - 1 || afterSecond != maxHealth - 1)
				{
					Fail($"Урон или неуязвимость работают неверно: first={afterFirst} second={afterSecond} max={maxHealth}.");
					return;
				}

				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(41);
				return;
			}

			if (phase == 41)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 1.4f)
				{
					return;
				}

				var health = Object.FindFirstObjectByType<PlayerHealth>();
				var respawner = Object.FindFirstObjectByType<PlayerRespawner>();
				var enemies = Object.FindObjectsByType<GrappleEnemy>(FindObjectsInactive.Include, FindObjectsSortMode.None);
				if (health == null || respawner == null || enemies == null || enemies.Length < 3)
				{
					Fail("Не найдены компоненты боя для проверки урона.");
					return;
				}

				if (health.Current != health.Max - 1)
				{
					Fail($"Здоровье изменилось без урона: {health.Current}/{health.Max}.");
					return;
				}

				for (var i = 0; i < enemies.Length; i++)
				{
					enemies[i]?.Die();
				}

				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(42);
				return;
			}

			if (phase == 42)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 0.3f)
				{
					return;
				}

				var gate = Object.FindFirstObjectByType<KillGate>();
				var respawner = Object.FindFirstObjectByType<PlayerRespawner>();
				var enemies = Object.FindObjectsByType<GrappleEnemy>(FindObjectsInactive.Include, FindObjectsSortMode.None);
				if (gate == null || respawner == null || enemies == null || enemies.Length < 3)
				{
					Fail("Не найдены барьер или монстры после убийства.");
					return;
				}

				var dead = 0;
				for (var i = 0; i < enemies.Length; i++)
				{
					if (enemies[i] != null && enemies[i].IsDead)
					{
						dead++;
					}
				}

				if (dead != enemies.Length || !gate.IsOpen)
				{
					Fail($"Барьер не открылся после зачистки: dead={dead}/{enemies.Length} open={gate.IsOpen}.");
					return;
				}

				respawner.Kill();
				SessionState.SetFloat(StartKey, (float)now);
				SetPhase(43);
				return;
			}

			if (phase == 43)
			{
				if (now - SessionState.GetFloat(StartKey, (float)now) < 2f)
				{
					return;
				}

				var respawner = Object.FindFirstObjectByType<PlayerRespawner>();
				var health = Object.FindFirstObjectByType<PlayerHealth>();
				var gate = Object.FindFirstObjectByType<KillGate>();
				var enemies = Object.FindObjectsByType<GrappleEnemy>(FindObjectsInactive.Include, FindObjectsSortMode.None);
				if (respawner == null || health == null || gate == null || enemies == null)
				{
					Fail("Не найдены компоненты после возрождения.");
					return;
				}

				if (respawner.IsDead || respawner.Deaths < 1)
				{
					Fail($"Возрождение не произошло: dead={respawner.IsDead} deaths={respawner.Deaths}.");
					return;
				}

				if (health.Current != health.Max)
				{
					Fail($"Здоровье не восстановилось: {health.Current}/{health.Max}.");
					return;
				}

				var alive = 0;
				for (var i = 0; i < enemies.Length; i++)
				{
					if (enemies[i] != null && !enemies[i].IsDead && enemies[i].gameObject.activeInHierarchy)
					{
						alive++;
					}
				}

				if (alive != enemies.Length || gate.IsOpen)
				{
					Fail($"Монстры или барьер не восстановились: alive={alive}/{enemies.Length} open={gate.IsOpen}.");
					return;
				}

				Succeed($"health={health.Current}/{health.Max} enemies={alive} deaths={respawner.Deaths} gateClosed={!gate.IsOpen}");
			}
		}

		static GrapplePullable FindCrate()
		{
			// Мелкие монстры тоже притягиваются, но в тесте предмета
			// нужен именно ящик, иначе он погибнет от столкновения.
			var pullables = Object.FindObjectsByType<GrapplePullable>(FindObjectsSortMode.None);
			foreach (var candidate in pullables)
			{
				if (candidate != null && candidate.GetComponent<GrappleEnemy>() == null)
				{
					return candidate;
				}
			}

			return null;
		}

		static void FinishBasic()
		{
			if (!CheckBasic(out var message))
			{
				Fail(message);
				return;
			}

			Succeed(message);
		}

		static void LogGrappleState(double now)
		{
			if (now < _nextLogTime)
			{
				return;
			}

			_nextLogTime = (float)now + 0.5f;

			var player = Object.FindFirstObjectByType<PlayerController>();
			var grapple = Object.FindFirstObjectByType<GrappleController>();
			if (player == null || grapple == null)
			{
				Debug.Log("[SMOKE] нет игрока или GrappleController");
				return;
			}

			var body = player.Body;
			var velocity = body != null ? body.linearVelocity : Vector3.zero;
			var leftField = typeof(GrappleController).GetField("_left", BindingFlags.Instance | BindingFlags.NonPublic);
			var left = leftField?.GetValue(grapple);
			var reelField = left?.GetType().GetField("ReelLength", BindingFlags.Instance | BindingFlags.Public);
			var anchorField = left?.GetType().GetField("Anchor", BindingFlags.Instance | BindingFlags.Public);
			var reel = reelField != null ? (float)reelField.GetValue(left) : 0f;
			var anchor = anchorField != null ? (Vector3)anchorField.GetValue(left) : Vector3.zero;
			var position = player.transform.position;
			var center = body != null ? body.worldCenterOfMass : position;
			var toAnchor = anchor - center;

			Debug.Log(
				$"[SMOKE] pos=({position.x:F2},{position.y:F2},{position.z:F2}) " +
				$"vel=({velocity.x:F2},{velocity.y:F2},{velocity.z:F2}) " +
				$"grounded={player.IsGrounded} hooked={grapple.HasAnyHook} reel={reel:F2} " +
				$"anchor=({anchor.x:F2},{anchor.y:F2},{anchor.z:F2}) " +
				$"center=({center.x:F2},{center.y:F2},{center.z:F2}) " +
				$"toAnchor=({toAnchor.x:F2},{toAnchor.y:F2},{toAnchor.z:F2}) " +
				$"kinematic={(body != null && body.isKinematic)} constraints={(body != null ? body.constraints.ToString() : "?")}");
		}

		static bool TryAttachHook(out string error)
		{
			error = null;
			var grapple = Object.FindFirstObjectByType<GrappleController>();
			var camera = Camera.main;
			if (grapple == null || camera == null)
			{
				error = "Не найдены GrappleController или камера.";
				return false;
			}

			var anchors = Object.FindObjectsByType<GrappleAnchor>(FindObjectsSortMode.None);
			if (anchors == null || anchors.Length == 0)
			{
				error = "На уровне нет GrappleAnchor.";
				return false;
			}

			GrappleAnchor nearest = null;
			var best = float.MaxValue;
			foreach (var anchor in anchors)
			{
				var distance = Vector3.Distance(camera.transform.position, anchor.transform.position);
				if (distance < best)
				{
					best = distance;
					nearest = anchor;
				}
			}

			var direction = nearest.transform.position - camera.transform.position;
			camera.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);

			var leftField = typeof(GrappleController).GetField("_left", BindingFlags.Instance | BindingFlags.NonPublic);
			var tryAttach = typeof(GrappleController).GetMethod("TryAttach", BindingFlags.Instance | BindingFlags.NonPublic);
			var hook = leftField?.GetValue(grapple);
			if (hook == null || tryAttach == null)
			{
				error = "Не удалось получить состояние крюка через рефлексию.";
				return false;
			}

			tryAttach.Invoke(grapple, new[] { hook });

			if (!grapple.HasAnyHook)
			{
				error = "Крюк не зацепился за ближайший якорь.";
				return false;
			}

			return true;
		}

		static object GetLeftHook(GrappleController grapple)
		{
			if (grapple == null)
			{
				return null;
			}

			var field = typeof(GrappleController).GetField("_left", BindingFlags.Instance | BindingFlags.NonPublic);
			return field?.GetValue(grapple);
		}

		static float GetHookReel(object hook)
		{
			if (hook == null)
			{
				return 0f;
			}

			var field = hook.GetType().GetField("ReelLength", BindingFlags.Instance | BindingFlags.Public);
			return field != null ? (float)field.GetValue(hook) : 0f;
		}

		static System.Action<bool> GetBoolEvent(object target, string name)
		{
			if (target == null)
			{
				return null;
			}

			var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
			return field?.GetValue(target) as System.Action<bool>;
		}

		static bool CheckBasic(out string message)
		{
			var errors = SessionState.GetInt(ErrorsKey, 0);
			var details = SessionState.GetString(DetailsKey, string.Empty);
			var player = Object.FindFirstObjectByType<PlayerController>();
			var gameplay = Object.FindFirstObjectByType<GameplayController>();
			var hasContext = ProjectContext.HasInstance;
			var y = player != null ? player.transform.position.y : float.NaN;
			var scene = SceneManager.GetActiveScene().name;

			var inputReady = false;
			if (hasContext)
			{
				try
				{
					var input = ProjectContext.Instance.Container.Resolve<InputHandler>();
					inputReady = input != null && input.IsReady;
				}
				catch
				{
					inputReady = false;
				}
			}

			message =
				$"scene={scene} ctx={hasContext} player={(player != null)} y={y:F2} " +
				$"gameplay={(gameplay != null)} input={inputReady} errors={errors}";

			if (errors > 0)
			{
				message += "\nПЕРВАЯ ОШИБКА:\n" + details;
			}

			return errors == 0
				   && hasContext
				   && scene == SceneNames.Level
				   && player != null
				   && gameplay != null
				   && inputReady
				   && !float.IsNaN(y)
				   && y > -1f
				   && y < 3f;
		}

		static void Succeed(string message)
		{
			SessionState.SetBool(PendingKey, false);
			Debug.Log("[SMOKE] OK " + message);
			EditorApplication.Exit(0);
		}

		static void Fail(string message)
		{
			SessionState.SetBool(PendingKey, false);
			var details = SessionState.GetString(DetailsKey, string.Empty);
			Debug.LogError("[SMOKE] FAILED " + message + (string.IsNullOrEmpty(details) ? string.Empty : "\n" + details));
			EditorApplication.Exit(1);
		}
	}
}
