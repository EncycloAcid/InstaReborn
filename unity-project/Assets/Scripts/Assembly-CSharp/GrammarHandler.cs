using System.Linq;
using UnityEngine;

public class GrammarHandler : MonoBehaviour
{
	public static GrammarHandler instance;

	private char[] vowels = new char[5] { 'a', 'e', 'i', 'o', 'u' };

	private char[] charsToTrim = new char[2] { ' ', '\t' };

	private void Awake()
	{
		instance = this;
	}

	public string AorAn(string startingWord)
	{
		string empty = string.Empty;
		if (vowels.Contains(startingWord.ToLower()[0]))
		{
			return "an ";
		}
		return "a ";
	}

	public string FirstLetterToUpper(string word)
	{
		if (word == null)
		{
			return null;
		}
		if (word.Length > 1)
		{
			return char.ToUpper(word[0]) + word.Substring(1);
		}
		return word.ToUpper();
	}

	public string RemoveLeadingSpace(string word)
	{
		return word.Trim(charsToTrim);
	}

	public string WasorWere(string word)
	{
		string empty = string.Empty;
		string text = word.Substring(word.Length - 2);
		if (text.Contains("s") && !word.Contains("penis") && !word.Contains("anus") && !word.Contains("wrist"))
		{
			return "were ";
		}
		return "was ";
	}
}
