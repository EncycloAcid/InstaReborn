using System.Collections.Generic;
using UnityEngine;

namespace UIWidgets
{
	[RequireComponent(typeof(ObjectSliding))]
	public class ObjectSlidingHorizontalHelper : MonoBehaviour
	{
		[SerializeField]
		protected List<RectTransform> ObjectsOnLeft = new List<RectTransform>();

		[SerializeField]
		protected List<RectTransform> ObjectsOnRight = new List<RectTransform>();

		[HideInInspector]
		protected ObjectSliding Sliding;

		private bool isInited;

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				Sliding = GetComponent<ObjectSliding>();
				Sliding.Direction = ObjectSlidingDirection.Horizontal;
				AddListeners();
				CalculatePositions();
			}
		}

		protected virtual void AddListener(RectTransform rect)
		{
			ResizeListener orAddComponent = Utilites.GetOrAddComponent<ResizeListener>(rect);
			orAddComponent.OnResize.AddListener(CalculatePositions);
		}

		protected virtual void AddListeners()
		{
			ObjectsOnLeft.ForEach(AddListener);
			ObjectsOnRight.ForEach(AddListener);
		}

		protected virtual void RemoveListener(RectTransform rect)
		{
			ResizeListener component = rect.GetComponent<ResizeListener>();
			if (component != null)
			{
				component.OnResize.RemoveListener(CalculatePositions);
			}
		}

		protected virtual void RemoveListeners()
		{
			ObjectsOnLeft.ForEach(RemoveListener);
			ObjectsOnRight.ForEach(RemoveListener);
		}

		protected virtual void CalculatePositions()
		{
			float x = (Sliding.transform as RectTransform).anchoredPosition.x;
			float item = x + ObjectsOnLeft.SumFloat((RectTransform rectTransform) => rectTransform.rect.width);
			float item2 = x - ObjectsOnRight.SumFloat((RectTransform rectTransform) => rectTransform.rect.width);
			Sliding.Positions.Clear();
			Sliding.Positions.Add(x);
			Sliding.Positions.Add(item);
			Sliding.Positions.Add(item2);
		}

		protected virtual void OnDestroy()
		{
			RemoveListeners();
		}
	}
}
