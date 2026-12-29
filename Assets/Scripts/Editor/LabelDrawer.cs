using GrappleGame.Architecture.Attributes;
using UnityEditor;
using UnityEngine;

namespace GrappleGame.EditorTools
{
	/// <summary>Рисует поле с подписью из <see cref="LabelAttribute"/>.</summary>
	[CustomPropertyDrawer(typeof(LabelAttribute))]
	public sealed class LabelDrawer : PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			var attribute = (LabelAttribute)this.attribute;
			EditorGUI.PropertyField(position, property, new GUIContent(attribute.Label), true);
		}

		public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
		{
			return EditorGUI.GetPropertyHeight(property, true);
		}
	}
}
