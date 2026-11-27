using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	public abstract class AutocompleteCustom<TValue, TListViewComponent, TListView> : MonoBehaviour, IStylable where TListViewComponent : ListViewItem where TListView : ListViewCustom<TListViewComponent, TValue>
	{
		[Serializable]
		public class SelectEvent : UnityEvent<TValue>
		{
		}

		[SerializeField]
		[FormerlySerializedAs("InputField")]
		protected InputField inputField;

		protected IInputFieldProxy inputFieldProxy;

		[SerializeField]
		public TListView TargetListView;

		[SerializeField]
		public TListView DisplayListView;

		[SerializeField]
		public bool AllowDuplicate;

		[SerializeField]
		public List<TValue> DataSource;

		[SerializeField]
		protected AutocompleteFilter filter = AutocompleteFilter.Contains;

		[SerializeField]
		public bool CaseSensitive;

		[SerializeField]
		public char[] DelimiterChars = new char[2] { ' ', '\n' };

		public Func<string, ObservableList<TValue>> CustomFilter;

		[SerializeField]
		protected AutocompleteInput InputType = AutocompleteInput.AllInput;

		[SerializeField]
		protected AutocompleteResult Result = AutocompleteResult.Replace;

		public UnityEvent OnOptionSelected = new UnityEvent();

		public SelectEvent OnOptionSelectedItem = new SelectEvent();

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

		protected Vector2 DisplayListViewAnchoredPosition;

		protected Transform DisplayListViewParent;

		protected int FixCaretPosition = -1;

		public InputField InputField
		{
			get
			{
				return inputField;
			}
			set
			{
				inputField = value;
				inputFieldProxy = null;
				InitInputField();
			}
		}

		protected virtual IInputFieldProxy InputFieldProxy
		{
			get
			{
				if (inputFieldProxy == null && inputField != null)
				{
					inputFieldProxy = new InputFieldProxy(inputField);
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

		protected string PrevInput
		{
			get
			{
				return PrevQuery;
			}
			set
			{
				PrevQuery = value;
			}
		}

		public abstract bool Startswith(TValue value);

		public abstract bool Contains(TValue value);

		protected abstract string GetStringValue(TValue value);

		protected virtual void Start()
		{
			Init();
		}

		protected virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				InitInputField();
				DisplayListView.gameObject.SetActive(false);
				DisplayListView.MultipleSelect = false;
				DisplayListView.OnSelect.AddListener(ItemSelected);
			}
		}

		protected virtual void InitInputField()
		{
			if (isInited)
			{
				InputFieldProxy.onValueChanged.AddListener(ApplyFilter);
				InputFieldListener orAddComponent = Utilites.GetOrAddComponent<InputFieldListener>(InputFieldProxy.gameObject);
				orAddComponent.OnMoveEvent.AddListener(SelectResult);
				orAddComponent.OnSubmitEvent.AddListener(SubmitResult);
				orAddComponent.onDeselect.AddListener(InputDeselected);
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

		protected virtual ObservableList<TValue> GetResults()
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
				if (DisplayListView.SelectedIndex == 0)
				{
					DisplayListView.SelectedIndex = DisplayListView.DataSource.Count - 1;
				}
				else
				{
					DisplayListView.SelectedIndex--;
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
			TValue val = DisplayListView.DataSource[DisplayListView.SelectedIndex];
			if (TargetListView != null)
			{
				TargetListView.Init();
				TargetListView.Set(val, AllowDuplicate);
			}
			string stringValue = GetStringValue(val);
			if (Result == AutocompleteResult.Append)
			{
				int num = ((!DisplayListView.gameObject.activeInHierarchy || eventData == null || isEnter) ? CaretPosition : InputFieldProxy.caretPosition);
				string text = InputFieldProxy.text.Substring(0, num);
				int num2 = text.LastIndexOfAny(DelimiterChars) + 1;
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
			OnOptionSelected.Invoke();
			OnOptionSelectedItem.Invoke(val);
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
			if (!InputFieldProxy.IsNull())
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
