using GrappleGame.Architecture.Configs;
using GrappleGame.Architecture.DI;
using GrappleGame.Features.Combat;
using GrappleGame.Features.Grapple;
using GrappleGame.Features.Level;
using GrappleGame.Features.Player;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Zenject;
using Object = UnityEngine.Object;

namespace GrappleGame.EditorTools
{
	/// <summary>
	/// Генератор контента: слои, материалы, конфиги, префабы и три сцены.
	/// Запуск: Tools/GrappleGame/Generate Project
	/// </summary>
	public static class ProjectGenerator
	{
		[MenuItem("Tools/GrappleGame/Generate Project")]
		public static void GenerateAll()
		{
			Debug.Log("=== GrappleGame: генерация проекта началась ===");

			GeneratorUtil.EnsureAllFolders();
			EnsureLayers();

			NormalizeInputActions();
			AssetDatabase.ImportAsset(EditorPaths.InputActions);

			var yellow = GeneratorUtil.CreateLitMaterial(EditorPaths.YellowMaterial, GeneratorUtil.Yellow, 0.35f, 1.1f);
			var red = GeneratorUtil.CreateLitMaterial(EditorPaths.RedMaterial, GeneratorUtil.Red, 0.3f, 0.9f);
			var blue = GeneratorUtil.CreateLitMaterial(EditorPaths.BlueMaterial, GeneratorUtil.Blue, 0.55f, 0.15f);
			var green = GeneratorUtil.CreateLitMaterial(EditorPaths.GreenMaterial, GeneratorUtil.Green, 0.35f, 1.0f);
			var purple = GeneratorUtil.CreateLitMaterial(EditorPaths.PurpleMaterial, GeneratorUtil.Purple, 0.4f, 0.55f);
			var dark = GeneratorUtil.CreateLitMaterial(EditorPaths.DarkMaterial, GeneratorUtil.Dark, 0.25f, 0f);
			var rope = GeneratorUtil.CreateUnlitMaterial(EditorPaths.RopeMaterial, GeneratorUtil.Yellow);
			var frictionless = GeneratorUtil.CreateFrictionlessMaterial(EditorPaths.FrictionlessMaterial);
			var gravityZone = GeneratorUtil.CreateTransparentMaterial(EditorPaths.GravityZoneMaterial, GeneratorUtil.GravityZone);
			var accelerationZone = GeneratorUtil.CreateTransparentMaterial(EditorPaths.AccelerationZoneMaterial, GeneratorUtil.AccelerationZone);
			var pullable = GeneratorUtil.CreateLitMaterial(EditorPaths.PullableMaterial, GeneratorUtil.Pullable, 0.35f, 0.4f);
			var enemySmall = GeneratorUtil.CreateLitMaterial(EditorPaths.SmallEnemyMaterial, GeneratorUtil.EnemySmall, 0.3f, 0.6f);
			var enemyHeavy = GeneratorUtil.CreateLitMaterial(EditorPaths.HeavyEnemyMaterial, GeneratorUtil.EnemyHeavy, 0.3f, 0.5f);

			var playerConfig = CreatePlayerConfig();
			var grappleConfig = CreateGrappleConfig();
			var cameraConfig = CreateCameraConfig();
			var levelConfig = CreateLevelConfig();
			var enemyConfig = CreateEnemyConfig();

			var inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(EditorPaths.InputActions);
			if (inputActions == null)
			{
				Debug.LogError("Не найден ассет входных действий: " + EditorPaths.InputActions);
			}

			CreateGameplayPrefabs(yellow, red, blue, green, purple, dark, rope, frictionless, gravityZone, accelerationZone, pullable, enemySmall, enemyHeavy, enemyConfig);
			CreatePlayerPrefab(dark, rope, frictionless);
			CreateProjectContextPrefab(playerConfig, grappleConfig, cameraConfig, levelConfig, enemyConfig, inputActions);

			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();

			SceneBuilder.BuildAll(yellow, red, blue, green, dark);

			ConfigureBuildSettings();
			ConfigurePlayerSettings();

			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();

			Debug.Log("=== GrappleGame: генерация проекта завершена ===");
		}

