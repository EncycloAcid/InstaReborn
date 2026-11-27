using UnityEngine;
using UnityEngine.UI;

public class AppVersion : MonoBehaviour
{
	public Text appVersionText;

	public string fileVersionURL;

	public string newVersion;

	private void OnEnable()
	{
		LatestVersion();
	}

	private void LatestVersion()
	{
		string version = Application.version;
		appVersionText.text = "Version " + version.ToString();
	}

}
