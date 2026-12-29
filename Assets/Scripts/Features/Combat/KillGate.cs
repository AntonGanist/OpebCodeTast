using UnityEngine;

namespace GrappleGame.Features.Combat
{
	/// <summary>
	/// Барьер, который открывается, когда все назначенные монстры убиты.
	/// Если игрок погиб и монстры восстановились, барьер снова закрывается.
	/// </summary>
	public sealed class KillGate : MonoBehaviour
	{
		[SerializeField] GrappleEnemy[] _enemies;
		[SerializeField] Collider[] _blockers;
		[SerializeField] Renderer[] _visuals;

		public bool IsOpen { get; private set; }

		void Start()
		{
			Apply(false);
		}

		void Update()
		{
			Apply(AllEnemiesDead());
		}

		bool AllEnemiesDead()
		{
			if (_enemies == null || _enemies.Length == 0)
			{
				return false;
			}

			for (var i = 0; i < _enemies.Length; i++)
			{
				if (_enemies[i] == null || !_enemies[i].IsDead)
				{
					return false;
				}
			}

			return true;
		}

		void Apply(bool open)
		{
			if (IsOpen == open)
			{
				return;
			}

			IsOpen = open;

			if (_blockers != null)
			{
				for (var i = 0; i < _blockers.Length; i++)
				{
					if (_blockers[i] != null)
					{
						_blockers[i].enabled = !open;
					}
				}
			}

			if (_visuals != null)
			{
				for (var i = 0; i < _visuals.Length; i++)
				{
					if (_visuals[i] != null)
					{
						_visuals[i].enabled = !open;
					}
				}
			}
		}
	}
}
