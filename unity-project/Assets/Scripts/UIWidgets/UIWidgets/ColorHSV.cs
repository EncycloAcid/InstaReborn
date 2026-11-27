using System;
using UnityEngine;

namespace UIWidgets
{
	[Serializable]
	public struct ColorHSV
	{
		[SerializeField]
		public int H;

		[SerializeField]
		public int S;

		[SerializeField]
		public int V;

		[SerializeField]
		public byte A;

		public Color ShaderColor
		{
			get
			{
				return new Color((float)H / 359f, (float)S / 255f, (float)V / 255f, (float)(int)A / 255f);
			}
		}

		public ColorHSV(int h, int s, int v, byte a)
		{
			H = h;
			S = s;
			V = v;
			A = a;
		}

		public ColorHSV(Color color)
		{
			float[] values = new float[3] { color.r, color.g, color.b };
			float num = Mathf.Max(values);
			float num2 = Mathf.Min(values);
			float num3 = num - num2;
			H = 0;
			if (num3 == 0f)
			{
				H = 0;
			}
			else if (num == color.r && color.g >= color.b)
			{
				H = Mathf.RoundToInt(60f * ((color.g - color.b) / num3));
			}
			else if (num == color.r && color.g < color.b)
			{
				H = Mathf.RoundToInt(60f * ((color.g - color.b) / num3)) + 360;
			}
			else if (num == color.g)
			{
				H = Mathf.RoundToInt(60f * ((color.b - color.r) / num3)) + 120;
			}
			else if (num == color.b)
			{
				H = Mathf.RoundToInt(60f * ((color.r - color.g) / num3)) + 240;
			}
			if (H < 0)
			{
				H += 360;
			}
			S = ((num != 0f) ? Mathf.RoundToInt((1f - num2 / num) * 255f) : 0);
			V = Mathf.RoundToInt(num * 255f);
			A = (byte)Mathf.RoundToInt(color.a * 255f);
		}

		public static implicit operator Color32(ColorHSV color)
		{
			return (Color)color;
		}

		public static implicit operator Color(ColorHSV color)
		{
			float value = Mathf.Abs((float)color.H / 360f % 1f);
			float value2 = Mathf.Abs((float)color.S / 256f % 1f);
			float value3 = Mathf.Abs((float)color.V / 256f % 1f);
			value = Mathf.Clamp(value, 0.001f, 0.999f);
			value2 = Mathf.Clamp(value2, 0.001f, 0.999f);
			value3 = Mathf.Clamp(value3, 0.001f, 0.999f);
			float num = value * 6f;
			if (num == 6f)
			{
				num = 0f;
			}
			int num2 = (int)num;
			float num3 = value3 * (1f - value2);
			float num4 = value3 * (1f - value2 * (num - (float)num2));
			float num5 = value3 * (1f - value2 * (1f - (num - (float)num2)));
			switch (num2)
			{
			case 0:
				return new Color(value3, num5, num3, (float)(int)color.A / 255f);
			case 1:
				return new Color(num4, value3, num3, (float)(int)color.A / 255f);
			case 2:
				return new Color(num3, value3, num5, (float)(int)color.A / 255f);
			case 3:
				return new Color(num3, num4, value3, (float)(int)color.A / 255f);
			case 4:
				return new Color(num5, num3, value3, (float)(int)color.A / 255f);
			default:
				return new Color(value3, num3, num4, (float)(int)color.A / 255f);
			}
		}

		public override bool Equals(object obj)
		{
			if (obj is ColorHSV)
			{
				return Equals((ColorHSV)obj);
			}
			return false;
		}

		public bool Equals(ColorHSV other)
		{
			return H == other.H && S == other.S && V == other.V && A == other.A;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public static bool operator ==(ColorHSV color1, ColorHSV color2)
		{
			return object.Equals(color1, color2);
		}

		public static bool operator !=(ColorHSV color1, ColorHSV color2)
		{
			return !object.Equals(color1, color2);
		}

		public override string ToString()
		{
			return string.Format("HSVA({0}, {1}, {2}, {3})", H, S, V, A);
		}

		public string ToString(string format)
		{
			return string.Format("HSVA({0}, {1}, {2}, {3})", H.ToString(format), S.ToString(format), V.ToString(format), A.ToString(format));
		}

		public static ColorHSV Lerp(ColorHSV a, ColorHSV b, float t)
		{
			t = Mathf.Clamp01(t);
			float num = (float)a.H + (float)(b.H - a.H) * t;
			float num2 = (float)a.S + (float)(b.S - a.S) * t;
			float num3 = (float)a.V + (float)(b.V - a.V) * t;
			float num4 = (float)(int)a.A + (float)(b.A - a.A) * t;
			return new ColorHSV((int)num, (int)num2, (int)num3, (byte)num4);
		}

		public void Validate()
		{
			H = Mathf.Clamp(H, 0, 359);
			S = Mathf.Clamp(S, 0, 255);
			V = Mathf.Clamp(V, 0, 255);
			A = (byte)Mathf.Clamp(A, 0, 255);
		}
	}
}
