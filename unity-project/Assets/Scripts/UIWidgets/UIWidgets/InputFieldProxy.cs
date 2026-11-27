using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIWidgets
{
	public class InputFieldProxy : IInputFieldProxy
	{
		private InputField inputField;

		public string text
		{
			get
			{
				return inputField.text;
			}
			set
			{
				inputField.text = value;
			}
		}

		public UnityEvent<string> onValueChange
		{
			get
			{
				return inputField.onValueChanged;
			}
		}

		public UnityEvent<string> onValueChanged
		{
			get
			{
				return inputField.onValueChanged;
			}
		}

		public UnityEvent<string> onEndEdit
		{
			get
			{
				return inputField.onEndEdit;
			}
		}

		public int caretPosition
		{
			get
			{
				return inputField.caretPosition;
			}
			set
			{
				inputField.caretPosition = value;
			}
		}

		public bool interactable
		{
			get
			{
				return inputField.interactable;
			}
			set
			{
				inputField.interactable = value;
			}
		}

		public GameObject gameObject
		{
			get
			{
				return (!(inputField != null)) ? null : inputField.gameObject;
			}
		}

		public InputFieldProxy(InputField input)
		{
			inputField = input;
		}

		public bool IsNull()
		{
			return inputField == null;
		}

		public bool IsMultiLineNewline()
		{
			return inputField.lineType == InputField.LineType.MultiLineNewline;
		}

		public void ActivateInputField()
		{
			inputField.ActivateInputField();
		}
	}
}
