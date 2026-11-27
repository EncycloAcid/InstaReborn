using System;
using UnityEngine;

namespace EasyLayoutNS
{
	[Serializable]
	public struct Padding
	{
		[SerializeField]
		public float Left;

		[SerializeField]
		public float Right;

		[SerializeField]
		public float Top;

		[SerializeField]
		public float Bottom;

		public Padding(float left, float right, float top, float bottom)
		{
			Left = left;
			Right = right;
			Top = top;
			Bottom = bottom;
		}

		public override string ToString()
		{
			return string.Format("Padding(left: {0}, right: {1}, top: {2}, bottom: {3})", Left, Right, Top, Bottom);
		}

		public override bool Equals(object obj)
		{
			if (obj is Padding)
			{
				return Equals((Padding)obj);
			}
			return false;
		}

		public bool Equals(Padding other)
		{
			return Left == other.Left && Right == other.Right && Top == other.Top && Bottom == other.Bottom;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public static bool operator ==(Padding padding1, Padding padding2)
		{
			return object.Equals(padding1, padding2);
		}

		public static bool operator !=(Padding padding1, Padding padding2)
		{
			return !object.Equals(padding1, padding2);
		}
	}
}
