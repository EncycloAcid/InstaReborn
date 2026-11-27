using UnityEngine;
using UnityEngine.UI;

// M3 navigation-bar active indicator: a pill behind the current tab's icon that springs open
// (expressive width + fade) when its page becomes the visible one.
public class M3NavIndicator : MonoBehaviour
{
	private static readonly string[,] NavToPage =
	{
		{ "Events Button", "Agent / Events Page" },
		{ "Education Button", "Education Page" },
		{ "Job Button", "Work Page" },
		{ "Romance Button", "Family Page" },
		{ "Home Button", "Luxury Page" },
		{ "Personal Button", "Personal Page" },
		{ "Settings Button", "Settings Page" },
	};

	private GameObject[] pages;
	private RectTransform[] pills;
	private Image[] pillImages;
	private M3Spring[] springs;
	private M3Icon[] icons;
	private Color32 pillColor;
	private Color32 iconActive;
	private Color32 iconIdle;

	public void Setup(Transform canvas, M3Palette palette)
	{
		pillColor = palette.SecondaryContainer;
		iconActive = palette.OnSecondaryContainer;
		iconIdle = palette.OnSurfaceVariant;
		int n = NavToPage.GetLength(0);
		icons = new M3Icon[n];
		pages = new GameObject[n];
		pills = new RectTransform[n];
		pillImages = new Image[n];
		springs = new M3Spring[n];
		for (int i = 0; i < n; i++)
		{
			Transform button = transform.Find(NavToPage[i, 0]);
			pages[i] = FindChild(canvas, NavToPage[i, 1]);
			if (button == null)
			{
				continue;
			}
			Image bg = button.GetComponent<Image>();
			if (bg != null)
			{
				bg.color = new Color(1f, 1f, 1f, 0f); // keep it as the tap target, hide the box
			}
			GameObject pill = new GameObject("M3NavIndicator", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			pill.GetComponent<LayoutElement>().ignoreLayout = true;
			RectTransform rt = (RectTransform)pill.transform;
			rt.SetParent(button, false);
			rt.SetAsFirstSibling();
			rt.anchorMin = new Vector2(0.04f, 0.08f);
			rt.anchorMax = new Vector2(0.96f, 0.92f);
			rt.offsetMin = rt.offsetMax = Vector2.zero;
			Image img = pill.GetComponent<Image>();
			img.raycastTarget = false;
			M3Shape.Apply(img, M3Shape.ShapeMode.Pill);
			pills[i] = rt;
			pillImages[i] = img;
			Transform iconT = button.Find("Image");
			string glyph;
			if (iconT != null && M3IconMap.ByNavButton.TryGetValue(NavToPage[i, 0], out glyph))
			{
				icons[i] = M3Icon.Apply(iconT.GetComponent<Image>(), iconIdle, glyph);
			}
			bool active = pages[i] != null && pages[i].activeInHierarchy;
			springs[i] = M3Spring.FastSpatial(active ? 1f : 0f);
			Paint(i);
		}
	}

	private static GameObject FindChild(Transform parent, string name)
	{
		foreach (Transform t in parent)
		{
			if (t.name == name)
			{
				return t.gameObject;
			}
		}
		return null;
	}

	private void Update()
	{
		if (pills == null)
		{
			return;
		}
		float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 20f);
		for (int i = 0; i < pills.Length; i++)
		{
			if (pills[i] == null)
			{
				continue;
			}
			springs[i].Target = pages[i] != null && pages[i].activeInHierarchy ? 1f : 0f;
			if (springs[i].Step(dt) || Mathf.Abs(pills[i].localScale.x - Width(springs[i].Value)) > 0.001f)
			{
				Paint(i);
			}
		}
	}

	private static float Width(float v)
	{
		return Mathf.LerpUnclamped(0.35f, 1f, v);
	}

	private void Paint(int i)
	{
		float v = springs[i].Value;
		pills[i].localScale = new Vector3(Width(v), 1f, 1f);
		Color c = pillColor;
		c.a = Mathf.Clamp01(v);
		pillImages[i].color = c;
		if (icons[i] != null)
		{
			icons[i].SetColor(Color32.Lerp(iconIdle, iconActive, Mathf.Clamp01(v)));
		}
	}
}
