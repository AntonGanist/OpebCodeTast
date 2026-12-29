using UnityEngine;

namespace GrappleGame.Architecture.Core
{
	public readonly struct PlayerDiedEvent
	{
		public readonly Vector3 Position;

		public PlayerDiedEvent(Vector3 position)
		{
			Position = position;
		}
	}

	public readonly struct PlayerRespawnedEvent
	{
		public readonly Vector3 Position;

		public PlayerRespawnedEvent(Vector3 position)
		{
			Position = position;
		}
	}

	public readonly struct PlayerHealthChangedEvent
	{
		public readonly int Current;
		public readonly int Max;

		public PlayerHealthChangedEvent(int current, int max)
		{
			Current = current;
			Max = max;
		}
	}

	public readonly struct PlayerDamagedEvent
	{
		public readonly int Amount;

		public PlayerDamagedEvent(int amount)
		{
			Amount = amount;
		}
	}

	public readonly struct LevelCompletedEvent
	{
		public readonly float Time;
		public readonly int Deaths;

		public LevelCompletedEvent(float time, int deaths)
		{
			Time = time;
			Deaths = deaths;
		}
	}

	public readonly struct HookAttachedEvent
	{
		public readonly int Slot;

		public HookAttachedEvent(int slot)
		{
			Slot = slot;
		}
	}

	public readonly struct HookDetachedEvent
	{
		public readonly int Slot;

		public HookDetachedEvent(int slot)
		{
			Slot = slot;
		}
	}

	public readonly struct HookMissedEvent
	{
		public readonly int Slot;

		public HookMissedEvent(int slot)
		{
			Slot = slot;
		}
	}

	public readonly struct GrappleAimChangedEvent
	{
		public readonly bool CanGrapple;

		public GrappleAimChangedEvent(bool canGrapple)
		{
			CanGrapple = canGrapple;
		}
	}

	public readonly struct GamePausedEvent
	{
		public readonly bool Paused;

		public GamePausedEvent(bool paused)
		{
			Paused = paused;
		}
	}
}
