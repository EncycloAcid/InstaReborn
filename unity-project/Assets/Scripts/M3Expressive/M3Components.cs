using System;
using System.Collections.Generic;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

// Applies M3 Expressive button hierarchy to UIWidgets Dialogs once CreateButtons() populates them:
// - Primary / confirm / single-action buttons -> Filled Primary pill
// - Destructive actions -> ErrorContainer pill
// - Secondary / cancel actions -> SecondaryContainer tonal pill
public class M3DialogStyler : MonoBehaviour
{
	private static readonly string[] DestructiveLabels =
	{
		"delete", "kill", "murder", "divorce", "drop out", "fire", "surrender",
		"quit", "reset", "abort", "break up", "euthanize", "put down", "abandon"
	};

	private static readonly string[] SecondaryLabels =
	{
		"no", "cancel", "close", "nevermind", "back", "ignore", "decline", "refuse", "later", "skip"
	};

	private static readonly string[] PrimaryLabels =
	{
		"okay", "ok", "yes", "confirm", "apply", "buy", "continue", "accept",
		"random", "start", "agree", "save", "hire", "marry", "enroll", "proceed"
	};

	private bool dirty;

	private void OnEnable()
	{
		dirty = true;
	}

	private void LateUpdate()
	{
		if (!dirty)
		{
			return;
		}
		dirty = false;
		if (!M3Skin.Active || M3Skin.CurrentPalette == null)
		{
			return;
		}
		StyleButtons(M3Skin.CurrentPalette, M3Skin.EmphasisFont);
	}

	public void RefreshNow()
	{
		if (M3Skin.Active && M3Skin.CurrentPalette != null)
		{
			StyleButtons(M3Skin.CurrentPalette, M3Skin.EmphasisFont);
		}
	}

	private void StyleButtons(M3Palette p, Font emphasis)
	{
		List<Button> activeButtons = new List<Button>();
		foreach (Button b in GetComponentsInChildren<Button>(false))
		{
			if (b != null && b.gameObject.activeInHierarchy)
			{
				activeButtons.Add(b);
			}
		}
		if (activeButtons.Count == 0)
		{
			return;
		}

		bool hasExplicitPrimary = false;
		if (activeButtons.Count > 1)
		{
			for (int i = 0; i < activeButtons.Count; i++)
			{
				string lbl = GetLabel(activeButtons[i]);
				if (MatchesAny(lbl, PrimaryLabels))
				{
					hasExplicitPrimary = true;
					break;
				}
			}
		}

		for (int i = 0; i < activeButtons.Count; i++)
		{
			Button b = activeButtons[i];
			string lbl = GetLabel(b);
			Color32 fill;
			Color32 onFill;

			if (MatchesAny(lbl, DestructiveLabels))
			{
				fill = p.ErrorContainer;
				onFill = p.OnErrorContainer;
			}
			else if (activeButtons.Count == 1 || MatchesAny(lbl, PrimaryLabels) || (!hasExplicitPrimary && i == 0 && !MatchesAny(lbl, SecondaryLabels)))
			{
				fill = p.Primary;
				onFill = p.OnPrimary;
			}
			else
			{
				fill = p.SecondaryContainer;
				onFill = p.OnSecondaryContainer;
			}

			Image img = FindButtonImage(b);
			if (img != null)
			{
				M3Surface.Apply(img, M3Shape.ShapeMode.Pill);
				img.color = fill;
			}

			ColorBlock cb = b.colors;
			cb.normalColor = Color.white;
			cb.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
			cb.selectedColor = Color.white;
			cb.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
			cb.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
			b.colors = cb;

			foreach (Text t in b.GetComponentsInChildren<Text>(true))
			{
				if (t.font == M3Icon.IconFont) continue;
				t.color = onFill;
				if (emphasis != null) t.font = emphasis;
			}

			if (b.GetComponent<M3PressMotion>() == null)
			{
				b.gameObject.AddComponent<M3PressMotion>();
			}
		}
	}

	private static Image FindButtonImage(Button b)
	{
		M3Surface surf = b.GetComponent<M3Surface>();
		if (surf != null && surf.Host != null)
		{
			return surf.Host;
		}
		Image img = b.targetGraphic as Image;
		if (img != null && img.name != "M3Surface")
		{
			return img;
		}
		return b.GetComponent<Image>();
	}

	private static string GetLabel(Button b)
	{
		Text t = b.GetComponentInChildren<Text>(true);
		return t != null && t.text != null ? t.text.Trim().ToLowerInvariant() : string.Empty;
	}

	private static bool MatchesAny(string label, string[] candidates)
	{
		if (string.IsNullOrEmpty(label))
		{
			return false;
		}
		for (int i = 0; i < candidates.Length; i++)
		{
			if (label == candidates[i] || label.StartsWith(candidates[i] + " "))
			{
				return true;
			}
		}
		return false;
	}
}

// Gives UIWidgets Progressbars semantic M3 colour roles (low = Error, mid = Warning, healthy = Primary)
// and guarantees high-contrast text on both the filled and unfilled sides of the bar.
[RequireComponent(typeof(Progressbar))]
public class M3ProgressBarTint : MonoBehaviour
{
	private Progressbar bar;
	private int lastValue = int.MinValue;
	private int lastMax = int.MinValue;
	private M3Palette lastPalette;

	private void Awake()
	{
		bar = GetComponent<Progressbar>();
	}

	private void OnEnable()
	{
		lastValue = int.MinValue;
		Refresh();
	}

	private void LateUpdate()
	{
		if (bar == null || !M3Skin.Active)
		{
			return;
		}
		if (bar.Value != lastValue || bar.Max != lastMax || lastPalette != M3Skin.CurrentPalette)
		{
			Refresh();
		}
	}

	public void Refresh()
	{
		if (bar == null)
		{
			bar = GetComponent<Progressbar>();
		}
		if (bar == null || !M3Skin.Active || M3Skin.CurrentPalette == null)
		{
			return;
		}
		M3Palette p = M3Skin.CurrentPalette;
		lastValue = bar.Value;
		lastMax = bar.Max;
		lastPalette = p;

		float ratio = bar.Max > 0 ? Mathf.Clamp01((float)bar.Value / bar.Max) : 1f;
		Color32 fill;
		Color32 onFill;
		if (ratio < 0.25f)
		{
			fill = p.Error;
			onFill = p.OnError;
		}
		else if (ratio < 0.45f)
		{
			fill = p.Warning;
			onFill = p.OnWarning;
		}
		else
		{
			fill = p.Primary;
			onFill = p.OnPrimary;
		}

		if (bar.FullBar != null)
		{
			bar.FullBar.color = fill;
		}
		if (bar.EmptyBar != null)
		{
			bar.EmptyBar.color = p.SurfaceContainerHighest;
		}
		if (bar.FullBarText != null)
		{
			bar.FullBarText.color = onFill;
			if (M3Skin.EmphasisFont != null) bar.FullBarText.font = M3Skin.EmphasisFont;
		}
		if (bar.EmptyBarText != null)
		{
			bar.EmptyBarText.color = p.OnSurfaceVariant;
			if (M3Skin.EmphasisFont != null) bar.EmptyBarText.font = M3Skin.EmphasisFont;
		}
	}
}
