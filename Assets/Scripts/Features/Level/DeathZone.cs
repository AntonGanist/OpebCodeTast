using GrappleGame.Features.Player;
using UnityEngine;

namespace GrappleGame.Features.Level
{
	/// <summary>Красная зона смерти. Убивает игрока при касании.</summary>
	public sealed class DeathZone : MonoBehaviour
	{
		void OnTriggerEnter(Collider other)
		{
			var respawner = other.GetComponentInParent<PlayerRespawner>();
			if (respawner != null)
			{
				respawner.Kill();
			}
		}
	}
}
