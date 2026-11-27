using System.Collections;
using UnityEngine;

namespace UIWidgets
{
	[RequireComponent(typeof(RectTransform))]
	public class SlideUp : MonoBehaviour
	{
		public bool UnscaledTime;

		private RectTransform rect;

		protected virtual void Awake()
		{
			rect = base.transform as RectTransform;
		}

		public void Run()
		{
			StartCoroutine(StartAnimation());
		}

		protected virtual IEnumerator StartAnimation()
		{
			yield return StartCoroutine(AnimationCollapse());
			base.gameObject.SetActive(false);
		}

		protected virtual void OnDisable()
		{
			Notify.FreeSlide(rect);
		}

		protected virtual IEnumerator AnimationCollapse()
		{
			float max_height = rect.rect.height;
			float speed = 200f;
			float time = max_height / speed;
			float end_time = GetTime() + time;
			while (GetTime() <= end_time)
			{
				float t = 1f - (end_time - GetTime()) / time;
				float height = Mathf.Lerp(max_height, 0f, t);
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
				yield return null;
			}
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, max_height);
		}

		protected virtual float GetTime()
		{
			return (!UnscaledTime) ? Time.time : Time.unscaledTime;
		}
	}
}
