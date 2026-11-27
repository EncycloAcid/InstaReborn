using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIWidgets
{
	public interface IInputFieldProxy
	{
		string text { get; set; }

		GameObject gameObject { get; }

		[Obsolete("Use onValueChanged()")]
		UnityEvent<string> onValueChange { get; }

		UnityEvent<string> onValueChanged { get; }

		UnityEvent<string> onEndEdit { get; }

		int caretPosition { get; set; }

		bool interactable { get; set; }

		bool IsNull();

		bool IsMultiLineNewline();

		void ActivateInputField();
	}
}
