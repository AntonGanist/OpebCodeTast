using GrappleGame.Architecture.Configs;
using GrappleGame.Architecture.Core;
using GrappleGame.Architecture.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace GrappleGame.Architecture.DI
{
	/// <summary>
	/// Глобальные зависимости: конфиги, event bus, настройки, ввод, навигация.
	/// Устанавливается из ProjectContext.prefab (Resources/ProjectContext).
	/// </summary>
	public sealed class ProjectInstaller : MonoInstaller
	{
		[SerializeField] PlayerConfig _playerConfig;
		[SerializeField] GrappleConfig _grappleConfig;
		[SerializeField] CameraConfig _cameraConfig;
		[SerializeField] LevelConfig _levelConfig;
		[SerializeField] EnemyConfig _enemyConfig;
		[SerializeField] InputActionAsset _inputActions;

		public override void InstallBindings()
		{
			if (_playerConfig != null)
			{
				Container.BindInstance(_playerConfig).AsSingle();
			}

			if (_grappleConfig != null)
			{
				Container.BindInstance(_grappleConfig).AsSingle();
			}

			if (_cameraConfig != null)
			{
				Container.BindInstance(_cameraConfig).AsSingle();
			}

			if (_levelConfig != null)
			{
				Container.BindInstance(_levelConfig).AsSingle();
			}

			if (_enemyConfig != null)
			{
				Container.BindInstance(_enemyConfig).AsSingle();
			}

			if (_inputActions != null)
			{
				Container.BindInstance(_inputActions).AsSingle();
			}

			Container.BindInterfacesAndSelfTo<EventBus>().AsSingle();
			Container.Bind<GameSettingsService>().AsSingle();
			Container.BindInterfacesAndSelfTo<InputHandler>().AsSingle().NonLazy();
			Container.Bind<SceneService>().AsSingle();
		}
	}
}
