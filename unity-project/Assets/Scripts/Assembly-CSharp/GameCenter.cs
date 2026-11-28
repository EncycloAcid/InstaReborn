using UnityEngine;

public class GameCenter : MonoBehaviour
{
	public static GameCenter instance;

	public bool connected;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
	}

	private void ProcessAuthentication(bool success)
	{
		if (success)
		{
			connected = true;
		}
		else
		{
			connected = false;
		}
	}

	public void ReportAchievement(string achievementId, double progress)
	{
		LocalAchievements.ReportProgress(achievementId, progress, (bool success) =>
		{
		});
	}
}
