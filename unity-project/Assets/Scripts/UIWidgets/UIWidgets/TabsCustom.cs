using System;
using System.Collections.Generic;
using System.Linq;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	public class TabsCustom<TTab, TButton> : MonoBehaviour, IStylable<StyleTabs> where TTab : Tab where TButton : TabButton
	{
		[SerializeField]
		public Transform Container;

		[SerializeField]
		public TButton DefaultTabButton;

		[SerializeField]
		public TButton ActiveTabButton;

		[SerializeField]
		private TTab[] tabObjects = new TTab[0];

		[SerializeField]
		[Tooltip("Tab name which will be active by default, if not specified will be opened first Tab.")]
		public string DefaultTabName = string.Empty;

		[SerializeField]
		[Tooltip("If true does not deactivate hidden tabs.")]
		public bool KeepTabsActive;

		[SerializeField]
		public TabSelectEvent OnTabSelect = new TabSelectEvent();

		protected List<TButton> DefaultButtons = new List<TButton>();

		protected List<TButton> ActiveButtons = new List<TButton>();

		protected List<UnityAction> Callbacks = new List<UnityAction>();

		private bool isInited;

		public TTab[] TabObjects
		{
			get
			{
				return tabObjects;
			}
			set
			{
				tabObjects = value;
				UpdateButtons();
			}
		}

		public TTab SelectedTab { get; protected set; }

		public void Start()
		{
			Init();
		}

		public void Init()
		{
			if (!isInited)
			{
				isInited = true;
				if (Container == null)
				{
					throw new NullReferenceException("Container is null. Set object of type GameObject to Container.");
				}
				if (DefaultTabButton == null)
				{
					throw new NullReferenceException("DefaultTabButton is null. Set object of type GameObject to DefaultTabButton.");
				}
				if (ActiveTabButton == null)
				{
					throw new NullReferenceException("ActiveTabButton is null. Set object of type GameObject to ActiveTabButton.");
				}
				DefaultTabButton.gameObject.SetActive(false);
				ActiveTabButton.gameObject.SetActive(false);
				UpdateButtons();
			}
		}

		protected virtual void UpdateButtons()
		{
			RemoveCallbacks();
			CreateButtons();
			AddCallbacks();
			if (tabObjects.Length == 0)
			{
				return;
			}
			if (!string.IsNullOrEmpty(DefaultTabName))
			{
				TTab tabByName = GetTabByName(DefaultTabName);
				if (tabByName != null)
				{
					SelectTab(tabByName);
					return;
				}
				Debug.LogWarning(string.Format("Tab with specified DefaultTabName \"{0}\" not found. Opened first Tab.", DefaultTabName), this);
				SelectTab(tabObjects[0]);
			}
			else
			{
				SelectTab(tabObjects[0]);
			}
		}

		private TTab GetTabByName(string tabName)
		{
			return tabObjects.FirstOrDefault((TTab x) => x.Name == tabName);
		}

		private void AddCallback(TTab tab, int index)
		{
			UnityAction item = () =>
			{
				SelectTab(tab);
			};
			Callbacks.Add(item);
			TButton val = DefaultButtons[index];
			val.onClick.AddListener(Callbacks[index]);
		}

		private void AddCallbacks()
		{
			tabObjects.ForEach(AddCallback);
		}

		private void RemoveCallback(TTab tab, int index)
		{
			if (tab != null && index < Callbacks.Count)
			{
				TButton val = DefaultButtons[index];
				val.onClick.RemoveListener(Callbacks[index]);
			}
		}

		private void RemoveCallbacks()
		{
			if (Callbacks.Count > 0)
			{
				tabObjects.ForEach(RemoveCallback);
				Callbacks.Clear();
			}
		}

		private void OnDestroy()
		{
			RemoveCallbacks();
		}

		public void SelectTab(string tabName)
		{
			TTab tabByName = GetTabByName(tabName);
			if (tabByName != null)
			{
				SelectTab(tabByName);
			}
			else
			{
				Debug.LogWarning(string.Format("Tab with specified name \"{0}\" not found.", tabName), this);
			}
		}

		public void SelectTab(TTab tab)
		{
			int num = Array.IndexOf(tabObjects, tab);
			if (num == -1)
			{
				throw new ArgumentException(string.Format("Tab with name \"{0}\" not found.", tab.Name));
			}
			SelectedTab = tabObjects[num];
			if (KeepTabsActive)
			{
				tabObjects[num].TabObject.transform.SetAsLastSibling();
			}
			else
			{
				tabObjects.ForEach(DeactivateTab);
				tabObjects[num].TabObject.SetActive(true);
			}
			DefaultButtons.ForEach(ActivateButton);
			TButton val = DefaultButtons[num];
			val.gameObject.SetActive(false);
			ActiveButtons.ForEach(DeactivateButton);
			TButton val2 = ActiveButtons[num];
			val2.gameObject.SetActive(true);
			OnTabSelect.Invoke(num);
			EventSystem current = EventSystem.current;
			TButton val3 = ActiveButtons[num];
			current.SetSelectedGameObject(val3.gameObject);
		}

		private void DeactivateTab(TTab tab)
		{
			tab.TabObject.SetActive(false);
		}

		private void ActivateButton(TButton button)
		{
			button.gameObject.SetActive(true);
		}

		private void DeactivateButton(TButton button)
		{
			button.gameObject.SetActive(false);
		}

		private void CreateButtons()
		{
			DefaultButtons.ForEach((TButton x) =>
			{
				x.interactable = true;
			});
			ActiveButtons.ForEach((TButton x) =>
			{
				x.interactable = true;
			});
			if (tabObjects.Length > DefaultButtons.Count)
			{
				for (int num = DefaultButtons.Count; num < tabObjects.Length; num++)
				{
					TButton item = Compatibility.Instantiate(DefaultTabButton);
					item.transform.SetParent(Container, false);
					DefaultButtons.Add(item);
					TButton item2 = Compatibility.Instantiate(ActiveTabButton);
					item2.transform.SetParent(Container, false);
					ActiveButtons.Add(item2);
				}
			}
			if (tabObjects.Length < DefaultButtons.Count)
			{
				for (int num2 = DefaultButtons.Count - 1; num2 > tabObjects.Length - 1; num2--)
				{
					TButton val = DefaultButtons[num2];
					UnityEngine.Object.Destroy(val.gameObject);
					TButton val2 = ActiveButtons[num2];
					UnityEngine.Object.Destroy(val2.gameObject);
					DefaultButtons.RemoveAt(num2);
					ActiveButtons.RemoveAt(num2);
				}
			}
			DefaultButtons.ForEach(SetButtonData);
			ActiveButtons.ForEach(SetButtonData);
		}

		protected virtual void SetButtonData(TButton button, int index)
		{
		}

		public virtual void DisableTab(TTab tab)
		{
			int num = Array.IndexOf(TabObjects, tab);
			if (num != -1)
			{
				TButton val = DefaultButtons[num];
				val.interactable = false;
				TButton val2 = ActiveButtons[num];
				val2.interactable = false;
			}
		}

		public virtual void EnableTab(TTab tab)
		{
			int num = Array.IndexOf(TabObjects, tab);
			if (num != -1)
			{
				TButton val = DefaultButtons[num];
				val.interactable = true;
				TButton val2 = ActiveButtons[num];
				val2.interactable = true;
			}
		}

		public virtual bool SetStyle(StyleTabs styleTyped, Style style)
		{
			if (DefaultTabButton != null)
			{
				styleTyped.DefaultButton.ApplyTo(DefaultTabButton.gameObject);
				DefaultButtons.ForEach((TButton x) =>
				{
					styleTyped.DefaultButton.ApplyTo(x.gameObject);
				});
			}
			if (ActiveTabButton != null)
			{
				styleTyped.ActiveButton.ApplyTo(ActiveTabButton.gameObject);
				ActiveButtons.ForEach((TButton x) =>
				{
					styleTyped.ActiveButton.ApplyTo(x.gameObject);
				});
			}
			TTab[] array = tabObjects;
			foreach (TTab val in array)
			{
				if (val.TabObject != null)
				{
					styleTyped.ContentBackground.ApplyTo(val.TabObject.GetComponent<Image>());
					style.ApplyForChildren(val.TabObject);
				}
			}
			return true;
		}
	}
}
