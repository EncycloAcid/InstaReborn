using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UIWidgets
{
	[AddComponentMenu("UI/UIWidgets/Switch Group")]
	public class SwitchGroup : MonoBehaviour
	{
		[SerializeField]
		public bool AllowSwitchOff;

		[NonSerialized]
		protected HashSet<Switch> Switches = new HashSet<Switch>();

		protected void ValidateSwitchIsInGroup(Switch currentSwitch)
		{
			if (currentSwitch == null || !Switches.Contains(currentSwitch))
			{
				throw new ArgumentException(string.Format("Switch {0} is not part of SwitchGroup {1}", currentSwitch, this));
			}
		}

		public void NotifySwitchOn(Switch currentSwitch)
		{
			ValidateSwitchIsInGroup(currentSwitch);
			foreach (Switch @switch in Switches)
			{
				if (@switch != currentSwitch)
				{
					@switch.IsOn = false;
				}
			}
		}

		public void UnregisterSwitch(Switch currentSwitch)
		{
			Switches.Remove(currentSwitch);
		}

		public void RegisterSwitch(Switch toggle)
		{
			Switches.Add(toggle);
		}

		public bool AnySwitchesOn()
		{
			return Switches.FirstOrDefault((Switch x) => x.IsOn) != null;
		}

		public IEnumerable<Switch> ActiveSwitches()
		{
			return Switches.Where((Switch x) => x.IsOn);
		}

		public void SetAllSwitchesOff()
		{
			bool allowSwitchOff = AllowSwitchOff;
			AllowSwitchOff = true;
			foreach (Switch @switch in Switches)
			{
				@switch.IsOn = false;
			}
			AllowSwitchOff = allowSwitchOff;
		}
	}
}
