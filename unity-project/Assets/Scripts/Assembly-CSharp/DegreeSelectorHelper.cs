using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DegreeSelectorHelper : MonoBehaviour
{
	[SerializeField]
	public Dropdown degreeList;

	public int selectedDegree;

	public EducationHandler EH;

	public List<string> randomDegrees;

	public HashSet<string> unique_items;

	private void OnEnable()
	{
		degreeList.options.Clear();
		randomDegrees.Clear();
		for (int i = 0; i < 10; i++)
		{
			int num = Random.Range(0, EH.dialogLines.Length);
			randomDegrees.Add(EH.dialogLines[num]);
		}
		unique_items = new HashSet<string>(randomDegrees);
		foreach (string unique_item in unique_items)
		{
			degreeList.options.Add(new Dropdown.OptionData
			{
				text = unique_item
			});
		}
		degreeList.RefreshShownValue();
	}

	private void Update()
	{
		selectedDegree = degreeList.value;
		if (degreeList.captionText.text != string.Empty)
		{
			GameObject.FindGameObjectWithTag("Player").GetComponent<You>().degree = degreeList.captionText.text;
		}
		else
		{
			GameObject.FindGameObjectWithTag("Player").GetComponent<You>().degree = "Paying Attention 101";
		}
	}

	public bool Validate()
	{
		bool flag = degreeList.captionText.text.Trim().Length > 0;
		if (!flag)
		{
			degreeList.Select();
		}
		return flag;
	}
}
