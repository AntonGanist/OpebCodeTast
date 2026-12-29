using System.Collections;
using GrappleGame.Architecture.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

namespace GrappleGame.Features.UI
{
	/// <summary>Экран загрузки: асинхронно грузит следующую сцену и показывает прогресс.</summary>
	public sealed class LoadingScreenView : MonoBehaviour
	{
		[SerializeField] Image _progressFill;
		[SerializeField] Text _progressText;
		[SerializeField] Text _tipText;

		static readonly string[] Tips =
		{
			"ЛКМ и ПКМ цепляют крюки за жёлтые точки.",
			"После отпускания крюк перезаряжается 1 секунду.",
			"Зажми E на крюке — подтянешься быстрее.",
			"Зажми Q на крюке — плавно опустишься вниз.",
			"Оранжевые ящики можно притянуть крюком к себе.",
			"Синие поверхности скользят: тормози заранее.",
			"Красное убивает. Зелёное завершает уровень.",
			"Фиолетовые платформы движутся — не зевай.",
			"Голубые зоны меняют гравитацию: можно ходить по потолку."
		};

		SceneService _scenes;

		[Inject]
		public void Construct(SceneService scenes)
		{
			_scenes = scenes;
		}

		void Start()
		{
			if (_tipText != null)
			{
				_tipText.text = Tips[Random.Range(0, Tips.Length)];
			}

			StartCoroutine(LoadRoutine());
		}

		IEnumerator LoadRoutine()
		{
			var target = _scenes.ConsumePendingScene();
			if (string.IsNullOrEmpty(target))
			{
				target = SceneNames.MainMenu;
			}

			var operation = SceneManager.LoadSceneAsync(target, LoadSceneMode.Single);
			if (operation == null)
			{
				yield break;
			}

			operation.allowSceneActivation = false;

			var elapsed = 0f;
			const float minimumDisplayTime = 1.1f;

			while (operation.progress < 0.9f)
			{
				elapsed += Time.unscaledDeltaTime;
				SetProgress(Mathf.Clamp01(operation.progress / 0.9f));
				yield return null;
			}

			while (elapsed < minimumDisplayTime)
			{
				elapsed += Time.unscaledDeltaTime;
				SetProgress(Mathf.Clamp01(elapsed / minimumDisplayTime));
				yield return null;
			}

			SetProgress(1f);
			yield return new WaitForSecondsRealtime(0.12f);
			operation.allowSceneActivation = true;
		}

		void SetProgress(float value)
		{
			if (_progressFill != null)
			{
				_progressFill.fillAmount = value;
			}

			if (_progressText != null)
			{
				_progressText.text = Mathf.RoundToInt(value * 100f) + "%";
			}
		}
	}
}
