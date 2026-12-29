using GrappleGame.Features.UI;
using Zenject;

namespace GrappleGame.Architecture.DI
{
	public sealed class LoadingSceneInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			Container.Bind<LoadingScreenView>().FromComponentInHierarchy().AsSingle();
		}
	}
}
