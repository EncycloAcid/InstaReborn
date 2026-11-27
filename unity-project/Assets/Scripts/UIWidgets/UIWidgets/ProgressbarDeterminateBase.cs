using System;
using System.Collections;
using UIWidgets.Attributes;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	[DataBindSupport]
	public abstract class ProgressbarDeterminateBase : MonoBehaviour, IStylable
	{
		[SerializeField]
		[DataBindField]
		public int Max = 100;

		[SerializeField]
		private int progressValue;

		[SerializeField]
		private Image fullBarMask;

		[SerializeField]
		private Image fullBarBorder;

		[SerializeField]
		private ProgressbarTextTypes textType;

		[SerializeField]
		public float Speed = 0.1f;

		[SerializeField]
		public ProgressbarSpeedType SpeedType = ProgressbarSpeedType.ConstantSpeed;

		[SerializeField]
		public bool UnscaledTime;

		private Func<ProgressbarDeterminateBase, string> textFunc = TextPercent;

		[SerializeField]
		public Image Background;

		[SerializeField]
		public Image EmptyBar;

		[SerializeField]
		public Image FullBarImage;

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
				progressValue = Mathf.Clamp(value, 0, Max);
				UpdateProgressbar();
			}
		}

		public Image FullBarMask
		{
			get
			{
				return fullBarMask;
			}
			set
			{
				fullBarMask = value;
				UpdateProgressbar();
			}
		}

		public Image FullBarBorder
		{
			get
			{
				return fullBarBorder;
			}
			set
			{
				fullBarBorder = value;
				UpdateProgressbar();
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

		public Func<ProgressbarDeterminateBase, string> TextFunc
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

		public bool IsAnimationRunning { get; protected set; }

		public static string TextNone(ProgressbarDeterminateBase bar)
		{
			return string.Empty;
		}

		public static string TextPercent(ProgressbarDeterminateBase bar)
		{
			return string.Format("{0:P0}", (float)bar.Value / (float)bar.Max);
		}

		public static string TextRange(ProgressbarDeterminateBase bar)
		{
			return string.Format("{0} / {1}", bar.Value, bar.Max);
		}

		public void Animate(int? targetValue = null)
		{
			if (currentAnimation != null)
			{
				StopCoroutine(currentAnimation);
			}
			if (SpeedType == ProgressbarSpeedType.TimeToValueChangedOnOne)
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
			IsAnimationRunning = true;
			StartCoroutine(currentAnimation);
		}

		public void Stop()
		{
			if (IsAnimationRunning)
			{
				StopCoroutine(currentAnimation);
				IsAnimationRunning = false;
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
			IsAnimationRunning = false;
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
			IsAnimationRunning = false;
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
			IsAnimationRunning = false;
		}

		public void Refresh()
		{
			ToggleTextType();
			UpdateProgressbar();
		}

		private void UpdateProgressbar()
		{
			float fillAmount = (float)Value / (float)Max;
			if (FullBarMask != null)
			{
				FullBarMask.fillAmount = fillAmount;
			}
			if (FullBarBorder != null)
			{
				FullBarBorder.fillAmount = fillAmount;
			}
			UpdateText();
		}

		protected abstract void UpdateText();

		protected void ToggleTextType()
		{
			switch (TextType)
			{
			case ProgressbarTextTypes.None:
				textFunc = TextNone;
				break;
			case ProgressbarTextTypes.Percent:
				textFunc = TextPercent;
				break;
			case ProgressbarTextTypes.Range:
				textFunc = TextRange;
				break;
			default:
				Debug.LogWarning("Unknown TextType: " + TextType);
				break;
			}
		}

		public virtual bool SetStyle(Style style)
		{
			style.ProgressbarDeterminate.FullbarImage.ApplyTo(FullBarImage);
			style.ProgressbarDeterminate.FullbarMask.ApplyTo(FullBarMask);
			style.ProgressbarDeterminate.FullbarBorder.ApplyTo(FullBarBorder);
			style.ProgressbarDeterminate.EmptyBar.ApplyTo(EmptyBar);
			style.ProgressbarDeterminate.Background.ApplyTo(Background);
			Value = progressValue;
			return true;
		}
	}
}
