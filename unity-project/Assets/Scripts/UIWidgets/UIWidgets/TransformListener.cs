using UnityEngine;
using UnityEngine.Events;

namespace UIWidgets
{
	[ExecuteInEditMode]
	public class TransformListener : MonoBehaviour
	{
		public UnityEvent OnTransformChanged = new UnityEvent();

		protected virtual void Update()
		{
			if (base.transform.hasChanged)
			{
				OnTransformChanged.Invoke();
				base.transform.hasChanged = false;
			}
		}

		protected virtual void OnEnable()
		{
			OnTransformChanged.Invoke();
		}

		protected virtual void OnDisable()
		{
			OnTransformChanged.Invoke();
		}
	}
}
