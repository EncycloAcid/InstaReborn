using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using UIWidgets;
using UnityEngine;

public class VicesHandler : MonoBehaviour
{
	[Serializable]
	public struct Drug
	{
		public string name;

		public int streetPrice;

		public int healthEffect;

		public float fatality;

		public int ageTaken;

		public bool detectable;
	}

	public static VicesHandler instance;

	public You player;

	public Dialog viceDialog;

	public TextAsset drugNames;

	public string[] dialogLines;

	public TextAsset alcoholNames;

	public string[] alcoholText;

	public TextAsset smokingNames;

	public string[] smokingText;

	public TextAsset smokingFlavours;

	public string[] smokingFlavourText;

	[Header("Drugs")]
	public TextAsset drugXML;

	public List<Drug> drugs = new List<Drug>();

	public string[] alcohol;

	public string[] smokes;

	public RomanceHandler romanceH;

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		GenerateDrugs();
	}

	public string GetAlcohol()
	{
		if (alcoholNames != null)
		{
			alcoholText = alcoholNames.text.Split('\n');
		}
		return alcoholText[UnityEngine.Random.Range(0, alcoholText.Length)];
	}

	public string GetSmokes()
	{
		if (smokingNames != null)
		{
			smokingText = smokingNames.text.Split('\n');
		}
		return smokingText[UnityEngine.Random.Range(0, smokingText.Length)];
	}

	public string GetSmokeFlavour()
	{
		if (smokingFlavours != null)
		{
			smokingFlavourText = smokingFlavours.text.Split('\n');
		}
		return smokingFlavourText[UnityEngine.Random.Range(0, smokingFlavourText.Length)];
	}

	public void GenerateDrugs()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(drugXML.text));
		string xpath = "//drugs/drug";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlNode firstChild = item2.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			XmlNode nextSibling2 = nextSibling.NextSibling;
			XmlNode nextSibling3 = nextSibling2.NextSibling;
			XmlNode nextSibling4 = nextSibling3.NextSibling;
			XmlNode nextSibling5 = nextSibling4.NextSibling;
			XmlNode nextSibling6 = nextSibling5.NextSibling;
			Drug item = new Drug
			{
				name = firstChild.InnerText,
				streetPrice = UnityEngine.Random.Range(int.Parse(nextSibling.InnerText), int.Parse(nextSibling2.InnerText)),
				healthEffect = UnityEngine.Random.Range(int.Parse(nextSibling3.InnerText), int.Parse(nextSibling4.InnerText)),
				fatality = (float)double.Parse(nextSibling5.InnerText),
				detectable = Convert.ToBoolean(nextSibling6.InnerText)
			};
			drugs.Add(item);
		}
	}

	public int GetDrugPrice(string drugName)
	{
		int result = 0;
		if (drugName.Contains("cannabis"))
		{
			result = 20;
		}
		else if (drugName.Contains("crack cocaine"))
		{
			result = UnityEngine.Random.Range(10, 25);
		}
		else if (drugName.Contains("cocaine"))
		{
			result = UnityEngine.Random.Range(80, 100);
		}
		else if (drugName.Contains("ecstasy"))
		{
			result = UnityEngine.Random.Range(1, 8);
		}
		else if (drugName.Contains("GHB"))
		{
			result = UnityEngine.Random.Range(5, 20);
		}
		else if (drugName.Contains("heroin"))
		{
			result = UnityEngine.Random.Range(10, 20);
		}
		else if (drugName.Contains("ketamine"))
		{
			result = UnityEngine.Random.Range(15, 40);
		}
		else if (drugName.Contains("laughing gas"))
		{
			result = 60;
		}
		else if (drugName.Contains("LSD"))
		{
			result = UnityEngine.Random.Range(1, 5);
		}
		else if (drugName.Contains("MDMA"))
		{
			result = UnityEngine.Random.Range(10, 15);
		}
		else if (drugName.Contains("meth"))
		{
			result = 15;
		}
		else if (drugName.Contains("salvia"))
		{
			result = 50;
		}
		else if (drugName.Contains("solvents"))
		{
			result = 2;
		}
		else if (drugName.Contains("poppers"))
		{
			result = UnityEngine.Random.Range(2, 6);
		}
		return result;
	}

	public int GetDrugEffect(string drugName)
	{
		int result = 0;
		if (drugName.Contains("cannabis") || drugName.Contains("marijuana") || drugName.Contains("pot") || drugName.Contains("weed"))
		{
			result = UnityEngine.Random.Range(0, 1);
		}
		else if (drugName.Contains("crack cocaine"))
		{
			result = UnityEngine.Random.Range(0, 8);
		}
		else if (drugName.Contains("cocaine"))
		{
			result = UnityEngine.Random.Range(0, 7);
		}
		else if (drugName.Contains("ecstasy"))
		{
			result = UnityEngine.Random.Range(0, 4);
		}
		else if (drugName.Contains("GHB"))
		{
			result = UnityEngine.Random.Range(0, 4);
		}
		else if (drugName.Contains("heroin"))
		{
			result = UnityEngine.Random.Range(0, 7);
		}
		else if (drugName.Contains("ketamine"))
		{
			result = UnityEngine.Random.Range(0, 5);
		}
		else if (drugName.Contains("laughing gas"))
		{
			result = UnityEngine.Random.Range(0, 1);
		}
		else if (drugName.Contains("LSD"))
		{
			result = UnityEngine.Random.Range(0, 2);
		}
		else if (drugName.Contains("MDMA"))
		{
			result = UnityEngine.Random.Range(0, 4);
		}
		else if (drugName.Contains("meth"))
		{
			result = UnityEngine.Random.Range(0, 7);
		}
		else if (drugName.Contains("salvia"))
		{
			result = UnityEngine.Random.Range(0, 1);
		}
		else if (drugName.Contains("solvents"))
		{
			result = UnityEngine.Random.Range(0, 3);
		}
		else if (drugName.Contains("poppers"))
		{
			result = UnityEngine.Random.Range(0, 1);
		}
		return result;
	}

	public float GetDrugFatality(string drugName)
	{
		float result = 0f;
		if (drugName.Contains("cannabis") || drugName.Contains("marijuana") || drugName.Contains("pot") || drugName.Contains("weed"))
		{
			result = 0f;
		}
		else if (drugName.Contains("crack cocaine"))
		{
			result = UnityEngine.Random.Range(5f, 15f);
		}
		else if (drugName.Contains("cocaine"))
		{
			result = UnityEngine.Random.Range(10f, 15f);
		}
		else if (drugName.Contains("ecstasy") || drugName.Contains("MDMA"))
		{
			result = UnityEngine.Random.Range(5f, 15f);
		}
		else if (drugName.Contains("GHB"))
		{
			result = UnityEngine.Random.Range(0f, 5f);
		}
		else if (drugName.Contains("heroin"))
		{
			result = UnityEngine.Random.Range(15f, 25f);
		}
		else if (drugName.Contains("ketamine"))
		{
			result = UnityEngine.Random.Range(0f, 15f);
		}
		else if (drugName.Contains("laughing gas"))
		{
			result = 0f;
		}
		else if (drugName.Contains("LSD"))
		{
			result = UnityEngine.Random.Range(0f, 5f);
		}
		else if (drugName.Contains("meth"))
		{
			result = UnityEngine.Random.Range(0f, 20f);
		}
		else if (drugName.Contains("salvia"))
		{
			result = 0f;
		}
		else if (drugName.Contains("solvents"))
		{
			result = UnityEngine.Random.Range(0f, 5f);
		}
		else if (drugName.Contains("poppers"))
		{
			result = 0f;
		}
		return result;
	}

	public void ViceChance()
	{
		int num = UnityEngine.Random.Range(0, 30);
		if ((num == 5) & (player.age >= 14))
		{
			SmokeOp();
		}
		else if ((num == 10) & (player.age >= 14))
		{
			DrugOp();
		}
		else if ((num == 15) & (player.age >= 14))
		{
			DrinkOp();
		}
	}

	public void AlwaysVice()
	{
		int num = UnityEngine.Random.Range(0, 3);
		if ((num == 0) & (player.age >= 14))
		{
			SmokeOp();
		}
		else if ((num == 1) & (player.age >= 14))
		{
			DrugOp();
		}
		else if ((num == 2) & (player.age >= 14))
		{
			DrinkOp();
		}
	}

	public void DrugOp()
	{
		Drug tempDrug = default(Drug);
		tempDrug = drugs[UnityEngine.Random.Range(0, drugs.Count)];
		tempDrug.streetPrice = Economy.Price(tempDrug.streetPrice); // struct copy: the base price list is untouched
		Dialog dialog = viceDialog.Clone();
		string title = "Drugs";
		string message = "You have been offered " + tempDrug.name + ", will you take it?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => takeDrugs(tempDrug)
			},
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool takeDrugs(Drug drug)
	{
		EventHandler.instance.GenericEvent("\nI took " + drug.name + ".", false);
		if (!CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQEg", 100.0, (bool success) =>
			{
			});
		}
		player.health -= drug.healthEffect;
		if (!player.prisoner)
		{
			player.bankBalance -= drug.streetPrice;
		}
		int num = player.drugsTaken.Length;
		Array.Resize(ref player.drugsTaken, num + 1);
		player.drugsTaken[num] = drug;
		player.drugsTaken[num].ageTaken = player.age;
		player.timesDrugged++;
		if (player.famous && !player.prisoner)
		{
			int num2 = UnityEngine.Random.Range(0, 100);
			if (num2 >= 75)
			{
				EventHandler.instance.GenericEvent("\nI was caught by the Paparazzi taking " + drug.name + ".\nA lot of people were disappointed.", false);
				player.happiness -= 15;
				if (player.bands.Count == 1)
				{
					player.bands[0].amountOfFans = player.bands[0].amountOfFans - UnityEngine.Random.Range(0, player.bands[0].amountOfFans / 5);
					player.bands[0].lostFansDueToBehaviour += UnityEngine.Random.Range(0, player.bands[0].amountOfFans / 5);
				}
				else if (player.bands.Count > 1)
				{
					int index = UnityEngine.Random.Range(0, player.bands.Count);
					player.bands[index].amountOfFans = player.bands[index].amountOfFans - UnityEngine.Random.Range(0, player.bands[index].amountOfFans / 5);
					player.socialMediaFollowers -= (long)UnityEngine.Random.Range(0f, player.socialMediaFollowers / 5);
					player.bands[index].lostFansDueToBehaviour += UnityEngine.Random.Range(0, player.bands[index].amountOfFans / 5);
				}
			}
			else if (num2 > 75)
			{
				EventHandler.instance.GenericEvent("\nI was caught by the Paparazzi taking " + drug.name + ", the photos were not published.", false);
				player.happiness -= 5;
			}
		}
		if (You.instance.paintings.Count > 0 && !You.instance.paintings.Last().finished)
		{
			You.instance.paintings.Last().drugInfluenced = true;
			You.instance.paintings.Last().drugName = drug.name;
		}
		if (player.partner != null && player.drugsTaken.Length >= 5 && UnityEngine.Random.Range(0, 100) <= 75)
		{
			romanceH.argument("I keep taking drugs");
		}
		return true;
	}

	public void DrinkOp()
	{
		string drink = GetAlcohol();
		Dialog dialog = viceDialog.Clone();
		string title = "Drink Up";
		string message = "You have been offered some " + drink + ", will you drink it?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => takeDrink(drink)
			},
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public bool takeDrink(string drink)
	{
		EventHandler.instance.GenericEvent("\nI started drinking " + drink + ".", false);
		int num = UnityEngine.Random.Range(0, 3);
		player.health -= num;
		player.happiness += 2;
		player.timesDrunk++;
		if (!player.prisoner)
		{
			player.bankBalance -= Economy.Price(3L);
		}
		if (player.partner != null && player.timesDrunk >= 5 && UnityEngine.Random.Range(0, 100) <= 50)
		{
			romanceH.argument("I keep drinking alcohol");
		}
		if (player.timesDrunk >= 5 && You.instance.illnesses.Where((IllnessHandler.Illness x) => x.name.Contains("Cirrhosis")).FirstOrDefault().name == null)
		{
			int num2 = UnityEngine.Random.Range(0, 100);
			if (num2 <= 25)
			{
				EventHandler.instance.GenericEvent("\nI've been diagnosed with Cirrhosis.", false);
				IllnessHandler.Illness item = new IllnessHandler.Illness
				{
					ageContracted = You.instance.age,
					illnessType = IllnessHandler.Illness.IllnessType.Disease,
					name = "Cirrhosis",
					fatal = true,
					curable = true,
					minDuration = 0,
					maxDuration = 0,
					minHealthRisk = 3,
					maxHealthRisk = 5
				};
				You.instance.illnesses.Add(item);
				You.instance.happiness -= 25;
			}
		}
		return true;
	}

	public void SmokeOp()
	{
		string smoke = GetSmokes();
		if (smoke.Equals("cigar") || smoke == "vape")
		{
			smoke = GetSmokeFlavour().ToLower() + " " + smoke;
		}
		Dialog dialog = viceDialog.Clone();
		string title = "Smoke Up";
		string message = "You have been offered to smoke " + GrammarHandler.instance.AorAn(smoke) + smoke + ".";
		DialogActions buttons = new DialogActions
		{
			{
				"Smoke",
				() => takeSmoke(smoke)
			},
			{
				"Leave",
				Dialog.Close
			}
		};
		string focusButton = "Smoke";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public bool takeSmoke(string smoke)
	{
		EventHandler.instance.GenericEvent("\nI started smoking " + smoke + "s.", false);
		int num = UnityEngine.Random.Range(0, 5);
		player.health -= num;
		player.happiness += 2;
		player.timesSmoked++;
		if (!player.prisoner)
		{
			player.bankBalance -= Economy.Price(10L);
		}
		if (player.partner != null && player.timesSmoked >= 5 && UnityEngine.Random.Range(0, 100) <= 50)
		{
			romanceH.argument("I keep smoking");
		}
		return true;
	}

	public void LookForDrugs()
	{
		Drug tempDrug = default(Drug);
		tempDrug = drugs[UnityEngine.Random.Range(0, drugs.Count)];
		tempDrug.streetPrice = Economy.Price(tempDrug.streetPrice); // struct copy: the base price list is untouched
		Dialog dialog = viceDialog.Clone();
		string title = "Drugs";
		string message = "You have been offered " + tempDrug.name + ", it will cost " + tempDrug.streetPrice.ToString("N0") + ".\n\nWill you take it?";
		DialogActions buttons = new DialogActions
		{
			{
				"Yes",
				() => takeDrugs(tempDrug)
			},
			{
				"No",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}
}
