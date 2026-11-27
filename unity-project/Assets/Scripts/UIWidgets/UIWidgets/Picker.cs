using System;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public abstract class Picker<TValue, TPicker> : MonoBehaviour, ITemplatable, IStylable where TPicker : Picker<TValue, TPicker>
	{
		private bool isTemplate = true;

		private static Templates<TPicker> templates;

		protected int? ModalKey;

		protected Action<TValue> OnSelect;

		protected Action OnCancel;

		public bool IsTemplate
		{
			get
			{
				return isTemplate;
			}
			set
			{
				isTemplate = value;
			}
		}

		public string TemplateName { get; set; }

		public static Templates<TPicker> Templates
		{
			get
			{
				if (templates == null)
				{
					templates = new Templates<TPicker>();
				}
				return templates;
			}
			set
			{
				templates = value;
			}
		}

		protected virtual void Awake()
		{
			if (IsTemplate)
			{
				base.gameObject.SetActive(false);
			}
		}

		protected virtual void OnDestroy()
		{
			if (!IsTemplate)
			{
				templates = null;
			}
			else if (TemplateName != null)
			{
				Templates.Delete(TemplateName);
			}
		}

		[Obsolete("Use Clone() instead.")]
		public TPicker Template()
		{
			return Clone();
		}

		public virtual TPicker Clone()
		{
			TPicker template = this as TPicker;
			if (TemplateName == null || !Templates.Exists(TemplateName))
			{
				if (!Templates.Exists(base.gameObject.name))
				{
					Templates.Add(base.gameObject.name, template);
				}
				else if (Templates.Get(base.gameObject.name) != this)
				{
					Templates.Add(base.gameObject.name, template);
				}
			}
			string text = base.gameObject.GetHashCode().ToString();
			if (!Templates.Exists(text))
			{
				Templates.Add(text, template);
			}
			else if (Templates.Get(text) != this)
			{
				Templates.Add(text, template);
			}
			return Templates.Instance(text);
		}

		public virtual void Show(TValue defaultValue, Action<TValue> onSelect, Action onCancel = null, Sprite modalSprite = null, Color? modalColor = null, Canvas canvas = null)
		{
			if (IsTemplate)
			{
				Debug.LogWarning("Use the template clone, not the template itself: PickerTemplate.Clone().Show(...), not PickerTemplate.Show(...)");
			}
			OnSelect = onSelect;
			OnCancel = onCancel;
			Transform transform = ((!(canvas != null)) ? Utilites.FindTopmostCanvas(base.gameObject.transform) : canvas.transform);
			if (transform != null)
			{
				base.transform.SetParent(transform, false);
			}
			if (!modalColor.HasValue)
			{
				modalColor = new Color(0f, 0f, 0f, 0.8f);
			}
			ModalKey = ModalHelper.Open(this, modalSprite, modalColor, Close);
			base.transform.SetAsLastSibling();
			base.gameObject.SetActive(true);
			BeforeOpen(defaultValue);
		}

		public virtual void Selected(TValue value)
		{
			OnSelect(value);
			Close();
		}

		public virtual void Cancel()
		{
			if (OnCancel != null)
			{
				OnCancel();
			}
			Close();
		}

		public abstract void BeforeOpen(TValue defaultValue);

		public abstract void BeforeClose();

		protected virtual void Close()
		{
			BeforeClose();
			int? modalKey = ModalKey;
			if (modalKey.HasValue)
			{
				int? modalKey2 = ModalKey;
				ModalHelper.Close(modalKey2.Value);
			}
			Return();
		}

		protected virtual void Return()
		{
			Templates.ToCache(this as TPicker);
		}

		public virtual bool SetStyle(Style style)
		{
			style.Dialog.Background.ApplyTo(GetComponent<Image>());
			style.Dialog.Title.ApplyTo(base.transform.Find("Header/Title"));
			style.Dialog.ContentBackground.ApplyTo(base.transform.Find("Content"));
			style.Dialog.Delimiter.ApplyTo(base.transform.Find("Delimiter/Delimiter"));
			style.ButtonClose.Background.ApplyTo(base.transform.Find("Header/CloseButton"));
			style.ButtonClose.Text.ApplyTo(base.transform.Find("Header/CloseButton/Text"));
			return true;
		}
	}
}
