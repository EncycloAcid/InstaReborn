using UnityEngine.UI;

namespace InstLifeOffline
{
	// Stand-in for Unity Analytics' old DataPrivacyButton (same script GUID as the original),
	// so the scene keeps a real Button here. The colour-scheme code walks every Button and
	// would hit a null without it. This offline build collects no analytics, so it does nothing.
	public class DataPrivacyButton : Button
	{
	}
}