		/// <summary>Приводит JSON входных действий к каноническому виду Unity.</summary>
		[MenuItem("Tools/GrappleGame/Normalize Input Actions")]
		public static void NormalizeInputActions()
		{
			NormalizeInputActionsAtPath(EditorPaths.InputActions);
		}

		/// <summary>Приводит шаблонные Project-wide Input Actions к каноническому виду Unity.</summary>
		[MenuItem("Tools/GrappleGame/Normalize Project Input Actions")]
		public static void NormalizeProjectInputActions()
		{
			NormalizeInputActionsAtPath(EditorPaths.Other + "/InputSystem_Actions.inputactions");
		}

		static void NormalizeInputActionsAtPath(string path)
		{
			if (!File.Exists(path))
			{
				Debug.LogError("Не найден файл входных действий: " + path);
				return;
			}

			var asset = InputActionAsset.FromJson(File.ReadAllText(path));
			File.WriteAllText(path, asset.ToJson());
			AssetDatabase.ImportAsset(path);
			Debug.Log("Входные действия приведены к каноническому виду: " + path);
		}

		static void EnsureLayers()
		{
			var tagManager = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
			if (tagManager == null || tagManager.Length == 0)
			{
				Debug.LogError("Не удалось открыть ProjectSettings/TagManager.asset");
				return;
			}

			var serialized = new SerializedObject(tagManager[0]);
			var layers = serialized.FindProperty("layers");
			if (layers == null)
			{
				Debug.LogError("Не найдено свойство layers в TagManager.");
				return;
			}

			SetLayer(layers, GameLayers.Player, "Player");
			SetLayer(layers, GameLayers.Grappleable, "Grappleable");
			SetLayer(layers, GameLayers.Hazard, "Hazard");
			SetLayer(layers, GameLayers.Finish, "Finish");
			SetLayer(layers, GameLayers.SlideSurface, "SlideSurface");
			SetLayer(layers, GameLayers.Enemy, "Enemy");

			serialized.ApplyModifiedPropertiesWithoutUndo();
			AssetDatabase.SaveAssets();
		}

		static void SetLayer(SerializedProperty layers, int index, string name)
		{
			if (index < 0 || index >= layers.arraySize)
			{
				return;
			}

			layers.GetArrayElementAtIndex(index).stringValue = name;
		}

		static PlayerConfig CreatePlayerConfig()
		{
			var config = ScriptableObject.CreateInstance<PlayerConfig>();
			config.Mass = 70f;
			config.Height = 1.8f;
			config.Radius = 0.35f;
			config.GroundMask = GameLayers.GroundMask;
			config.MoveAcceleration = 55f;
			config.MaxSpeed = 13f;
			config.AirControl = 0.42f;
			config.GroundBrake = 3f;
			config.JumpHeight = 1.8f;
			config.GravityMultiplier = 2.1f;
			config.TerminalVelocity = 55f;
			config.MaxHealth = 3;
			config.HitInvulnerability = 1.2f;
			config.RespawnDelay = 0.7f;
			return GeneratorUtil.SaveAsset(config, EditorPaths.PlayerConfig);
		}

		static GrappleConfig CreateGrappleConfig()
		{
			var config = ScriptableObject.CreateInstance<GrappleConfig>();
			config.MaxRange = 65f;
			config.RayMask = GameLayers.GrappleMask;
			config.PullAcceleration = 32f;
			config.RopeStiffness = 14f;
			config.ReelSpeed = 6f;
			config.MinRopeLength = 3f;
			config.RopeConstraint = 0.85f;
			config.HookCooldown = 1f;
			config.PullStrength = 1f;
			config.PullRampDuration = 0.35f;
			config.PullRampCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
			config.LowerSpeed = 6f;
			config.ObjectPullAcceleration = 45f;
			config.ObjectMaxSpeed = 14f;
			config.ObjectStopDistance = 2.5f;
			return GeneratorUtil.SaveAsset(config, EditorPaths.GrappleConfig);
		}

