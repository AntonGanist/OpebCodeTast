using GrappleGame.Architecture.Attributes;
using UnityEngine;

namespace GrappleGame.Architecture.Configs
{
	[CreateAssetMenu(menuName = "GrappleGame/Configs/Camera", fileName = "CameraConfig")]
	public sealed class CameraConfig : ScriptableObject
	{
		[Label("Чувствительность мыши")]
		[Tooltip("Базовая чувствительность, градусов на пиксель движения мыши.")]
		public float MouseSensitivity = 0.11f;

		[Label("Минимальный наклон, °")]
		public float MinPitch = -85f;

		[Label("Максимальный наклон, °")]
		public float MaxPitch = 85f;

		[Label("Угол обзора камеры, °")]
		public float FieldOfView = 75f;
	}
}
