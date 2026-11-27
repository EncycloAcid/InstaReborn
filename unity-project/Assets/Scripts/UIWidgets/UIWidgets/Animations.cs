using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public static class Animations
	{
		public static IEnumerator Rotate(RectTransform rectTransform, float time = 0.5f, float startAngle = 0f, float endAngle = 90f, bool unscaledTime = false, Action actionAfter = null)
		{
			Vector3 start_rotarion = rectTransform.localRotation.eulerAngles;
			float end_time = ((!unscaledTime) ? Time.time : Time.unscaledTime) + time;
			while (((!unscaledTime) ? Time.time : Time.unscaledTime) <= end_time)
			{
				float t = 1f - (end_time - ((!unscaledTime) ? Time.time : Time.unscaledTime)) / time;
				float rotation_x = Mathf.Lerp(startAngle, endAngle, t);
				rectTransform.localRotation = Quaternion.Euler(rotation_x, start_rotarion.y, start_rotarion.z);
				yield return null;
			}
			rectTransform.localRotation = Quaternion.Euler(start_rotarion);
			if (actionAfter != null)
			{
				actionAfter();
			}
		}

		public static IEnumerator RotateZ(RectTransform rectTransform, float time = 0.5f, float startAngle = 0f, float endAngle = 90f, bool unscaledTime = false, Action actionAfter = null)
		{
			Vector3 start_rotarion = rectTransform.localRotation.eulerAngles;
			float end_time = ((!unscaledTime) ? Time.time : Time.unscaledTime) + time;
			while (((!unscaledTime) ? Time.time : Time.unscaledTime) <= end_time)
			{
				float t = 1f - (end_time - ((!unscaledTime) ? Time.time : Time.unscaledTime)) / time;
				rectTransform.localRotation = Quaternion.Euler(z: Mathf.Lerp(startAngle, endAngle, t), x: start_rotarion.x, y: start_rotarion.y);
				yield return null;
			}
			rectTransform.localRotation = Quaternion.Euler(start_rotarion);
			if (actionAfter != null)
			{
				actionAfter();
			}
		}

		public static IEnumerator Collapse(RectTransform rectTransform, float time = 0.5f, bool isHorizontal = false, bool unscaledTime = false, Action actionAfter = null)
		{
			Vector2 size = rectTransform.rect.size;
			LayoutElement layoutElement = Utilites.GetOrAddComponent<LayoutElement>(rectTransform);
			if (size.x == 0f || size.y == 0f)
			{
				size = new Vector2(layoutElement.preferredWidth, layoutElement.preferredHeight);
			}
			float end_time = ((!unscaledTime) ? Time.time : Time.unscaledTime) + time;
			while (((!unscaledTime) ? Time.time : Time.unscaledTime) <= end_time)
			{
				if (isHorizontal)
				{
					float t = 1f - (end_time - ((!unscaledTime) ? Time.time : Time.unscaledTime)) / time;
					float num = Mathf.Lerp(size.x, 0f, t);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
					layoutElement.preferredWidth = num;
				}
				else
				{
					float t2 = 1f - (end_time - ((!unscaledTime) ? Time.time : Time.unscaledTime)) / time;
					float num2 = Mathf.Lerp(size.y, 0f, t2);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
					layoutElement.preferredHeight = num2;
				}
				yield return null;
			}
			if (isHorizontal)
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
				layoutElement.preferredWidth = size.x;
			}
			else
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
				layoutElement.preferredHeight = size.y;
			}
			if (actionAfter != null)
			{
				actionAfter();
			}
		}

		public static IEnumerator CollapseFlexible(RectTransform rectTransform, float time = 0.5f, bool isHorizontal = false, bool unscaledTime = false, Action actionAfter = null)
		{
			LayoutElement layoutElement = Utilites.GetOrAddComponent<LayoutElement>(rectTransform);
			if (isHorizontal)
			{
				layoutElement.preferredWidth = -1f;
			}
			else
			{
				layoutElement.preferredHeight = -1f;
			}
			float end_time = ((!unscaledTime) ? Time.time : Time.unscaledTime) + time;
			while (((!unscaledTime) ? Time.time : Time.unscaledTime) <= end_time)
			{
				float t = 1f - (end_time - ((!unscaledTime) ? Time.time : Time.unscaledTime)) / time;
				float size = Mathf.Lerp(1f, 0f, t);
				if (isHorizontal)
				{
					layoutElement.flexibleWidth = size;
				}
				else
				{
					layoutElement.flexibleHeight = size;
				}
				yield return null;
			}
			if (isHorizontal)
			{
				layoutElement.flexibleWidth = 0f;
			}
			else
			{
				layoutElement.flexibleHeight = 0f;
			}
			if (actionAfter != null)
			{
				actionAfter();
			}
		}

		public static IEnumerator Open(RectTransform rectTransform, float time = 0.5f, bool isHorizontal = false, bool unscaledTime = false, Action actionAfter = null)
		{
			Vector2 size = rectTransform.rect.size;
			LayoutElement layoutElement = Utilites.GetOrAddComponent<LayoutElement>(rectTransform);
			if (size.x == 0f || size.y == 0f)
			{
				size = new Vector2(layoutElement.preferredWidth, layoutElement.preferredHeight);
			}
			float end_time = ((!unscaledTime) ? Time.time : Time.unscaledTime) + time;
			while (((!unscaledTime) ? Time.time : Time.unscaledTime) <= end_time)
			{
				if (isHorizontal)
				{
					float t = 1f - (end_time - ((!unscaledTime) ? Time.time : Time.unscaledTime)) / time;
					float num = Mathf.Lerp(0f, size.x, t);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
					layoutElement.preferredWidth = num;
				}
				else
				{
					float t2 = 1f - (end_time - ((!unscaledTime) ? Time.time : Time.unscaledTime)) / time;
					float num2 = Mathf.Lerp(0f, size.y, t2);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
					layoutElement.preferredHeight = num2;
				}
				yield return null;
			}
			if (isHorizontal)
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
				layoutElement.preferredWidth = size.x;
			}
			else
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
				layoutElement.preferredHeight = size.y;
			}
			if (actionAfter != null)
			{
				actionAfter();
			}
		}

		public static IEnumerator OpenFlexible(RectTransform rectTransform, float time = 0.5f, bool isHorizontal = false, bool unscaledTime = false, Action actionAfter = null)
		{
			LayoutElement layoutElement = Utilites.GetOrAddComponent<LayoutElement>(rectTransform);
			if (isHorizontal)
			{
				layoutElement.preferredWidth = -1f;
			}
			else
			{
				layoutElement.preferredHeight = -1f;
			}
			float end_time = ((!unscaledTime) ? Time.time : Time.unscaledTime) + time;
			while (((!unscaledTime) ? Time.time : Time.unscaledTime) <= end_time)
			{
				float t = 1f - (end_time - ((!unscaledTime) ? Time.time : Time.unscaledTime)) / time;
				float size = Mathf.Lerp(0f, 1f, t);
				if (isHorizontal)
				{
					layoutElement.flexibleWidth = size;
				}
				else
				{
					layoutElement.flexibleHeight = size;
				}
				yield return null;
			}
			if (isHorizontal)
			{
				layoutElement.flexibleWidth = 1f;
			}
			else
			{
				layoutElement.flexibleHeight = 1f;
			}
			if (actionAfter != null)
			{
				actionAfter();
			}
		}
	}
}
