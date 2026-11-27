using System;
using System.Collections;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Tooltip")]
	[RequireComponent(typeof(RectTransform))]
	public class Tooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IStylable, IEventSystemHandler
	{
		[SerializeField]
		protected GameObject tooltipObject;

		[SerializeField]
		public bool BringToFront = true;

		[NonSerialized]
		protected bool IsAtFront;

		[SerializeField]
		public float ShowDelay = 0.3f;

		[SerializeField]
		public bool UnscaledTime = true;

		[HideInInspector]
		protected Vector2? anchoredPosition;

		[HideInInspector]
		protected Transform canvasTransform;

		[HideInInspector]
		protected Transform tooltipObjectParent;

		[SerializeField]
		public UnityEvent OnShow = new UnityEvent();

		[SerializeField]
		public UnityEvent OnHide = new UnityEvent();

		protected IEnumerator currentCoroutine;

		public GameObject TooltipObject
		{
			get
			{
				return tooltipObject;
			}
			set
			{
				tooltipObject = value;
				if (tooltipObject != null)
				{
					tooltipObjectParent = tooltipObject.transform.parent;
				}
			}
		}

		protected virtual void Start()
		{
			Init();
		}

		protected virtual void Init()
		{
			TooltipObject = tooltipObject;
			if (TooltipObject != null)
			{
				canvasTransform = Utilites.FindTopmostCanvas(tooltipObjectParent);
				TooltipObject.SetActive(false);
			}
		}

		protected virtual IEnumerator ShowCoroutine()
		{
			if (UnscaledTime)
			{
				yield return StartCoroutine(Utilites.WaitForSecondsUnscaled(ShowDelay));
			}
			else
			{
				yield return new WaitForSeconds(ShowDelay);
			}
			if (canvasTransform == null)
			{
				Init();
			}
			if (canvasTransform != null && BringToFront && !IsAtFront)
			{
				IsAtFront = true;
				anchoredPosition = (TooltipObject.transform as RectTransform).anchoredPosition;
				tooltipObjectParent = tooltipObject.transform.parent;
				TooltipObject.transform.SetParent(canvasTransform);
			}
			TooltipObject.SetActive(true);
			OnShow.Invoke();
		}

		public void Show()
		{
			if (!(TooltipObject == null))
			{
				currentCoroutine = ShowCoroutine();
				StartCoroutine(currentCoroutine);
			}
		}

		protected virtual IEnumerator HideCoroutine()
		{
			if (currentCoroutine != null)
			{
				StopCoroutine(currentCoroutine);
			}
			if (!(TooltipObject != null))
			{
				yield break;
			}
			TooltipObject.SetActive(false);
			OnHide.Invoke();
			yield return null;
			if (canvasTransform != null && IsAtFront)
			{
				IsAtFront = false;
				TooltipObject.transform.SetParent(tooltipObjectParent);
				Vector2? vector = anchoredPosition;
				if (vector.HasValue)
				{
					RectTransform obj = TooltipObject.transform as RectTransform;
					Vector2? vector2 = anchoredPosition;
					obj.anchoredPosition = vector2.Value;
				}
			}
		}

		public void Hide()
		{
			StartCoroutine(HideCoroutine());
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			Show();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			Hide();
		}

		public void OnSelect(BaseEventData eventData)
		{
			Show();
		}

		public void OnDeselect(BaseEventData eventData)
		{
			Hide();
		}

		public virtual bool SetStyle(Style style)
		{
			IStylable component = Compatibility.GetComponent<IStylable>(tooltipObject);
			if (component != null)
			{
				component.SetStyle(style);
			}
			else
			{
				style.Tooltip.Background.ApplyTo(tooltipObject);
				style.Tooltip.Text.ApplyTo(tooltipObject.transform.Find("Text"));
			}
			return true;
		}
	}
}
