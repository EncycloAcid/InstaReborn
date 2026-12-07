using UnityEngine;
using UnityEngine.UI;

// Layout-safe M3 surface layer: puts rounded geometry on a layout-ignored child when the host is
// managed by a LayoutGroup or ContentSizeFitter so layout never loops. Idempotent on live re-theming.
public class M3Surface : MonoBehaviour
{
	public Image Host;
	public Image Surface;
	public M3Shape Shape;
	public float InsetRef;
	public bool TintedBySelectable;

	[System.NonSerialized]
	private bool registered;

	public static M3Shape Apply(Image host, M3Shape.ShapeMode mode, float radiusRef = 64f, float insetRef = 0f)
	{
		if (host == null) return null;
		if (host.name == "M3Surface" && host.transform.parent != null)
		{
			M3Surface parentSurface = host.transform.parent.GetComponent<M3Surface>();
			if (parentSurface != null && parentSurface.Host != null) host = parentSurface.Host;
		}
		if (!NeedsOverlay(host))
		{
			return M3Shape.Apply(host, mode, radiusRef);
		}
		M3Surface s = host.GetComponent<M3Surface>() ?? host.gameObject.AddComponent<M3Surface>();
		s.InsetRef = insetRef;
		s.Build(host, mode, radiusRef);
		return s.Shape;
	}

	public static M3Shape ShapeOf(GameObject go)
	{
		M3Surface s = go.GetComponent<M3Surface>();
		return (s != null && s.Shape != null) ? s.Shape : go.GetComponent<M3Shape>();
	}

	private static bool NeedsOverlay(Image host)
	{
		Transform parent = host.transform.parent;
		return (parent != null && parent.GetComponent<LayoutGroup>() != null) || host.GetComponent<ContentSizeFitter>() != null;
	}

	private void Build(Image host, M3Shape.ShapeMode mode, float radiusRef)
	{
		Host = host;
		if (Surface == null)
		{
			Transform existing = host.transform.Find("M3Surface");
			GameObject go = existing != null
				? existing.gameObject
				: new GameObject("M3Surface", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
			go.layer = host.gameObject.layer;
			RectTransform rt = (RectTransform)go.transform;
			rt.SetParent(host.transform, false);
			rt.SetAsFirstSibling();
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.offsetMin = rt.offsetMax = Vector2.zero;
			go.GetComponent<LayoutElement>().ignoreLayout = true;
			Surface = go.GetComponent<Image>();
			Surface.raycastTarget = false;
			Register();

			Selectable sel = host.GetComponent<Selectable>();
			if ((sel == null || sel.targetGraphic != host) && host.transform.parent != null)
			{
				sel = host.transform.parent.GetComponent<Selectable>();
			}
			if (sel != null && sel.targetGraphic == host)
			{
				sel.targetGraphic = Surface;
				TintedBySelectable = true;
				ColorBlock cb = sel.colors;
				Color tint = (sel.interactable ? cb.normalColor : cb.disabledColor) * cb.colorMultiplier;
				Surface.CrossFadeColor(tint, 0f, true, true);
			}
		}
		Shape = M3Shape.Apply(Surface, mode, radiusRef);
		ApplyInset();
		Sync();
	}

	private void Awake() => Register();

	private void OnEnable()
	{
		Register();
		ApplyInset();
		Sync();
	}

	private void OnRectTransformDimensionsChange()
	{
		if (isActiveAndEnabled) ApplyInset();
	}

	private void Register()
	{
		if (!registered && Host != null && Surface != null)
		{
			Host.RegisterDirtyVerticesCallback(Sync);
			registered = true;
		}
	}

	private void ApplyInset()
	{
		if (Surface == null || InsetRef <= 0f) return;
		RectTransform rt = (RectTransform)Surface.transform;
		float h = ((RectTransform)transform).rect.height;
		float inset = Mathf.Min(InsetRef * M3Shape.RefToLocal(Surface), h * 0.14f);
		rt.offsetMin = new Vector2(0f, inset);
		rt.offsetMax = new Vector2(0f, -inset);
	}

	private void Sync()
	{
		if (Host == null || Surface == null) return;
		Color c = Host.color;
		if (c.a > 0.0001f)
		{
			Surface.color = c;
			c.a = 0f;
			Host.color = c;
		}
	}

	// List rows (UIWidgets) tint their background with CrossFadeColor on the host's CanvasRenderer;
	// the host is invisible, so pass that tint on (otherwise rows showed as plain white pills).
	private void LateUpdate()
	{
		if (Host == null || Surface == null || TintedBySelectable) return;
		Color tint = Host.canvasRenderer.GetColor();
		if (Surface.canvasRenderer.GetColor() != tint) Surface.canvasRenderer.SetColor(tint);
	}

	private void OnDestroy()
	{
		if (Host != null) Host.UnregisterDirtyVerticesCallback(Sync);
	}
}
