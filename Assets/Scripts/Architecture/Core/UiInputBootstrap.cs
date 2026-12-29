using UnityEngine;
using UnityEngine.InputSystem.UI;

namespace GrappleGame.Architecture.Core
{
	/// <summary>
	/// Назначает UI-модулю стандартные действия Input System прямо в Awake,
	/// чтобы не хранить в сцене ссылки на несохранённые действия.
	/// </summary>
	[RequireComponent(typeof(InputSystemUIInputModule))]
	public sealed class UiInputBootstrap : MonoBehaviour
	{
		void Awake()
		{
			var module = GetComponent<InputSystemUIInputModule>();
			if (module.actionsAsset == null)
			{
				module.AssignDefaultActions();
			}
		}
	}
}
