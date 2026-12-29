using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GrappleGame.EditorTools
{
	public static class GeneratorUtil
	{
		public static readonly Color Yellow = new(1f, 0.77f, 0f);
		public static readonly Color Red = new(0.9f, 0.2f, 0.17f);
		public static readonly Color Blue = new(0.18f, 0.42f, 1f);
		public static readonly Color Green = new(0.18f, 0.8f, 0.25f);
		public static readonly Color Purple = new(0.49f, 0.3f, 1f);
		public static readonly Color GravityZone = new(0.15f, 0.75f, 1f, 0.28f);
		public static readonly Color AccelerationZone = new(1f, 0.3f, 0.75f, 0.28f);
		public static readonly Color Pullable = new(1f, 0.55f, 0.15f);
		public static readonly Color EnemySmall = new(1f, 0.28f, 0.16f);
		public static readonly Color EnemyHeavy = new(0.62f, 0.22f, 0.85f);
		public static readonly Color Dark = new(0.11f, 0.12f, 0.15f);
		public static readonly Color DarkPanel = new(0.05f, 0.06f, 0.09f, 0.96f);
		public static readonly Color LightText = new(0.92f, 0.94f, 0.98f);

		public static void EnsureFolder(string path)
		{
			var parts = path.Split('/');
			var current = parts[0];
			for (var i = 1; i < parts.Length; i++)
			{
				var next = current + "/" + parts[i];
				if (!AssetDatabase.IsValidFolder(next))
				{
					AssetDatabase.CreateFolder(current, parts[i]);
				}

				current = next;
			}
		}

		public static void EnsureAllFolders()
		{
			EnsureFolder(EditorPaths.Configs);
			EnsureFolder(EditorPaths.Content);
			EnsureFolder(EditorPaths.Materials);
			EnsureFolder(EditorPaths.Prefabs);
			EnsureFolder(EditorPaths.Resources);
			EnsureFolder(EditorPaths.Scenes);
			EnsureFolder(EditorPaths.Audio);
			EnsureFolder(EditorPaths.Models);
			EnsureFolder(EditorPaths.Shaders);
			EnsureFolder("Assets/Scripts/Architecture/Attributes");
			EnsureFolder("Assets/Scripts/Architecture/Configs");
			EnsureFolder("Assets/Scripts/Architecture/Core");
			EnsureFolder("Assets/Scripts/Architecture/DI");
			EnsureFolder("Assets/Scripts/Architecture/Input");
			EnsureFolder("Assets/Scripts/Features/Grapple");
			EnsureFolder("Assets/Scripts/Features/Combat");
			EnsureFolder("Assets/Scripts/Features/Level");
			EnsureFolder("Assets/Scripts/Features/Player");
			EnsureFolder("Assets/Scripts/Features/UI");
			EnsureFolder("Assets/Scripts/Editor");
		}

		public static T SaveAsset<T>(T asset, string path) where T : Object
		{
			if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
			{
				AssetDatabase.DeleteAsset(path);
			}

			AssetDatabase.CreateAsset(asset, path);
			return asset;
		}

		public static GameObject SavePrefab(GameObject root, string path)
		{
			if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
			{
				AssetDatabase.DeleteAsset(path);
			}

			var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
			Object.DestroyImmediate(root);
			return prefab;
		}

		public static Material CreateLitMaterial(string path, Color color, float smoothness, float emissionStrength)
		{
			if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
			{
				AssetDatabase.DeleteAsset(path);
			}

			var shader = Shader.Find("Universal Render Pipeline/Lit");
			if (shader == null)
			{
				shader = Shader.Find("Standard");
			}

			var material = new Material(shader)
			{
				name = System.IO.Path.GetFileNameWithoutExtension(path)
			};

			material.SetColor("_BaseColor", color);
			material.SetColor("_Color", color);
			material.SetFloat("_Smoothness", smoothness);
			material.SetFloat("_Metallic", 0f);

			if (emissionStrength > 0f)
			{
				material.EnableKeyword("_EMISSION");
				material.SetColor("_EmissionColor", color * emissionStrength);
				material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
			}

			AssetDatabase.CreateAsset(material, path);
			return material;
		}

		/// <summary>Полупрозрачный материал URP Lit для зон.</summary>
		public static Material CreateTransparentMaterial(string path, Color color)
		{
			if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
			{
				AssetDatabase.DeleteAsset(path);
			}

			var shader = Shader.Find("Universal Render Pipeline/Lit");
			if (shader == null)
			{
				shader = Shader.Find("Standard");
			}

			var material = new Material(shader)
			{
				name = System.IO.Path.GetFileNameWithoutExtension(path)
			};

			material.SetColor("_BaseColor", color);
			material.SetColor("_Color", color);
			material.SetFloat("_Smoothness", 0.4f);
			material.SetFloat("_Metallic", 0f);
			material.SetFloat("_Surface", 1f);
			material.SetFloat("_Blend", 0f);
			material.SetFloat("_ZWrite", 0f);
			material.SetOverrideTag("RenderType", "Transparent");
			material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
			material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
			material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
			material.DisableKeyword("_ALPHATEST_ON");
			material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

			AssetDatabase.CreateAsset(material, path);
			return material;
		}

		public static Material CreateUnlitMaterial(string path, Color color)		{
			if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
			{
				AssetDatabase.DeleteAsset(path);
			}

			var shader = Shader.Find("Universal Render Pipeline/Unlit");
			if (shader == null)
			{
				shader = Shader.Find("Unlit/Color");
			}

			var material = new Material(shader)
			{
				name = System.IO.Path.GetFileNameWithoutExtension(path)
			};

			material.SetColor("_BaseColor", color);
			material.SetColor("_Color", color);

			AssetDatabase.CreateAsset(material, path);
			return material;
		}

		public static PhysicsMaterial CreateFrictionlessMaterial(string path)
		{
			if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
			{
				AssetDatabase.DeleteAsset(path);
			}

			var material = new PhysicsMaterial("M_Frictionless")
			{
				dynamicFriction = 0f,
				staticFriction = 0f,
				bounciness = 0f
			};

			AssetDatabase.CreateAsset(material, path);
			return material;
		}

		public static void SetObjectField(Object target, string fieldName, Object value)
		{
			var serialized = new SerializedObject(target);
			var property = serialized.FindProperty(fieldName);
			if (property == null)
			{
				Debug.LogError($"Поле '{fieldName}' не найдено у {target.GetType().Name}");
				return;
			}

			property.objectReferenceValue = value;
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		public static void SetObjectArrayField(Object target, string fieldName, Object[] values)
		{
			var serialized = new SerializedObject(target);
			var property = serialized.FindProperty(fieldName);
			if (property == null)
			{
				Debug.LogError($"Поле '{fieldName}' не найдено у {target.GetType().Name}");
				return;
			}

			property.arraySize = values?.Length ?? 0;
			for (var i = 0; i < property.arraySize; i++)
			{
				property.GetArrayElementAtIndex(i).objectReferenceValue = values != null ? values[i] : null;
			}

			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		public static void SetBoolField(Object target, string fieldName, bool value)		{
			var serialized = new SerializedObject(target);
			var property = serialized.FindProperty(fieldName);
			if (property == null)
			{
				Debug.LogError($"Поле '{fieldName}' не найдено у {target.GetType().Name}");
				return;
			}

			property.boolValue = value;
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		public static void SetFloatField(Object target, string fieldName, float value)
		{
			var serialized = new SerializedObject(target);
			var property = serialized.FindProperty(fieldName);
			if (property == null)
			{
				Debug.LogError($"Поле '{fieldName}' не найдено у {target.GetType().Name}");
				return;
			}

			property.floatValue = value;
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		public static void SetVector3Field(Object target, string fieldName, Vector3 value)
		{
			var serialized = new SerializedObject(target);
			var property = serialized.FindProperty(fieldName);
			if (property == null)
			{
				Debug.LogError($"Поле '{fieldName}' не найдено у {target.GetType().Name}");
				return;
			}

			property.vector3Value = value;
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		public static void SetEnumField(Object target, string fieldName, int value)		{
			var serialized = new SerializedObject(target);
			var property = serialized.FindProperty(fieldName);
			if (property == null)
			{
				Debug.LogError($"Поле '{fieldName}' не найдено у {target.GetType().Name}");
				return;
			}

			property.enumValueIndex = value;
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		public static void SetVector3ArrayField(Object target, string fieldName, Vector3[] values)
		{
			var serialized = new SerializedObject(target);
			var property = serialized.FindProperty(fieldName);
			if (property == null)
			{
				Debug.LogError($"Поле '{fieldName}' не найдено у {target.GetType().Name}");
				return;
			}

			property.arraySize = values.Length;
			for (var i = 0; i < values.Length; i++)
			{
				property.GetArrayElementAtIndex(i).vector3Value = values[i];
			}

			serialized.ApplyModifiedPropertiesWithoutUndo();
		}
	}
}
