using UnityEngine;
using UnityEngine.EventSystems;

namespace UIWidgets
{
	public abstract class ListViewCustomDragSupport<TListView, TComponent, TItem> : DragSupport<TItem> where TListView : ListViewCustom<TComponent, TItem> where TComponent : ListViewItem
	{
		[SerializeField]
		public TListView ListView;

		[SerializeField]
		public TComponent DragInfo;

		[SerializeField]
		public Vector3 DragInfoOffset = new Vector3(-5f, 5f, 0f);

		private int index;

		[SerializeField]
		public bool DeleteAfterDrop = true;

		protected virtual void Start()
		{
			if (DragInfo != null)
			{
				DragInfo.gameObject.SetActive(false);
			}
		}

		protected override void InitDrag(PointerEventData eventData)
		{
			TComponent component = GetComponent<TComponent>();
			base.Data = GetData(component);
			index = component.Index;
			ShowDragInfo();
		}

		protected abstract TItem GetData(TComponent component);

		protected abstract void SetDragInfoData(TItem data);

		protected virtual void ShowDragInfo()
		{
			if (!(DragInfo == null))
			{
				DragInfo.transform.SetParent(base.DragPoint, false);
				DragInfo.transform.localPosition = DragInfoOffset;
				SetDragInfoData(base.Data);
				DragInfo.gameObject.SetActive(true);
			}
		}

		protected virtual void HideDragInfo()
		{
			if (!(DragInfo == null))
			{
				DragInfo.gameObject.SetActive(false);
			}
		}

		public override void Dropped(bool success)
		{
			HideDragInfo();
			if (DeleteAfterDrop && success && ListView != null)
			{
				int num = ListView.DataSource.IndexOf(base.Data);
				int num2 = ListView.DataSource.LastIndexOf(base.Data);
				if (index == num)
				{
					ListView.DataSource.RemoveAt(index);
				}
				else if (index + 1 == num2)
				{
					ListView.DataSource.RemoveAt(index + 1);
				}
				else
				{
					ListView.DataSource.Remove(base.Data);
				}
			}
			base.Dropped(success);
		}
	}
}
