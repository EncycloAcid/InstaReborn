using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Material 3 Expressive spring physics, zero-idle driver, tactile press morph + haptics, and entrance motion.
public struct M3Spring
{
	public float Value, Velocity, Target, Stiffness, Damping;

	public static M3Spring FastSpatial(float v) => new M3Spring { Value = v, Target = v, Stiffness = 800f, Damping = 0.6f };
	public static M3Spring DefaultSpatial(float v) => new M3Spring { Value = v, Target = v, Stiffness = 380f, Damping = 0.8f };
	public static M3Spring FastEffects(float v) => new M3Spring { Value = v, Target = v, Stiffness = 1600f, Damping = 1f };

	public bool Step(float dt)
	{
		float omega = Mathf.Sqrt(Stiffness);
		int steps = Mathf.Max(1, Mathf.CeilToInt(dt / (1f / 240f)));
		float h = dt / steps;
		for (int i = 0; i < steps; i++)
		{
			float a = -Stiffness * (Value - Target) - 2f * Damping * omega * Velocity;
			Velocity += a * h;
			Value += Velocity * h;
		}
		bool rest = Mathf.Abs(Value - Target) < 0.0005f && Mathf.Abs(Velocity) < 0.0005f;
		if (rest)
		{
			Value = Target;
			Velocity = 0f;
		}
		return !rest;
	}
}

public interface IM3Animated
{
	bool Tick(float dt);
}

public class M3MotionDriver : MonoBehaviour
{
	private static M3MotionDriver instance;
	private readonly List<IM3Animated> running = new List<IM3Animated>();
	private readonly List<IM3Animated> pending = new List<IM3Animated>();

	public static void Run(IM3Animated anim)
	{
		if (instance == null)
		{
			GameObject go = new GameObject("M3MotionDriver") { hideFlags = HideFlags.HideInHierarchy };
			instance = go.AddComponent<M3MotionDriver>();
		}
		if (!instance.running.Contains(anim) && !instance.pending.Contains(anim))
		{
			instance.pending.Add(anim);
		}
	}

	public static void HapticTick()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			using (AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (AndroidJavaObject activity = up.GetStatic<AndroidJavaObject>("currentActivity"))
			using (AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow"))
			using (AndroidJavaObject decor = window.Call<AndroidJavaObject>("getDecorView"))
			{
				decor.Call<bool>("performHapticFeedback", 4); // HapticFeedbackConstants.CLOCK_TICK
			}
		}
		catch { }
#endif
	}

	private void Update()
	{
		if (pending.Count > 0)
		{
			running.AddRange(pending);
			pending.Clear();
		}
		float dt = Mathf.Min(Time.unscaledDeltaTime, 1f / 20f);
		for (int i = running.Count - 1; i >= 0; i--)
		{
			IM3Animated a = running[i];
			bool alive = a is Object o ? o != null : a != null;
			if (!alive || !a.Tick(dt))
			{
				running.RemoveAt(i);
			}
		}
	}
}

public class M3PressMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IM3Animated
{
	public float PressedScale = 0.94f;
	public float PressedMorph = 0.55f;

	private M3Spring scale = M3Spring.FastSpatial(1f);
	private M3Spring morph = M3Spring.FastSpatial(1f);
	private M3Shape shape;
	private bool down;
	private Vector3 baseScale = Vector3.one;

	private void Awake() => baseScale = transform.localScale;

	private M3Shape FindShape() => shape != null ? shape : (shape = M3Surface.ShapeOf(gameObject));

	private void OnDisable()
	{
		down = false;
		scale.Value = scale.Target = 1f;
		scale.Velocity = 0f;
		morph.Value = morph.Target = 1f;
		morph.Velocity = 0f;
		transform.localScale = baseScale;
		if (FindShape() != null)
		{
			shape.MorphScale = 1f;
			shape.Refresh();
		}
	}

	public void OnPointerDown(PointerEventData e)
	{
		down = true;
		scale.Target = PressedScale;
		morph.Target = PressedMorph;
		M3MotionDriver.HapticTick();
		M3MotionDriver.Run(this);
	}

	public void OnPointerUp(PointerEventData e) => Release();

	public void OnPointerExit(PointerEventData e)
	{
		if (down) Release();
	}

	private void Release()
	{
		down = false;
		scale.Target = 1f;
		morph.Target = 1f;
		M3MotionDriver.Run(this);
	}

	public bool Tick(float dt)
	{
		if (this == null || !isActiveAndEnabled) return false;
		bool a = scale.Step(dt);
		bool b = morph.Step(dt);
		float s = scale.Value;
		transform.localScale = new Vector3(baseScale.x * s, baseScale.y * s, baseScale.z);
		if (FindShape() != null)
		{
			shape.MorphScale = Mathf.Clamp(morph.Value, 0.05f, 1.15f);
			shape.Refresh();
		}
		return a || b;
	}
}

public class M3EnterMotion : MonoBehaviour, IM3Animated
{
	public float FromScale = 0.96f;
	public bool Bouncy;

	private M3Spring scale;
	private M3Spring alpha;
	[SerializeField] private CanvasGroup group;
	[SerializeField] private bool ownsGroup;
	private Vector3 baseScale = Vector3.one;

	private void Awake()
	{
		baseScale = transform.localScale;
		if (group == null) group = GetComponent<CanvasGroup>();
		if (group == null)
		{
			group = gameObject.AddComponent<CanvasGroup>();
			ownsGroup = true;
		}
	}

	private void OnEnable()
	{
		scale = Bouncy ? M3Spring.FastSpatial(FromScale) : M3Spring.DefaultSpatial(FromScale);
		scale.Target = 1f;
		alpha = M3Spring.FastEffects(0f);
		alpha.Target = 1f;
		Apply();
		M3MotionDriver.Run(this);
	}

	private void OnDisable()
	{
		transform.localScale = baseScale;
		if (ownsGroup && group != null) group.alpha = 1f;
	}

	public bool Tick(float dt)
	{
		if (this == null || !isActiveAndEnabled) return false;
		bool a = scale.Step(dt);
		bool b = alpha.Step(dt);
		Apply();
		return a || b;
	}

	private void Apply()
	{
		float s = scale.Value;
		transform.localScale = new Vector3(baseScale.x * s, baseScale.y * s, baseScale.z);
		if (ownsGroup && group != null) group.alpha = Mathf.Clamp01(alpha.Value);
	}
}