		static CameraConfig CreateCameraConfig()
		{
			var config = ScriptableObject.CreateInstance<CameraConfig>();
			config.MouseSensitivity = 0.11f;
			config.MinPitch = -85f;
			config.MaxPitch = 85f;
			config.FieldOfView = 75f;
			return GeneratorUtil.SaveAsset(config, EditorPaths.CameraConfig);
		}

		static LevelConfig CreateLevelConfig()
		{
			var config = ScriptableObject.CreateInstance<LevelConfig>();
			config.DisplayName = "Полигон 01";
			config.TargetTime = 150f;
			return GeneratorUtil.SaveAsset(config, EditorPaths.LevelConfig);
		}

		static EnemyConfig CreateEnemyConfig()
		{
			var config = ScriptableObject.CreateInstance<EnemyConfig>();
			config.KillSpeed = 12f;
			config.ContactDamage = 1;
			return GeneratorUtil.SaveAsset(config, EditorPaths.EnemyConfig);
		}

		static void CreateGameplayPrefabs(Material yellow, Material red, Material blue, Material green, Material purple, Material dark, Material rope, PhysicsMaterial frictionless, Material gravityZone, Material accelerationZone, Material pullable, Material enemySmall, Material enemyHeavy, EnemyConfig enemyConfig)
		{
			CreateAnchorPrefab(yellow);
			CreateDeathZonePrefab(red);
			CreateSlidingPlatformPrefab(blue, frictionless);
			CreateFinishPrefab(green);
			CreateMovingPlatformPrefab(purple);
			CreateRotatingPlatformPrefab(purple);
			CreateGravityZonePrefab(gravityZone);
			CreateAccelerationZonePrefab(accelerationZone);
			CreatePullableCratePrefab(pullable);
			CreateSmallEnemyPrefab(enemySmall, enemyConfig);
			CreateHeavyEnemyPrefab(enemyHeavy, enemyConfig);
			AssetDatabase.SaveAssets();
		}

		static void CreateAnchorPrefab(Material material)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			go.name = "GrappleAnchor";
			go.layer = GameLayers.Grappleable;
			go.transform.localScale = Vector3.one;
			go.GetComponent<MeshRenderer>().sharedMaterial = material;
			var collider = go.GetComponent<SphereCollider>();
			collider.radius = 0.5f;
			collider.isTrigger = false;
			go.AddComponent<GrappleAnchor>();

			GeneratorUtil.SavePrefab(go, EditorPaths.AnchorPrefab);
		}

		static void CreateDeathZonePrefab(Material material)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = "DeathZone";
			go.layer = GameLayers.Hazard;
			go.GetComponent<MeshRenderer>().sharedMaterial = material;
			var collider = go.GetComponent<BoxCollider>();
			collider.isTrigger = true;
			go.AddComponent<DeathZone>();

