using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UIWidgets
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class LayoutSwitcher : MonoBehaviour
	{
		[SerializeField]
		protected List<RectTransform> Objects = new List<RectTransform>();

		[SerializeField]
		public List<UILayout> Layouts = new List<UILayout>();

		[SerializeField]
		public LayoutSwitcherEvent LayoutChanged = new LayoutSwitcherEvent();

		[SerializeField]
		[Tooltip("Display size used when actual display size cannot be detected.")]
		public float DefaultDisplaySize;

		protected int WindowWidth;

		protected int WindowHeight;

		protected virtual void Update()
		{
			if (WindowWidth != Screen.width || WindowHeight != Screen.height)
			{
				WindowWidth = Screen.width;
				WindowHeight = Screen.height;
				ResolutionChanged();
			}
		}

		public virtual void SaveLayout(UILayout layout)
		{
			layout.Save(Objects);
		}

		public virtual void ResolutionChanged()
		{
			UILayout currentLayout = GetCurrentLayout();
			if (currentLayout != null)
			{
				currentLayout.Load();
				LayoutChanged.Invoke(currentLayout);
			}
		}

		public virtual UILayout GetCurrentLayout()
		{
			if (Layouts.Count == 0)
			{
				return null;
			}
			float displaySize = DisplaySize();
			float aspectRatio = AspectRatio();
			List<UILayout> list = Layouts.Where((UILayout x) =>
			{
				float num = Mathf.Abs(aspectRatio - x.AspectRatio.x / x.AspectRatio.y);
				return num < 0.05f;
			}).ToList();
			if (list.Count == 0)
			{
				return null;
			}
			List<UILayout> list2 = (from x in list
				where displaySize < x.MaxDisplaySize
				orderby Mathf.Abs(x.MaxDisplaySize - displaySize)
				select x).ToList();
			if (list2.Count == 0)
			{
				list2 = list.OrderBy((UILayout x) => Mathf.Abs(x.MaxDisplaySize - displaySize)).ToList();
			}
			return list2.First();
		}

		public virtual float AspectRatio()
		{
			return (float)WindowWidth / (float)WindowHeight;
		}

		public virtual float DisplaySize()
		{
			if (Screen.dpi == 0f)
			{
				return DefaultDisplaySize;
			}
			return Mathf.Sqrt(WindowWidth ^ (2 + WindowHeight) ^ 2) / Screen.dpi;
		}
	}
}
