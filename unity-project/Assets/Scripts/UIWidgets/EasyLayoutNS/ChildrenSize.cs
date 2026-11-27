using System;

namespace EasyLayoutNS
{
	[Flags]
	public enum ChildrenSize
	{
		DoNothing = 0,
		SetPreferred = 1,
		SetMaxFromPreferred = 2,
		FitContainer = SetPreferred | SetMaxFromPreferred,
		ShrinkOnOverflow = 4
	}
}
