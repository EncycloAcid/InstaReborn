using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace UIWidgets
{
	public class TreeViewCustomNodeDragSupport<TTreeViewComponent, TListViewComponent, TItem> : DragSupport<TreeNode<TItem>> where TTreeViewComponent : TreeViewComponentBase<TItem> where TListViewComponent : MonoBehaviour, IViewData<TItem>
	{
		[SerializeField]
		public TListViewComponent DragInfo;

		[SerializeField]
		[FormerlySerializedAs("LocalPosition")]
		public Vector3 DragInfoOffset = new Vector3(-5f, 5f, 0f);

		protected virtual TreeNode<TItem> Node
		{
			get
			{
				TTreeViewComponent component = GetComponent<TTreeViewComponent>();
				return component.Node;
			}
		}

		protected virtual void Start()
		{
			if (DragInfo != null)
			{
				DragInfo.gameObject.SetActive(false);
			}
		}

		protected override void InitDrag(PointerEventData eventData)
		{
			base.Data = Node;
			ShowDragInfo();
		}

		protected virtual void ShowDragInfo()
		{
			if (!(DragInfo == null))
			{
				DragInfo.transform.SetParent(base.DragPoint, false);
				DragInfo.transform.localPosition = DragInfoOffset;
				DragInfo.SetData(base.Data.Item);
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
			base.Dropped(success);
		}
	}
}
