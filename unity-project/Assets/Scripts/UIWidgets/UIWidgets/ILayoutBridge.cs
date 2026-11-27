using UnityEngine;

namespace UIWidgets
{
	public interface ILayoutBridge
	{
		bool IsHorizontal { get; set; }

		bool UpdateContentSizeFitter { get; set; }

		void UpdateLayout();

		void SetFiller(float first, float last);

		Vector2 GetItemSize();

		float GetMargin();

		float GetFullMargin();

		float GetFullMarginX();

		float GetFullMarginY();

		Vector4 GetMarginSize();

		float GetSpacing();

		float GetSpacingX();

		float GetSpacingY();

		int ColumnsConstraint(int columns);

		int RowsConstraint(int rows);
	}
}
