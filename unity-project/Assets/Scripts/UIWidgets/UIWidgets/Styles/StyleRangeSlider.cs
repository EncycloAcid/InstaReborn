using System;
using UnityEngine;
using UnityEngine.UI;

namespace UIWidgets.Styles
{
	[Serializable]
	public class StyleRangeSlider : IStyleDefaultValues
	{
		[SerializeField]
		public StyleImage Background;

		[SerializeField]
		public StyleImage UsableRange;

		[SerializeField]
		public StyleImage Fill;

		[SerializeField]
		public StyleImage HandleMin;

		[SerializeField]
		public Selectable.Transition HandleMinTransition = Selectable.Transition.SpriteSwap;

		[SerializeField]
		public ColorBlock HandleMinColors = new ColorBlock
		{
			normalColor = Color.white,
			highlightedColor = new Color32(245, 245, 245, byte.MaxValue),
			pressedColor = new Color32(200, 200, 200, byte.MaxValue),
			disabledColor = new Color32(200, 200, 200, 128),
			colorMultiplier = 1f,
			fadeDuration = 0.1f
		};

		[SerializeField]
		public SpriteState HandleMinSprites;

		[SerializeField]
		public AnimationTriggers HandleMinAnimation;

		[SerializeField]
		public StyleImage HandleMax;

		[SerializeField]
		public Selectable.Transition HandleMaxTransition = Selectable.Transition.SpriteSwap;

		[SerializeField]
		public ColorBlock HandleMaxColors;

		[SerializeField]
		public SpriteState HandleMaxSprites;

		[SerializeField]
		public AnimationTriggers HandleMaxAnimation;
	}
}
