using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(RectTransform))]
	public class ModalHelper : MonoBehaviour, ITemplatable, IPointerClickHandler, IEventSystemHandler
	{
		private static Templates<ModalHelper> Templates = new Templates<ModalHelper>();

		private static Dictionary<int, ModalHelper> used = new Dictionary<int, ModalHelper>();

		private static string key = "ModalTemplate";

		private bool isTemplate = true;

		private UnityEvent OnClick = new UnityEvent();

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

		public static int Open(Component parentGameObject, Sprite sprite = null, Color? color = null, UnityAction onClick = null)
		{
			if (!Templates.Exists(key))
			{
				Templates.FindTemplates();
				CreateTemplate();
			}
			ModalHelper modalHelper = Templates.Instance(key);
			modalHelper.transform.SetParent(Utilites.FindTopmostCanvas(parentGameObject.transform), false);
			modalHelper.gameObject.SetActive(true);
			modalHelper.transform.SetAsLastSibling();
			RectTransform rectTransform = modalHelper.transform as RectTransform;
			rectTransform.sizeDelta = new Vector2(0f, 0f);
			rectTransform.anchorMin = new Vector2(0f, 0f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.anchoredPosition = new Vector2(0f, 0f);
			Image component = modalHelper.GetComponent<Image>();
			if (sprite != null)
			{
				component.sprite = sprite;
			}
			if (color.HasValue)
			{
				component.color = color.Value;
			}
			modalHelper.OnClick.RemoveAllListeners();
			if (onClick != null)
			{
				modalHelper.OnClick.AddListener(onClick);
			}
			used.Add(modalHelper.GetHashCode(), modalHelper);
			return modalHelper.GetHashCode();
		}

		private static void CreateTemplate()
		{
			GameObject gameObject = new GameObject(key);
			ModalHelper template = gameObject.AddComponent<ModalHelper>();
			gameObject.AddComponent<Image>();
			LayoutElement layoutElement = gameObject.AddComponent<LayoutElement>();
			layoutElement.ignoreLayout = true;
			Templates.Add(key, template);
			gameObject.gameObject.SetActive(false);
		}

		public static GameObject GetInstance(int index)
		{
			return (used == null || !used.ContainsKey(index)) ? null : used[index].gameObject;
		}

		public static void Close(int index)
		{
			if (used != null && used.ContainsKey(index))
			{
				used[index].OnClick.RemoveAllListeners();
				Templates.ToCache(used[index]);
				used.Remove(index);
			}
		}

		protected virtual void OnDestroy()
		{
			Templates.Delete(key);
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				OnClick.Invoke();
			}
		}
	}
}
