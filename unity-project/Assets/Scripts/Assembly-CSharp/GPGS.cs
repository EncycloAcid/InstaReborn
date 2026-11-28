using UnityEngine;

// Offline rebuild: Google Play Games sign-in removed (its native library is 32-bit only
// and the old Play Games API is retired). Achievements are stored on the device (LocalAchievements).
public class GPGS : MonoBehaviour
{
	public static GPGS instance;

	public void Awake()
	{
		Object.DontDestroyOnLoad(this);
		if (Object.FindObjectsByType(GetType(), FindObjectsSortMode.None).Length > 1)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void SignInCallback(bool success)
	{
	}
}
