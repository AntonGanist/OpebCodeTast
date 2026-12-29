using System.Collections;
using GrappleGame.Architecture.Core;
using GrappleGame.Features.Grapple;
using GrappleGame.Features.Level;
using GrappleGame.Features.Player;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace GrappleGame.Features.UI
{
	/// <summary>
	/// HUD уровня: таймер, смерти, готовность двух крюков, подтягивание и финиш.
	/// Перезарядка крюков показана полосками, а не текстом.
	/// </summary>
	public sealed class HudView : MonoBehaviour
	{
		[Header("HUD")]
		[SerializeField] Text _timerText;
		[SerializeField] Text _deathsText;
		[SerializeField] Image _hookLeftFill;
		[SerializeField] Image _hookRightFill;
		[SerializeField] Text _hookLeftLabel;
		[SerializeField] Text _hookRightLabel;
		[SerializeField] Text _boostLabel;
		[SerializeField] Image[] _healthSegments;
		[SerializeField] Image _crosshair;
		[SerializeField] Image _deathFlash;
		[SerializeField] Image _hurtFlash;

		[Header("Панель победы")]
		[SerializeField] GameObject _winPanel;
		[SerializeField] Text _winTitle;
		[SerializeField] Text _winStats;
		[SerializeField] Button _restartButton;
		[SerializeField] Button _menuButton;

		[Header("Цвета")]
		[SerializeField] Color _crosshairIdle = Color.white;
		[SerializeField] Color _crosshairActive = new(1f, 0.77f, 0f);
		[SerializeField] Color _hookReady = new(1f, 0.77f, 0f);
		[SerializeField] Color _hookCooling = new(0.18f, 0.42f, 1f);
		[SerializeField] Color _hookAttached = new(0.18f, 0.8f, 0.25f);
		[SerializeField] Color _boostIdle = new(0.65f, 0.7f, 0.8f, 0.85f);
		[SerializeField] Color _boostActive = new(1f, 0.77f, 0f);
		[SerializeField] Color _healthFull = new(0.95f, 0.25f, 0.2f, 1f);
		[SerializeField] Color _healthEmpty = new(0.16f, 0.18f, 0.24f, 0.9f);

		IEventBus _eventBus;
		GameplayController _gameplay;
		SceneService _scenes;
		GrappleController _grapple;
		PlayerHealth _health;

		System.IDisposable _deathSub;
		System.IDisposable _respawnSub;
		System.IDisposable _completeSub;
		System.IDisposable _aimSub;
		System.IDisposable _damageSub;

		Coroutine _flashRoutine;
		Coroutine _hurtRoutine;

		[Inject]
		public void Construct(
			IEventBus eventBus,
			GameplayController gameplay,
			SceneService scenes,
			GrappleController grapple,
			PlayerHealth health)
		{
			_eventBus = eventBus;
			_gameplay = gameplay;
			_scenes = scenes;
			_grapple = grapple;
			_health = health;
		}

		void Start()
		{
			if (_winPanel != null)
			{
				_winPanel.SetActive(false);
			}

			if (_deathFlash != null)
			{
				SetFlashAlpha(0f);
			}

			if (_hurtFlash != null)
			{
				SetHurtAlpha(0f);
			}

			SetCrosshair(_crosshairIdle);
			UpdateHookBar(_hookLeftFill, _hookLeftLabel, 0);
			UpdateHookBar(_hookRightFill, _hookRightLabel, 1);

			_deathSub = _eventBus.Subscribe<PlayerDiedEvent>(OnPlayerDied);
			_respawnSub = _eventBus.Subscribe<PlayerRespawnedEvent>(OnPlayerRespawned);
			_completeSub = _eventBus.Subscribe<LevelCompletedEvent>(OnLevelCompleted);
			_aimSub = _eventBus.Subscribe<GrappleAimChangedEvent>(e => SetCrosshair(e.CanGrapple ? _crosshairActive : _crosshairIdle));
			_damageSub = _eventBus.Subscribe<PlayerDamagedEvent>(_ => OnPlayerDamaged());

			if (_restartButton != null)
			{
				_restartButton.onClick.AddListener(() => _scenes.RestartLevel());
			}

			if (_menuButton != null)
			{
				_menuButton.onClick.AddListener(() => _scenes.LoadMainMenu());
			}
		}

		void Update()
		{
			if (_gameplay != null)
			{
				if (_timerText != null)
				{
					_timerText.text = "Время: " + FormatTime(_gameplay.Elapsed);
				}

				if (_deathsText != null)
				{
					_deathsText.text = "Смертей: " + _gameplay.Deaths;
				}
			}

			UpdateHookBar(_hookLeftFill, _hookLeftLabel, 0);
			UpdateHookBar(_hookRightFill, _hookRightLabel, 1);
			UpdatePullLabel();
			UpdateHealth();
		}

		void UpdateHookBar(Image fill, Text label, int slot)
		{
			if (fill == null)
			{
				return;
			}

			var ready = _grapple != null ? _grapple.GetCooldown01(slot) : 1f;
			var attached = _grapple != null && _grapple.IsHookAttached(slot);
			fill.fillAmount = ready;

			var color = attached ? _hookAttached : ready >= 1f ? _hookReady : _hookCooling;
			fill.color = color;

			if (label != null)
			{
				label.color = color;
			}
		}

		void UpdatePullLabel()
		{
			if (_boostLabel == null)
			{
				return;
			}

			var pulling = _grapple != null && _grapple.IsPulling;
			_boostLabel.text = pulling ? "E · ПОДТЯГИВАНИЕ" : "E · подтягивание";
			_boostLabel.color = pulling ? _boostActive : _boostIdle;
		}

		void UpdateHealth()
		{
			if (_healthSegments == null || _healthSegments.Length == 0)
			{
				return;
			}

			var current = _health != null ? _health.Current : _healthSegments.Length;
			for (var i = 0; i < _healthSegments.Length; i++)
			{
				if (_healthSegments[i] != null)
				{
					_healthSegments[i].color = i < current ? _healthFull : _healthEmpty;
				}
			}
		}

		void OnDestroy()
		{
			_deathSub?.Dispose();
			_respawnSub?.Dispose();
			_completeSub?.Dispose();
			_aimSub?.Dispose();
			_damageSub?.Dispose();
		}

		void OnPlayerDied(PlayerDiedEvent evt)
		{
			if (_flashRoutine != null)
			{
				StopCoroutine(_flashRoutine);
			}

			_flashRoutine = StartCoroutine(FlashRoutine());
		}

		void OnPlayerDamaged()
		{
			if (_hurtFlash == null)
			{
				return;
			}

			if (_hurtRoutine != null)
			{
				StopCoroutine(_hurtRoutine);
			}

			_hurtRoutine = StartCoroutine(HurtRoutine());
		}

		void OnPlayerRespawned(PlayerRespawnedEvent evt)
		{
			if (_deathFlash != null)
			{
				SetFlashAlpha(0f);
			}

			if (_hurtFlash != null)
			{
				SetHurtAlpha(0f);
			}
		}

		void OnLevelCompleted(LevelCompletedEvent evt)
		{
			SetCrosshair(_crosshairIdle);

			if (_winPanel != null)
			{
				_winPanel.SetActive(true);
			}

			if (_winTitle != null)
			{
				_winTitle.text = "УРОВЕНЬ ПРОЙДЕН";
			}

			if (_winStats != null)
			{
				_winStats.text = "Время: " + FormatTime(evt.Time) + "\nСмертей: " + evt.Deaths;
			}
		}

		IEnumerator FlashRoutine()
		{
			SetFlashAlpha(0.45f);
			var duration = 0.55f;
			var time = 0f;
			while (time < duration)
			{
				time += Time.deltaTime;
				SetFlashAlpha(Mathf.Lerp(0.45f, 0f, time / duration));
				yield return null;
			}

			SetFlashAlpha(0f);
			_flashRoutine = null;
		}

		void SetFlashAlpha(float alpha)
		{
			if (_deathFlash == null)
			{
				return;
			}

			var color = _deathFlash.color;
			color.a = alpha;
			_deathFlash.color = color;
		}

		IEnumerator HurtRoutine()
		{
			SetHurtAlpha(0.28f);
			var duration = 0.25f;
			var time = 0f;
			while (time < duration)
			{
				time += Time.deltaTime;
				SetHurtAlpha(Mathf.Lerp(0.28f, 0f, time / duration));
				yield return null;
			}

			SetHurtAlpha(0f);
			_hurtRoutine = null;
		}

		void SetHurtAlpha(float alpha)
		{
			if (_hurtFlash == null)
			{
				return;
			}

			var color = _hurtFlash.color;
			color.a = alpha;
			_hurtFlash.color = color;
		}

		void SetCrosshair(Color color)
		{
			if (_crosshair != null)
			{
				_crosshair.color = color;
			}
		}

		public static string FormatTime(float seconds)
		{
			var minutes = Mathf.FloorToInt(seconds / 60f);
			var rest = Mathf.FloorToInt(seconds % 60f);
			return minutes.ToString("00") + ":" + rest.ToString("00");
		}
	}
}
