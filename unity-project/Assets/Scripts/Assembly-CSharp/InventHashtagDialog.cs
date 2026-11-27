using UnityEngine;
using UnityEngine.UI;

public class InventHashtagDialog : MonoBehaviour
{
	public string hashtag;

	public InputField hashtagInput;

	public void HashtagChange()
	{
		hashtag = "#";
		hashtag += hashtagInput.text;
	}
}
