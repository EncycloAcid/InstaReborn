using System.Collections.Generic;
using System.Linq;
using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets.WidgetGeneration
{
	public abstract class TestBase<T> : MonoBehaviour
	{
		[SerializeField]
		public List<Sprite> Sprites;

		[SerializeField]
		public List<Texture2D> Textures;

		[SerializeField]
		public GameObject RootCanvas;

		[SerializeField]
		public Style StyleDefault;

		[SerializeField]
		public Style StyleBlue;

		protected abstract T GenerateItem(int index);

		protected abstract T GenerateItem(string name, int index);

		public void SetDefaultStyle()
		{
			StyleDefault.ApplyTo(RootCanvas);
		}

		public void SetBlueStyle()
		{
			StyleBlue.ApplyTo(RootCanvas);
		}

		protected Sprite GetSprite()
		{
			if (Sprites.Count == 0)
			{
				return null;
			}
			return Sprites[Random.Range(0, Sprites.Count - 1)];
		}

		protected Texture2D GetTexture()
		{
			if (Textures.Count == 0)
			{
				return null;
			}
			return Textures[Random.Range(0, Textures.Count - 1)];
		}

		protected ObservableList<T> GenerateList(int count)
		{
			return Enumerable.Range(1, count).Select(GenerateItem).ToObservableList();
		}

		protected ObservableList<TreeNode<T>> GenerateNodes(List<int> config, string namePrefix = "Node ")
		{
			return Enumerable.Range(1, config[0]).Select((int x) =>
			{
				string text = namePrefix + x;
				T nodeItem = GenerateItem(text, x);
				ObservableList<TreeNode<T>> nodeNodes = ((config.Count <= 1) ? null : GenerateNodes(config.GetRange(1, config.Count - 1), text + " - "));
				return new TreeNode<T>(nodeItem, nodeNodes, true);
			}).ToObservableList();
		}

		protected static Color RandomColor()
		{
			return new Color(Random.value, Random.value, Random.value, Random.value);
		}
	}
}
