using System;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets
{
	public class Popup : MonoBehaviour, ITemplatable, IStylable
	{
		[SerializeField]
		private Text titleText;

		[SerializeField]
		private Text contentText;

		[SerializeField]
		private Image popupIcon;

		private DialogInfoBase info;

		private bool isTemplate = true;

		private static Templates<Popup> templates;

		protected int? ModalKey;

		public Text TitleText
		{
			get
			{
				return titleText;
			}
			set
			{
				titleText = value;
			}
		}

		public Text ContentText
		{
			get
			{
				return contentText;
			}
			set
			{
				contentText = value;
			}
		}

		public Image Icon
		{
			get
			{
				return popupIcon;
			}
			set
			{
				popupIcon = value;
			}
		}

		public DialogInfoBase Info
		{
			get
			{
				if (info == null)
				{
					info = GetComponent<DialogInfoBase>();
				}
				return info;
			}
		}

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

		public static Templates<Popup> Templates
		{
			get
			{
				if (templates == null)
				{
					templates = new Templates<Popup>();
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

		[Obsolete("Use Clone(templateName) instead.")]
		public static Popup Template(string templateName)
		{
			return Clone(templateName);
		}

		[Obsolete("Use Clone() instead.")]
		public Popup Template()
		{
			return Clone();
		}

		public static Popup Clone(string templateName)
		{
			return Templates.Instance(templateName);
		}

		public Popup Clone()
		{
			if (TemplateName == null || !Templates.Exists(TemplateName))
			{
				if (!Templates.Exists(base.gameObject.name))
				{
					Templates.Add(base.gameObject.name, this);
				}
				else if (Templates.Get(base.gameObject.name) != this)
				{
					Templates.Add(base.gameObject.name, this);
				}
			}
			string text = base.gameObject.GetHashCode().ToString();
			if (!Templates.Exists(text))
			{
				Templates.Add(text, this);
			}
			else if (Templates.Get(text) != this)
			{
				Templates.Add(text, this);
			}
			return Templates.Instance(text);
		}

		public virtual void Show(string title = null, string message = null, Vector3? position = null, Sprite icon = null, bool modal = false, Sprite modalSprite = null, Color? modalColor = null, Canvas canvas = null)
		{
			if (IsTemplate)
			{
				Debug.LogWarning("Use the template clone, not the template itself: PopupTemplate.Clone().Show(...), not PopupTemplate.Show(...)");
			}
			if (!position.HasValue)
			{
				position = new Vector3(0f, 0f, 0f);
			}
			SetInfo(title, message, icon);
			Transform transform = ((!(canvas != null)) ? Utilites.FindTopmostCanvas(base.gameObject.transform) : canvas.transform);
			if (transform != null)
			{
				base.transform.SetParent(transform, false);
			}
			if (modal)
			{
				ModalKey = ModalHelper.Open(this, modalSprite, modalColor, Close);
			}
			else
			{
				ModalKey = null;
			}
			base.transform.SetAsLastSibling();
			base.transform.localPosition = position.Value;
			base.gameObject.SetActive(true);
		}

		public virtual void SetInfo(string title = null, string message = null, Sprite icon = null)
		{
			if (Info != null)
			{
				Info.SetInfo(title, message, icon);
				return;
			}
			if (title != null && TitleText != null)
			{
				TitleText.text = title;
			}
			if (message != null && ContentText != null)
			{
				ContentText.text = message;
			}
			if (icon != null && Icon != null)
			{
				Icon.sprite = icon;
			}
		}

		public virtual void Close()
		{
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
			Templates.ToCache(this);
			ResetParametres();
		}

		protected virtual void ResetParametres()
		{
			Popup popup = Templates.Get(TemplateName);
			string title = ((!(popup.TitleText != null)) ? string.Empty : popup.TitleText.text);
			string message = ((!(popup.ContentText != null)) ? string.Empty : popup.ContentText.text);
			Sprite icon = ((!(popup.Icon != null)) ? null : popup.Icon.sprite);
			SetInfo(title, message, icon);
		}

		public bool SetStyle(Style style)
		{
			style.Dialog.Background.ApplyTo(GetComponent<Image>());
			style.Dialog.Title.ApplyTo(TitleText);
			style.Dialog.ContentBackground.ApplyTo(base.transform.Find("Content"));
			style.Dialog.ContentText.ApplyTo(ContentText);
			style.Dialog.Delimiter.ApplyTo(base.transform.Find("Delimiter/Delimiter"));
			style.Dialog.Button.ApplyTo(base.transform.Find("Buttons/Close"));
			style.ButtonClose.Background.ApplyTo(base.transform.Find("Header/CloseButton"));
			return true;
		}
	}
}
