using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Draggable")]
	[RequireComponent(typeof(RectTransform))]
	public class Draggable : MonoBehaviour
	{
		[SerializeField]
		private GameObject handle;

		private DraggableHandle handleScript;

		[SerializeField]
		public bool Horizontal = true;

		[SerializeField]
		public bool Vertical = true;

		public DraggableRestriction Restriction;

		[SerializeField]
		public AnimationCurve Curve = AnimationCurve.EaseInOut(0f, 0f, 0.2f, 1f);

		public bool UnscaledTime;

		public GameObject Handle
		{
			get
			{
				return handle;
			}
			set
			{
				SetHandle(value);
			}
		}

		protected virtual void Start()
		{
			SetHandle((!(handle != null)) ? base.gameObject : handle);
		}

		protected virtual void SetHandle(GameObject value)
		{
			if (handle != null)
			{
				Object.Destroy(handleScript);
			}
			handle = value;
			handleScript = Utilites.GetOrAddComponent<DraggableHandle>(handle);
			handleScript.Drag(base.gameObject.transform as RectTransform);
		}
	}
}
