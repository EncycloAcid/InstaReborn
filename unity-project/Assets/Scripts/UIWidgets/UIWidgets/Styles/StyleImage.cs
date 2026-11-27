using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleImage : IStyleDefaultValues
	{
		[SerializeField]
		public Sprite Sprite;

		[SerializeField]
		public Color Color = Color.white;

		[SerializeField]
		public Image.Type ImageType = Image.Type.Sliced;

		[SerializeField]
		public bool PreserveAspect;

		[SerializeField]
		public bool FillCenter = true;

		[SerializeField]
		public Image.FillMethod FillMethod = Image.FillMethod.Radial360;

		[SerializeField]
		public int FillOrigin;

		[SerializeField]
		[Range(0f, 1f)]
		public float FillAmount;

		[SerializeField]
		public bool FillClockwise = true;

		[SerializeField]
		public Material Material;

		public virtual void ApplyTo(GameObject go)
		{
			if (go != null)
			{
				ApplyTo(go.GetComponent<Image>());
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

		public virtual void ApplyTo(Image component)
		{
			if (!(component == null))
			{
				component.sprite = Sprite;
				component.color = Color;
				component.material = Material;
				component.type = ImageType;
				component.preserveAspect = PreserveAspect;
				component.fillCenter = FillCenter;
				component.fillMethod = FillMethod;
				component.fillOrigin = FillOrigin;
				component.fillAmount = FillAmount;
				component.fillClockwise = FillClockwise;
				component.SetAllDirty();
			}
		}
	}
}
