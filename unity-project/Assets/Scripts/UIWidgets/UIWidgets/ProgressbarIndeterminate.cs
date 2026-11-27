using System.Collections;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ProgressbarIndeterminate : MonoBehaviour, IStylable
	{
		[SerializeField]
		public ProgressbarDirection Direction;

		[SerializeField]
		public RawImage Bar;

		[SerializeField]
		public Image Border;

		[SerializeField]
		public Image Mask;

		[SerializeField]
		public float Speed = 0.1f;

		[SerializeField]
		public bool UnscaledTime;

		private IEnumerator currentAnimation;

		public bool IsAnimationRunning { get; protected set; }

		public void Animate()
		{
			if (currentAnimation != null)
			{
				StopCoroutine(currentAnimation);
			}
			currentAnimation = IndeterminateAnimation();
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

		protected virtual float GetTime()
		{
			return (!UnscaledTime) ? Time.time : Time.unscaledTime;
		}

		private IEnumerator IndeterminateAnimation()
		{
			while (true)
			{
				Rect r = Bar.uvRect;
				if (Direction == ProgressbarDirection.Horizontal)
				{
					r.x = GetTime() * (0f - Speed) % 1f;
				}
				else
				{
					r.y = GetTime() * (0f - Speed) % 1f;
				}
				Bar.uvRect = r;
				yield return null;
			}
		}

		public virtual bool SetStyle(Style style)
		{
			style.ProgressbarIndeterminate.Texture.ApplyTo(Bar);
			style.ProgressbarIndeterminate.Mask.ApplyTo(Mask);
			style.ProgressbarIndeterminate.Border.ApplyTo(Border);
			return true;
		}
	}
}
