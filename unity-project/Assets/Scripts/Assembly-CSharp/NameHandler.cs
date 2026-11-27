using UnityEngine;

public class NameHandler : MonoBehaviour
{
	public TextAsset MaleNames;

	public TextAsset FemaleNames;

	public TextAsset Surnames;

	private string[] dialogLines;

	public string GetMaleNames()
	{
		if (MaleNames != null)
		{
			dialogLines = MaleNames.text.Split('\n');
		}
		string text = dialogLines[Random.Range(0, dialogLines.Length)];
		return text.Trim();
	}

	public string GetFemaleNames()
	{
		if (FemaleNames != null)
		{
			dialogLines = FemaleNames.text.Split('\n');
		}
		string text = dialogLines[Random.Range(0, dialogLines.Length)];
		return text.Trim();
	}

	public string GetSurnames()
	{
		if (Surnames != null)
		{
			dialogLines = Surnames.text.Split('\n');
		}
		string text = dialogLines[Random.Range(0, dialogLines.Length)];
		return text.Trim();
	}
}
