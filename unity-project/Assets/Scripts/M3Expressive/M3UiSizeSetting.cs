using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Settings > UI: an "Interface Size" slider (75-100%) under the events-log speed slider.
// Built by cloning that slider and its label so it matches the existing settings list.
// The new size is applied when the finger lifts, so the slider doesn't move while being dragged.
public static class M3UiSizeSetting
{
	private const string SliderName = "M3InterfaceSize";
	private const string LabelName = "M3InterfaceSizeLabel";
	private const float MinPercent = 75f;
	private const float MaxPercent = 100f;

	public static void Install()
	{
		SettingsHandler[] all = Object.FindObjectsByType<SettingsHandler>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		SettingsHandler settings = all.Length > 0 ? all[0] : null;
		if (settings == null || settings.eventsLogSpeed == null || settings.eventsLogHeader == null)
		{
			return;
		}
		Transform parent = settings.eventsLogSpeed.transform.parent;
		if (parent == null || parent.Find(SliderName) != null)
		{
			return;
		}
		Text label = Object.Instantiate(settings.eventsLogHeader, parent, false);
		label.name = LabelName;
		Slider slider = Object.Instantiate(settings.eventsLogSpeed, parent, false);
		slider.name = SliderName;
		int index = settings.eventsLogSpeed.transform.GetSiblingIndex();
		label.transform.SetSiblingIndex(index + 1);
		slider.transform.SetSiblingIndex(index + 2);

		// Drop the cloned scroll-speed listener (it would overwrite that setting).
		slider.onValueChanged = new Slider.SliderEvent();
		slider.wholeNumbers = true;
		slider.minValue = MinPercent;
		slider.maxValue = MaxPercent;
		slider.SetValueWithoutNotify(ToPercent(M3ScreenFit.UiScale));
		SetLabel(label, slider.value);
		slider.onValueChanged.AddListener((float v) => SetLabel(label, v));

		EventTrigger trigger = slider.gameObject.GetComponent<EventTrigger>();
		if (trigger == null)
		{
			trigger = slider.gameObject.AddComponent<EventTrigger>();
		}
		EventTrigger.Entry up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
		up.callback.AddListener((BaseEventData _) => Apply(slider.value));
		trigger.triggers.Add(up);

		// Make room in the settings column if its height isn't driven by a layout.
		RectTransform column = parent as RectTransform;
		if (column != null)
		{
			float added = Height(label.rectTransform) + Height((RectTransform)slider.transform) + 10f;
			column.sizeDelta = new Vector2(column.sizeDelta.x, column.sizeDelta.y + added);
		}
	}

	private static float ToPercent(float uiScale)
	{
		return Mathf.Clamp(Mathf.Round(100f / uiScale), MinPercent, MaxPercent);
	}

	private static void Apply(float percent)
	{
		float scale = 100f / Mathf.Clamp(percent, MinPercent, MaxPercent);
		if (Mathf.Abs(scale - M3ScreenFit.UiScale) > 0.001f)
		{
			M3ScreenFit.SetUiScale(scale);
		}
	}

	private static void SetLabel(Text label, float percent)
	{
		label.text = "Interface Size: " + Mathf.RoundToInt(percent) + "%";
	}

	private static float Height(RectTransform rt)
	{
		return rt.rect.height * rt.localScale.y;
	}
}
