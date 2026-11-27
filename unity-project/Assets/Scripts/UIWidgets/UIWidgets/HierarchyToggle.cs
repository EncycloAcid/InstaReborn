using UnityEngine;

namespace UIWidgets
{
	public class HierarchyToggle : MonoBehaviour
	{
		protected Transform Parent;

		protected Vector2 AnchoredPosition;

		protected Vector2 SizeDelta;

		public void SetParent(Transform newParent)
		{
			Parent = base.transform.parent;
			AnchoredPosition = (base.transform as RectTransform).anchoredPosition;
			SizeDelta = (base.transform as RectTransform).sizeDelta;
			base.transform.SetParent(newParent);
		}

		public void SetParent(GameObject newParent)
		{
			SetParent(newParent.transform);
		}

		public void Restore()
		{
			if (!(Parent == null))
			{
				base.transform.SetParent(Parent);
				(base.transform as RectTransform).anchoredPosition = AnchoredPosition;
				(base.transform as RectTransform).sizeDelta = SizeDelta;
			}
		}
	}
}
