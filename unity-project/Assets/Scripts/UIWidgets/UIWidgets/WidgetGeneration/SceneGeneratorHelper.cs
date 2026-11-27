using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.WidgetGeneration
{
	public class SceneGeneratorHelper : MonoBehaviour
	{
		[SerializeField]
		public GameObject Canvas;

		[SerializeField]
		public Accordion Accordion;

		[SerializeField]
		public RectTransform ListsParent;

		[SerializeField]
		public RectTransform TileViewParent;

		[SerializeField]
		public RectTransform TreeViewParent;

		[SerializeField]
		public GameObject LabelListView;

		[SerializeField]
		public Button ListViewButton;

		[SerializeField]
		public Button TreeViewButton;

		[SerializeField]
		public Button StyleDefaultButton;

		[SerializeField]
		public Button StyleBlueButton;

		[SerializeField]
		public RectTransform TableParent;

		[SerializeField]
		public GameObject LabelTable;

		[SerializeField]
		public RectTransform TreeGraphParent;

		[SerializeField]
		public GameObject LabelTreeGraph;

		[SerializeField]
		public RectTransform AutocompleteParent;

		[SerializeField]
		public GameObject LabelAutocomplete;

		[SerializeField]
		public GameObject LabelCombobox;

		[SerializeField]
		public GameObject LabelComboboxMultiselect;
	}
}
