using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleCombobox : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage SingleInputBackground;

		[SerializeField]
		public StyleImage SingleDefaultItemBackground;

		[SerializeField]
		public StyleText SingleDefaultItemText;

		[SerializeField]
		public StyleImage MultipleInputBackground;

		[SerializeField]
		public StyleImage MultipleDefaultItemBackground;

		[SerializeField]
		public StyleText MultipleDefaultItemText;

		[SerializeField]
		public StyleText Input;

		[SerializeField]
		public StyleText Placeholder;

		[SerializeField]
		[FormerlySerializedAs("Button")]
		public StyleImage ToggleButton;

		[SerializeField]
		public StyleImage RemoveBackground;

		[SerializeField]
		public StyleText RemoveText;
	}
}
