using UnityEngine;

namespace UIWidgets
{
	public class ListViewPaginator : ScrollRectPaginator
	{
		[SerializeField]
		protected ListViewBase ListView;

		[SerializeField]
		protected int perPage = 1;

		private bool isListViewPaginatorInited;

		public int PerPage
		{
			get
			{
				return Mathf.Max(1, perPage);
			}
			set
			{
				perPage = Mathf.Max(1, value);
				RecalculatePages();
			}
		}

		protected override void Init()
		{
			if (!isListViewPaginatorInited)
			{
				isListViewPaginatorInited = true;
				ListView.Init();
				ScrollRect = ListView.GetScrollRect();
				base.Init();
			}
		}

		protected override void ScrollChanged()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			float num = Mathf.Abs((!IsHorizontal()) ? DragDelta.y : DragDelta.x);
			float num2 = Time.unscaledTime - DragStarted;
			if (!(num >= FastDragDistance) || !(num2 <= FastDragTime))
			{
				int page = Mathf.FloorToInt((float)ListView.GetNearestItemIndex() / (float)(ListView.GetItemsPerBlock() * PerPage));
				GoToPage(page, true);
				DragDelta = Vector2.zero;
				DragStarted = 0f;
				return;
			}
			float num3 = ((!IsHorizontal()) ? (0f - DragDelta.y) : DragDelta.x);
			DragDelta = Vector2.zero;
			if (num3 != 0f)
			{
				int page2 = ((!(num3 < 0f)) ? (base.CurrentPage - 1) : (base.CurrentPage + 1));
				GoToPage(page2, false);
			}
		}

		protected override void RecalculatePages()
		{
			SetScrollRectMaxDrag();
			int num = ListView.GetItemsPerBlock() * PerPage;
			Pages = ((num != 0) ? Mathf.CeilToInt((float)ListView.GetItemsCount() / (float)num) : 0);
			if (currentPage >= Pages)
			{
				GoToPage(Pages - 1);
			}
		}

		protected override float GetPagePosition(int page)
		{
			return ListView.GetItemPosition(page * ListView.GetItemsPerBlock() * PerPage);
		}
	}
}
