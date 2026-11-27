using UnityEngine;

public class EthnicityHandler : MonoBehaviour
{
	public TextAsset Ethnicities;

	private string[] dialogLines;

	public string GetEthnicity()
	{
		if (Ethnicities != null)
		{
			dialogLines = Ethnicities.text.Split('\n');
		}
		return dialogLines[Random.Range(0, dialogLines.Length)];
	}
}
