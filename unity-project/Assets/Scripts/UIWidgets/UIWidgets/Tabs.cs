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
	public class Tabs : MonoBehaviour, IStylable<StyleTabs>
	{
		[SerializeField]
		public Transform Container;

		[SerializeField]
		public Button DefaultTabButton;

		[SerializeField]
		public Button ActiveTabButton;

		[SerializeField]
		private Tab[] tabObjects = new Tab[0];

		[SerializeField]
		[Tooltip("Tab name which will be active by default, if not specified will be opened first Tab.")]
		public string DefaultTabName = string.Empty;

		[SerializeField]
		[Tooltip("If true does not deactivate hidden tabs.")]
		public bool KeepTabsActive;

		[SerializeField]
		public TabSelectEvent OnTabSelect = new TabSelectEvent();

		protected List<Button> DefaultButtons = new List<Button>();

		protected List<Button> ActiveButtons = new List<Button>();

		protected List<UnityAction> Callbacks = new List<UnityAction>();

		public Tab[] TabObjects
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

		public Tab SelectedTab { get; protected set; }

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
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
				if (IsExistsTabName(DefaultTabName))
				{
					SelectTab(DefaultTabName);
					return;
				}
				Debug.LogWarning(string.Format("Tab with specified DefaultTabName \"{0}\" not found. Opened first Tab.", DefaultTabName), this);
				SelectTab(tabObjects[0].Name);
			}
			else
			{
				SelectTab(tabObjects[0].Name);
			}
		}

		protected virtual bool IsExistsTabName(string tabName)
		{
			return tabObjects.Any((Tab x) => x.Name == tabName);
		}

		protected virtual void AddCallback(Tab tab, int index)
		{
			string tabName = tab.Name;
			UnityAction item = () =>
			{
				SelectTab(tabName);
			};
			Callbacks.Add(item);
			DefaultButtons[index].onClick.AddListener(Callbacks[index]);
		}

		protected virtual void AddCallbacks()
		{
			tabObjects.ForEach(AddCallback);
		}

		protected virtual void RemoveCallback(Tab tab, int index)
		{
			if (tab != null && index < Callbacks.Count)
			{
				DefaultButtons[index].onClick.RemoveListener(Callbacks[index]);
			}
		}

		protected virtual void RemoveCallbacks()
		{
			if (Callbacks.Count > 0)
			{
				tabObjects.ForEach(RemoveCallback);
				Callbacks.Clear();
			}
		}

		protected virtual void OnDestroy()
		{
			RemoveCallbacks();
		}

		public void SelectTab(string tabName)
		{
			int num = Array.FindIndex(tabObjects, (Tab x) => x.Name == tabName);
			if (num == -1)
			{
				throw new ArgumentException(string.Format("Tab with name \"{0}\" not found.", tabName));
			}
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
			DefaultButtons[num].gameObject.SetActive(false);
			ActiveButtons.ForEach(DeactivateButton);
			ActiveButtons[num].gameObject.SetActive(true);
			SelectedTab = tabObjects[num];
			OnTabSelect.Invoke(num);
			EventSystem.current.SetSelectedGameObject(ActiveButtons[num].gameObject);
		}

		protected virtual void DeactivateTab(Tab tab)
		{
			tab.TabObject.SetActive(false);
		}

		protected virtual void ActivateButton(Button button)
		{
			button.gameObject.SetActive(true);
		}

		protected virtual void DeactivateButton(Button button)
		{
			button.gameObject.SetActive(false);
		}

		protected virtual void CreateButtons()
		{
			DefaultButtons.ForEach((Button x) =>
			{
				x.interactable = true;
			});
			ActiveButtons.ForEach((Button x) =>
			{
				x.interactable = true;
			});
			if (tabObjects.Length > DefaultButtons.Count)
			{
				for (int num = DefaultButtons.Count; num < tabObjects.Length; num++)
				{
					Button button = Compatibility.Instantiate(DefaultTabButton);
					button.transform.SetParent(Container, false);
					DefaultButtons.Add(button);
					Button button2 = Compatibility.Instantiate(ActiveTabButton);
					button2.transform.SetParent(Container, false);
					ActiveButtons.Add(button2);
				}
			}
			if (tabObjects.Length < DefaultButtons.Count)
			{
				for (int num2 = DefaultButtons.Count - 1; num2 > tabObjects.Length - 1; num2--)
				{
					UnityEngine.Object.Destroy(DefaultButtons[num2].gameObject);
					UnityEngine.Object.Destroy(ActiveButtons[num2].gameObject);
					DefaultButtons.RemoveAt(num2);
					ActiveButtons.RemoveAt(num2);
				}
			}
			DefaultButtons.ForEach(SetButtonName);
			ActiveButtons.ForEach(SetButtonName);
		}

		protected virtual void SetButtonName(Button button, int index)
		{
			TabButtonComponentBase component = button.GetComponent<TabButtonComponentBase>();
			if (component == null)
			{
				button.gameObject.SetActive(true);
				button.GetComponentInChildren<Text>().text = TabObjects[index].Name;
			}
			else
			{
				component.SetButtonData(TabObjects[index]);
			}
		}

		public virtual void DisableTab(Tab tab)
		{
			int num = Array.IndexOf(TabObjects, tab);
			if (num != -1)
			{
				DefaultButtons[num].interactable = false;
				ActiveButtons[num].interactable = false;
			}
		}

		public virtual void EnableTab(Tab tab)
		{
			int num = Array.IndexOf(TabObjects, tab);
			if (num != -1)
			{
				DefaultButtons[num].interactable = true;
				ActiveButtons[num].interactable = true;
			}
		}

		public virtual bool SetStyle(StyleTabs styleTyped, Style style)
		{
			if (DefaultTabButton != null)
			{
				styleTyped.DefaultButton.ApplyTo(DefaultTabButton.gameObject);
				DefaultButtons.ForEach((Button x) =>
				{
					styleTyped.DefaultButton.ApplyTo(x.gameObject);
				});
			}
			if (ActiveTabButton != null)
			{
				styleTyped.ActiveButton.ApplyTo(ActiveTabButton.gameObject);
				ActiveButtons.ForEach((Button x) =>
				{
					styleTyped.ActiveButton.ApplyTo(x.gameObject);
				});
			}
			Tab[] array = tabObjects;
			foreach (Tab tab in array)
			{
				if (tab.TabObject != null)
				{
					styleTyped.ContentBackground.ApplyTo(tab.TabObject.GetComponent<Image>());
					style.ApplyForChildren(tab.TabObject);
				}
			}
			return true;
		}
	}
}
