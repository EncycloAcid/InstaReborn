using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public static class Compatibility
	{
		public static T Instantiate<T>(T original) where T : Object
		{
			return Object.Instantiate(original);
		}

		public static void SetLayoutChildControlsSize(HorizontalOrVerticalLayoutGroup lg, bool width, bool height)
		{
			lg.childControlWidth = width;
			lg.childControlHeight = height;
		}

		public static CursorMode GetCursorMode()
		{
			return CursorMode.Auto;
		}

		public static void GetComponents<T>(GameObject source, List<T> components) where T : class
		{
			source.GetComponents(components);
		}

		public static T GetComponent<T>(Component source) where T : class
		{
			return GetComponent<T>(source.gameObject);
		}

		public static T GetComponent<T>(GameObject source) where T : class
		{
			return source.GetComponent<T>();
		}
	}
}
