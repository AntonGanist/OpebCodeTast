using GrappleGame.Features.Player;
using UnityEngine;
using Zenject;

namespace GrappleGame.Features.Level
{
	/// <summary>Зелёная финишная зона.</summary>
	public sealed class FinishZone : MonoBehaviour
	{
		GameplayController _gameplay;
		bool _triggered;

		[Inject]
		public void Construct(GameplayController gameplay)
		{
			_gameplay = gameplay;
		}

		void OnTriggerEnter(Collider other)
		{
			if (_triggered || _gameplay == null)
			{
				return;
			}

			if (other.GetComponentInParent<PlayerRespawner>() == null)
			{
				return;
			}

			_triggered = true;
			_gameplay.CompleteLevel();
		}
	}
}
