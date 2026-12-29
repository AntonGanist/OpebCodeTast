using GrappleGame.Architecture.Attributes;
using UnityEngine;

namespace GrappleGame.Architecture.Configs
{
	[CreateAssetMenu(menuName = "GrappleGame/Configs/Grapple", fileName = "GrappleConfig")]
	public sealed class GrappleConfig : ScriptableObject
	{
		[Header("Захват")]
		[Label("Максимальная дальность, м")]
		[Tooltip("Длина луча, которым крюк ищет якорь.")]
		public float MaxRange = 65f;

		[Label("Маска слоёв для луча")]
		public LayerMask RayMask = ~0;

		[Header("Притяжение")]
		[Label("Ускорение притяжения, м/с²")]
		[Tooltip("Постоянная сила, тянущая игрока к точке зацепа.")]
		public float PullAcceleration = 32f;

		[Label("Упругость троса")]
		[Tooltip("Дополнительная сила при натянутом тросе.")]
		public float RopeStiffness = 14f;

		[Label("Скорость подтягивания, м/с")]
		public float ReelSpeed = 6f;

		[Label("Минимальная длина троса, м")]
		public float MinRopeLength = 3f;

		[Label("Гашение рывка троса")]
		[Range(0f, 1f)]
		[Tooltip("Доля скорости, направленной от якоря, которая гасится.")]
		public float RopeConstraint = 0.85f;

		[Header("Перезарядка")]
		[Label("Перезарядка крюка, с")]
		[Tooltip("Отсчёт начинается после отпускания зацепившегося крюка. Промах не тратит заряд.")]
		public float HookCooldown = 1f;

		[Header("Подтягивание (E)")]
		[Label("Сила подтягивания")]
		[Range(0f, 5f)]
		[Tooltip("Множитель тяги, пока зажата E. Без E игрок просто висит на тросе.")]
		public float PullStrength = 1f;

		[Label("Длительность разгона, с")]
		[Range(0.05f, 2f)]
		[Tooltip("За сколько секунд тяга плавно выходит на полную мощность.")]
		public float PullRampDuration = 0.35f;

		[Label("Кривая подтягивания")]
		[Tooltip("Прогресс 0..1 по горизонтали, доля тяги 0..1 по вертикали.")]
		public AnimationCurve PullRampCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[Header("Ослабление крюка (Q)")]
		[Label("Скорость ослабления, м/с")]
		[Tooltip("С какой скоростью трос вытравливается, пока зажата Q. Игрок опускается примерно с этой скоростью.")]
		public float LowerSpeed = 6f;

		[Header("Притягиваемые предметы")]
		[Label("Ускорение притяжения, м/с²")]
		[Tooltip("Сила, с которой зацепленный предмет летит к игроку.")]
		public float ObjectPullAcceleration = 45f;

		[Label("Предельная скорость, м/с")]
		[Tooltip("Максимальная скорость притягиваемого предмета.")]
		public float ObjectMaxSpeed = 14f;

		[Label("Дистанция остановки, м")]
		[Tooltip("На каком расстоянии от игрока предмет перестаёт притягиваться.")]
		public float ObjectStopDistance = 2.5f;

		/// <summary>
		/// Множитель тяги для текущей доли разгона подтягивания.
		/// Без E доля равна нулю, поэтому игрок висит без ускорения к якорю.
		/// </summary>
		public float EvaluatePullStrength(float progress)
		{
			var t = Mathf.Clamp01(progress);
			var factor = PullRampCurve != null && PullRampCurve.length > 0
				? Mathf.Clamp01(PullRampCurve.Evaluate(t))
				: t;

			return Mathf.Max(0f, PullStrength) * factor;
		}
	}
}
