using GrappleGame.Architecture.Attributes;
using UnityEngine;

namespace GrappleGame.Architecture.Configs
{
	[CreateAssetMenu(menuName = "GrappleGame/Configs/Player", fileName = "PlayerConfig")]
	public sealed class PlayerConfig : ScriptableObject
	{
		[Header("Масса и геометрия")]
		[Label("Масса игрока, кг")]
		public float Mass = 70f;

		[Label("Высота капсулы, м")]
		public float Height = 1.8f;

		[Label("Радиус капсулы, м")]
		public float Radius = 0.35f;

		[Label("Маска поверхности под ногами")]
		public LayerMask GroundMask = ~0;

		[Header("Движение")]
		[Label("Ускорение разгона, м/с²")]
		[Tooltip("Насколько быстро игрок набирает скорость при вводе направления.")]
		public float MoveAcceleration = 55f;

		[Label("Максимальная скорость, м/с")]
		[Tooltip("Предел горизонтальной скорости без крюка.")]
		public float MaxSpeed = 13f;

		[Label("Доля управления в воздухе")]
		[Range(0f, 1f)]
		[Tooltip("Какая часть ускорения доступна в полёте.")]
		public float AirControl = 0.4f;

		[Label("Торможение на земле, м/с²")]
		[Tooltip("Замедление без ввода. Малое значение даёт скольжение.")]
		public float GroundBrake = 3.5f;

		[Label("Высота прыжка, м")]
		[Tooltip("Начальная скорость прыжка считается из этой высоты и гравитации.")]
		public float JumpHeight = 1.8f;

		[Label("Множитель гравитации")]
		[Tooltip("Во сколько раз гравитация сильнее обычной. Ускоряет падение.")]
		public float GravityMultiplier = 2f;

		[Label("Предельная скорость падения, м/с")]
		public float TerminalVelocity = 55f;

		[Header("Здоровье")]
		[Label("Максимум здоровья")]
		[Tooltip("Сколько ударов монстров выдерживает игрок.")]
		public int MaxHealth = 3;

		[Label("Неуязвимость после удара, с")]
		[Tooltip("Пока действует неуязвимость, новые удары игнорируются.")]
		public float HitInvulnerability = 1.2f;

		[Header("Смерть и возрождение")]
		[Label("Задержка возрождения, с")]
		public float RespawnDelay = 0.7f;
	}
}
