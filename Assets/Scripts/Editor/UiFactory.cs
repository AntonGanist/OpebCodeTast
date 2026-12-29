using GrappleGame.Architecture.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace GrappleGame.EditorTools
{
	public static class UiFactory
	{
		static Font _font;

		public static Font DefaultFont
		{
			get
			{
				if (_font != null)
				{
					return _font;
				}

				_font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
				if (_font == null)
				{
					_font = Resources.GetBuiltinResource<Font>("Arial.ttf");
				}

				if (_font == null)
				{
					_font = Font.CreateDynamicFontFromOSFont("Arial", 20);
				}

				return _font;
			}
		}

		public static Canvas CreateCanvas(string name, Transform parent = null)
		{
			var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
			if (parent != null)
			{
				go.transform.SetParent(parent, false);
			}

			var canvas = go.GetComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 0;

			var scaler = go.GetComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920f, 1080f);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0.5f;

			return canvas;
		}

		public static void CreateEventSystem()
		{
			var go = new GameObject("EventSystem");
			go.AddComponent<EventSystem>();
			go.AddComponent<InputSystemUIInputModule>();
			go.AddComponent<UiInputBootstrap>();
		}

		public static RectTransform CreateRect(
			Transform parent,
			string name,
			Vector2 anchorMin,
			Vector2 anchorMax,
			Vector2 pivot,
			Vector2 anchoredPosition,
			Vector2 sizeDelta)
		{
			var go = new GameObject(name, typeof(RectTransform));
			var rect = go.GetComponent<RectTransform>();
			rect.SetParent(parent, false);
			rect.anchorMin = anchorMin;
			rect.anchorMax = anchorMax;
			rect.pivot = pivot;
			rect.anchoredPosition = anchoredPosition;
			rect.sizeDelta = sizeDelta;
			return rect;
		}

		public static RectTransform StretchRect(Transform parent, string name)
		{
			var rect = CreateRect(parent, name, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
			return rect;
		}

		public static Image CreateImage(
			Transform parent,
			string name,
			Color color,
			Vector2 anchorMin,
			Vector2 anchorMax,
			Vector2 pivot,
			Vector2 anchoredPosition,
			Vector2 sizeDelta,
			bool raycastTarget = false)
		{
			var rect = CreateRect(parent, name, anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);
			var image = rect.gameObject.AddComponent<Image>();
			image.color = color;
			image.raycastTarget = raycastTarget;
			return image;
		}

		public static Image CreateFullscreenImage(Transform parent, string name, Color color, bool raycastTarget = false)
		{
			var rect = StretchRect(parent, name);
			var image = rect.gameObject.AddComponent<Image>();
			image.color = color;
			image.raycastTarget = raycastTarget;
			return image;
		}

		public static Text CreateText(
			Transform parent,
			string name,
			string content,
			int fontSize,
			Color color,
			TextAnchor alignment,
			Vector2 anchorMin,
			Vector2 anchorMax,
			Vector2 pivot,
			Vector2 anchoredPosition,
			Vector2 sizeDelta,
			FontStyle style = FontStyle.Normal)
		{
			var rect = CreateRect(parent, name, anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);
			var text = rect.gameObject.AddComponent<Text>();
			text.font = DefaultFont;
			text.text = content;
			text.fontSize = fontSize;
			text.color = color;
			text.alignment = alignment;
			text.fontStyle = style;
			text.raycastTarget = false;
			text.horizontalOverflow = HorizontalWrapMode.Wrap;
			text.verticalOverflow = VerticalWrapMode.Overflow;
			text.lineSpacing = 1f;
			return text;
		}

		public static Button CreateButton(
			Transform parent,
			string name,
			string label,
			Vector2 anchorMin,
			Vector2 anchorMax,
			Vector2 pivot,
			Vector2 anchoredPosition,
			Vector2 sizeDelta,
			Color background,
			int fontSize = 24)
		{
			var rect = CreateRect(parent, name, anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);
			var image = rect.gameObject.AddComponent<Image>();
			image.color = background;

			var button = rect.gameObject.AddComponent<Button>();
			button.targetGraphic = image;
			button.navigation = new Navigation { mode = Navigation.Mode.None };

			var colors = button.colors;
			colors.normalColor = Color.white;
			colors.highlightedColor = new Color(0.82f, 0.87f, 1f);
			colors.pressedColor = new Color(0.6f, 0.7f, 0.9f);
			colors.selectedColor = new Color(0.82f, 0.87f, 1f);
			colors.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.5f);
			colors.colorMultiplier = 1f;
			button.colors = colors;

			var text = CreateText(
				rect,
				"Label",
				label,
				fontSize,
				GeneratorUtil.LightText,
				TextAnchor.MiddleCenter,
				Vector2.zero,
				Vector2.one,
				new Vector2(0.5f, 0.5f),
				Vector2.zero,
				Vector2.zero,
				FontStyle.Bold);

			text.rectTransform.offsetMin = new Vector2(8f, 4f);
			text.rectTransform.offsetMax = new Vector2(-8f, -4f);

			return button;
		}

		public static Slider CreateSlider(
			Transform parent,
			string name,
			Vector2 anchorMin,
			Vector2 anchorMax,
			Vector2 pivot,
			Vector2 anchoredPosition,
			Vector2 sizeDelta,
			Color fillColor)
		{
			var rect = CreateRect(parent, name, anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);
			var slider = rect.gameObject.AddComponent<Slider>();

			var background = CreateImage(
				rect,
				"Background",
				new Color(0.16f, 0.18f, 0.23f, 1f),
				new Vector2(0f, 0.25f),
				new Vector2(1f, 0.75f),
				new Vector2(0.5f, 0.5f),
				Vector2.zero,
				Vector2.zero);

			var fillArea = CreateRect(rect, "Fill Area", new Vector2(0f, 0.25f), new Vector2(1f, 0.75f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-16f, 0f));
			fillArea.offsetMin = new Vector2(8f, 0f);
			fillArea.offsetMax = new Vector2(-8f, 0f);

			var fillRect = CreateRect(fillArea, "Fill", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 0f));
			fillRect.offsetMin = Vector2.zero;
			fillRect.offsetMax = Vector2.zero;
			var fillImage = fillRect.gameObject.AddComponent<Image>();
			fillImage.color = fillColor;
			fillImage.type = Image.Type.Filled;
			fillImage.fillMethod = Image.FillMethod.Horizontal;
			fillImage.fillAmount = 1f;
			fillImage.raycastTarget = false;

			var handleArea = CreateRect(rect, "Handle Slide Area", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-16f, 0f));
			handleArea.offsetMin = new Vector2(8f, 0f);
			handleArea.offsetMax = new Vector2(-8f, 0f);

			var handleRect = CreateRect(handleArea, "Handle", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(18f, 0f));
			handleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 18f);
			var handleImage = handleRect.gameObject.AddComponent<Image>();
			handleImage.color = Color.white;

			slider.fillRect = fillRect;
			slider.handleRect = handleRect;
			slider.targetGraphic = handleImage;
			slider.direction = Slider.Direction.LeftToRight;
			slider.minValue = 0f;
			slider.maxValue = 1f;
			slider.wholeNumbers = false;
			slider.navigation = new Navigation { mode = Navigation.Mode.None };

			// Клик по всей полосе слайдера, а не только по ручке.
			background.raycastTarget = true;

			return slider;
		}
	}
}
