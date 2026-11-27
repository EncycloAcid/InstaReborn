using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	public class Style : ScriptableObject, IStyleDefaultValues
	{
		[SerializeField]
		[HideInInspector]
		protected bool Default;

		[SerializeField]
		[FormerlySerializedAs("Common")]
		[FormerlySerializedAs("Short")]
		public StyleFast Fast;

		[Header("Collections")]
		[Tooltip("ListView's, TiveView's and TreeView's style")]
		[SerializeField]
		public StyleCollections Collections;

		[SerializeField]
		public StyleTreeView TreeView;

		[SerializeField]
		public StyleCombobox Combobox;

		[SerializeField]
		public StyleTable Table;

		[SerializeField]
		public StyleFileListView FileListView;

		[SerializeField]
		public StyleText IOCollectionsErrors;

		[Header("Containers")]
		[SerializeField]
		public StyleAccordion Accordion;

		[SerializeField]
		public StyleTabs TabsTop;

		[SerializeField]
		public StyleTabs TabsLeft;

		[Header("Dialogs")]
		[SerializeField]
		public StyleDialog Dialog;

		[SerializeField]
		public StyleNotify Notify;

		[Header("Input")]
		[SerializeField]
		public StyleAutocomplete Autocomplete;

		[SerializeField]
		public StyleButton ButtonBig;

		[SerializeField]
		public StyleButton ButtonSmall;

		[SerializeField]
		public StyleCalendar Calendar;

		[SerializeField]
		public StyleCenteredSlider CenteredSliderHorizontal;

		[SerializeField]
		public StyleCenteredSlider CenteredSliderVertical;

		[SerializeField]
		public StyleColorPicker ColorPicker;

		[SerializeField]
		public StyleColorPickerRange ColorPickerRangeHorizontal;

		[SerializeField]
		public StyleColorPickerRange ColorPickerRangeVertical;

		[SerializeField]
		public StyleRangeSlider RangeSliderHorizontal;

		[SerializeField]
		public StyleRangeSlider RangeSliderVertical;

		[SerializeField]
		public StyleSpinner Spinner;

		[SerializeField]
		public StyleSwitch Switch;

		[SerializeField]
		public StyleTime Time;

		[Header("Misc")]
		[SerializeField]
		public StyleAudioPlayer AudioPlayer;

		[SerializeField]
		public StyleProgressbarDeterminate ProgressbarDeterminate;

		[SerializeField]
		public StyleProgressbarIndeterminate ProgressbarIndeterminate;

		[SerializeField]
		public StyleTooltip Tooltip;

		[SerializeField]
		public StylePaginator Paginator;

		[SerializeField]
		public StyleButtonClose ButtonClose;

		[Header("Default Unity Widgets")]
		[SerializeField]
		public StyleCanvas Canvas;

		[SerializeField]
		public StyleText Text;

		[SerializeField]
		public StyleScrollbar HorizontalScrollbar;

		[SerializeField]
		public StyleScrollbar VerticalScrollbar;

		[SerializeField]
		public StyleInputField InputField;

		[SerializeField]
		public StyleUnityButton Button;

		[SerializeField]
		public StyleSlider Slider;

		[SerializeField]
		public StyleToggle Toggle;

		[SerializeField]
		public StyleDropdown Dropdown;

		public static Func<StyleText, GameObject, bool> TMProSupport;

		static Style()
		{
			TMProSupport = (StyleText style, GameObject go) => false;
		}

		protected virtual bool ApplyTo(Component component)
		{
			bool flag = false;
			Text.ApplyTo(component as Text);
			flag |= ApplyTo(component as Scrollbar);
			flag |= ApplyTo(component as InputField);
			flag |= ApplyTo(component as Button);
			flag |= ApplyTo(component as Slider);
			flag |= ApplyTo(component as Toggle);
			ApplyTo(component as Canvas);
			return flag | ApplyTo(component as Dropdown);
		}

		protected virtual bool ApplyTo(Dropdown component)
		{
			if (component == null)
			{
				return false;
			}
			Dropdown.ApplyTo(component, this);
			return true;
		}

		protected virtual bool ApplyTo(Toggle component)
		{
			if (component == null)
			{
				return false;
			}
			Toggle.ApplyTo(component);
			return true;
		}

		protected virtual void ApplyTo(Canvas component)
		{
			if (component != null)
			{
				Canvas.ApplyTo(component);
			}
		}

		protected virtual bool ApplyTo(Slider component)
		{
			if (component == null)
			{
				return false;
			}
			Slider.ApplyTo(component);
			return true;
		}

		protected virtual bool ApplyTo(InputField component)
		{
			if (component == null)
			{
				return false;
			}
			InputField.ApplyTo(component);
			return true;
		}

		protected virtual bool ApplyTo(Button component)
		{
			if (component == null)
			{
				return false;
			}
			Button.ApplyTo(component);
			return true;
		}

		protected virtual bool ApplyTo(Scrollbar component)
		{
			if (component == null)
			{
				return false;
			}
			if (component.direction == Scrollbar.Direction.LeftToRight || component.direction == Scrollbar.Direction.RightToLeft)
			{
				HorizontalScrollbar.ApplyTo(component);
			}
			else
			{
				VerticalScrollbar.ApplyTo(component);
			}
			return true;
		}

		public virtual void ApplyTo(Transform target, bool stylableOnly = false)
		{
			if (!(target == null))
			{
				ApplyTo(target.gameObject, stylableOnly);
			}
		}

		public virtual void ApplyTo(GameObject target, bool stylableOnly = false)
		{
			List<IStylable> list = new List<IStylable>();
			Compatibility.GetComponents(target, list);
			bool flag = false;
			if (!stylableOnly && list.Count == 0)
			{
				List<Component> list2 = new List<Component>();
				Compatibility.GetComponents(target, list2);
				foreach (Component item in list2)
				{
					flag |= ApplyTo(item);
				}
				if (!flag)
				{
					flag |= TMProSupport(Text, target);
				}
			}
			foreach (IStylable item2 in list)
			{
				flag |= item2.SetStyle(this);
			}
			if (flag)
			{
				return;
			}
			foreach (Transform item3 in target.transform)
			{
				ApplyTo(item3.gameObject, stylableOnly);
			}
		}

		public virtual void ApplyForChildren(GameObject parent, bool stylableOnly = false)
		{
			foreach (Transform item in parent.transform)
			{
				ApplyTo(item.gameObject, stylableOnly);
			}
		}

		public static void ApplyTo(GameObject tagret, Style style)
		{
			style.ApplyTo(tagret);
		}
	}
}
