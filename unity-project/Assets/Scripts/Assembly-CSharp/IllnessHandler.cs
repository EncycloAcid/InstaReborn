using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UIWidgets;
using UnityEngine;

public class IllnessHandler : MonoBehaviour
{
	[Serializable]
	public struct Illness
	{
		public enum IllnessType
		{
			Disease = 0,
			Disorder = 1,
			Special = 2,
			STD = 3,
			Virus = 4,
			Military = 5
		}

		public string name;

		public int ageContracted;

		public int minDuration;

		public int maxDuration;

		public int endAge;

		public int minHealthRisk;

		public int maxHealthRisk;

		public IllnessType illnessType;

		public bool curable;

		public int priceToCure;

		public bool fatal;
	}

	[Serializable]
	public struct Injuries
	{
		public enum InjuryType
		{
			Assault = 0,
			Broken = 1,
			Burn = 2,
			Car_Accident = 3,
			Concussion = 4,
			Cut = 5,
			Fracture = 6,
			Head_Injury = 7,
			Whiplash = 8
		}

		public string name;

		public int ageInjured;

		public int duration;

		public int endAge;

		public int healthRisk;

		public InjuryType injuryType;
	}

	public static IllnessHandler instance;

	[Header("Data")]
	public TextAsset maleCancerData;

	public string[] maleCancerList;

	public TextAsset femaleCancerData;

	public string[] femaleCancerList;

	public TextAsset illnessXMLData;

	public List<Illness> diseases = new List<Illness>();

	public List<Illness> disorders = new List<Illness>();

	public List<Illness> STDs = new List<Illness>();

	public List<Illness> viruses = new List<Illness>();

	public List<Illness> special = new List<Illness>();

	public List<Illness> military = new List<Illness>();

	[Header("Suicide")]
	private int suicideAgeCheck;

	[Header("UI")]
	public Dialog hospitalDialog;

	public Dialog clinicDialog;

	private void Awake()
	{
		instance = this;
		loadIllnessXML();
	}

	public void Start()
	{
		loadMaleCancer();
		loadFemaleCancer();
	}

