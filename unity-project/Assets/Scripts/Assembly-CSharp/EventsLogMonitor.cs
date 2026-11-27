using UnityEngine;
using UnityEngine.UI;

public class EventsLogMonitor : MonoBehaviour
{
	public Text EventsLogText;

	public Scrollbar eventsVerticalScrollbar;

	public bool updated;

	private void Update()
	{
		if (EventsLogText.rectTransform.offsetMax.y < 0f)
		{
		}
		if (!updated)
		{
			MakeTheSizeRightAgain();
		}
	}

	public void MakeTheSizeRightAgain()
	{
		float a = 0f;
		float a2 = 0f;
		a = Mathf.Min(a, EventsLogText.rectTransform.offsetMin.y);
		a2 = Mathf.Max(a2, EventsLogText.rectTransform.offsetMax.y);
		You component = GameObject.Find("Player").GetComponent<You>();
		float num = 0f;
		num = ((component.bands.Count <= 0) ? ((float)component.age * 3.5f * 90f + (float)EventHandler.instance.eventLog.Count) : ((float)component.age * 3.5f * 100f + (float)EventHandler.instance.eventLog.Count));
		EventsLogText.rectTransform.sizeDelta = new Vector2(EventsLogText.rectTransform.sizeDelta.x, num);
		if (component.age < 15)
		{
			EventsLogText.rectTransform.offsetMax = new Vector2(EventsLogText.rectTransform.offsetMax.x, num * 0.3f);
		}
		updated = true;
	}
}