			GeneratorUtil.SavePrefab(go, EditorPaths.DeathZonePrefab);
		}

		static void CreateSlidingPlatformPrefab(Material material, PhysicsMaterial frictionless)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = "SlidingPlatform";
			go.layer = GameLayers.SlideSurface;
			go.GetComponent<MeshRenderer>().sharedMaterial = material;
			var collider = go.GetComponent<BoxCollider>();
			collider.sharedMaterial = frictionless;
			go.AddComponent<SlidingSurface>();

			GeneratorUtil.SavePrefab(go, EditorPaths.SlidingPlatformPrefab);
		}

		static void CreateFinishPrefab(Material material)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = "FinishZone";
			go.layer = GameLayers.Finish;
			go.transform.localScale = new Vector3(4f, 0.35f, 4f);
			go.GetComponent<MeshRenderer>().sharedMaterial = material;
			var collider = go.GetComponent<BoxCollider>();
			collider.isTrigger = true;
			go.AddComponent<FinishZone>();

			GeneratorUtil.SavePrefab(go, EditorPaths.FinishZonePrefab);
		}

		static void CreateMovingPlatformPrefab(Material material)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = "MovingPlatform";
			go.layer = 0;
			go.GetComponent<MeshRenderer>().sharedMaterial = material;

			var body = go.AddComponent<Rigidbody>();
			body.isKinematic = true;
			body.useGravity = false;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			go.AddComponent<MovingPlatform>();

			GeneratorUtil.SavePrefab(go, EditorPaths.MovingPlatformPrefab);
		}

		static void CreateRotatingPlatformPrefab(Material material)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = "RotatingPlatform";
			go.layer = 0;
			go.GetComponent<MeshRenderer>().sharedMaterial = material;

			var body = go.AddComponent<Rigidbody>();
			body.isKinematic = true;
			body.useGravity = false;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			go.AddComponent<RotatingPlatform>();

			GeneratorUtil.SavePrefab(go, EditorPaths.RotatingPlatformPrefab);
		}

		static void CreateGravityZonePrefab(Material material)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = "GravityZone";
			go.layer = 0;
			go.GetComponent<MeshRenderer>().sharedMaterial = material;

			var collider = go.GetComponent<BoxCollider>();
			collider.isTrigger = true;
			go.AddComponent<GravityZone>();

			GeneratorUtil.SavePrefab(go, EditorPaths.GravityZonePrefab);
		}

		static void CreateAccelerationZonePrefab(Material material)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = "AccelerationZone";
			go.layer = 0;
			go.GetComponent<MeshRenderer>().sharedMaterial = material;

			var collider = go.GetComponent<BoxCollider>();
			collider.isTrigger = true;
			go.AddComponent<AccelerationResetZone>();

			GeneratorUtil.SavePrefab(go, EditorPaths.AccelerationZonePrefab);
		}

		static void CreatePullableCratePrefab(Material material)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = "PullableCrate";
			go.layer = 0;
			go.transform.localScale = Vector3.one * 1.1f;
			go.GetComponent<MeshRenderer>().sharedMaterial = material;

			var body = go.AddComponent<Rigidbody>();
			body.mass = 6f;
			body.linearDamping = 0.4f;
			body.angularDamping = 0.6f;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			go.AddComponent<GrapplePullable>();

			GeneratorUtil.SavePrefab(go, EditorPaths.PullableCratePrefab);
		}

		static void CreateSmallEnemyPrefab(Material material, EnemyConfig config)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
			go.name = "EnemySmall";
			go.layer = GameLayers.Enemy;
			go.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			go.GetComponent<MeshRenderer>().sharedMaterial = material;

			var body = go.AddComponent<Rigidbody>();
			body.mass = 6f;
			body.useGravity = false;
			body.linearDamping = 1.2f;
			body.angularDamping = 2f;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

			var pullable = go.AddComponent<GrapplePullable>();
			GeneratorUtil.SetFloatField(pullable, "_stopDistance", 0.6f);

			var enemy = go.AddComponent<GrappleEnemy>();
			GeneratorUtil.SetEnumField(enemy, "_kind", (int)EnemyKind.Small);
			GeneratorUtil.SetObjectField(enemy, "_config", config);
			GeneratorUtil.SetObjectField(enemy, "_body", body);

			GeneratorUtil.SavePrefab(go, EditorPaths.SmallEnemyPrefab);
		}

		static void CreateHeavyEnemyPrefab(Material material, EnemyConfig config)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
			go.name = "EnemyHeavy";
			go.layer = GameLayers.Enemy;
			go.transform.localScale = new Vector3(1.3f, 1.2f, 1.3f);
			go.GetComponent<MeshRenderer>().sharedMaterial = material;
			go.AddComponent<GrappleAnchor>();

			var enemy = go.AddComponent<GrappleEnemy>();
			GeneratorUtil.SetEnumField(enemy, "_kind", (int)EnemyKind.Heavy);
			GeneratorUtil.SetObjectField(enemy, "_config", config);

			GeneratorUtil.SavePrefab(go, EditorPaths.HeavyEnemyPrefab);
		}

		static void CreatePlayerPrefab(Material dark, Material rope, PhysicsMaterial frictionless)
		{
			var root = new GameObject("Player");
			root.layer = GameLayers.Player;

			var body = root.AddComponent<Rigidbody>();
			body.mass = 70f;
			body.useGravity = false;
			body.constraints = RigidbodyConstraints.FreezeRotation;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			body.linearDamping = 0f;
			body.angularDamping = 0.05f;

			var capsule = root.AddComponent<CapsuleCollider>();
			capsule.height = 1.8f;
			capsule.radius = 0.35f;
			capsule.center = new Vector3(0f, 0.9f, 0f);
			capsule.sharedMaterial = frictionless;

			var controller = root.AddComponent<PlayerController>();
			var look = root.AddComponent<PlayerLook>();
			var gravity = root.AddComponent<PlayerGravity>();
			var grapple = root.AddComponent<GrappleController>();
			var respawner = root.AddComponent<PlayerRespawner>();
			root.AddComponent<PlayerHealth>();

			var cameraGo = new GameObject("PlayerCamera");
			cameraGo.transform.SetParent(root.transform, false);
			cameraGo.transform.localPosition = new Vector3(0f, 1.62f, 0f);
			cameraGo.tag = "MainCamera";
			var camera = cameraGo.AddComponent<Camera>();
			camera.fieldOfView = 75f;
			camera.nearClipPlane = 0.03f;
			camera.farClipPlane = 600f;
			camera.clearFlags = CameraClearFlags.Skybox;
			cameraGo.AddComponent<AudioListener>();

			CreateLauncher("LauncherLeft", cameraGo.transform, dark, new Vector3(-0.3f, -0.24f, 0.5f));
			CreateLauncher("LauncherRight", cameraGo.transform, dark, new Vector3(0.3f, -0.24f, 0.5f));

			var leftRope = CreateRope("RopeLeft", root.transform, rope);
			var rightRope = CreateRope("RopeRight", root.transform, rope);

			GeneratorUtil.SetObjectField(controller, "_rigidbody", body);
			GeneratorUtil.SetObjectField(controller, "_capsule", capsule);
			GeneratorUtil.SetObjectField(look, "_cameraTransform", cameraGo.transform);
			GeneratorUtil.SetObjectField(grapple, "_camera", camera);
			GeneratorUtil.SetObjectField(grapple, "_hookOrigin", cameraGo.transform);
			GeneratorUtil.SetObjectField(grapple, "_leftRope", leftRope);
			GeneratorUtil.SetObjectField(grapple, "_rightRope", rightRope);
			GeneratorUtil.SetObjectField(respawner, "_rigidbody", body);
			GeneratorUtil.SetObjectField(respawner, "_controller", controller);
			GeneratorUtil.SetObjectField(respawner, "_gravity", gravity);
			GeneratorUtil.SetObjectField(respawner, "_grapple", grapple);

			GeneratorUtil.SavePrefab(root, EditorPaths.PlayerPrefab);
		}

		static void CreateLauncher(string name, Transform parent, Material material, Vector3 localPosition)
		{
			var launcher = GameObject.CreatePrimitive(PrimitiveType.Cube);
			launcher.name = name;
			Object.DestroyImmediate(launcher.GetComponent<Collider>());
			launcher.transform.SetParent(parent, false);
			launcher.transform.localPosition = localPosition;
			launcher.transform.localScale = new Vector3(0.14f, 0.14f, 0.42f);
			launcher.layer = GameLayers.Player;
			launcher.GetComponent<MeshRenderer>().sharedMaterial = material;
		}

		static LineRenderer CreateRope(string name, Transform parent, Material material)
		{
			var go = new GameObject(name);
			go.layer = GameLayers.Player;
			go.transform.SetParent(parent, false);
			var line = go.AddComponent<LineRenderer>();
			line.sharedMaterial = material;
			line.useWorldSpace = true;
			line.positionCount = 2;
			line.startWidth = 0.045f;
			line.endWidth = 0.02f;
			line.numCapVertices = 4;
			line.alignment = LineAlignment.View;
			line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			line.receiveShadows = false;
			line.startColor = GeneratorUtil.Yellow;
			line.endColor = new Color(1f, 0.9f, 0.45f, 0.9f);
			line.enabled = false;
			return line;
		}

		static void CreateProjectContextPrefab(
			PlayerConfig playerConfig,
			GrappleConfig grappleConfig,
			CameraConfig cameraConfig,
			LevelConfig levelConfig,
			EnemyConfig enemyConfig,
			InputActionAsset inputActions)
		{
			var root = new GameObject("ProjectContext");
			var context = root.AddComponent<ProjectContext>();
			var installer = root.AddComponent<ProjectInstaller>();

			GeneratorUtil.SetBoolField(context, "_findSiblingMonoInstallers", true);
			GeneratorUtil.SetObjectField(installer, "_playerConfig", playerConfig);
			GeneratorUtil.SetObjectField(installer, "_grappleConfig", grappleConfig);
			GeneratorUtil.SetObjectField(installer, "_cameraConfig", cameraConfig);
			GeneratorUtil.SetObjectField(installer, "_levelConfig", levelConfig);
			GeneratorUtil.SetObjectField(installer, "_enemyConfig", enemyConfig);
			GeneratorUtil.SetObjectField(installer, "_inputActions", inputActions);

			GeneratorUtil.SavePrefab(root, EditorPaths.ProjectContextPrefab);
		}

		static void ConfigureBuildSettings()
		{
			EditorBuildSettings.scenes = new[]
			{
				new EditorBuildSettingsScene(EditorPaths.LoadingScene, true),
				new EditorBuildSettingsScene(EditorPaths.MenuScene, true),
				new EditorBuildSettingsScene(EditorPaths.LevelScene, true)
			};
		}

		static void ConfigurePlayerSettings()
		{
			PlayerSettings.productName = "Крюк и скольжение";
			PlayerSettings.companyName = "GrappleGame";
			PlayerSettings.defaultScreenWidth = 1920;
			PlayerSettings.defaultScreenHeight = 1080;
			PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
			PlayerSettings.colorSpace = ColorSpace.Linear;
		}

		/// <summary>Проверка, что всё сгенерировано (для batch-режима).</summary>
		[MenuItem("Tools/GrappleGame/Validate Project")]
		public static void ValidateProject()
		{
			var missing = string.Empty;
			Check(EditorPaths.PlayerPrefab, ref missing);
			Check(EditorPaths.AnchorPrefab, ref missing);
			Check(EditorPaths.DeathZonePrefab, ref missing);
			Check(EditorPaths.SlidingPlatformPrefab, ref missing);
			Check(EditorPaths.FinishZonePrefab, ref missing);
			Check(EditorPaths.MovingPlatformPrefab, ref missing);
			Check(EditorPaths.RotatingPlatformPrefab, ref missing);
			Check(EditorPaths.GravityZonePrefab, ref missing);
			Check(EditorPaths.AccelerationZonePrefab, ref missing);
			Check(EditorPaths.PullableCratePrefab, ref missing);
			Check(EditorPaths.SmallEnemyPrefab, ref missing);
			Check(EditorPaths.HeavyEnemyPrefab, ref missing);
			Check(EditorPaths.EnemyConfig, ref missing);
			Check(EditorPaths.ProjectContextPrefab, ref missing);
			Check(EditorPaths.LoadingScene, ref missing);
			Check(EditorPaths.MenuScene, ref missing);
			Check(EditorPaths.LevelScene, ref missing);

			if (string.IsNullOrEmpty(missing))
			{
				Debug.Log("GrappleGame validation: OK");
			}
			else
			{
				Debug.LogError("GrappleGame validation: отсутствуют " + missing);
			}
		}

		static void Check(string path, ref string missing)
		{
			if (AssetDatabase.LoadAssetAtPath<Object>(path) == null)
			{
				missing += path + "; ";
			}
		}
	}
}
