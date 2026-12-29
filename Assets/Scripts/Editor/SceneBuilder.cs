using GrappleGame.Architecture.Core;
using GrappleGame.Architecture.DI;
using GrappleGame.Features.Combat;
using GrappleGame.Features.Level;
using GrappleGame.Features.Player;
using GrappleGame.Features.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;
using Object = UnityEngine.Object;

namespace GrappleGame.EditorTools
{
	/// <summary>Сборка трёх сцен: загрузка, меню, уровень.</summary>
	public static class SceneBuilder
	{
		static GameObject _platformPrefab;
		static GameObject _anchorPrefab;
		static GameObject _deathZonePrefab;
		static GameObject _finishPrefab;
		static GameObject _movingPlatformPrefab;
		static GameObject _rotatingPlatformPrefab;
		static GameObject _gravityZonePrefab;
		static GameObject _accelerationZonePrefab;
		static GameObject _pullableCratePrefab;
		static GameObject _smallEnemyPrefab;
		static GameObject _heavyEnemyPrefab;
		static GameObject _playerPrefab;
		static Material _darkMaterial;
		static Material _hazardMaterial;

		public static void BuildAll(Material yellow, Material red, Material blue, Material green, Material dark)
		{
			_darkMaterial = dark;
			_hazardMaterial = red;
			_platformPrefab = LoadPrefab(EditorPaths.SlidingPlatformPrefab);
			_anchorPrefab = LoadPrefab(EditorPaths.AnchorPrefab);
			_deathZonePrefab = LoadPrefab(EditorPaths.DeathZonePrefab);
			_finishPrefab = LoadPrefab(EditorPaths.FinishZonePrefab);
			_movingPlatformPrefab = LoadPrefab(EditorPaths.MovingPlatformPrefab);
			_rotatingPlatformPrefab = LoadPrefab(EditorPaths.RotatingPlatformPrefab);
			_gravityZonePrefab = LoadPrefab(EditorPaths.GravityZonePrefab);
			_accelerationZonePrefab = LoadPrefab(EditorPaths.AccelerationZonePrefab);
			_pullableCratePrefab = LoadPrefab(EditorPaths.PullableCratePrefab);
			_smallEnemyPrefab = LoadPrefab(EditorPaths.SmallEnemyPrefab);
			_heavyEnemyPrefab = LoadPrefab(EditorPaths.HeavyEnemyPrefab);
			_playerPrefab = LoadPrefab(EditorPaths.PlayerPrefab);

			BuildLoadingScene();
			BuildMenuScene();
			BuildLevelScene();
		}

		static GameObject LoadPrefab(string path)
		{
			var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
			if (prefab == null)
			{
				Debug.LogError("Префаб не найден: " + path);
			}

			return prefab;
		}

		static Scene NewScene()
		{
			var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

			var camera = Camera.main;
			if (camera != null)
			{
				Object.DestroyImmediate(camera.gameObject);
			}

			SetupLighting();
			return scene;
		}

		static void SetupLighting()
		{
			var light = Object.FindFirstObjectByType<Light>();
			if (light == null)
			{
				var lightGo = new GameObject("Directional Light");
				light = lightGo.AddComponent<Light>();
				light.type = LightType.Directional;
			}

			light.transform.rotation = Quaternion.Euler(48f, -36f, 0f);
			light.color = new Color(1f, 0.96f, 0.9f);
			light.intensity = 1.2f;
			light.shadows = LightShadows.Soft;
			light.shadowStrength = 0.75f;

			RenderSettings.sun = light;
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight = new Color(0.24f, 0.27f, 0.34f);
			RenderSettings.fog = true;
			RenderSettings.fogMode = FogMode.Linear;
			RenderSettings.fogStartDistance = 70f;
			RenderSettings.fogEndDistance = 280f;
			RenderSettings.fogColor = new Color(0.03f, 0.05f, 0.09f);

			var skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
			if (skybox != null)
			{
				RenderSettings.skybox = skybox;
			}
		}

		static Camera CreateCamera(string name, Vector3 position, Vector3 lookAt, Color background, bool skybox, float fov)
		{
			var go = new GameObject(name);
			go.tag = "MainCamera";
			var camera = go.AddComponent<Camera>();
			camera.fieldOfView = fov;
			camera.nearClipPlane = 0.03f;
			camera.farClipPlane = 600f;
			camera.clearFlags = skybox ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
			camera.backgroundColor = background;
			go.AddComponent<AudioListener>();

			go.transform.position = position;
			go.transform.rotation = Quaternion.LookRotation((lookAt - position).normalized, Vector3.up);
			return camera;
		}

		static GameObject Instantiate(GameObject prefab, Scene scene, Transform parent, string name, Vector3 position, Quaternion rotation, Vector3 scale)
		{
			if (prefab == null)
			{
				return null;
			}

			var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
			instance.name = name;
			instance.transform.SetParent(parent, false);
			instance.transform.SetPositionAndRotation(position, rotation);
			instance.transform.localScale = scale;
			return instance;
		}