	private void loadIllnessXML()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(new StringReader(illnessXMLData.text));
		string xpath = "//illnesses/illness";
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
			XmlNode nextSibling7 = nextSibling6.NextSibling;
			XmlNode nextSibling8 = nextSibling7.NextSibling;
			Illness item = new Illness
			{
				name = firstChild.InnerText,
				minDuration = int.Parse(nextSibling.InnerText),
				maxDuration = int.Parse(nextSibling2.InnerText),
				minHealthRisk = int.Parse(nextSibling3.InnerText),
				maxHealthRisk = int.Parse(nextSibling4.InnerText),
				illnessType = (Illness.IllnessType)Enum.Parse(typeof(Illness.IllnessType), nextSibling5.InnerText),
				curable = Convert.ToBoolean(nextSibling6.InnerText),
				priceToCure = int.Parse(nextSibling7.InnerText),
				fatal = Convert.ToBoolean(nextSibling8.InnerText)
			};
			if (item.illnessType == Illness.IllnessType.Disease)
			{
				diseases.Add(item);
			}
			else if (item.illnessType == Illness.IllnessType.Disorder)
			{
				disorders.Add(item);
			}
			else if (item.illnessType == Illness.IllnessType.STD)
			{
				STDs.Add(item);
			}
			else if (item.illnessType == Illness.IllnessType.Virus)
			{
				viruses.Add(item);
			}
			else if (item.illnessType == Illness.IllnessType.Special)
			{
				special.Add(item);
			}
			else if (item.illnessType == Illness.IllnessType.Military)
			{
				military.Add(item);
			}
		}
	}

	public void GiveIllness(Person person)
	{
		int num = UnityEngine.Random.Range(0, 150);
		if (num < 3)
		{
			IllnessSelector(person);
		}
		if (person.happiness < 5)
		{
			HappinessCheck(person);
		}
	}

	private void IllnessSelector(Person person)
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (num <= 30 && num > 20 && You.instance.yearsOfMilitaryExperience > 20)
		{
			GiveMilitaryIllness(person);
		}
		else if (num <= 100 && num > 30)
		{
			GiveVirus(person);
		}
		else if (num <= 30 && num > 20)
		{
			GiveDisease(person);
		}
		else if (num <= 20 && num > 5 && disorders.Count > 0)
		{
			GiveDisorder(person);
		}
		else if (num <= 5 && num > 0)
		{
			if (UnityEngine.Random.Range(0, 3) <= 1)
			{
				CancerChance(person);
			}
			else
			{
				GiveSpecial(person);
			}
		}
	}

	private void loadMaleCancer()
	{
		if (maleCancerData != null)
		{
			maleCancerList = maleCancerData.text.Split('\n');
		}
	}

	private void loadFemaleCancer()
	{
		if (femaleCancerData != null)
		{
			femaleCancerList = femaleCancerData.text.Split('\n');
		}
	}

	public void DurationChecker(Person person)
	{
		foreach (Illness illness in person.illnesses)
		{
			if (illness.endAge == person.age && illness.curable)
			{
				cureIllness(illness, person);
				break;
			}
		}
	}

	public void GiveSTD(Person person)
	{
		Illness illness = default(Illness);
		illness = STDs[UnityEngine.Random.Range(0, STDs.Count)];
		illness.ageContracted = person.age;
		illness.endAge = illness.ageContracted + UnityEngine.Random.Range(illness.minDuration, illness.maxDuration);
		for (int i = 0; i < person.illnesses.Count; i++)
		{
			if (person.illnesses[i].name == illness.name)
			{
				illness.name = STDs[UnityEngine.Random.Range(0, STDs.Count)].name;
				break;
			}
		}
		EventHandler.instance.GenericEvent("\nI have contracted " + illness.name + ".", false);
		person.illnesses.Add(illness);
		person.happiness -= 5;
	}

	public void cureIllness(Illness illness, Person person)
	{
		if (person.name == "Player")
		{
			EventHandler.instance.GenericEvent("\nI no longer have " + illness.name + ".", false);
		}
		person.happiness += 5;
		if (!illness.name.Contains("herpes"))
		{
			person.illnesses.Remove(illness);
		}
	}

	public void CancerChance(Person person)
	{
		Illness item = new Illness
		{
			ageContracted = person.age,
			illnessType = Illness.IllnessType.Disease
		};
		if (person.gender == "Male")
		{
			item.name = maleCancerList[UnityEngine.Random.Range(0, maleCancerList.Length)] + " cancer";
		}
		if (person.gender == "Female")
		{
			item.name = femaleCancerList[UnityEngine.Random.Range(0, femaleCancerList.Length)] + " cancer";
		}
		item.minHealthRisk = 1;
		item.maxHealthRisk = 6;
		item.minDuration = 5;
		item.maxDuration = 50;
		item.priceToCure = UnityEngine.Random.Range(7000, 30000);
		item.fatal = true;
		item.endAge = item.ageContracted + UnityEngine.Random.Range(item.minDuration, item.maxDuration);
		for (int i = 0; i < person.illnesses.Count; i++)
		{
			if (person.illnesses[i].name == item.name)
			{
				return;
			}
		}
		EventHandler.instance.GenericEvent("\nI've been diagnosed with " + item.name + ".", false);
		person.illnesses.Add(item);
		person.happiness -= 25;
	}

	public void HeartAttack(Person person)
	{
		int num = UnityEngine.Random.Range(0, 5);
		int num2 = UnityEngine.Random.Range(15, 25);
		if (num == 1)
		{
			EventHandler.instance.GenericEvent("\nI've suffered a fatal heart attack.", false);
			person.death(person, "a fatal heart attack");
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI've suffered a heart attack.", false);
			person.health -= num2;
		}
	}

	public void HappinessCheck(Person person)
	{
		if (person.happiness < 5 && !person.depressed)
		{
			EventHandler.instance.GenericEvent("\nI've been diagnosed with depression.", false);
			Illness item = new Illness
			{
				ageContracted = person.age,
				illnessType = Illness.IllnessType.Disorder,
				name = "depression"
			};
			person.illnesses.Add(item);
			person.depressed = true;
			suicideAgeCheck = person.age + 4;
		}
	}

	public void GiveVirus(Person person)
	{
		Illness illness = default(Illness);
		illness = viruses[UnityEngine.Random.Range(0, viruses.Count)];
		illness.ageContracted = person.age;
		illness.endAge = illness.ageContracted + UnityEngine.Random.Range(illness.minDuration, illness.maxDuration);
		for (int i = 0; i < person.illnesses.Count; i++)
		{
			if (person.illnesses[i].name == illness.name)
			{
				return;
			}
		}
		EventHandler.instance.GenericEvent("\nI've been diagnosed with " + illness.name + ".", false);
		person.illnesses.Add(illness);
		person.happiness -= 5;
	}

	public void GiveDisease(Person person)
	{
		Illness illness = default(Illness);
		illness = diseases[UnityEngine.Random.Range(0, diseases.Count)];
		illness.ageContracted = person.age;
		illness.endAge = illness.ageContracted + UnityEngine.Random.Range(illness.minDuration, illness.maxDuration);
		for (int i = 0; i < person.illnesses.Count; i++)
		{
			if (person.illnesses[i].name == illness.name)
			{
				return;
			}
		}
		if (!illness.name.Equals("coronary heart disease") || person.fitness <= 25)
		{
			EventHandler.instance.GenericEvent("\nI've been diagnosed with " + illness.name + ".", false);
			person.illnesses.Add(illness);
			person.happiness -= 5;
		}
	}

	public void GiveDisorder(Person person)
	{
		Illness illness = default(Illness);
		illness = disorders[UnityEngine.Random.Range(0, disorders.Count)];
		illness.ageContracted = person.age;
		illness.endAge = illness.ageContracted + UnityEngine.Random.Range(illness.minDuration, illness.maxDuration);
		for (int i = 0; i < person.illnesses.Count; i++)
		{
			if (person.illnesses[i].name == illness.name)
			{
				return;
			}
		}
		EventHandler.instance.GenericEvent("\nI've been diagnosed with " + illness.name + ".", false);
		person.illnesses.Add(illness);
		person.happiness -= 5;
	}

	public void GiveSpecial(Person person)
	{
		Illness illness = default(Illness);
		illness = special[UnityEngine.Random.Range(0, special.Count)];
		illness.ageContracted = person.age;
		illness.endAge = illness.ageContracted + UnityEngine.Random.Range(illness.minDuration, illness.maxDuration);
		for (int i = 0; i < person.illnesses.Count; i++)
		{
			if (person.illnesses[i].name == illness.name)
			{
				return;
			}
		}
		EventHandler.instance.GenericEvent("\nI've been diagnosed with " + illness.name + ".", false);
		person.illnesses.Add(illness);
		person.happiness -= 5;
		if (illness.name == "gender dysphoria" && !person.depressed)
		{
			EventHandler.instance.GenericEvent("\nI've been diagnosed with depression.", false);
			Illness item = new Illness
			{
				ageContracted = person.age,
				illnessType = Illness.IllnessType.Disorder,
				name = "depression"
			};
			person.illnesses.Add(item);
			person.depressed = true;
			person.happiness = 0;
			suicideAgeCheck = person.age + 4;
		}
	}

	public void GiveMilitaryIllness(Person person)
	{
		Illness illness = default(Illness);
		illness = military[UnityEngine.Random.Range(0, military.Count)];
		illness.ageContracted = person.age;
		illness.endAge = illness.ageContracted + UnityEngine.Random.Range(illness.minDuration, illness.maxDuration);
		for (int i = 0; i < person.illnesses.Count; i++)
		{
			if (person.illnesses[i].name == illness.name)
			{
				return;
			}
		}
		EventHandler.instance.GenericEvent("\nI've been diagnosed with " + illness.name + " as a result of my time in the military.", false);
		person.illnesses.Add(illness);
		person.happiness -= 5;
	}

	public void VisitClinic()
	{
		Dialog dialog = clinicDialog.Clone();
		string title = "Clinic";
		string message = "Select a service.";
		DialogActions buttons = new DialogActions
		{
			{
				"Abortion",
				() => GoToClinic("Abortion")
			},
			{
				"STD Check",
				() => GoToClinic("STD Check")
			},
			{
				"Leave",
				Dialog.Close
			}
		};
		string focusButton = "Leave";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GoToClinic(string reason)
	{
		if (You.instance.age < 14)
		{
			EventHandler.instance.GenericEvent("\nMy parents took me to the clinic.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI went to the clinic.", false);
		}
		if (reason == "Abortion")
		{
			ClinicPregnancy();
		}
		else if (reason == "STD Check")
		{
			ClinicSTD();
		}
		return true;
	}

	private void ClinicPregnancy()
	{
		if (!You.instance.pregnant || You.instance.gender == "Male")
		{
			EventHandler.instance.GeneralAlert("Clinic", "You are not pregnant.");
			return;
		}
		EventHandler.instance.GenericEvent("\nI had an abortion.", false);
		You.instance.pregnant = false;
		You.instance.pregnancies.Clear();
		if (You.instance.CountryLivingIn.freeHealthcare)
		{
			EventHandler.instance.GeneralAlert("Clinic", "You didn't have to pay as your country has free healthcare.");
		}
		else
		{
			PayForAbort();
		}
	}

	private void ClinicSTD()
	{
		int num = 0;
		for (int i = 0; i < You.instance.illnesses.Count; i++)
		{
			if (You.instance.illnesses[i].illnessType == Illness.IllnessType.STD && !You.instance.illnesses[i].name.Contains("herpes"))
			{
				num++;
			}
		}
		if (num == 0)
		{
			EventHandler.instance.GeneralAlert("Clinic", "You have no STDs to cure (or they're not curable).");
			return;
		}
		for (int j = 0; j < You.instance.illnesses.Count; j++)
		{
			if (You.instance.illnesses[j].curable && You.instance.illnesses[j].illnessType == Illness.IllnessType.STD && You.instance.illnesses[j].curable)
			{
				if (You.instance.CountryLivingIn.freeHealthcare)
				{
					EventHandler.instance.GeneralAlert("Clinic", "You didn't have to pay as your country has free healthcare.");
				}
				else
				{
					PayForCure(You.instance.illnesses[j]);
				}
				EventHandler.instance.GeneralAlert("Clinic", "The clinic cured your " + You.instance.illnesses[j].name + ".");
				cureIllness(You.instance.illnesses[j], You.instance);
				break;
			}
		}
	}

	public void VisitHospital()
	{
		Dialog dialog = hospitalDialog.Clone();
		string title = "Hospital";
		string message = "Which service do you require?";
		DialogActions buttons = new DialogActions
		{
			{ "Illness Check", GoToHospital },
			{ "Chemo", Chemotherapy },
			{
				"None",
				Dialog.Close
			}
		};
		string focusButton = "Yes";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	private bool GoToHospital()
	{
		int num = 0;
		for (int i = 0; i < You.instance.illnesses.Count; i++)
		{
			if (You.instance.illnesses[i].illnessType == Illness.IllnessType.Disease || You.instance.illnesses[i].illnessType == Illness.IllnessType.Virus || You.instance.illnesses[i].illnessType == Illness.IllnessType.Special)
			{
				num++;
			}
		}
		if (You.instance.age < 14)
		{
			EventHandler.instance.GenericEvent("\nMy parents took me to the hospital.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI went to the hospital.", false);
		}
		if (!You.instance.fitToWork)
		{
			EventHandler.instance.GeneralAlert("Hospital", "You are not fit to work. This may be due to old age or that your death is near.");
		}
		if (num == 0)
		{
			EventHandler.instance.GeneralAlert("Hospital", "You have no illnesses to cure (or they're not curable).");
		}
		else
		{
			for (int j = 0; j < You.instance.illnesses.Count; j++)
			{
				if (You.instance.illnesses[j].curable && (You.instance.illnesses[j].illnessType == Illness.IllnessType.Disease || You.instance.illnesses[j].illnessType == Illness.IllnessType.Virus || (You.instance.illnesses[j].illnessType == Illness.IllnessType.Special && You.instance.illnesses[j].curable)))
				{
					if (You.instance.CountryLivingIn.freeHealthcare)
					{
						EventHandler.instance.GeneralAlert("Hospital", "You didn't have to pay as your country has free healthcare.");
					}
					else
					{
						PayForCure(You.instance.illnesses[j]);
					}
					EventHandler.instance.GeneralAlert("Hospital", "The hospital cured your " + You.instance.illnesses[j].name + ".");
					cureIllness(You.instance.illnesses[j], You.instance);
					break;
				}
			}
		}
		return true;
	}

	private bool Chemotherapy()
	{
		int num = 0;
		for (int i = 0; i < You.instance.illnesses.Count; i++)
		{
			if (You.instance.illnesses[i].name.Contains("cancer"))
			{
				num++;
			}
		}
		if (You.instance.age < 14)
		{
			EventHandler.instance.GenericEvent("\nMy parents took me to the hospital.", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI went to the hospital.", false);
		}
		if (num == 0)
		{
			EventHandler.instance.GeneralAlert("Chemotherapy", "You don't have cancer (or it's not curable).");
		}
		else
		{
			for (int j = 0; j < You.instance.illnesses.Count; j++)
			{
				if (!You.instance.illnesses[j].name.Contains("cancer"))
				{
					continue;
				}
				if (UnityEngine.Random.Range(0, 100) <= 30)
				{
					if (You.instance.CountryLivingIn.freeHealthcare)
					{
						EventHandler.instance.GeneralAlert("Chemotherapy", "You didn't have to pay as your country has free healthcare.");
					}
					else
					{
						PayForCure(You.instance.illnesses[j]);
					}
					EventHandler.instance.GeneralAlert("Chemotherapy", "Chemotherapy cured your " + You.instance.illnesses[j].name + ".");
					cureIllness(You.instance.illnesses[j], You.instance);
				}
				else
				{
					EventHandler.instance.GeneralAlert("Chemotherapy", "The chemotherapy did not cure your " + You.instance.illnesses[j].name + ".");
				}
				break;
			}
		}
		return true;
	}

	private void PayForCure(Illness illness)
	{
		int num = 0;
		if (illness.illnessType == Illness.IllnessType.Disease || illness.illnessType == Illness.IllnessType.Virus || illness.illnessType == Illness.IllnessType.Special)
		{
			num = illness.priceToCure;
		}
		if (You.instance.age < 14)
		{
			EventHandler.instance.GenericEvent("\nMy parents had to pay " + num.ToString("N0") + " to cure my " + illness.name + ".", false);
		}
		else
		{
			EventHandler.instance.GenericEvent("\nI had to pay " + num.ToString("N0") + " to cure my " + illness.name + ".", false);
		}
	}

	private void PayForAbort()
	{
	}
}
