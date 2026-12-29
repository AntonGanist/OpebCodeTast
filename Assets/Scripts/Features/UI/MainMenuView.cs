using GrappleGame.Architecture.Core;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace GrappleGame.Features.UI
{
	public sealed class MainMenuView : MonoBehaviour
	{
		[SerializeField] Button _playButton;
		[SerializeField] Button _settingsButton;
		[SerializeField] Button _quitButton;
		[SerializeField] Button _backButton;
		[SerializeField] GameObject _settingsPanel;
		[SerializeField] Slider _sensitivitySlider;
		[SerializeField] Slider _volumeSlider;
		[SerializeField] Text _sensitivityValue;
		[SerializeField] Text _volumeValue;

		SceneService _scenes;
		GameSettingsService _settings;

		[Inject]
		public void Construct(SceneService scenes, GameSettingsService settings)
		{
			_scenes = scenes;
			_settings = settings;
		}

		void Start()
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;

			if (_settingsPanel != null)
			{
				_settingsPanel.SetActive(false);
			}

			if (_playButton != null)
			{
				_playButton.onClick.AddListener(() => _scenes.LoadLevel());
			}

			if (_settingsButton != null)
			{
				_settingsButton.onClick.AddListener(OpenSettings);
			}

			if (_quitButton != null)
			{
				_quitButton.onClick.AddListener(Quit);
			}

			if (_backButton != null)
			{
				_backButton.onClick.AddListener(CloseSettings);
			}

			if (_sensitivitySlider != null)
			{
				_sensitivitySlider.minValue = 0.2f;
				_sensitivitySlider.maxValue = 3f;
				_sensitivitySlider.SetValueWithoutNotify(_settings.SensitivityMultiplier);
				_sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
			}

			if (_volumeSlider != null)
			{
				_volumeSlider.minValue = 0f;
				_volumeSlider.maxValue = 1f;
				_volumeSlider.SetValueWithoutNotify(_settings.MasterVolume);
				_volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
			}

			UpdateLabels();
		}

		void OpenSettings()
		{
			if (_settingsPanel == null)
			{
				return;
			}

			_settingsPanel.SetActive(true);
			_sensitivitySlider?.SetValueWithoutNotify(_settings.SensitivityMultiplier);
			_volumeSlider?.SetValueWithoutNotify(_settings.MasterVolume);
			UpdateLabels();
		}

		void CloseSettings()
		{
			if (_settingsPanel != null)
			{
				_settingsPanel.SetActive(false);
			}
		}

		void OnSensitivityChanged(float value)
		{
			_settings.SetSensitivity(value);
			UpdateLabels();
		}

		void OnVolumeChanged(float value)
		{
			_settings.SetMasterVolume(value);
			UpdateLabels();
		}

		void UpdateLabels()
		{
			if (_sensitivityValue != null)
			{
				_sensitivityValue.text = _settings.SensitivityMultiplier.ToString("0.00") + "x";
			}

			if (_volumeValue != null)
			{
				_volumeValue.text = Mathf.RoundToInt(_settings.MasterVolume * 100f) + "%";
			}
		}

		static void Quit()
		{
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#else
			Application.Quit();
#endif
		}
	}
}
