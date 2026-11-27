using System;
using System.Collections;
using UIWidgets.Attributes;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public class Progressbar : MonoBehaviour
	{
		[SerializeField]
		[DataBindField]
		public int Max = 100;

		[SerializeField]
		[FormerlySerializedAs("_value")]
		private int progressValue;

		[SerializeField]
		private ProgressbarDirection Direction;

		[SerializeField]
		private ProgressbarTypes type;

		[SerializeField]
		public RawImage IndeterminateBar;

		[SerializeField]
		public GameObject DeterminateBar;

		[SerializeField]
		public Image EmptyBar;

		[SerializeField]
		public Text EmptyBarText;

		[SerializeField]
		private Image fullBar;

		[SerializeField]
		public Text FullBarText;

		[SerializeField]
		public RectTransform BarMask;

		[SerializeField]
		private ProgressbarTextTypes textType;

		[SerializeField]
		public float Speed = 0.1f;

		[SerializeField]
		public ProgressbarSpeedType SpeedType = ProgressbarSpeedType.ConstantSpeed;

		[SerializeField]
		public bool UnscaledTime;

		private Func<Progressbar, string> textFunc = TextPercent;

		private IEnumerator currentAnimation;

		[DataBindField]
		public int Value
		{
			get
			{
				return progressValue;
			}
			set
			{
				if (value > Max)
				{
					value = Max;
				}
				progressValue = value;
				UpdateProgressbar();
			}
		}

		public ProgressbarTypes Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
				ToggleType();
			}
		}

		public Image FullBar
		{
			get
			{
				return fullBar;
			}
			set
			{
				fullBar = value;
			}
		}

		private RectTransform FullBarRectTransform
		{
			get
			{
				return fullBar.transform as RectTransform;
			}
		}

		public ProgressbarTextTypes TextType
		{
			get
			{
				return textType;
			}
			set
			{
				textType = value;
				ToggleTextType();
			}
		}

		public Func<Progressbar, string> TextFunc
		{
			get
			{
				return textFunc;
			}
			set
			{
				textFunc = value;
				UpdateText();
			}
		}

		public bool IsAnimationRun { get; protected set; }

		public static string TextNone(Progressbar bar)
		{
			return string.Empty;
		}

		public static string TextPercent(Progressbar bar)
		{
			return string.Format("{0:P0}", (float)bar.Value / (float)bar.Max);
		}

		public static string TextRange(Progressbar bar)
		{
			return string.Format("{0} / {1}", bar.Value, bar.Max);
		}

		public void Animate(int? targetValue = null)
		{
			if (currentAnimation != null)
			{
				StopCoroutine(currentAnimation);
			}
			if (Type == ProgressbarTypes.Indeterminate)
			{
				currentAnimation = IndeterminateAnimation();
			}
			else if (SpeedType == ProgressbarSpeedType.TimeToValueChangedOnOne)
			{
				currentAnimation = AnimationPerOne((!targetValue.HasValue) ? Max : targetValue.Value);
			}
			else if (SpeedType == ProgressbarSpeedType.ConstantSpeed)
			{
				currentAnimation = AnimationConstantSpeed((!targetValue.HasValue) ? Max : targetValue.Value);
			}
			else if (SpeedType == ProgressbarSpeedType.ConstantTime)
			{
				currentAnimation = AnimationConstantTime((!targetValue.HasValue) ? Max : targetValue.Value);
			}
			IsAnimationRun = true;
			StartCoroutine(currentAnimation);
		}

		public void Stop()
		{
			if (IsAnimationRun)
			{
				StopCoroutine(currentAnimation);
				IsAnimationRun = false;
			}
		}

		private IEnumerator AnimationPerOne(int targetValue)
		{
			if (targetValue > Max)
			{
				targetValue = Max;
			}
			int delta = targetValue - Value;
			if (delta != 0)
			{
				while (true)
				{
					if (delta > 0)
					{
						progressValue++;
					}
					else
					{
						progressValue--;
					}
					UpdateProgressbar();
					if (progressValue == targetValue)
					{
						break;
					}
					yield return new WaitForSeconds(Speed);
				}
			}
			IsAnimationRun = false;
		}

		protected virtual float GetTime()
		{
			return (!UnscaledTime) ? Time.time : Time.unscaledTime;
		}

		private IEnumerator AnimationConstantSpeed(int targetValue)
		{
			if (targetValue > Max)
			{
				targetValue = Max;
			}
			int start = Value;
			int delta = targetValue - start;
			if (delta != 0)
			{
				float step = Speed / (float)Max;
				float total_time = Mathf.Abs(step * (float)delta);
				float start_time = GetTime();
				float end_time = start_time + total_time;
				do
				{
					float progress = Mathf.Min(1f, (GetTime() - start_time) / total_time);
					progressValue = start + Mathf.RoundToInt(progress * (float)delta);
					UpdateProgressbar();
					yield return null;
				}
				while (end_time > GetTime());
				progressValue = targetValue;
				UpdateProgressbar();
			}
			IsAnimationRun = false;
		}

		private IEnumerator AnimationConstantTime(int targetValue)
		{
			if (targetValue > Max)
			{
				targetValue = Max;
			}
			int start = Value;
			int delta = targetValue - start;
			if (delta != 0)
			{
				float total_time = Speed;
				float start_time = GetTime();
				float end_time = start_time + total_time;
				do
				{
					float progress = Mathf.Min(1f, (GetTime() - start_time) / total_time);
					progressValue = start + Mathf.RoundToInt(progress * (float)delta);
					UpdateProgressbar();
					yield return null;
				}
				while (end_time > GetTime());
				progressValue = targetValue;
				UpdateProgressbar();
			}
			IsAnimationRun = false;
		}

		private IEnumerator IndeterminateAnimation()
		{
			while (true)
			{
				Rect r = IndeterminateBar.uvRect;
				if (Direction == ProgressbarDirection.Horizontal)
				{
					r.x = GetTime() * Speed % 1f;
				}
				else
				{
					r.y = GetTime() * Speed % 1f;
				}
				IndeterminateBar.uvRect = r;
				yield return null;
			}
		}

		public void Refresh()
		{
			FullBar = fullBar;
			ToggleType();
			ToggleTextType();
			UpdateProgressbar();
		}

		private void UpdateProgressbar()
		{
			if (BarMask != null && FullBar != null)
			{
				float num = (float)Value / (float)Max;
				BarMask.sizeDelta = ((Direction != ProgressbarDirection.Horizontal) ? new Vector2(BarMask.sizeDelta.x, FullBarRectTransform.rect.height * num) : new Vector2(FullBarRectTransform.rect.width * num, BarMask.sizeDelta.y));
			}
			UpdateText();
		}

		protected virtual void UpdateText()
		{
			string text = textFunc(this);
			if (FullBarText != null)
			{
				FullBarText.text = text;
			}
			if (EmptyBarText != null)
			{
				EmptyBarText.text = text;
			}
		}

		private void ToggleType()
		{
			bool flag = type == ProgressbarTypes.Determinate;
			if (DeterminateBar != null)
			{
				DeterminateBar.gameObject.SetActive(flag);
			}
			if (IndeterminateBar != null)
			{
				IndeterminateBar.gameObject.SetActive(!flag);
			}
		}

		private void ToggleTextType()
		{
			if (TextType == ProgressbarTextTypes.None)
			{
				textFunc = TextNone;
			}
			else if (TextType == ProgressbarTextTypes.Percent)
			{
				textFunc = TextPercent;
			}
			else if (TextType == ProgressbarTextTypes.Range)
			{
				textFunc = TextRange;
			}
		}
	}
}
