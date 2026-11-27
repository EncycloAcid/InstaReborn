using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	public class Accordion : MonoBehaviour, IStylable
	{
		[SerializeField]
		[FormerlySerializedAs("Items")]
		protected List<AccordionItem> items = new List<AccordionItem>();

		protected ObservableList<AccordionItem> dataSource;

		[SerializeField]
		public bool OnlyOneOpen = true;

		[SerializeField]
		public bool AllItemsCanBeClosed;

		[SerializeField]
		public bool Animate = true;

		[SerializeField]
		public float AnimationDuration = 0.5f;

		[SerializeField]
		public bool UnscaledTime;

		[SerializeField]
		public AccordionDirection Direction = AccordionDirection.Vertical;

		[SerializeField]
		public ResizeMethods ResizeMethod;

		[SerializeField]
		public bool DisableClosed = true;

		[SerializeField]
		public AccordionEvent OnToggleItem = new AccordionEvent();

		protected List<AccordionItemComponent> Components = new List<AccordionItemComponent>();

		protected List<UnityAction> Callbacks = new List<UnityAction>();

		[Obsolete("Use DataSource instead.")]
		public List<AccordionItem> Items
		{
			get
			{
				return DataSource.ToList();
			}
			set
			{
				DataSource = new ObservableList<AccordionItem>(value);
			}
		}

		public virtual ObservableList<AccordionItem> DataSource
		{
			get
			{
				if (dataSource == null)
				{
					dataSource = new ObservableList<AccordionItem>(items);
					dataSource.OnChange += UpdateItems;
				}
				return dataSource;
			}
			set
			{
				if (dataSource != null)
				{
					dataSource.OnChange -= UpdateItems;
				}
				dataSource = value;
				if (dataSource != null)
				{
					dataSource.OnChange += UpdateItems;
				}
				UpdateItems();
			}
		}

		protected virtual void Start()
		{
			UpdateItems();
		}

		protected virtual void UpdateItems()
		{
			RemoveCallbacks();
			AddCallbacks();
			UpdateLayout();
		}

		protected virtual void AddCallback(AccordionItem item)
		{
			if (item.Open)
			{
				Open(item, false);
			}
			else
			{
				Close(item, false);
			}
			UnityAction unityAction = () =>
			{
				ToggleItem(item);
			};
			AccordionItemComponent orAddComponent = Utilites.GetOrAddComponent<AccordionItemComponent>(item.ToggleObject);
			orAddComponent.OnClick.AddListener(unityAction);
			item.ContentObjectRect = item.ContentObject.transform as RectTransform;
			item.ContentLayoutElement = Utilites.GetOrAddComponent<LayoutElement>(item.ContentObject);
			item.ContentObjectHeight = item.ContentObjectRect.rect.height;
			if (item.ContentObjectHeight == 0f)
			{
				item.ContentObjectHeight = LayoutUtility.GetPreferredHeight(item.ContentObjectRect);
			}
			item.ContentObjectWidth = item.ContentObjectRect.rect.width;
			if (item.ContentObjectWidth == 0f)
			{
				item.ContentObjectWidth = LayoutUtility.GetPreferredWidth(item.ContentObjectRect);
			}
			Components.Add(orAddComponent);
			Callbacks.Add(unityAction);
		}

		protected virtual void AddCallbacks()
		{
			DataSource.ForEach(AddCallback);
		}

		protected virtual void RemoveCallback(AccordionItemComponent component, int index)
		{
			if (!(component == null) && index < Callbacks.Count)
			{
				component.OnClick.RemoveListener(Callbacks[index]);
			}
		}

		protected virtual void RemoveCallbacks()
		{
			Components.ForEach(RemoveCallback);
			Components.Clear();
			Callbacks.Clear();
		}

		protected virtual void OnDestroy()
		{
			RemoveCallbacks();
		}

		public virtual void ToggleItem(AccordionItem item)
		{
			if (item.Open)
			{
				if (!OnlyOneOpen || AllItemsCanBeClosed)
				{
					Close(item);
				}
				return;
			}
			if (OnlyOneOpen)
			{
				DataSource.Where(IsOpen).ForEach(Close);
			}
			Open(item);
		}

		public virtual void Open(AccordionItem item)
		{
			if (!item.Open)
			{
				if (OnlyOneOpen)
				{
					DataSource.Where(IsOpen).ForEach(Close);
				}
				Open(item, Animate);
			}
		}

		public virtual void Close(AccordionItem item)
		{
			if (item.Open)
			{
				Close(item, Animate);
			}
		}

		protected bool IsOpen(AccordionItem item)
		{
			return item.Open;
		}

		protected bool IsHorizontal()
		{
			return Direction == AccordionDirection.Horizontal;
		}

		protected virtual void Open(AccordionItem item, bool animate)
		{
			if (item.CurrentCoroutine != null)
			{
				StopCoroutine(item.CurrentCoroutine);
				if (IsHorizontal())
				{
					item.ContentObjectRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, item.ContentObjectWidth);
					if (ResizeMethod == ResizeMethods.Size)
					{
						item.ContentLayoutElement.preferredWidth = -1f;
					}
					else if (ResizeMethod == ResizeMethods.Flexible)
					{
						item.ContentLayoutElement.flexibleWidth = 1f;
					}
				}
				else
				{
					item.ContentObjectRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, item.ContentObjectHeight);
					if (ResizeMethod == ResizeMethods.Size)
					{
						item.ContentLayoutElement.preferredHeight = -1f;
					}
					else if (ResizeMethod == ResizeMethods.Flexible)
					{
						item.ContentLayoutElement.flexibleHeight = 1f;
					}
				}
				item.ContentObject.SetActive(false);
			}
			if (animate)
			{
				item.CurrentCoroutine = StartCoroutine(OpenCoroutine(item));
			}
			else
			{
				item.ContentObject.SetActive(true);
				OnToggleItem.Invoke(item);
			}
			item.ContentObject.SetActive(true);
			item.Open = true;
		}

		protected virtual void Close(AccordionItem item, bool animate)
		{
			if (item.CurrentCoroutine != null)
			{
				StopCoroutine(item.CurrentCoroutine);
				item.ContentObject.SetActive(true);
				if (IsHorizontal())
				{
					if (item.ContentObjectRect != null)
					{
						item.ContentObjectRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, item.ContentObjectWidth);
					}
					if (ResizeMethod == ResizeMethods.Size)
					{
						item.ContentLayoutElement.preferredWidth = item.ContentObjectWidth;
					}
					else if (ResizeMethod == ResizeMethods.Flexible)
					{
						item.ContentLayoutElement.flexibleWidth = 0f;
					}
				}
				else
				{
					if (item.ContentObjectRect != null)
					{
						item.ContentObjectRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, item.ContentObjectHeight);
					}
					if (ResizeMethod == ResizeMethods.Size)
					{
						item.ContentLayoutElement.preferredHeight = item.ContentObjectHeight;
					}
					else if (ResizeMethod == ResizeMethods.Flexible)
					{
						item.ContentLayoutElement.flexibleHeight = 0f;
					}
				}
			}
			if (item.ContentObjectRect != null)
			{
				item.ContentObjectHeight = item.ContentObjectRect.rect.height;
				item.ContentObjectWidth = item.ContentObjectRect.rect.width;
			}
			if (animate)
			{
				item.CurrentCoroutine = StartCoroutine(HideCoroutine(item));
				return;
			}
			item.ContentObject.SetActive(false);
			item.Open = false;
			OnToggleItem.Invoke(item);
		}

		protected virtual IEnumerator OpenCoroutine(AccordionItem item)
		{
			item.ContentObject.SetActive(true);
			item.Open = true;
			if (ResizeMethod == ResizeMethods.Size)
			{
				yield return StartCoroutine(Animations.Open(item.ContentObjectRect, AnimationDuration, IsHorizontal(), UnscaledTime, () =>
				{
					if (IsHorizontal())
					{
						item.ContentLayoutElement.preferredWidth = -1f;
					}
					else
					{
						item.ContentLayoutElement.preferredHeight = -1f;
					}
					LayoutUtilites.UpdateLayout(item.ContentObjectRect.parent.GetComponent<LayoutGroup>());
					item.ContentObjectWidth = item.ContentObjectRect.rect.width;
					item.ContentObjectHeight = item.ContentObjectRect.rect.height;
				}));
			}
			else if (ResizeMethod == ResizeMethods.Flexible)
			{
				yield return StartCoroutine(Animations.OpenFlexible(item.ContentObjectRect, AnimationDuration, IsHorizontal()));
			}
			UpdateLayout();
			OnToggleItem.Invoke(item);
		}

		protected void UpdateLayout()
		{
			LayoutUtilites.UpdateLayout(GetComponent<LayoutGroup>());
		}

		protected virtual IEnumerator HideCoroutine(AccordionItem item)
		{
			if (ResizeMethod == ResizeMethods.Size)
			{
				yield return StartCoroutine(Animations.Collapse(item.ContentObjectRect, AnimationDuration, IsHorizontal(), UnscaledTime, () =>
				{
					if (IsHorizontal())
					{
						item.ContentLayoutElement.preferredWidth = -1f;
					}
					else
					{
						item.ContentLayoutElement.preferredHeight = -1f;
					}
				}));
			}
			else if (ResizeMethod == ResizeMethods.Flexible)
			{
				yield return StartCoroutine(Animations.CollapseFlexible(item.ContentObjectRect, AnimationDuration, IsHorizontal()));
			}
			item.Open = false;
			if (DisableClosed)
			{
				item.ContentObject.SetActive(false);
			}
			else
			{
				RectTransform.Axis axis = ((!IsHorizontal()) ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal);
				item.ContentObjectRect.SetSizeWithCurrentAnchors(axis, 0f);
			}
			UpdateLayout();
			OnToggleItem.Invoke(item);
		}

		public virtual void CloseAll()
		{
			DataSource.ForEach(Close);
		}

		public virtual bool SetStyle(Style style)
		{
			if (dataSource != null)
			{
				foreach (AccordionItem item in (IEnumerable<AccordionItem>)dataSource)
				{
					style.ApplyForChildren(item.ContentObject);
					style.Accordion.ApplyTo(item);
				}
			}
			else if (items != null)
			{
				foreach (AccordionItem item2 in items)
				{
					style.ApplyForChildren(item2.ContentObject);
					style.Accordion.ApplyTo(item2);
				}
			}
			return true;
		}
	}
}
