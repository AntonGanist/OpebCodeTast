using System;
using UnityEngine;

namespace GrappleGame.Architecture.Input
{
	/// <summary>
	/// Единая точка ввода. События приходят из Input System при изменении состояния
	/// действий, поэтому игровому коду не нужно опрашивать клавиши каждый кадр.
	/// </summary>
	public interface IInputHandler
	{
		/// <summary>Направление движения (WASD / стик). Приходит при изменении.</summary>
		event Action<Vector2> MoveChanged;

		/// <summary>Дельта обзора (мышь / стик). Приходит при изменении.</summary>
		event Action<Vector2> LookChanged;

		/// <summary>Прыжок нажат.</summary>
		event Action JumpPerformed;

		/// <summary>Состояние левого крюка: true — зажат, false — отпущен.</summary>
		event Action<bool> HookLeftHeld;

		/// <summary>Состояние правого крюка: true — зажат, false — отпущен.</summary>
		event Action<bool> HookRightHeld;

		/// <summary>Состояние подтягивания крюка: true — клавиша зажата, false — отпущена.</summary>
		event Action<bool> BoostHeld;

		/// <summary>Состояние ослабления крюка: true — Q зажата, false — отпущена.</summary>
		event Action<bool> LowerHeld;

		/// <summary>Пауза нажата.</summary>
		event Action PausePerformed;
	}
}
