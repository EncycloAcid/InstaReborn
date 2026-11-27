using System;
using UnityEngine;
using UnityEngine.UI;

public class Changelog : MonoBehaviour
{
	public TextAsset changelog;

	public Text changelogLocation;

	public string[] totalLines;

	private void Awake()
	{
		ReadChangelog();
		changelogLocation.text = changelog.text;
		AutoFitText();
	}

	private void ReadChangelog()
	{
		if (changelog != null)
		{
			totalLines = changelog.text.Split('\n');
		}
		Array.Resize(ref totalLines, totalLines.Length);
	}

	private void AutoFitText()
	{
		int num = changelogLocation.fontSize * totalLines.Length;
		changelogLocation.rectTransform.sizeDelta = new Vector2(0f, num);
		changelogLocation.rectTransform.offsetMax = new Vector2(changelogLocation.rectTransform.offsetMax.x, 0f);
	}
}
