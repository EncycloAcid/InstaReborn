using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public static class Utilites
	{
		public static T GetOrAddComponent<T>(Component obj) where T : Component
		{
			T val = obj.GetComponent<T>();
			if (val == null)
			{
				val = obj.gameObject.AddComponent<T>();
			}
			return val;
		}

		public static T GetOrAddComponent<T>(GameObject obj) where T : Component
		{
			T val = obj.GetComponent<T>();
			if (val == null)
			{
				val = obj.AddComponent<T>();
			}
			return val;
		}

		public static void FixInstantiated(Component source, Component instance)
		{
			FixInstantiated(source.gameObject, instance.gameObject);
		}

		public static void FixInstantiated(GameObject source, GameObject instance)
		{
			RectTransform rectTransform = source.transform as RectTransform;
			if (!(rectTransform == null))
			{
				RectTransform rectTransform2 = instance.transform as RectTransform;
				rectTransform2.localPosition = rectTransform.localPosition;
				rectTransform2.localRotation = rectTransform.localRotation;
				rectTransform2.localScale = rectTransform.localScale;
				rectTransform2.anchoredPosition = rectTransform.anchoredPosition;
				rectTransform2.sizeDelta = rectTransform.sizeDelta;
			}
		}

		public static Transform FindCanvas(Transform currentObject)
		{
			Canvas componentInParent = currentObject.GetComponentInParent<Canvas>();
			if (componentInParent == null)
			{
				return null;
			}
			return componentInParent.transform;
		}

		public static Transform FindTopmostCanvas(Transform currentObject)
		{
			Canvas[] componentsInParent = currentObject.GetComponentsInParent<Canvas>();
			if (componentsInParent.Length == 0)
			{
				return null;
			}
			return componentsInParent[componentsInParent.Length - 1].transform;
		}

		public static Vector3 CalculateDragPosition(Vector3 screenPosition, Canvas canvas, RectTransform canvasRect)
		{
			Vector2 sizeDelta = canvasRect.sizeDelta;
			Vector2 vector = Vector2.zero;
			Vector2 a = sizeDelta;
			bool flag = canvas.renderMode == RenderMode.ScreenSpaceOverlay;
			bool flag2 = canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null;
			Vector3 result;
			if (flag || flag2)
			{
				result = screenPosition;
			}
			else
			{
				Ray ray = canvas.worldCamera.ScreenPointToRay(screenPosition);
				float enter;
				new Plane(canvasRect.forward, canvasRect.position).Raycast(ray, out enter);
				result = canvasRect.InverseTransformPoint(ray.origin + ray.direction * enter);
				vector = -Vector2.Scale(a, canvasRect.pivot);
				a = sizeDelta - vector;
			}
			result.x = Mathf.Clamp(result.x, vector.x, a.y);
			result.y = Mathf.Clamp(result.y, vector.x, a.y);
			return result;
		}

		[Obsolete("Use LayoutUtilites.UpdateLayout() instead.")]
		public static void UpdateLayout(LayoutGroup layout)
		{
			LayoutUtilites.UpdateLayout(layout);
		}

		public static Vector2 GetTopLeftCorner(RectTransform rect)
		{
			Vector2 size = rect.rect.size;
			Vector2 anchoredPosition = rect.anchoredPosition;
			Vector2 pivot = rect.pivot;
			anchoredPosition.x -= size.x * pivot.x;
			anchoredPosition.y += size.y * (1f - pivot.y);
			return anchoredPosition;
		}

		public static void SetTopLeftCorner(RectTransform rect, Vector2 position)
		{
			Vector2 vector = position - GetTopLeftCorner(rect);
			rect.anchoredPosition += vector;
		}

		public static IEnumerator WaitForSecondsUnscaled(float seconds)
		{
			float end_time = Time.unscaledTime + seconds;
			while (Time.unscaledTime < end_time)
			{
				yield return null;
			}
		}

		public static void CheckRunTime(Action action, string log = "")
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			action();
			stopwatch.Stop();
			TimeSpan elapsed = stopwatch.Elapsed;
			string text = string.Format("{0:00}:{1:00}:{2:00}.{3:0000}", elapsed.Hours, elapsed.Minutes, elapsed.Seconds, elapsed.Milliseconds / 10);
			UnityEngine.Debug.Log("RunTime " + text + "; " + log);
		}

		public static bool IsHorizontal(Slider slider)
		{
			return slider.direction == Slider.Direction.LeftToRight || slider.direction == Slider.Direction.RightToLeft;
		}

		public static string RGB2Hex(Color32 c)
		{
			return string.Format("#{0:X2}{1:X2}{2:X2}", c.r, c.g, c.b);
		}

		public static string RGBA2Hex(Color32 c)
		{
			return string.Format("#{0:X2}{1:X2}{2:X2}{3:X2}", c.r, c.g, c.b, c.a);
		}

		public static bool TryParseHex(string hex, out byte result)
		{
			return byte.TryParse(hex, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out result);
		}

		public static bool TryHexToRGBA(string hex, out Color32 result)
		{
			result = Color.black;
			if (string.IsNullOrEmpty(hex))
			{
				return false;
			}
			string text = hex.Trim('#', ';');
			byte result2;
			byte result3;
			byte result4;
			byte result5;
			if (text.Length == 8)
			{
				if (!TryParseHex(text.Substring(0, 2), out result2))
				{
					return false;
				}
				if (!TryParseHex(text.Substring(2, 2), out result3))
				{
					return false;
				}
				if (!TryParseHex(text.Substring(4, 2), out result4))
				{
					return false;
				}
				if (!TryParseHex(text.Substring(6, 2), out result5))
				{
					return false;
				}
			}
			else if (text.Length == 6)
			{
				if (!TryParseHex(text.Substring(0, 2), out result2))
				{
					return false;
				}
				if (!TryParseHex(text.Substring(2, 2), out result3))
				{
					return false;
				}
				if (!TryParseHex(text.Substring(4, 2), out result4))
				{
					return false;
				}
				result5 = byte.MaxValue;
			}
			else
			{
				if (text.Length != 3)
				{
					return false;
				}
				if (!TryParseHex(text.Substring(0, 1), out result2))
				{
					return false;
				}
				if (!TryParseHex(text.Substring(1, 1), out result3))
				{
					return false;
				}
				if (!TryParseHex(text.Substring(2, 1), out result4))
				{
					return false;
				}
				result2 *= 17;
				result3 *= 17;
				result4 *= 17;
				result5 = byte.MaxValue;
			}
			result = new Color32(result2, result3, result4, result5);
			return true;
		}
	}
}
