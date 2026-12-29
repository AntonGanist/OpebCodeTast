using UnityEngine.SceneManagement;

namespace GrappleGame.Architecture.Core
{
	/// <summary>
	/// Навигация между сценами через экран загрузки.
	/// Живёт в ProjectContext, поэтому хранит "следующую" сцену между кадрами.
	/// </summary>
	public sealed class SceneService
	{
		string _pendingScene;

		public string ConsumePendingScene()
		{
			var scene = _pendingScene;
			_pendingScene = null;
			return scene;
		}

		public void LoadLevel()
		{
			GoThroughLoading(SceneNames.Level);
		}

		public void RestartLevel()
		{
			GoThroughLoading(SceneNames.Level);
		}

		public void LoadMainMenu()
		{
			GoThroughLoading(SceneNames.MainMenu);
		}

		public void GoThroughLoading(string sceneName)
		{
			_pendingScene = sceneName;
			SceneManager.LoadScene(SceneNames.Loading);
		}
	}
}
