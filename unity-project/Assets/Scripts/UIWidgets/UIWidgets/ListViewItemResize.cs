using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIWidgets
{
	[Serializable]
	public class ListViewItemResize : UnityEvent<int, Vector2>
	{
	}
}
