using System;

namespace EasyLayoutNS
{
	[Flags]
	public enum Anchors
	{
		UpperLeft = 0,
		UpperCenter = 1,
		UpperRight = 2,
		MiddleLeft = UpperCenter | UpperRight,
		MiddleCenter = 4,
		MiddleRight = UpperCenter | MiddleCenter,
		LowerLeft = UpperRight | MiddleCenter,
		LowerCenter = MiddleLeft | MiddleCenter,
		LowerRight = 8
	}
}
