using UnityEngine;

// Offline rebuild: no ad network connection is made.
public class AdTracker : MonoBehaviour
{
	public static AdTracker instance;

	[Header("Ads")]
	public int adInterval;

	public int currentLivesCounter;

	private void Awake()
	{
		Object.DontDestroyOnLoad(this);
		if (instance == null)
		{
			instance = this;
		}
		else if (instance != this)
		{
			Object.Destroy(base.gameObject);
		}
		adInterval = Random.Range(3, 5);
	}

	public void ResetAdCounter()
	{
		currentLivesCounter = 1;
	}
}
