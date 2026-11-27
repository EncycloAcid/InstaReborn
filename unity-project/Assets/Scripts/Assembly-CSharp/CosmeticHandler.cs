using UnityEngine;

public class CosmeticHandler : MonoBehaviour
{
	public GameObject CosmeticDashboard;

	public void OpenCosmeticDashboard()
	{
		CosmeticDashboard.SetActive(true);
	}

	public void CloseCosmeticDashboard()
	{
		CosmeticDashboard.SetActive(false);
	}
}
