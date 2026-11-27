using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIWidgets
{
	public class Autocomplete : MonoBehaviour, IStylable
	{
		[SerializeField]
		protected InputField InputField;

		protected IInputFieldProxy inputFieldProxy;

		[SerializeField]
		public ListView DisplayListView;

		[SerializeField]
		public ListView TargetListView;

		[SerializeField]
		public bool AllowDuplicate;

		[SerializeField]
		public List<string> DataSource;

		[SerializeField]
		protected AutocompleteFilter filter;

		[SerializeField]
		public bool CaseSensitive;

		[SerializeField]
		public char[] DelimiterChars = new char[2] { ' ', '\n' };

		public Func<string, ObservableList<string>> CustomFilter;

		[SerializeField]
		protected AutocompleteInput InputType;

		[SerializeField]
		protected AutocompleteResult Result;

		public AutocompleteEvent OnOptionSelected = new AutocompleteEvent();

		[HideInInspector]
		protected string Query = string.Empty;

		protected string PrevQuery;

		protected int CaretPosition;

		[SerializeField]
		public int MinLength;

		[SerializeField]
		public float SearchDelay;

		[SerializeField]
		public bool UnscaledTime = true;

		protected IEnumerator SearchCoroutine;

		private bool isInited;

		protected bool AllowItemSelectionEvent;

		protected Transform CanvasTransform;

		protected int FixCaretPosition = -1;

		protected virtual IInputFieldProxy InputFieldProxy
		{
			get
			{
				if (inputFieldProxy == null)
				{
					inputFieldProxy = new InputFieldProxy(InputField);
				}
				return inputFieldProxy;
			}
		}

		public AutocompleteFilter Filter
		{
			get
			{
				return filter;
			}
			set
			{
				filter = value;
				CustomFilter = null;
			}
		}

		[HideInInspector]
		[Obsolete("Use Query instead.")]
		protected string Input
		{
			get
			{
				return Query;
			}
			set
			{
				Query = value;
			}
		}

		public virtual bool Startswith(string value)
		{
			if (CaseSensitive)
			{
				return value.StartsWith(Query);
			}
			return value.ToLower().StartsWith(Query.ToLower());
		}

		public virtual bool Contains(string value)
		{
			if (CaseSensitive)
			{
				return value.Contains(Query);
			}
			return value.ToLower().Contains(Query.ToLower());
		}

		protected virtual string GetStringValue(string value)
		{
			return value;
		}

		protected virtual void Start()
		{
			Init();
		}

		protected virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				InputFieldProxy.onValueChanged.AddListener(ApplyFilter);
				InputFieldListener orAddComponent = Utilites.GetOrAddComponent<InputFieldListener>(InputFieldProxy.gameObject);
				orAddComponent.OnMoveEvent.AddListener(SelectResult);
				orAddComponent.OnSubmitEvent.AddListener(SubmitResult);
				orAddComponent.onDeselect.AddListener(InputDeselected);
				DisplayListView.gameObject.SetActive(false);
				DisplayListView.MultipleSelect = false;
				DisplayListView.OnSelect.AddListener(ItemSelected);
			}
		}

		public virtual string GetInputFieldText()
		{
			return InputFieldProxy.text;
		}

		protected virtual void InputDeselected(BaseEventData eventData)
		{
			PointerEventData pointerEventData = eventData as PointerEventData;
			if (pointerEventData != null && pointerEventData.pointerCurrentRaycast.gameObject != null && pointerEventData.pointerCurrentRaycast.gameObject.transform.IsChildOf(DisplayListView.transform))
			{
				AllowItemSelectionEvent = true;
				return;
			}
			AllowItemSelectionEvent = false;
			HideOptions();
		}

		protected virtual void ItemSelected(int index, ListViewItem component)
		{
			if (AllowItemSelectionEvent)
			{
				AllowItemSelectionEvent = false;
				SubmitResult(null);
			}
		}

		protected virtual void HideOptions(string input)
		{
			HideOptions();
		}

		protected virtual void HideOptions()
		{
			if (CanvasTransform != null)
			{
				Utilites.GetOrAddComponent<HierarchyToggle>(DisplayListView).Restore();
			}
			DisplayListView.gameObject.SetActive(false);
		}

		protected virtual void ShowOptions()
		{
			CanvasTransform = Utilites.FindTopmostCanvas(DisplayListView.transform);
			if (CanvasTransform != null)
			{
				Utilites.GetOrAddComponent<HierarchyToggle>(DisplayListView).SetParent(CanvasTransform);
			}
			DisplayListView.gameObject.SetActive(true);
		}

		protected virtual ObservableList<string> GetResults()
		{
			if (CustomFilter != null)
			{
				return CustomFilter(Query);
			}
			if (Filter == AutocompleteFilter.Startswith)
			{
				return DataSource.Where(Startswith).ToObservableList();
			}
			return DataSource.Where(Contains).ToObservableList();
		}

		protected virtual string Input2Query(string input)
		{
			if (InputType == AutocompleteInput.AllInput)
			{
				return input;
			}
			int caretPosition = InputFieldProxy.caretPosition;
			if (input.Length >= caretPosition)
			{
				string text = input.Substring(0, caretPosition);
				int startIndex = text.LastIndexOfAny(DelimiterChars) + 1;
				return text.Substring(startIndex).Trim();
			}
			return input;
		}

		protected virtual void ApplyFilter(string input)
		{
			if (SearchCoroutine != null)
			{
				StopCoroutine(SearchCoroutine);
			}
			if (EventSystem.current.currentSelectedGameObject != InputFieldProxy.gameObject)
			{
				return;
			}
			Query = Input2Query(input);
			if (!(Query == PrevQuery))
			{
				PrevQuery = Query;
				if (Query.Length < MinLength)
				{
					DisplayListView.DataSource.Clear();
					HideOptions();
					return;
				}
				DisplayListView.Init();
				DisplayListView.MultipleSelect = false;
				SearchCoroutine = Search();
				StartCoroutine(SearchCoroutine);
			}
		}

		protected virtual IEnumerator Search()
		{
			if (SearchDelay > 0f)
			{
				if (UnscaledTime)
				{
					yield return StartCoroutine(Utilites.WaitForSecondsUnscaled(SearchDelay));
				}
				else
				{
					yield return new WaitForSeconds(SearchDelay);
				}
			}
			DisplayListView.DataSource = GetResults();
			if (DisplayListView.DataSource.Count > 0)
			{
				ShowOptions();
				DisplayListView.SelectedIndex = -1;
			}
			else
			{
				HideOptions();
			}
		}

		protected virtual void Update()
		{
			if (!AllowItemSelectionEvent)
			{
				CaretPosition = InputFieldProxy.caretPosition;
			}
		}

		protected virtual void SelectResult(AxisEventData eventData)
		{
			if (!DisplayListView.gameObject.activeInHierarchy || DisplayListView.DataSource.Count == 0)
			{
				return;
			}
			switch (eventData.moveDir)
			{
			case MoveDirection.Up:
				if (DisplayListView.SelectedIndex > 0)
				{
					DisplayListView.SelectedIndex--;
				}
				else
				{
					DisplayListView.SelectedIndex = DisplayListView.DataSource.Count - 1;
				}
				DisplayListView.ScrollTo(DisplayListView.SelectedIndex);
				InputFieldProxy.caretPosition = CaretPosition;
				break;
			case MoveDirection.Down:
				if (DisplayListView.SelectedIndex == DisplayListView.DataSource.Count - 1)
				{
					DisplayListView.SelectedIndex = 0;
				}
				else
				{
					DisplayListView.SelectedIndex++;
				}
				DisplayListView.ScrollTo(DisplayListView.SelectedIndex);
				InputFieldProxy.caretPosition = CaretPosition;
				break;
			default:
				if (Input2Query(InputFieldProxy.text) != Query)
				{
					ApplyFilter(InputFieldProxy.text);
				}
				break;
			}
		}

		protected virtual void SubmitResult(BaseEventData eventData)
		{
			SubmitResult(eventData, false);
		}

		protected virtual void SubmitResult(BaseEventData eventData, bool isEnter)
		{
			if (DisplayListView.SelectedIndex == -1)
			{
				return;
			}
			if (InputFieldProxy.IsMultiLineNewline())
			{
				if (!DisplayListView.gameObject.activeInHierarchy)
				{
					return;
				}
				isEnter = false;
			}
			string text = DisplayListView.DataSource[DisplayListView.SelectedIndex];
			if (TargetListView != null)
			{
				TargetListView.Init();
				TargetListView.Set(text, AllowDuplicate);
			}
			string stringValue = GetStringValue(text);
			if (Result == AutocompleteResult.Append)
			{
				int num = ((!DisplayListView.gameObject.activeInHierarchy || eventData == null || isEnter) ? CaretPosition : InputFieldProxy.caretPosition);
				string text2 = InputFieldProxy.text.Substring(0, num);
				int num2 = text2.LastIndexOfAny(DelimiterChars) + 1;
				InputFieldProxy.text = InputFieldProxy.text.Substring(0, num2) + stringValue + InputFieldProxy.text.Substring(num);
				InputFieldProxy.caretPosition = num2 + stringValue.Length;
				if (isEnter)
				{
					FixCaretPosition = num2 + stringValue.Length;
					InputFieldProxy.ActivateInputField();
				}
			}
			else
			{
				InputFieldProxy.text = stringValue;
				InputFieldProxy.caretPosition = stringValue.Length;
				FixCaretPosition = stringValue.Length;
			}
			OnOptionSelected.Invoke(text);
			HideOptions();
		}

		protected virtual void LateUpdate()
		{
			if (FixCaretPosition != -1)
			{
				InputFieldProxy.caretPosition = FixCaretPosition;
				FixCaretPosition = -1;
			}
		}

		protected virtual void OnDestroy()
		{
			if (DisplayListView != null)
			{
				DisplayListView.OnSelect.RemoveListener(ItemSelected);
			}
			if (InputField != null)
			{
				InputFieldProxy.onValueChanged.RemoveListener(ApplyFilter);
				InputFieldListener component = InputFieldProxy.gameObject.GetComponent<InputFieldListener>();
				if (component != null)
				{
					component.OnMoveEvent.RemoveListener(SelectResult);
					component.OnSubmitEvent.RemoveListener(SubmitResult);
					component.onDeselect.RemoveListener(InputDeselected);
				}
			}
		}

		protected virtual void SetStyleInput(Style style)
		{
			if (!(InputField == null))
			{
				style.Autocomplete.InputField.ApplyTo(InputField.textComponent.gameObject, true);
				if (InputField.placeholder != null)
				{
					style.Autocomplete.Placeholder.ApplyTo(InputField.placeholder.gameObject);
				}
			}
		}

		public virtual bool SetStyle(Style style)
		{
			style.Autocomplete.Background.ApplyTo(GetComponent<Image>());
			SetStyleInput(style);
			if (DisplayListView != null)
			{
				DisplayListView.SetStyle(style);
			}
			if (TargetListView != null)
			{
				TargetListView.SetStyle(style);
			}
			return true;
		}
	}
}
