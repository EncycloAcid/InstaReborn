using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class ColorsList : MonoBehaviour, IStylable
	{
		[SerializeField]
		protected ColorPicker colorPicker;

		[SerializeField]
		protected ColorPickerRange colorPickerRange;

		[SerializeField]
		protected ListViewColors listView;

		[SerializeField]
		protected Button addButton;

		public ColorPicker ColorPicker
		{
			get
			{
				return colorPicker;
			}
			set
			{
				colorPicker = value;
			}
		}

		public ColorPickerRange ColorPickerRange
		{
			get
			{
				return colorPickerRange;
			}
			set
			{
				colorPickerRange = value;
			}
		}

		public ListViewColors ListView
		{
			get
			{
				return listView;
			}
			set
			{
				if (listView != null)
				{
					listView.OnSelectObject.RemoveListener(SetColor);
				}
				listView = value;
				if (listView != null)
				{
					listView.OnSelectObject.AddListener(SetColor);
				}
			}
		}

		public Button AddButton
		{
			get
			{
				return addButton;
			}
			set
			{
				if (addButton != null)
				{
					addButton.onClick.RemoveListener(AddColor);
				}
				addButton = value;
				if (addButton != null)
				{
					addButton.onClick.AddListener(AddColor);
				}
			}
		}

		public virtual void Start()
		{
			ColorPicker = colorPicker;
			ColorPickerRange = colorPickerRange;
			ListView = listView;
			AddButton = addButton;
		}

		protected virtual void AddColor()
		{
			if (ColorPicker != null)
			{
				ListView.DataSource.Add(ColorPicker.Color);
			}
			else if (ColorPickerRange != null)
			{
				ListView.DataSource.Add(ColorPickerRange.Color);
			}
		}

		protected virtual void SetColor(int index)
		{
			if (ColorPicker != null)
			{
				ColorPicker.Color = ListView.DataSource[index];
			}
			else if (ColorPickerRange != null)
			{
				ColorPickerRange.Color = ListView.DataSource[index];
			}
		}

		public virtual bool SetStyle(Style style)
		{
			if (listView != null)
			{
				listView.SetStyle(style);
			}
			style.ButtonSmall.ApplyTo(addButton);
			return true;
		}
	}
}
