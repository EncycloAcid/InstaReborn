using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleRawImage : IStyleDefaultValues
	{
		[SerializeField]
		public Texture2D Texture;

		[SerializeField]
		public Color Color = Color.white;

		[SerializeField]
		public Material Material;

		[SerializeField]
		public Rect UVRect = new Rect(1f, 0f, 4f, 1f);

		public virtual void ApplyTo(GameObject go)
		{
			if (go != null)
			{
				ApplyTo(go.GetComponent<RawImage>());
			}
		}

		public virtual void ApplyTo(Transform transform)
		{
			if (transform != null)
			{
				ApplyTo(transform.gameObject);
			}
		}

		public virtual void ApplyTo(Component component)
		{
			if (component != null)
			{
				ApplyTo(component.gameObject);
			}
		}

		public virtual void ApplyTo(RawImage component)
		{
			if (!(component == null))
			{
				component.texture = Texture;
				component.color = Color;
				component.material = Material;
				component.uvRect = UVRect;
				component.SetAllDirty();
			}
		}
	}
}
