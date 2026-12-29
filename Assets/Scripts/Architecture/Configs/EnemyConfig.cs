using GrappleGame.Architecture.Attributes;
using UnityEngine;

namespace GrappleGame.Architecture.Configs
{
	[CreateAssetMenu(menuName = "GrappleGame/Configs/Enemy", fileName = "EnemyConfig")]
	public sealed class EnemyConfig : ScriptableObject
	{
		[Header("Бой")]
		[Label("Скорость убийства, м/с")]
		[Tooltip("Если относительная скорость столкновения игрока и врага не меньше этого значения, враг погибает и не наносит урон.")]
		public float KillSpeed = 12f;

		[Label("Урон при касании")]
		[Tooltip("Сколько здоровья теряет игрок, столкнувшись с врагом на низкой скорости.")]
		public int ContactDamage = 1;
	}
}
