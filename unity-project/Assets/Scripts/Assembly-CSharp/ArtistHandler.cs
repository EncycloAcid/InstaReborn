using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class ArtistHandler : MonoBehaviour
{
	[Serializable]
	public class Painting
	{
		public enum paintingQuality
		{
			Low = 0,
			Medium = 1,
			High = 2,
			Perfect = 3
		}

		public string paintingName;

		public string subject;

		public string artStyle;

		public int yearsToSpendPainting;

		public int paintingFinishDate;

		public string description;

		public paintingQuality quality;

		public int value;

		public bool finished;

		public bool drugInfluenced;

		public string drugName;
	}

	[Serializable]
	public class fruit
	{
		public string fruitName;

		public string fruitNamePlural;
	}

	public static ArtistHandler instance;

	private char[] vowels = new char[5] { 'a', 'e', 'i', 'o', 'u' };

	private string grammarAorAnSubject = string.Empty;

	private string grammarIsOrAre = string.Empty;

	private string grammarAorAnArtStyle = string.Empty;

	[Header("Data")]
	public TextAsset coloursUsedDescriptorData;

	public TextAsset coloursUsedShadeData;

	public TextAsset coloursUsedData;

	public TextAsset frameTypeData;

	public TextAsset canvasDamageTypeData;

	public TextAsset fruitEatenTypeData;

	public TextAsset familyCommTypeData;

	public TextAsset familyEmotionData;

	public TextAsset drugContainerData;

	public TextAsset partyVibeData;

	public TextAsset objectsInSpaceData;

	private string[] coloursUsedDescriptor;

	private string[] coloursUsedShade;

	private string[] coloursUsed;

	private string[] frameType;

	private string[] canvasDamageType;

	private string[] fruitEatenType;

	private string[] familyCommType;

	private string[] familyEmotion;

	private string[] drugContainer;

	private string[] partyVibe;

	private string[] objectsInSpace;

	public TextAsset artStyleText;

	public string[] artStyles;

	public TextAsset quantifiersText;

	public string[] quantifiers;

	[Header("Fruits")]
	public TextAsset fruitXML;

	public List<fruit> fruits = new List<fruit>();

	public Dialog PaintingCreator_;

	public Dialog dialogTemplate;

	public bool stillPainting;

	public ListView paintingsList;

	public string selectedPaintingName;

	public Button CreatePaintingButton;

	private int monthsInGallery;

	private void Awake()
	{
		instance = this;
		paintingsList.Start();
	}

	private void Start()
	{
		LoadArtStyles();
		LoadQuantifiers();
		LoadFruits();
		LoadArtData();
	}

	private void LoadArtStyles()
	{
		if (artStyleText != null)
		{
			artStyles = artStyleText.text.Split('\n');
		}
		Array.Resize(ref artStyles, artStyles.Length);
	}

	private void LoadQuantifiers()
	{
		if (quantifiersText != null)
		{
			quantifiers = quantifiersText.text.Split('\n');
		}
		Array.Resize(ref quantifiers, quantifiers.Length);
	}

	private void LoadFruits()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(fruitXML.text));
		string xpath = "//fruits/fruit";
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode firstChild = item.FirstChild;
			XmlNode nextSibling = firstChild.NextSibling;
			fruit fruit2 = new fruit();
			fruit2.fruitName = firstChild.InnerText;
			fruit2.fruitNamePlural = nextSibling.InnerText;
			fruits.Add(fruit2);
		}
	}

	private void LoadArtData()
	{
		if (coloursUsedDescriptorData != null)
		{
			coloursUsedDescriptor = coloursUsedDescriptorData.text.Split('\n');
		}
		if (coloursUsedShadeData != null)
		{
			coloursUsedShade = coloursUsedShadeData.text.Split('\n');
		}
		if (coloursUsedData != null)
		{
			coloursUsed = coloursUsedData.text.Split('\n');
		}
		if (frameTypeData != null)
		{
			frameType = frameTypeData.text.Split('\n');
		}
		if (canvasDamageTypeData != null)
		{
			canvasDamageType = canvasDamageTypeData.text.Split('\n');
		}
		if (fruitEatenTypeData != null)
		{
			fruitEatenType = fruitEatenTypeData.text.Split('\n');
		}
		if (familyCommTypeData != null)
		{
			familyCommType = familyCommTypeData.text.Split('\n');
		}
		if (familyEmotionData != null)
		{
			familyEmotion = familyEmotionData.text.Split('\n');
		}
		if (drugContainerData != null)
		{
			drugContainer = drugContainerData.text.Split('\n');
		}
		if (partyVibeData != null)
		{
			partyVibe = partyVibeData.text.Split('\n');
		}
		if (objectsInSpaceData != null)
		{
			objectsInSpace = objectsInSpaceData.text.Split('\n');
		}
	}

	public void ArtistCareerLoopThrough()
	{
		if (You.instance.alive)
		{
			for (int i = 0; i < You.instance.paintings.Count; i++)
			{
				if (You.instance.paintings[i].paintingFinishDate == You.instance.age && !You.instance.paintings[i].finished)
				{
					FinishPainting(You.instance.paintings[i]);
				}
			}
		}
		if (UnityEngine.Random.Range(0, 15) == 0 && You.instance.artistReputation >= 25000 && You.instance.paintings.Count > 0)
		{
			CompanyArtForOffice();
		}
	}

	public void CreateAPaintingButton()
	{
		createAPainting();
	}

	private bool createAPainting()
	{
		Dialog createPaintingD = PaintingCreator_.Clone();
		Dialog dialog = createPaintingD;
		DialogActions buttons = new DialogActions
		{
			{
				"Create Painting",
				() => ValidatePainting(createPaintingD.GetComponent<PaintingCreator>(), createPaintingD.GetComponent<PaintingCreator>().paintingName, createPaintingD.GetComponent<PaintingCreator>().artStyle, createPaintingD.GetComponent<PaintingCreator>().subject, createPaintingD.GetComponent<PaintingCreator>().yearsToSpendPainting)
			},
			{
				"Back Out",
				Dialog.Close
			}
		};
		dialog.Show(null, null, buttons, "Create Painting", null, null, true, null, new Color(0f, 0f, 0f, 0.8f));
		return true;
	}

	private bool ValidatePainting(PaintingCreator paintingCreator, string name, string style, string subject, int paintingTime)
	{
		if (!paintingCreator.Validate())
		{
			return false;
		}
		CreatingPainting(name, style, subject, paintingTime);
		return true;
	}

	private void CreatingPainting(string name, string style, string subject, int paintingTime)
	{
		stillPainting = true;
		Painting painting = new Painting();
		painting.paintingName = name;
		painting.artStyle = style;
		painting.subject = subject;
		painting.yearsToSpendPainting = paintingTime;
		painting.paintingFinishDate = You.instance.age + paintingTime;
		int num = UnityEngine.Random.Range(0, 200);
		if (You.instance.painting >= num)
		{
			painting.quality = Painting.paintingQuality.Perfect;
		}
		else if (You.instance.painting <= 100 && You.instance.painting > 85)
		{
			painting.quality = Painting.paintingQuality.High;
		}
		else if (You.instance.painting <= 85 && You.instance.painting > 25)
		{
			painting.quality = Painting.paintingQuality.Medium;
		}
		else if (You.instance.painting <= 25 && You.instance.painting > 0)
		{
			painting.quality = Painting.paintingQuality.Low;
		}
		if (painting.subject == "Fruit")
		{
			PaintingDescriptionFruit(painting);
		}
		else if (painting.subject == "Nature")
		{
			PaintingDescriptionNature(painting);
		}
		else if (painting.subject == "Personal: Birth")
		{
			PaintingPersonalBirth(painting);
		}
		else if (painting.subject == "Personal: Birthday")
		{
			PaintingPersonalBirthday(painting);
		}
		else if (painting.subject == "Personal: Crime")
		{
			PaintingPersonalCrime(painting);
		}
		else if (painting.subject == "Personal: Depression")
		{
			PaintingPersonalDepression(painting);
		}
		else if (painting.subject == "Personal: Drugs")
		{
			PaintingPersonalDrugs(painting);
		}
		else if (painting.subject == "Personal: Illness")
		{
			PaintingPersonalIllness(painting);
		}
		else if (painting.subject == "Personal: Injuries")
		{
			PaintingPersonalInjuries(painting);
		}
		else if (painting.subject == "Personal: Music")
		{
			PaintingPersonalMusic(painting);
		}
		else if (painting.subject == "Personal: Painting")
		{
			PaintingPersonalPainting(painting);
		}
		else if (painting.subject == "Personal: Partner")
		{
			PaintingPersonalPartner(painting);
		}
		else if (painting.subject == "Personal: Space Travel")
		{
			PaintingPersonalSpaceTravel(painting);
		}
		PaintingDescriptionQuality(painting);
		You.instance.paintings.Add(painting);
		EventHandler.instance.GenericEvent("\nI started painting \"" + painting.paintingName + "\".", false);
		if (You.instance.artistReputation == 0)
		{
			You.instance.artistReputation = You.instance.painting;
		}
		painting.value = Economy.Price((int)(painting.quality + painting.yearsToSpendPainting) * You.instance.artistReputation);
		You.instance.artistReputation += (int)(painting.quality + painting.yearsToSpendPainting) * (10 * You.instance.painting);
		CreatePaintingButton.interactable = false;
	}

	private void PaintingDescriptionFruit(Painting painting)
	{
		string empty = string.Empty;
		bool flag = false;
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			empty = fruits[UnityEngine.Random.Range(0, fruits.Count)].fruitNamePlural.ToLower();
			flag = true;
			grammarIsOrAre = "are ";
		}
		else
		{
			empty = fruits[UnityEngine.Random.Range(0, fruits.Count)].fruitName.ToLower();
			grammarIsOrAre = "is ";
		}
		if (vowels.Contains(empty.ToLower()[0]))
		{
			grammarAorAnSubject = "an ";
		}
		else
		{
			grammarAorAnSubject = "a ";
		}
		if (vowels.Contains(painting.artStyle.ToLower()[0]))
		{
			grammarAorAnArtStyle = "an ";
		}
		else
		{
			grammarAorAnArtStyle = "a ";
		}
		if (flag)
		{
			painting.description = "You painted " + quantifiers[UnityEngine.Random.Range(0, quantifiers.Length)].ToLower() + " " + empty + " in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
		}
		else
		{
			painting.description = "You painted " + grammarAorAnSubject + empty + " in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
		}
		int num = UnityEngine.Random.Range(0, 8);
		if (num == 0)
		{
			string description = painting.description;
			painting.description = description + ", the " + empty + " " + grammarIsOrAre + "in a bowl.";
		}
		else if (num == 1 && flag)
		{
			string description = painting.description;
			painting.description = description + ", the " + empty + " " + grammarIsOrAre + "all over the ground.";
		}
		else if (num == 1 && !flag)
		{
			string description = painting.description;
			painting.description = description + ", the " + empty + " " + grammarIsOrAre + "on the ground.";
		}
		else if (num == 2)
		{
			string description = painting.description;
			painting.description = description + ", the " + empty + " " + grammarIsOrAre + "in a refrigerator.";
		}
		else if (num == 3)
		{
			string description = painting.description;
			painting.description = description + ", the " + empty + " " + grammarIsOrAre + "in a crate.";
		}
		else if (num == 4)
		{
			string description = painting.description;
			painting.description = description + ", the " + empty + " " + grammarIsOrAre + "in a chest.";
		}
		else if (num == 5 && flag)
		{
			string description = painting.description;
			painting.description = description + ", the " + empty + " " + grammarIsOrAre + "in bags.";
		}
		else if (num == 5 && !flag)
		{
			string description = painting.description;
			painting.description = description + ", the " + empty + " " + grammarIsOrAre + "in a bag.";
		}
		else
		{
			switch (num)
			{
			case 6:
			{
				string description = painting.description;
				painting.description = description + ", the " + empty + " " + grammarIsOrAre + "in a car.";
				break;
			}
			case 7:
			{
				string description = painting.description;
				painting.description = description + ", the " + empty + " " + grammarIsOrAre + "in a cupboard.";
				break;
			}
			}
		}
		if (UnityEngine.Random.Range(0, 10) <= 3)
		{
			if (flag)
			{
				string description = painting.description;
				painting.description = description + " Someone has " + fruitEatenType[UnityEngine.Random.Range(0, fruitEatenType.Length)] + " eaten one of the " + empty + ".";
			}
			else
			{
				string description = painting.description;
				painting.description = description + " Someone has " + fruitEatenType[UnityEngine.Random.Range(0, fruitEatenType.Length)] + " eaten the " + empty + ".";
			}
		}
		if (UnityEngine.Random.Range(0, 10) <= 1)
		{
			string description = painting.description;
			painting.description = description + " The " + empty + " " + grammarIsOrAre + "rotten.";
		}
		painting.description += " The scene is set in";
		switch (UnityEngine.Random.Range(0, 16))
		{
		case 0:
			painting.description += " the interior of a shop";
			break;
		case 1:
			painting.description += " the interior of a house";
			break;
		case 2:
			painting.description += " a harsh desert";
			break;
		case 3:
			painting.description = painting.description + " " + You.instance.CountryLivingIn.capital;
			break;
		case 4:
			painting.description += " a garden";
			break;
		case 5:
			painting.description += " a forest";
			break;
		case 6:
			painting.description += " a sewer";
			break;
		case 7:
			painting.description += " a tundra";
			break;
		case 8:
			painting.description += " a field";
			break;
		case 9:
			painting.description += " your neighbor's house";
			break;
		case 10:
			painting.description = painting.description + " the " + You.instance.CountryLivingIn.capital + " backstreets";
			break;
		case 11:
			painting.description += " your neighbor's house";
			break;
		case 12:
			painting.description += " a palace";
			break;
		case 13:
			painting.description += " a castle";
			break;
		case 14:
			painting.description += " a cave";
			break;
		case 15:
			painting.description = painting.description + " " + CountryHandler.instance.country[UnityEngine.Random.Range(0, CountryHandler.instance.country.Count)].capital;
			break;
		}
		PaintingDescriptionColours(painting);
	}

	private void PaintingDescriptionNature(Painting painting)
	{
		if (vowels.Contains(painting.artStyle.ToLower()[0]))
		{
			grammarAorAnArtStyle = "an ";
		}
		else
		{
			grammarAorAnArtStyle = "a ";
		}
		painting.description = "You painted a landscape in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style.";
		painting.description += " The painting shows";
		switch (UnityEngine.Random.Range(0, 11))
		{
		case 0:
			painting.description += " a mountain range";
			break;
		case 1:
			painting.description += " a valley";
			break;
		case 2:
			painting.description += " a forest";
			break;
		case 3:
			painting.description += " one tree";
			break;
		case 4:
			painting.description += " a garden";
			break;
		case 5:
			painting.description += " a river";
			break;
		case 6:
			painting.description += " a tundra";
			break;
		case 7:
			painting.description += " a field";
			break;
		case 8:
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				painting.description += " a castle";
			}
			else
			{
				painting.description += " a castle, lost in time";
			}
			break;
		case 9:
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				painting.description += " a cave";
			}
			else
			{
				painting.description += " a cave filled with bats";
			}
			break;
		case 10:
			painting.description += " a glacier";
			break;
		}
		if (UnityEngine.Random.Range(0, 4) == 0)
		{
			string[] array = new string[4] { "spring", "summer", "autumn", "winter" };
			painting.description = painting.description + " in the " + array[UnityEngine.Random.Range(0, array.Length)] + " season";
		}
		if (UnityEngine.Random.Range(0, 4) == 0)
		{
			string[] array2 = new string[10] { "a church", "some animals", "a train", "fishermen", "the night sky", "the sunset", "the sunrise", "morning dew", "clouds", "a rabid doggo" };
			painting.description = painting.description + ", " + array2[UnityEngine.Random.Range(0, array2.Length)] + " can be seen in the distance";
		}
		PaintingDescriptionColours(painting);
	}

	private void PaintingDescriptionColours(Painting painting)
	{
		string text = string.Empty;
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
		}
		else if (UnityEngine.Random.Range(0, 3) == 1)
		{
			text = coloursUsedDescriptor[UnityEngine.Random.Range(0, coloursUsedDescriptor.Length)] + " ";
		}
		text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
		string description = painting.description;
		painting.description = description + ", the colours used were " + text + " and " + coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)] + ".";
	}

	private void PaintingDescriptionQuality(Painting painting)
	{
		if (painting.quality == Painting.paintingQuality.Low)
		{
			switch (UnityEngine.Random.Range(0, 6))
			{
			case 0:
				painting.description = painting.description + " The canvas is " + canvasDamageType[UnityEngine.Random.Range(0, canvasDamageType.Length)] + ".";
				break;
			case 1:
				painting.description += " The paint has smudged.";
				break;
			case 2:
				painting.description += " The paint has run.";
				break;
			case 3:
				painting.description += " The shading is out of place.";
				break;
			case 4:
				painting.description += " The artist's signature has smudged.";
				break;
			case 5:
				painting.description += " There are no standout features.";
				break;
			}
		}
		else if (painting.quality == Painting.paintingQuality.Medium)
		{
			switch (UnityEngine.Random.Range(0, 3))
			{
			case 0:
				painting.description += " The colour scheme fits well.";
				break;
			case 1:
				painting.description = painting.description + " The " + frameType[UnityEngine.Random.Range(0, frameType.Length)] + " frame accents the scene.";
				break;
			case 2:
				painting.description += " There are no standout features.";
				break;
			}
		}
		else if (painting.quality == Painting.paintingQuality.High)
		{
			switch (UnityEngine.Random.Range(0, 4))
			{
			case 0:
				painting.description += " The colour scheme is excellent.";
				break;
			case 1:
				painting.description += " A high quality canvas has been used.";
				break;
			case 2:
				painting.description += " The shading has blended well.";
				break;
			case 3:
				painting.description = painting.description + " The " + frameType[UnityEngine.Random.Range(0, frameType.Length)] + " frame accents the scene.";
				break;
			}
		}
		else if (painting.quality == Painting.paintingQuality.Perfect)
		{
			painting.description += " The painting is in perfect condition.";
			painting.value *= 2;
		}
	}

	public void FinishPainting(Painting painting)
	{
		stillPainting = false;
		EventHandler.instance.GenericEvent("\nI finished painting \"" + painting.paintingName + "\".", false);
		DrugInfluenceCheck(painting);
		EventHandler.instance.GeneralAlert(painting.paintingName, painting.description + "\n\n <b>Value:</b> " + painting.value.ToString("N0"));
		painting.finished = true;
		You.instance.totalPaintingsPainted++;
	}

	public void SelectPainting()
	{
		selectedPaintingName = paintingsList.DataSource[paintingsList.SelectedIndex];
	}

	public void ViewPaintingDetails()
	{
		if (paintingsList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a work of art...");
		}
		else if (paintingsList.SelectedIndex != -1)
		{
			Painting painting = You.instance.paintings.ElementAt(paintingsList.SelectedIndex);
			EventHandler.instance.GeneralAlert(painting.paintingName, painting.description + "\n\n <b>Value:</b> " + painting.value.ToString("N0"));
		}
	}

	public void SellPainting()
	{
		if (paintingsList.SelectedIndex == -1)
		{
			EventHandler.instance.GeneralAlert("Try Again", "You haven't selected a work of art...");
		}
		else if (paintingsList.SelectedIndex != -1)
		{
			Painting painting = You.instance.paintings[paintingsList.SelectedIndex];
			You.instance.bankBalance += painting.value;
			EventHandler.instance.GenericEvent("\nI sold my painting, \"" + painting.paintingName + "\", for " + painting.value.ToString("N0") + ".", false);
			EventHandler.instance.GeneralAlert(painting.paintingName, "You sold " + painting.paintingName + " for " + painting.value.ToString("N0"));
			You.instance.totalPaintingsSold++;
			You.instance.totalPaintingsSoldValue += painting.value;
			You.instance.happiness += (int)You.instance.paintings[paintingsList.SelectedIndex].quality;
			You.instance.paintings.RemoveAt(paintingsList.SelectedIndex);
			paintingsList.DataSource.RemoveAt(paintingsList.SelectedIndex);
			paintingsList.Select(paintingsList.DataSource.Count - 1);
		}
	}

	private void PaintingPersonalBirth(Painting painting)
	{
		if (vowels.Contains(painting.artStyle.ToLower()[0]))
		{
			grammarAorAnArtStyle = "an ";
		}
		else
		{
			grammarAorAnArtStyle = "a ";
		}
		painting.description = "You painted your birth in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			string description = painting.description;
			painting.description = description + ", in the background you can see your Mother " + DamageHandler.instance.damageTypesArtist[UnityEngine.Random.Range(0, DamageHandler.instance.damageTypesArtist.Length)] + " her " + DamageHandler.instance.femaleBodyParts[UnityEngine.Random.Range(0, DamageHandler.instance.femaleBodyParts.Length)];
		}
		else
		{
			string description = painting.description;
			painting.description = description + ", in the background you can see your family " + familyCommType[UnityEngine.Random.Range(0, familyCommType.Length)] + " with " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)];
		}
		PaintingDescriptionColours(painting);
	}

	private void PaintingPersonalBirthday(Painting painting)
	{
		if (vowels.Contains(painting.artStyle.ToLower()[0]))
		{
			grammarAorAnArtStyle = "an ";
		}
		else
		{
			grammarAorAnArtStyle = "a ";
		}
		painting.description = "You painted one of your birthday parties in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style, the cake has '" + UnityEngine.Random.Range(2, You.instance.age - 1).ToString("N0") + " years old' written on it in icing";
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			painting.description = painting.description + ", the atmosphere of the painting suggests that the people who attended were having a " + partyVibe[UnityEngine.Random.Range(0, partyVibe.Length)] + " time";
		}
		if (UnityEngine.Random.Range(0, 5) == 0)
		{
			painting.description += ", you are sat alone at a table";
		}
		if (UnityEngine.Random.Range(0, 5) == 0 && You.instance.mother.alive)
		{
			painting.description += ", your mother is nowhere to be found";
		}
		PaintingDescriptionColours(painting);
	}

	private void PaintingPersonalCrime(Painting painting)
	{
		if (You.instance.crimes.Count >= 1)
		{
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			PrisonHandler.PrisonSentence prisonSentence = You.instance.crimes[UnityEngine.Random.Range(0, You.instance.crimes.Count)];
			painting.description = "You painted yourself being arrested for " + prisonSentence.crime + " at age " + (prisonSentence.releaseAge - prisonSentence.prisonTime).ToString("N0") + " in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				painting.description = painting.description + ", it illustrates how much Officer " + You.instance.CountryLivingIn.surnames[UnityEngine.Random.Range(0, You.instance.CountryLivingIn.surnames.Count)] + " struggled to arrest you";
			}
			PaintingDescriptionColours(painting);
		}
		else
		{
			string text = string.Empty;
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
			}
			text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
			painting.description = "The painting is a blank canvas, you cannot remember committing a crime. You splashed some " + text + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
		}
	}

	private void PaintingPersonalDepression(Painting painting)
	{
		if (You.instance.depressed)
		{
			painting.description = "You painted the whole canvas black to illustrate how you feel inside.";
			return;
		}
		string text = string.Empty;
		if (UnityEngine.Random.Range(0, 3) == 0)
		{
			text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
		}
		text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
		painting.description = "The painting is a blank canvas, you are not depressed. You splashed some " + text + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
	}

	private void PaintingPersonalDrugs(Painting painting)
	{
		if (You.instance.drugsTaken.Length >= 1)
		{
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			VicesHandler.Drug drug = You.instance.drugsTaken[UnityEngine.Random.Range(0, You.instance.drugsTaken.Length)];
			painting.description = "You painted the time you took " + drug.name + " at age " + drug.ageTaken + " in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				painting.description = painting.description + ", in the background you can see more drugs in a " + drugContainer[UnityEngine.Random.Range(0, drugContainer.Length)];
			}
			PaintingDescriptionColours(painting);
		}
		else
		{
			string text = string.Empty;
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
			}
			text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
			painting.description = "The painting is a blank canvas, you cannot remember ever taking drugs. You splashed some " + text + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
		}
	}

	private void PaintingPersonalIllness(Painting painting)
	{
		if (You.instance.illnesses.Count >= 1)
		{
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			IllnessHandler.Illness illness = You.instance.illnesses[UnityEngine.Random.Range(0, You.instance.illnesses.Count)];
			painting.description = "You painted the time you were diagnosed with " + illness.name + " at age " + illness.ageContracted + " in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				painting.description = painting.description + ", the painting is so detailed you can make out the Doctor's surname on their badge, \"" + You.instance.CountryLivingIn.surnames[UnityEngine.Random.Range(0, You.instance.CountryLivingIn.surnames.Count)] + "\"";
			}
			PaintingDescriptionColours(painting);
		}
		else
		{
			string text = string.Empty;
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
			}
			text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
			painting.description = "The painting is a blank canvas, you cannot remember being ill. You splashed some " + text + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
		}
	}

	private void PaintingPersonalInjuries(Painting painting)
	{
		if (You.instance.injuries.Count >= 1)
		{
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			IllnessHandler.Injuries injuries = You.instance.injuries[UnityEngine.Random.Range(0, You.instance.injuries.Count)];
			string empty = string.Empty;
			empty = ((!vowels.Contains(injuries.name.ToLower()[0])) ? "a " : "an ");
			painting.description = "You painted the time you suffered " + empty + injuries.name + " at age " + injuries.ageInjured + " in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				if (You.instance.gender == "Male")
				{
					string description = painting.description;
					painting.description = description + ", the painting illustrates the moment your " + DamageHandler.instance.maleBodyParts[UnityEngine.Random.Range(0, DamageHandler.instance.maleBodyParts.Length)] + " " + DamageHandler.instance.damageTypes[UnityEngine.Random.Range(0, DamageHandler.instance.damageTypes.Length)];
				}
				else
				{
					string description = painting.description;
					painting.description = description + ", the painting illustrates the moment your " + DamageHandler.instance.femaleBodyParts[UnityEngine.Random.Range(0, DamageHandler.instance.femaleBodyParts.Length)] + " " + DamageHandler.instance.damageTypes[UnityEngine.Random.Range(0, DamageHandler.instance.damageTypes.Length)];
				}
			}
			PaintingDescriptionColours(painting);
		}
		else
		{
			string text = string.Empty;
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
			}
			text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
			painting.description = "The painting is a blank canvas, you cannot remember being injured. You splashed some " + text + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
		}
	}

	private void PaintingPersonalMusic(Painting painting)
	{
		if (You.instance.bands.Count >= 1)
		{
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			BandHandler.Artist artist = You.instance.bands[UnityEngine.Random.Range(0, You.instance.bands.Count)];
			if (artist.records.Count > 0)
			{
				BandHandler.Record record = artist.records[UnityEngine.Random.Range(0, artist.records.Count)];
				painting.description = "You painted the " + record.recordType + " release party for '" + record.recordName + "' by " + artist.artistName + " in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
				if (UnityEngine.Random.Range(0, 3) == 0)
				{
					string description = painting.description;
					painting.description = description + ", your face shows signs of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + " not knowing it would go on to sell " + record.numberOfRecordsSold.ToString("N0") + " copies";
				}
			}
			else
			{
				painting.description = "You painted the formation of " + artist.artistName + " in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			}
			PaintingDescriptionColours(painting);
		}
		else
		{
			string text = string.Empty;
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
			}
			text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
			painting.description = "The painting is a blank canvas, you cannot remember being a musician. You splashed some " + text + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
		}
	}

	private void PaintingPersonalPainting(Painting painting)
	{
		if (You.instance.paintings.Count >= 1)
		{
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			painting.description = "You painted yourself painting \"" + You.instance.paintings[UnityEngine.Random.Range(0, You.instance.paintings.Count)].paintingName + "\" in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				painting.description = painting.description + ", you have a look of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + " on your face";
			}
			PaintingDescriptionColours(painting);
		}
		else
		{
			string text = string.Empty;
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
			}
			text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
			painting.description = "The painting is a blank canvas, there are no paintings left in your storage to copy. You splashed some " + text + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
		}
	}

	private void PaintingPersonalPartner(Painting painting)
	{
		if (You.instance.partner != null)
		{
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			painting.description = "You painted your partner, " + You.instance.partner.GetFirstName() + ", in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				painting.description = painting.description + ", they have a look of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + " on their face";
			}
			int num = UnityEngine.Random.Range(0, 3);
			if (num == 0 && You.instance.partner.appearance <= 10)
			{
				painting.description += ", your painting highlights their less than attractive appearance";
			}
			else if (num == 0 && You.instance.partner.appearance >= 90)
			{
				painting.description += ", your painting highlights their supermodel appearance";
			}
			PaintingDescriptionColours(painting);
			You.instance.relationshipStability += 5;
		}
		else if (You.instance.previousPartners.Count > 0)
		{
			Person person = You.instance.previousPartners[UnityEngine.Random.Range(0, You.instance.previousPartners.Count)];
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			painting.description = "You painted your ex-partner, " + person.GetFirstName() + ", in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				painting.description = painting.description + ", they have a look of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + " on their face";
			}
			int num2 = UnityEngine.Random.Range(0, 3);
			if (num2 == 0 && person.appearance <= 10)
			{
				painting.description += ", your painting highlights their less than attractive appearance";
			}
			else if (num2 == 0 && person.appearance >= 90)
			{
				painting.description += ", your painting highlights their supermodel appearance";
			}
			PaintingDescriptionColours(painting);
		}
		else
		{
			string text = string.Empty;
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				text = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
			}
			text += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
			painting.description = "The painting is a blank canvas, you do not have a partner or an ex-partner. You splashed some " + text + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
		}
	}

	private void PaintingPersonalSpaceTravel(Painting painting)
	{
		bool flag = false;
		HolidayHandler.Holiday[] holidays = You.instance.holidays;
		for (int i = 0; i < holidays.Length; i++)
		{
			HolidayHandler.Holiday holiday = holidays[i];
			if (holiday.travelClass.Equals("Space Travel"))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			string text = objectsInSpace[UnityEngine.Random.Range(0, objectsInSpace.Length)];
			string text2 = familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)];
			if (vowels.Contains(painting.artStyle.ToLower()[0]))
			{
				grammarAorAnArtStyle = "an ";
			}
			else
			{
				grammarAorAnArtStyle = "a ";
			}
			painting.description = "You painted the time you went to space in " + grammarAorAnArtStyle + painting.artStyle.ToLower() + " style";
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				string description = painting.description;
				painting.description = description + ", you remember " + text + " giving you a feeling of " + text2;
			}
			if (UnityEngine.Random.Range(0, 4) == 0)
			{
				painting.description += ". Your painting captured the glow of a comet far far away";
			}
			PaintingDescriptionColours(painting);
		}
		else
		{
			string text3 = string.Empty;
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				text3 = coloursUsedShade[UnityEngine.Random.Range(0, coloursUsedShade.Length)] + " ";
			}
			text3 += coloursUsed[UnityEngine.Random.Range(0, coloursUsed.Length)];
			painting.description = "The painting is a blank canvas, you have not been into space. You splashed some " + text3 + " paint onto the canvas in a moment of " + familyEmotion[UnityEngine.Random.Range(0, familyEmotion.Length)] + ".";
		}
	}

	public void PlacePaintingInGallery()
	{
	}

	public void CompanyArtForOffice()
	{
		Painting painting = You.instance.paintings[UnityEngine.Random.Range(0, You.instance.paintings.Count)];
		if (painting.finished)
		{
			JobsHandler.Company company = GameObject.Find("Handlers").GetComponent<JobsHandler>().companies[UnityEngine.Random.Range(0, GameObject.Find("Handlers").GetComponent<JobsHandler>().companies.Count)];
			int copies = UnityEngine.Random.Range(0, 200);
			int pricePerCopy = UnityEngine.Random.Range(5, 150);
			int num = copies * pricePerCopy;
			Dialog dialog = dialogTemplate.Clone();
			string title = "Office Art";
			string message = company.name + " has offered to buy " + copies.ToString("N0") + " copies of your painting \"" + painting.paintingName + "\", for " + pricePerCopy.ToString("N0") + " each, to put up in their office. \n\n Will you sell? \n\n <b>Deal Value:</b> " + num.ToString("N0");
			DialogActions buttons = new DialogActions
			{
				{
					"Sell Copies",
					() => SellArtToCompanyYes(company, painting, copies, pricePerCopy)
				},
				{
					"Back Out",
					Dialog.Close
				}
			};
			string focusButton = "Sell Copies";
			Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
			dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
		}
	}

	private bool SellArtToCompanyYes(JobsHandler.Company company, Painting painting, int copies, int pricePerCopy)
	{
		int num = copies * pricePerCopy;
		You.instance.artistReputation += num / 3;
		You.instance.bankBalance += num;
		EventHandler.instance.GenericEvent("\nI sold " + copies.ToString("N0") + " copies of my painting \"" + painting.paintingName + "\" to " + company.name + ". The deal was worth " + num.ToString("N0") + ".", false);
		return true;
	}

	public void LoadPaintings()
	{
		paintingsList.Clear();
		foreach (Painting painting in You.instance.paintings)
		{
			paintingsList.Add(painting.paintingName);
		}
	}

	private void DrugInfluenceCheck(Painting painting)
	{
		if (painting.drugInfluenced)
		{
			if (UnityEngine.Random.Range(0, 2) == 0)
			{
				painting.description = painting.description + "\n\nThe painting has been influnced by your intake of " + painting.drugName.ToLower() + ", the unique outcome has increased the painting's value.";
				painting.value *= 2;
			}
			else
			{
				painting.description = painting.description + "\n\nThe painting has been influnced by your intake of " + painting.drugName.ToLower() + ", the unique outcome has decreased the painting's value.";
				painting.value /= 2;
			}
		}
	}
}
