using System;
using System.Collections;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	[DataBindSupport]
	public abstract class TimeBase : MonoBehaviour, IStylable
	{
		[SerializeField]
		protected string timeText = DateTime.Now.TimeOfDay.ToString();

		[SerializeField]
		protected string timeMinText = "00:00:00";

		[SerializeField]
		protected string timeMaxText = "23:59:59";

		[SerializeField]
		protected TimeSpan time = DateTime.Now.TimeOfDay;

		[SerializeField]
		protected TimeSpan timeMin = new TimeSpan(0, 0, 0);

		[SerializeField]
		protected TimeSpan timeMax = new TimeSpan(23, 59, 59);

		protected IInputFieldProxy InputProxyHours;

		protected IInputFieldProxy InputProxyMinutes;

		protected IInputFieldProxy InputProxySeconds;

		[SerializeField]
		protected ButtonAdvanced ButtonHoursIncrease;

		[SerializeField]
		protected ButtonAdvanced ButtonHoursDecrease;

		[SerializeField]
		protected ButtonAdvanced ButtonMinutesIncrease;

		[SerializeField]
		protected ButtonAdvanced ButtonMinutesDecrease;

		[SerializeField]
		protected ButtonAdvanced ButtonSecondsIncrease;

		[SerializeField]
		protected ButtonAdvanced ButtonSecondsDecrease;

		[SerializeField]
		public bool AllowHold = true;

		[SerializeField]
		public float HoldStartDelay = 0.5f;

		[SerializeField]
		public float HoldChangeDelay = 0.1f;

		private IEnumerator HoldCoroutine;

		[DataBindEvent(new string[] { "Time" })]
		public TimeEvent OnTimeChanged = new TimeEvent();

		private bool isInited;

		[DataBindField]
		public virtual TimeSpan Time
		{
			get
			{
				return time;
			}
			set
			{
				if (!(time == value))
				{
					time = value;
					if (time.Ticks < 0)
					{
						time += new TimeSpan(1, 0, 0, 0);
					}
					if (time.Days > 0)
					{
						time -= new TimeSpan(time.Days, 0, 0, 0);
					}
					time = Clamp(time);
					UpdateInputs();
					OnTimeChanged.Invoke(time);
				}
			}
		}

		public TimeSpan TimeMin
		{
			get
			{
				return timeMin;
			}
			set
			{
				timeMin = value;
				Time = Clamp(Time);
			}
		}

		public TimeSpan TimeMax
		{
			get
			{
				return timeMax;
			}
			set
			{
				timeMax = value;
				Time = Clamp(Time);
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				if (!TimeSpan.TryParse(timeText, out time))
				{
					Debug.LogWarning("TimeText cannot be parsed.");
				}
				if (!TimeSpan.TryParse(timeMinText, out timeMin))
				{
					Debug.LogWarning("TimeMinText cannot be parsed.");
				}
				if (!TimeSpan.TryParse(timeMaxText, out timeMax))
				{
					Debug.LogWarning("TimeMaxText cannot be parsed.");
				}
				InitInput();
				UpdateInputs();
				AddListeners();
			}
		}

		protected abstract void InitInput();

		protected virtual TimeSpan Clamp(TimeSpan t)
		{
			if (t < timeMin)
			{
				t = timeMin;
			}
			if (t > timeMax)
			{
				t = timeMax;
			}
			return t;
		}

		protected virtual void AddListeners()
		{
			if (InputProxyHours != null)
			{
				InputProxyHours.onEndEdit.AddListener(UpdateHours);
			}
			if (InputProxyMinutes != null)
			{
				InputProxyMinutes.onEndEdit.AddListener(UpdateMinutes);
			}
			if (InputProxySeconds != null)
			{
				InputProxySeconds.onEndEdit.AddListener(UpdateSeconds);
			}
			if (ButtonHoursIncrease != null)
			{
				ButtonHoursIncrease.onClick.AddListener(HoursIncrease);
				ButtonHoursIncrease.onPointerDown.AddListener(ButtonHoursIncreaseDown);
				ButtonHoursIncrease.onPointerUp.AddListener(ButtonUp);
			}
			if (ButtonHoursDecrease != null)
			{
				ButtonHoursDecrease.onClick.AddListener(HoursDecrease);
				ButtonHoursDecrease.onPointerDown.AddListener(ButtonHoursDecreaseDown);
				ButtonHoursDecrease.onPointerUp.AddListener(ButtonUp);
			}
			if (ButtonMinutesIncrease != null)
			{
				ButtonMinutesIncrease.onClick.AddListener(MinutesIncrease);
				ButtonMinutesIncrease.onPointerDown.AddListener(ButtonMinutesIncreaseDown);
				ButtonMinutesIncrease.onPointerUp.AddListener(ButtonUp);
			}
			if (ButtonMinutesDecrease != null)
			{
				ButtonMinutesDecrease.onClick.AddListener(MinutesDecrease);
				ButtonMinutesDecrease.onPointerDown.AddListener(ButtonMinutesDecreaseDown);
				ButtonMinutesDecrease.onPointerUp.AddListener(ButtonUp);
			}
			if (ButtonSecondsIncrease != null)
			{
				ButtonSecondsIncrease.onClick.AddListener(SecondsIncrease);
				ButtonSecondsIncrease.onPointerDown.AddListener(ButtonSecondsIncreaseDown);
				ButtonSecondsIncrease.onPointerUp.AddListener(ButtonUp);
			}
			if (ButtonSecondsDecrease != null)
			{
				ButtonSecondsDecrease.onClick.AddListener(SecondsDecrease);
				ButtonSecondsDecrease.onPointerDown.AddListener(ButtonSecondsDecreaseDown);
				ButtonSecondsDecrease.onPointerUp.AddListener(ButtonUp);
			}
		}

		protected virtual void RemoveListeners()
		{
			if (InputProxyHours != null)
			{
				InputProxyHours.onEndEdit.RemoveListener(UpdateHours);
			}
			if (InputProxyMinutes != null)
			{
				InputProxyMinutes.onEndEdit.RemoveListener(UpdateMinutes);
			}
			if (InputProxySeconds != null)
			{
				InputProxySeconds.onEndEdit.RemoveListener(UpdateSeconds);
			}
			if (ButtonHoursIncrease != null)
			{
				ButtonHoursIncrease.onClick.RemoveListener(HoursIncrease);
				ButtonHoursIncrease.onPointerDown.RemoveListener(ButtonHoursIncreaseDown);
				ButtonHoursIncrease.onPointerUp.RemoveListener(ButtonUp);
			}
			if (ButtonHoursDecrease != null)
			{
				ButtonHoursDecrease.onClick.RemoveListener(HoursDecrease);
				ButtonHoursDecrease.onPointerDown.RemoveListener(ButtonHoursDecreaseDown);
				ButtonHoursDecrease.onPointerUp.RemoveListener(ButtonUp);
			}
			if (ButtonMinutesIncrease != null)
			{
				ButtonMinutesIncrease.onClick.RemoveListener(MinutesIncrease);
				ButtonMinutesIncrease.onPointerDown.RemoveListener(ButtonMinutesIncreaseDown);
				ButtonMinutesIncrease.onPointerUp.RemoveListener(ButtonUp);
			}
			if (ButtonMinutesDecrease != null)
			{
				ButtonMinutesDecrease.onClick.RemoveListener(MinutesDecrease);
				ButtonMinutesDecrease.onPointerDown.RemoveListener(ButtonMinutesDecreaseDown);
				ButtonMinutesDecrease.onPointerUp.RemoveListener(ButtonUp);
			}
			if (ButtonSecondsIncrease != null)
			{
				ButtonSecondsIncrease.onClick.RemoveListener(SecondsIncrease);
				ButtonSecondsIncrease.onPointerDown.RemoveListener(ButtonSecondsIncreaseDown);
				ButtonSecondsIncrease.onPointerUp.RemoveListener(ButtonUp);
			}
			if (ButtonSecondsDecrease != null)
			{
				ButtonSecondsDecrease.onClick.RemoveListener(SecondsDecrease);
				ButtonSecondsDecrease.onPointerDown.RemoveListener(ButtonSecondsDecreaseDown);
				ButtonSecondsDecrease.onPointerUp.RemoveListener(ButtonUp);
			}
		}

		protected virtual void UpdateHours(string hours)
		{
			int result = 0;
			if (int.TryParse(hours, out result))
			{
				Time += new TimeSpan(Mathf.Abs(result) - time.Hours, 0, 0);
			}
			else
			{
				UpdateInputs();
			}
		}

		protected virtual void UpdateMinutes(string minutes)
		{
			int result = 0;
			if (int.TryParse(minutes, out result))
			{
				Time += new TimeSpan(0, Mathf.Abs(result) - time.Minutes, 0);
			}
			else
			{
				UpdateInputs();
			}
		}

		protected virtual void UpdateSeconds(string seconds)
		{
			int result = 0;
			if (int.TryParse(seconds, out result))
			{
				Time += new TimeSpan(0, 0, Mathf.Abs(result) - time.Seconds);
			}
			else
			{
				UpdateInputs();
			}
		}

		public void HoursIncrease()
		{
			Time += new TimeSpan(1, 0, 0);
		}

		public void HoursDecrease()
		{
			Time -= new TimeSpan(1, 0, 0);
		}

		public void MinutesIncrease()
		{
			Time += new TimeSpan(0, 1, 0);
		}

		public void MinutesDecrease()
		{
			Time -= new TimeSpan(0, 1, 0);
		}

		public void SecondsIncrease()
		{
			Time += new TimeSpan(0, 0, 1);
		}

		public void SecondsDecrease()
		{
			Time -= new TimeSpan(0, 0, 1);
		}

		protected virtual void OnDestroy()
		{
			RemoveListeners();
		}

		public virtual void UpdateInputs()
		{
			if (InputProxyHours != null)
			{
				InputProxyHours.text = Time.Hours.ToString("D2");
			}
			if (InputProxyMinutes != null)
			{
				InputProxyMinutes.text = Time.Minutes.ToString("D2");
			}
			if (InputProxySeconds != null)
			{
				InputProxySeconds.text = Time.Seconds.ToString("D2");
			}
		}

		protected virtual IEnumerator HoldCreateCoroutine(Action action)
		{
			if (AllowHold)
			{
				yield return new WaitForSeconds(HoldStartDelay);
				while (AllowHold)
				{
					action();
					yield return new WaitForSeconds(HoldChangeDelay);
				}
			}
		}

		protected virtual void HoldStart(Action action)
		{
			HoldStop();
			HoldCoroutine = HoldCreateCoroutine(action);
			StartCoroutine(HoldCoroutine);
		}

		protected virtual void HoldStop()
		{
			if (HoldCoroutine != null)
			{
				StopCoroutine(HoldCoroutine);
			}
		}

		public void ButtonUp(PointerEventData eventData)
		{
			HoldStop();
		}

		public void ButtonHoursIncreaseDown(PointerEventData eventData)
		{
			HoldStart(HoursIncrease);
		}

		public void ButtonHoursDecreaseDown(PointerEventData eventData)
		{
			HoldStart(HoursDecrease);
		}

		public void ButtonMinutesIncreaseDown(PointerEventData eventData)
		{
			HoldStart(MinutesIncrease);
		}

		public void ButtonMinutesDecreaseDown(PointerEventData eventData)
		{
			HoldStart(MinutesDecrease);
		}

		public void ButtonSecondsIncreaseDown(PointerEventData eventData)
		{
			HoldStart(SecondsIncrease);
		}

		public void ButtonSecondsDecreaseDown(PointerEventData eventData)
		{
			HoldStart(SecondsDecrease);
		}

		public virtual bool SetStyle(Style style)
		{
			style.Time.ButtonIncrease.ApplyTo(ButtonHoursIncrease);
			style.Time.ButtonDecrease.ApplyTo(ButtonHoursDecrease);
			style.Time.ButtonIncrease.ApplyTo(ButtonMinutesIncrease);
			style.Time.ButtonDecrease.ApplyTo(ButtonMinutesDecrease);
			style.Time.ButtonIncrease.ApplyTo(ButtonSecondsIncrease);
			style.Time.ButtonDecrease.ApplyTo(ButtonSecondsDecrease);
			return true;
		}
	}
}