		static void CreateSceneContext<T>() where T : MonoInstaller
		{
			var go = new GameObject("SceneContext");
			var context = go.AddComponent<SceneContext>();
			go.AddComponent<T>();
			GeneratorUtil.SetBoolField(context, "_findSiblingMonoInstallers", true);
		}

		static void Save(Scene scene, string path)
		{
			EditorSceneManager.MarkSceneDirty(scene);
			EditorSceneManager.SaveScene(scene, path);
			Debug.Log("Сцена сохранена: " + path);
		}

		// ---------------------------------------------------------------- Loading

		static void BuildLoadingScene()
		{
			var scene = NewScene();
			CreateCamera("LoadingCamera", new Vector3(0f, 2f, -10f), new Vector3(0f, 2f, 0f), new Color(0.02f, 0.03f, 0.05f), false, 60f);

			var canvas = UiFactory.CreateCanvas("LoadingCanvas");
			var view = canvas.gameObject.AddComponent<LoadingScreenView>();

			UiFactory.CreateFullscreenImage(canvas.transform, "Background", new Color(0.02f, 0.03f, 0.05f, 1f));

			var title = UiFactory.CreateText(
				canvas.transform,
				"Title",
				"ЗАГРУЗКА",
				54,
				GeneratorUtil.LightText,
				TextAnchor.MiddleCenter,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 120f),
				new Vector2(700f, 80f),
				FontStyle.Bold);

			UiFactory.CreateText(
				canvas.transform,
				"Subtitle",
				"Подготовка полигона",
				20,
				new Color(0.65f, 0.7f, 0.8f),
				TextAnchor.MiddleCenter,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 68f),
				new Vector2(700f, 30f));

			var bar = UiFactory.CreateImage(
				canvas.transform,
				"ProgressBar",
				new Color(0.12f, 0.14f, 0.19f, 1f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, -20f),
				new Vector2(620f, 22f));

			var fillRect = UiFactory.StretchRect(bar.transform, "Fill");
			var fill = fillRect.gameObject.AddComponent<Image>();
			fill.color = GeneratorUtil.Yellow;
			fill.type = Image.Type.Filled;
			fill.fillMethod = Image.FillMethod.Horizontal;
			fill.fillOrigin = (int)Image.OriginHorizontal.Left;
			fill.fillAmount = 0f;
			fill.raycastTarget = false;

