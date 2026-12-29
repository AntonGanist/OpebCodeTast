using UnityEngine;
using Zenject;

namespace GrappleGame.Architecture.Core
{
	/// <summary>
	/// Пользовательские настройки, сохраняются в PlayerPrefs.
	/// </summary>
	public sealed class GameSettingsService : IInitializable
	{
		const string SensitivityKey = "grapple.sensitivity";
		const string VolumeKey = "grapple.volume";

		public float SensitivityMultiplier { get; private set; } = 1f;
		public float MasterVolume { get; private set; } = 0.8f;

		public void Initialize()
		{
			SensitivityMultiplier = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, 1f), 0.1f, 3f);
			MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.8f));
			AudioListener.volume = MasterVolume;
		}

		public void SetSensitivity(float value)
		{
			SensitivityMultiplier = Mathf.Clamp(value, 0.1f, 3f);
			PlayerPrefs.SetFloat(SensitivityKey, SensitivityMultiplier);
			PlayerPrefs.Save();
		}

		public void SetMasterVolume(float value)
		{
			MasterVolume = Mathf.Clamp01(value);
			AudioListener.volume = MasterVolume;
			PlayerPrefs.SetFloat(VolumeKey, MasterVolume);
			PlayerPrefs.Save();
		}
	}
}
