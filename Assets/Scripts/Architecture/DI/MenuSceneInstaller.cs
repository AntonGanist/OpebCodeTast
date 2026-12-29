using GrappleGame.Features.UI;
using Zenject;

namespace GrappleGame.Architecture.DI
{
	public sealed class MenuSceneInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			Container.Bind<MainMenuView>().FromComponentInHierarchy().AsSingle();
		}
	}
}
