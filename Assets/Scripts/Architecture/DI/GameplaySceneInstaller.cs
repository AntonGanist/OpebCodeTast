using GrappleGame.Features.Combat;
using GrappleGame.Features.Grapple;
using GrappleGame.Features.Level;
using GrappleGame.Features.Player;
using GrappleGame.Features.UI;
using Zenject;

namespace GrappleGame.Architecture.DI
{
	/// <summary>
	/// Привязки сцены уровня. MonoInstaller лежит на объекте SceneContext,
	/// у контекста включён флаг поиска соседних инсталлеров.
	/// </summary>
	public sealed class GameplaySceneInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			Container.Bind<RespawnPoint>().FromComponentInHierarchy().AsSingle();
			Container.Bind<PlayerController>().FromComponentInHierarchy().AsSingle();
			Container.Bind<PlayerHealth>().FromComponentInHierarchy().AsSingle();
			Container.Bind<PlayerLook>().FromComponentInHierarchy().AsSingle();
			Container.Bind<GrappleController>().FromComponentInHierarchy().AsSingle();
			Container.Bind<PlayerRespawner>().FromComponentInHierarchy().AsSingle();
			Container.Bind<GameplayController>().FromComponentInHierarchy().AsSingle();
			Container.Bind<EnemyRegistry>().FromComponentInHierarchy().AsSingle();
			Container.Bind<HudView>().FromComponentInHierarchy().AsSingle();
			Container.Bind<PauseController>().FromComponentInHierarchy().AsSingle();
		}
	}
}
