using System.Collections.Generic;
using UnityEngine;

namespace UIWidgets
{
	[RequireComponent(typeof(ObjectSliding))]
	public class ObjectSlidingVerticalHelper : MonoBehaviour
	{
		[SerializeField]
		protected List<RectTransform> ObjectsOnTop = new List<RectTransform>();

		[SerializeField]
		protected List<RectTransform> ObjectsOnBottom = new List<RectTransform>();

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
				Sliding.Direction = ObjectSlidingDirection.Vertical;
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
			ObjectsOnTop.ForEach(AddListener);
			ObjectsOnBottom.ForEach(AddListener);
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
			ObjectsOnTop.ForEach(RemoveListener);
			ObjectsOnBottom.ForEach(RemoveListener);
		}

		protected virtual void CalculatePositions()
		{
			float y = (Sliding.transform as RectTransform).anchoredPosition.y;
			float item = y - ObjectsOnTop.SumFloat((RectTransform x) => x.rect.height);
			float item2 = y + ObjectsOnBottom.SumFloat((RectTransform x) => x.rect.height);
			Sliding.Positions.Clear();
			Sliding.Positions.Add(y);
			Sliding.Positions.Add(item);
			Sliding.Positions.Add(item2);
		}

		protected virtual void OnDestroy()
		{
			RemoveListeners();
		}
	}
}
