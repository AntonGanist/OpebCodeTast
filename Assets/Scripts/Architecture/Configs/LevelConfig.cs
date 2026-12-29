using GrappleGame.Architecture.Attributes;
using UnityEngine;

namespace GrappleGame.Architecture.Configs
{
	[CreateAssetMenu(menuName = "GrappleGame/Configs/Level", fileName = "LevelConfig")]
	public sealed class LevelConfig : ScriptableObject
	{
		[Label("Название уровня")]
		public string DisplayName = "Полигон 01";

		[Label("Целевое время, с")]
		[Tooltip("Ориентировочное время прохождения. Показывается в HUD.")]
		public float TargetTime = 120f;
	}
}