			var percent = UiFactory.CreateText(
				canvas.transform,
				"Percent",
				"0%",
				24,
				GeneratorUtil.LightText,
				TextAnchor.MiddleCenter,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, -62f),
				new Vector2(300f, 34f),
				FontStyle.Bold);

			var tip = UiFactory.CreateText(
				canvas.transform,
				"Tip",
				"ЛКМ и ПКМ цепляют крюки за жёлтые точки.",
				20,
				new Color(0.55f, 0.6f, 0.72f),
				TextAnchor.MiddleCenter,
				new Vector2(0.5f, 0f),
				new Vector2(0.5f, 0f),
				new Vector2(0.5f, 0f),
				new Vector2(0f, 90f),
				new Vector2(1100f, 40f));

			GeneratorUtil.SetObjectField(view, "_progressFill", fill);
			GeneratorUtil.SetObjectField(view, "_progressText", percent);
			GeneratorUtil.SetObjectField(view, "_tipText", tip);

			CreateSceneContext<LoadingSceneInstaller>();
			Save(scene, EditorPaths.LoadingScene);
		}

		// ------------------------------------------------------------------- Menu

		static void BuildMenuScene()
		{
			var scene = NewScene();

			var diorama = new GameObject("Diorama").transform;
			Instantiate(_platformPrefab, scene, diorama, "Platform_Main", new Vector3(0f, 0f, 0f), Quaternion.identity, new Vector3(12f, 1f, 12f));
			Instantiate(_platformPrefab, scene, diorama, "Platform_Back", new Vector3(6f, 2f, 7f), Quaternion.Euler(0f, 18f, 0f), new Vector3(6f, 1f, 6f));
			Instantiate(_anchorPrefab, scene, diorama, "Anchor_1", new Vector3(-4f, 5f, 2f), Quaternion.identity, Vector3.one * 1.3f);
			Instantiate(_anchorPrefab, scene, diorama, "Anchor_2", new Vector3(4f, 6f, 4f), Quaternion.identity, Vector3.one * 1.3f);
			Instantiate(_anchorPrefab, scene, diorama, "Anchor_3", new Vector3(0f, 8f, -2f), Quaternion.identity, Vector3.one * 1.3f);
			Instantiate(_deathZonePrefab, scene, diorama, "Hazard_1", new Vector3(2f, 2.4f, 1f), Quaternion.Euler(12f, 32f, 8f), new Vector3(1.6f, 1.6f, 1.6f));
			Instantiate(_deathZonePrefab, scene, diorama, "Hazard_2", new Vector3(-2.5f, 3.2f, -2f), Quaternion.Euler(-8f, 12f, 20f), new Vector3(1.1f, 1.1f, 1.1f));

			var target = new GameObject("DioramaTarget");
			target.transform.position = new Vector3(0f, 3f, 0.5f);

			var camera = CreateCamera("MenuCamera", new Vector3(0f, 7f, -18f), target.transform.position, Color.black, true, 55f);
			var spin = camera.gameObject.AddComponent<MenuCameraSpin>();
			GeneratorUtil.SetObjectField(spin, "_target", target.transform);
			GeneratorUtil.SetFloatField(spin, "_degreesPerSecond", 6f);

			BuildMenuUi();
			CreateSceneContext<MenuSceneInstaller>();
			Save(scene, EditorPaths.MenuScene);
		}

		static void BuildMenuUi()
		{
			var canvas = UiFactory.CreateCanvas("MenuCanvas");
			var view = canvas.gameObject.AddComponent<MainMenuView>();

			UiFactory.CreateImage(
				canvas.transform,
				"LeftPanel",
				new Color(0.03f, 0.04f, 0.07f, 0.88f),
				new Vector2(0f, 0f),
				new Vector2(0.42f, 1f),
				new Vector2(0f, 0.5f),
				Vector2.zero,
				Vector2.zero,
				true);

			UiFactory.CreateText(
				canvas.transform,
				"Title",
				"КРЮК\nИ СКОЛЬЖЕНИЕ",
				72,
				GeneratorUtil.LightText,
				TextAnchor.UpperLeft,
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(52f, -58f),
				new Vector2(620f, 220f),
				FontStyle.Bold);

			UiFactory.CreateImage(
				canvas.transform,
				"Accent",
				GeneratorUtil.Yellow,
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(54f, -252f),
				new Vector2(130f, 5f));

			UiFactory.CreateText(
				canvas.transform,
				"Subtitle",
				"Скользи. Цепляйся. Доберись до финиша.",
				21,
				new Color(0.7f, 0.75f, 0.85f),
				TextAnchor.UpperLeft,
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(54f, -278f),
				new Vector2(560f, 70f));

			var play = UiFactory.CreateButton(
				canvas.transform, "PlayButton", "ИГРАТЬ",
				new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
				new Vector2(52f, 300f), new Vector2(340f, 60f),
				new Color(0.16f, 0.42f, 0.9f), 26);

			var settings = UiFactory.CreateButton(
				canvas.transform, "SettingsButton", "НАСТРОЙКИ",
				new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
				new Vector2(52f, 224f), new Vector2(340f, 60f),
				new Color(0.16f, 0.18f, 0.24f), 24);

			var quit = UiFactory.CreateButton(
				canvas.transform, "QuitButton", "ВЫХОД",
				new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
				new Vector2(52f, 148f), new Vector2(340f, 60f),
				new Color(0.16f, 0.18f, 0.24f), 24);

			UiFactory.CreateText(
				canvas.transform,
				"Controls",
				"WASD — движение · ПРОБЕЛ — прыжок\nЛКМ / ПКМ — крюки · E — подтянуться · Q — ослабить · ESC — пауза",
				17,
				new Color(0.6f, 0.65f, 0.75f),
				TextAnchor.LowerLeft,
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(54f, 38f),
				new Vector2(620f, 60f));

			UiFactory.CreateText(
				canvas.transform,
				"Version",
				"v0.1 · Zenject · New Input System",
				15,
				new Color(0.45f, 0.5f, 0.6f),
				TextAnchor.LowerRight,
				new Vector2(1f, 0f),
				new Vector2(1f, 0f),
				new Vector2(1f, 0f),
				new Vector2(-30f, 24f),
				new Vector2(520f, 26f));

			BuildSettingsPanel(canvas.transform, view, play, settings, quit);
			UiFactory.CreateEventSystem();
		}

		static void BuildSettingsPanel(Transform canvas, MainMenuView view, Button play, Button settings, Button quit)
		{
			var overlay = UiFactory.CreateFullscreenImage(canvas, "SettingsOverlay", new Color(0f, 0f, 0f, 0.65f), true);
			var box = UiFactory.CreateImage(
				overlay.transform,
				"SettingsPanel",
				GeneratorUtil.DarkPanel,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				Vector2.zero,
				new Vector2(760f, 500f),
				true);

			UiFactory.CreateText(
				box.transform,
				"Title",
				"НАСТРОЙКИ",
				38,
				GeneratorUtil.LightText,
				TextAnchor.MiddleCenter,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 190f),
				new Vector2(600f, 60f),
				FontStyle.Bold);

			UiFactory.CreateText(
				box.transform,
				"SensitivityLabel",
				"Чувствительность мыши",
				20,
				GeneratorUtil.LightText,
				TextAnchor.MiddleLeft,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 118f),
				new Vector2(600f, 30f));

			var sensitivityValue = UiFactory.CreateText(
				box.transform,
				"SensitivityValue",
				"1.00x",
				20,
				GeneratorUtil.Yellow,
				TextAnchor.MiddleRight,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 118f),
				new Vector2(600f, 30f),
				FontStyle.Bold);

			var sensitivity = UiFactory.CreateSlider(
				box.transform,
				"SensitivitySlider",
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 76f),
				new Vector2(600f, 26f),
				GeneratorUtil.Yellow);

			UiFactory.CreateText(
				box.transform,
				"VolumeLabel",
				"Громкость",
				20,
				GeneratorUtil.LightText,
				TextAnchor.MiddleLeft,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 18f),
				new Vector2(600f, 30f));

			var volumeValue = UiFactory.CreateText(
				box.transform,
				"VolumeValue",
				"80%",
				20,
				GeneratorUtil.Yellow,
				TextAnchor.MiddleRight,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 18f),
				new Vector2(600f, 30f),
				FontStyle.Bold);

			var volume = UiFactory.CreateSlider(
				box.transform,
				"VolumeSlider",
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, -24f),
				new Vector2(600f, 26f),
				GeneratorUtil.Green);

			var back = UiFactory.CreateButton(
				box.transform,
				"BackButton",
				"НАЗАД",
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, -168f),
				new Vector2(240f, 56f),
				new Color(0.16f, 0.18f, 0.24f));

			GeneratorUtil.SetObjectField(view, "_playButton", play);
			GeneratorUtil.SetObjectField(view, "_settingsButton", settings);
			GeneratorUtil.SetObjectField(view, "_quitButton", quit);
			GeneratorUtil.SetObjectField(view, "_backButton", back);
			GeneratorUtil.SetObjectField(view, "_settingsPanel", overlay.gameObject);
			GeneratorUtil.SetObjectField(view, "_sensitivitySlider", sensitivity);
			GeneratorUtil.SetObjectField(view, "_volumeSlider", volume);
			GeneratorUtil.SetObjectField(view, "_sensitivityValue", sensitivityValue);
			GeneratorUtil.SetObjectField(view, "_volumeValue", volumeValue);

			overlay.gameObject.SetActive(false);
		}

		// ------------------------------------------------------------------ Level

		static void BuildLevelScene()
		{
			var scene = NewScene();

			var environment = new GameObject("Environment").transform;
			var gameplay = new GameObject("Gameplay").transform;
			gameplay.gameObject.AddComponent<GameplayController>();
			gameplay.gameObject.AddComponent<EnemyRegistry>();
			var ui = new GameObject("UI").transform;

			var platforms = new[]
			{
				new Vector4(0f, 0f, 0f, 12f),
				new Vector4(0f, 2f, 20f, 8f),
				new Vector4(-7f, 4f, 34f, 7f),
				new Vector4(6f, 6f, 48f, 6f),
				new Vector4(0f, 8f, 62f, 6f),
				new Vector4(-8f, 10f, 76f, 6f),
				new Vector4(0f, 12f, 92f, 8f),
				new Vector4(0f, 14f, 106f, 10f)
			};

			for (var i = 0; i < platforms.Length; i++)
			{
				var p = platforms[i];
				Instantiate(
					_platformPrefab,
					scene,
					environment,
					"Platform_" + (i + 1),
					new Vector3(p.x, p.y, p.z),
					Quaternion.identity,
					new Vector3(p.w, 1f, p.w));
			}

			var anchors = new[]
			{
				new Vector3(0f, 5f, 6f),
				new Vector3(0f, 7f, 13f),
				new Vector3(0f, 9.5f, 26f),
				new Vector3(-3f, 11f, 30f),
				new Vector3(0f, 12.5f, 41f),
				new Vector3(7f, 12.5f, 46f),
				new Vector3(0f, 14.5f, 56f),
				new Vector3(-4f, 16f, 70f),
				new Vector3(0f, 18f, 86f),
				new Vector3(0f, 20f, 100f)
			};

			for (var i = 0; i < anchors.Length; i++)
			{
				Instantiate(_anchorPrefab, scene, environment, "Anchor_" + (i + 1), anchors[i], Quaternion.identity, Vector3.one * 1.3f);
			}

			var hazards = new[]
			{
				new Vector4(0f, 4f, 16f, 2.5f),
				new Vector4(-4f, 6f, 29f, 1.5f),
				new Vector4(3f, 8f, 43f, 2f),
				new Vector4(-1f, 10f, 68f, 2f),
				new Vector4(-6f, 12f, 84f, 2f),
				new Vector4(2f, 13f, 96f, 1.5f)
			};

			for (var i = 0; i < hazards.Length; i++)
			{
				var h = hazards[i];
				Instantiate(
					_deathZonePrefab,
					scene,
					environment,
					"Hazard_" + (i + 1),
					new Vector3(h.x, h.y, h.z),
					Quaternion.Euler(i * 13f, i * 27f, i * 9f),
					Vector3.one * h.w);
			}

			Instantiate(
				_deathZonePrefab,
				scene,
				environment,
				"DeathFloor",
				new Vector3(0f, -14f, 53f),
				Quaternion.identity,
				new Vector3(60f, 12f, 140f));

			Instantiate(
				_finishPrefab,
				scene,
				environment,
				"Finish",
				new Vector3(0f, 14.68f, 106f),
				Quaternion.identity,
				new Vector3(4f, 0.35f, 4f));

			BuildMovingObstacles(scene, environment);
			BuildZones(scene, environment);
			BuildPullables(scene, environment);
			BuildCombat(scene, environment);

			var spawnPosition = new Vector3(0f, 0.55f, -3f);
			var spawn = new GameObject("RespawnPoint");
			spawn.transform.SetParent(gameplay, false);
			spawn.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);
			spawn.AddComponent<RespawnPoint>();

			var player = Instantiate(_playerPrefab, scene, gameplay, "Player", spawnPosition, Quaternion.identity, Vector3.one);
			if (player == null)
			{
				Debug.LogError("Не удалось создать игрока в сцене уровня.");
			}

			BuildHud(ui);

			CreateSceneContext<GameplaySceneInstaller>();
			Save(scene, EditorPaths.LevelScene);
		}

		static void BuildMovingObstacles(Scene scene, Transform environment)
		{
			var first = Instantiate(
				_movingPlatformPrefab,
				scene,
				environment,
				"MovingPlatform_1",
				new Vector3(0f, 0.9f, 9f),
				Quaternion.identity,
				new Vector3(3f, 0.6f, 5f));
			ConfigureMovingPlatform(
				first,
				new[] { new Vector3(0f, 0f, -2f), new Vector3(0f, 0f, 5f) },
				2f,
				0.4f,
				false);

			var rotating = Instantiate(
				_rotatingPlatformPrefab,
				scene,
				environment,
				"RotatingPlatform_1",
				new Vector3(0f, 5f, 41f),
				Quaternion.identity,
				new Vector3(9f, 0.5f, 2.5f));
			ConfigureRotatingPlatform(rotating, 0, 90f, 40f);

			var second = Instantiate(
				_movingPlatformPrefab,
				scene,
				environment,
				"MovingPlatform_2",
				new Vector3(-4f, 9.1f, 68f),
				Quaternion.Euler(0f, 20f, 0f),
				new Vector3(3f, 0.6f, 4f));
			ConfigureMovingPlatform(
				second,
				new[] { new Vector3(0f, 0f, -2f), new Vector3(0f, 0f, 5f) },
				1.6f,
				0.6f,
				false);
		}

		static void ConfigureMovingPlatform(GameObject platform, Vector3[] points, float speed, float pause, bool loop)
		{
			if (platform == null)
			{
				return;
			}

			var component = platform.GetComponent<MovingPlatform>();
			if (component == null)
			{
				return;
			}

			GeneratorUtil.SetVector3ArrayField(component, "_points", points);
			GeneratorUtil.SetFloatField(component, "_speed", speed);
			GeneratorUtil.SetFloatField(component, "_pause", pause);
			GeneratorUtil.SetBoolField(component, "_loop", loop);
		}

		static void ConfigureRotatingPlatform(GameObject platform, int mode, float angle, float speed)
		{
			if (platform == null)
			{
				return;
			}

			var component = platform.GetComponent<RotatingPlatform>();
			if (component == null)
			{
				return;
			}

			GeneratorUtil.SetEnumField(component, "_mode", mode);
			GeneratorUtil.SetFloatField(component, "_angle", angle);
			GeneratorUtil.SetFloatField(component, "_speed", speed);
		}

		static void BuildZones(Scene scene, Transform environment)
		{
			// Небольшая комната справа от старта: при входе гравитация
			// переворачивается, игрок идёт по потолку, в конце — сброс.
			CreateSolid(
				scene,
				environment,
				"GravityRoom_Floor",
				new Vector3(16f, 0f, 0f),
				Quaternion.identity,
				new Vector3(16f, 1f, 12f));
			CreateSolid(
				scene,
				environment,
				"GravityRoom_Ceiling",
				new Vector3(16f, 6f, 0f),
				Quaternion.identity,
				new Vector3(16f, 1f, 12f));
			CreateSolid(
				scene,
				environment,
				"GravityRoom_Bridge",
				new Vector3(7f, 0f, 0f),
				Quaternion.identity,
				new Vector3(4f, 1f, 4f));

			var gravityZone = Instantiate(
				_gravityZonePrefab,
				scene,
				environment,
				"GravityZone_Ceiling",
				new Vector3(14f, 3f, 0f),
				Quaternion.identity,
				new Vector3(11f, 5.5f, 11f));
			ConfigureGravityZone(gravityZone, Vector3.up);

			var resetZone = Instantiate(
				_gravityZonePrefab,
				scene,
				environment,
				"GravityZone_Reset",
				new Vector3(21.5f, 3f, 0f),
				Quaternion.identity,
				new Vector3(4f, 5.5f, 11f));
			ConfigureGravityZone(resetZone, Vector3.down);

			// Зона на основном маршруте: разово гасит скорость при входе.
			var accelerationZone = Instantiate(
				_accelerationZonePrefab,
				scene,
				environment,
				"AccelerationResetZone_1",
				new Vector3(0f, 9f, 62f),
				Quaternion.identity,
				new Vector3(5f, 2f, 5f));
			ConfigureAccelerationZone(accelerationZone, 0.55f);
		}

		static GameObject CreateSolid(Scene scene, Transform parent, string name, Vector3 position, Quaternion rotation, Vector3 scale)
		{
			var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = name;
			go.layer = 0;
			go.transform.SetParent(parent, false);
			go.transform.SetPositionAndRotation(position, rotation);
			go.transform.localScale = scale;

			if (_darkMaterial != null)
			{
				go.GetComponent<MeshRenderer>().sharedMaterial = _darkMaterial;
			}

			return go;
		}

		static void ConfigureGravityZone(GameObject zone, Vector3 gravityDirection)
		{
			if (zone == null)
			{
				return;
			}

			var component = zone.GetComponent<GravityZone>();
			if (component != null)
			{
				GeneratorUtil.SetVector3Field(component, "_gravityDirection", gravityDirection);
			}
		}

		static void ConfigureAccelerationZone(GameObject zone, float velocityLoss)
		{
			if (zone == null)
			{
				return;
			}

			var component = zone.GetComponent<AccelerationResetZone>();
			if (component != null)
			{
				GeneratorUtil.SetFloatField(component, "_velocityLoss", velocityLoss);
			}
		}

		static void BuildPullables(Scene scene, Transform environment)
		{
			Instantiate(
				_pullableCratePrefab,
				scene,
				environment,
				"PullableCrate_1",
				new Vector3(3.5f, 1.1f, 4.5f),
				Quaternion.identity,
				Vector3.one);

			Instantiate(
				_pullableCratePrefab,
				scene,
				environment,
				"PullableCrate_2",
				new Vector3(1.5f, 3.1f, 20f),
				Quaternion.identity,
				Vector3.one);
		}

		static void BuildCombat(Scene scene, Transform environment)
		{
			// Арена на второй платформе: два мелких монстра и толстяк,
			// за которыми стоит барьер. Пока все трое живы, проход закрыт.
			var smallOne = Instantiate(
				_smallEnemyPrefab,
				scene,
				environment,
				"EnemySmall_1",
				new Vector3(2.4f, 3.3f, 18.2f),
				Quaternion.identity,
				new Vector3(0.8f, 0.8f, 0.8f));

			var smallTwo = Instantiate(
				_smallEnemyPrefab,
				scene,
				environment,
				"EnemySmall_2",
				new Vector3(-2.4f, 3.3f, 20.4f),
				Quaternion.identity,
				new Vector3(0.8f, 0.8f, 0.8f));

			var heavy = Instantiate(
				_heavyEnemyPrefab,
				scene,
				environment,
				"EnemyHeavy_1",
				new Vector3(0f, 3.7f, 21.6f),
				Quaternion.identity,
				new Vector3(1.3f, 1.2f, 1.3f));

			var gate = CreateSolid(
				scene,
				environment,
				"KillGate",
				new Vector3(0f, 6.5f, 23.2f),
				Quaternion.identity,
				new Vector3(8f, 8f, 0.4f));

			if (gate == null)
			{
				return;
			}

			gate.GetComponent<MeshRenderer>().sharedMaterial = _hazardMaterial;

			var component = gate.AddComponent<KillGate>();
			GeneratorUtil.SetObjectArrayField(
				component,
				"_enemies",
				new Object[]
				{
					smallOne != null ? smallOne.GetComponent<GrappleEnemy>() : null,
					smallTwo != null ? smallTwo.GetComponent<GrappleEnemy>() : null,
					heavy != null ? heavy.GetComponent<GrappleEnemy>() : null
				});
			GeneratorUtil.SetObjectArrayField(component, "_blockers", new Object[] { gate.GetComponent<Collider>() });
			GeneratorUtil.SetObjectArrayField(component, "_visuals", new Object[] { gate.GetComponent<Renderer>() });
		}

		static Image CreateHookBar(Transform parent, string name, Vector2 position)
		{
			var background = UiFactory.CreateImage(
				parent,
				name,
				new Color(0.12f, 0.14f, 0.19f, 0.92f),
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				position,
				new Vector2(200f, 16f));

			var fillRect = UiFactory.StretchRect(background.transform, "Fill");
			var fill = fillRect.gameObject.AddComponent<Image>();
			fill.color = GeneratorUtil.Yellow;
			fill.type = Image.Type.Filled;
			fill.fillMethod = Image.FillMethod.Horizontal;
			fill.fillOrigin = (int)Image.OriginHorizontal.Left;
			fill.fillAmount = 1f;
			fill.raycastTarget = false;
			return fill;
		}

		static void BuildHud(Transform uiRoot)
		{
			var canvas = UiFactory.CreateCanvas("HudCanvas", uiRoot);
			var hud = canvas.gameObject.AddComponent<HudView>();
			var pause = canvas.gameObject.AddComponent<PauseController>();

			var crosshair = UiFactory.CreateImage(
				canvas.transform,
				"Crosshair",
				Color.white,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				Vector2.zero,
				new Vector2(7f, 7f));

			var timer = UiFactory.CreateText(
				canvas.transform,
				"Timer",
				"Время: 00:00",
				28,
				GeneratorUtil.LightText,
				TextAnchor.UpperLeft,
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(28f, -22f),
				new Vector2(400f, 40f),
				FontStyle.Bold);

			var deaths = UiFactory.CreateText(
				canvas.transform,
				"Deaths",
				"Смертей: 0",
				22,
				new Color(0.85f, 0.88f, 0.95f),
				TextAnchor.UpperLeft,
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(0f, 1f),
				new Vector2(28f, -66f),
				new Vector2(400f, 32f));

			var hookLeft = UiFactory.CreateText(
				canvas.transform,
				"HookLeft",
				"ЛКМ",
				19,
				new Color(0.85f, 0.88f, 0.95f, 0.8f),
				TextAnchor.LowerLeft,
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(28f, 64f),
				new Vector2(56f, 24f),
				FontStyle.Bold);

			var hookLeftFill = CreateHookBar(canvas.transform, "HookLeftBar", new Vector2(90f, 68f));

			var hookRight = UiFactory.CreateText(
				canvas.transform,
				"HookRight",
				"ПКМ",
				19,
				new Color(0.85f, 0.88f, 0.95f, 0.8f),
				TextAnchor.LowerLeft,
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(28f, 30f),
				new Vector2(56f, 24f),
				FontStyle.Bold);

			var hookRightFill = CreateHookBar(canvas.transform, "HookRightBar", new Vector2(90f, 34f));

			var boost = UiFactory.CreateText(
				canvas.transform,
				"Boost",
				"E · подтягивание",
				17,
				new Color(0.65f, 0.7f, 0.8f, 0.85f),
				TextAnchor.LowerLeft,
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(0f, 0f),
				new Vector2(28f, 100f),
				new Vector2(240f, 24f),
				FontStyle.Bold);

			var healthSegments = new Image[3];
			for (var i = 0; i < healthSegments.Length; i++)
			{
				healthSegments[i] = UiFactory.CreateImage(
					canvas.transform,
					"Health_" + (i + 1),
					GeneratorUtil.Red,
					new Vector2(0f, 1f),
					new Vector2(0f, 1f),
					new Vector2(0f, 1f),
					new Vector2(28f + i * 48f, -104f),
					new Vector2(42f, 14f));
			}

			UiFactory.CreateText(
				canvas.transform,
				"Hint",
				"WASD — движение · ПРОБЕЛ — прыжок · ЛКМ / ПКМ — крюки · E — подтянуться · Q — ослабить · ESC — пауза",
				17,
				new Color(0.65f, 0.7f, 0.8f),
				TextAnchor.LowerCenter,
				new Vector2(0.5f, 0f),
				new Vector2(0.5f, 0f),
				new Vector2(0.5f, 0f),
				new Vector2(0f, 24f),
				new Vector2(1400f, 28f));

			var flash = UiFactory.CreateFullscreenImage(canvas.transform, "DeathFlash", new Color(0.85f, 0.05f, 0.05f, 0f));
			flash.raycastTarget = false;

			var hurtFlash = UiFactory.CreateFullscreenImage(canvas.transform, "HurtFlash", new Color(1f, 0.1f, 0.05f, 0f));
			hurtFlash.raycastTarget = false;

			var winOverlay = BuildWinPanel(canvas.transform, out var winTitle, out var winStats, out var winRestart, out var winMenu);
			var pauseOverlay = BuildPausePanel(canvas.transform, out var resume, out var pauseRestart, out var pauseMenu);

			GeneratorUtil.SetObjectField(hud, "_timerText", timer);
			GeneratorUtil.SetObjectField(hud, "_deathsText", deaths);
			GeneratorUtil.SetObjectField(hud, "_hookLeftFill", hookLeftFill);
			GeneratorUtil.SetObjectField(hud, "_hookRightFill", hookRightFill);
			GeneratorUtil.SetObjectField(hud, "_hookLeftLabel", hookLeft);
			GeneratorUtil.SetObjectField(hud, "_hookRightLabel", hookRight);
			GeneratorUtil.SetObjectField(hud, "_boostLabel", boost);
			GeneratorUtil.SetObjectArrayField(hud, "_healthSegments", healthSegments);
			GeneratorUtil.SetObjectField(hud, "_crosshair", crosshair);
			GeneratorUtil.SetObjectField(hud, "_deathFlash", flash);
			GeneratorUtil.SetObjectField(hud, "_hurtFlash", hurtFlash);
			GeneratorUtil.SetObjectField(hud, "_winPanel", winOverlay);
			GeneratorUtil.SetObjectField(hud, "_winTitle", winTitle);
			GeneratorUtil.SetObjectField(hud, "_winStats", winStats);
			GeneratorUtil.SetObjectField(hud, "_restartButton", winRestart);
			GeneratorUtil.SetObjectField(hud, "_menuButton", winMenu);

			GeneratorUtil.SetObjectField(pause, "_pausePanel", pauseOverlay);
			GeneratorUtil.SetObjectField(pause, "_resumeButton", resume);
			GeneratorUtil.SetObjectField(pause, "_restartButton", pauseRestart);
			GeneratorUtil.SetObjectField(pause, "_menuButton", pauseMenu);

			winOverlay.SetActive(false);
			pauseOverlay.SetActive(false);

			UiFactory.CreateEventSystem();
		}

		static GameObject BuildWinPanel(Transform parent, out Text title, out Text stats, out Button restart, out Button menu)
		{
			var overlay = UiFactory.CreateFullscreenImage(parent, "WinPanel", new Color(0f, 0f, 0f, 0.6f), true).gameObject;

			var box = UiFactory.CreateImage(
				overlay.transform,
				"Window",
				GeneratorUtil.DarkPanel,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				Vector2.zero,
				new Vector2(760f, 480f),
				true);

			title = UiFactory.CreateText(
				box.transform,
				"Title",
				"УРОВЕНЬ ПРОЙДЕН",
				42,
				GeneratorUtil.Green,
				TextAnchor.MiddleCenter,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 150f),
				new Vector2(700f, 70f),
				FontStyle.Bold);

			stats = UiFactory.CreateText(
				box.transform,
				"Stats",
				"Время: 00:00\nСмертей: 0",
				26,
				GeneratorUtil.LightText,
				TextAnchor.MiddleCenter,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 56f),
				new Vector2(700f, 100f));

			restart = UiFactory.CreateButton(
				box.transform,
				"RestartButton",
				"ЗАНОВО",
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(-160f, -120f),
				new Vector2(280f, 60f),
				new Color(0.16f, 0.42f, 0.9f));

			menu = UiFactory.CreateButton(
				box.transform,
				"MenuButton",
				"В МЕНЮ",
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(160f, -120f),
				new Vector2(280f, 60f),
				new Color(0.16f, 0.18f, 0.24f));

			return overlay;
		}

		static GameObject BuildPausePanel(Transform parent, out Button resume, out Button restart, out Button menu)
		{
			var overlay = UiFactory.CreateFullscreenImage(parent, "PausePanel", new Color(0f, 0f, 0f, 0.7f), true).gameObject;

			var box = UiFactory.CreateImage(
				overlay.transform,
				"Window",
				GeneratorUtil.DarkPanel,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				Vector2.zero,
				new Vector2(620f, 430f),
				true);

			UiFactory.CreateText(
				box.transform,
				"Title",
				"ПАУЗА",
				40,
				GeneratorUtil.LightText,
				TextAnchor.MiddleCenter,
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0.5f, 0.5f),
				new Vector2(0f, 140f),
				new Vector2(560f, 60f),
				FontStyle.Bold);

			resume = UiFactory.CreateButton(
				box.transform, "ResumeButton", "ПРОДОЛЖИТЬ",
				new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
				new Vector2(0f, 46f), new Vector2(320f, 58f),
				new Color(0.16f, 0.42f, 0.9f));

			restart = UiFactory.CreateButton(
				box.transform, "RestartButton", "ЗАНОВО",
				new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
				new Vector2(0f, -34f), new Vector2(320f, 58f),
				new Color(0.16f, 0.18f, 0.24f));

			menu = UiFactory.CreateButton(
				box.transform, "MenuButton", "В МЕНЮ",
				new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
				new Vector2(0f, -114f), new Vector2(320f, 58f),
				new Color(0.16f, 0.18f, 0.24f));

			return overlay;
		}
	}
}
