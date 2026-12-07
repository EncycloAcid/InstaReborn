using UnityEngine;

public class WorldHandler : MonoBehaviour
{
	private JobsHandler jobH;

	private IllnessHandler illyH;

	private CountryHandler countryH;

	private LeisureHandler leisureH;

	public CountryHandler.Country[] countries;

	public int worldAverageIncome;

	public void Start()
	{
		jobH = GameObject.FindGameObjectWithTag("Handlers").GetComponent<JobsHandler>();
		illyH = GameObject.FindGameObjectWithTag("Handlers").GetComponent<IllnessHandler>();
		leisureH = GameObject.FindGameObjectWithTag("Handlers").GetComponent<LeisureHandler>();
		worldStartup();
	}

	public void worldStartup()
	{
		worldAverageIncome = Random.Range(0, 5000);
	}

	public void worldSim()
	{
		CountryHandler.instance.CountryYearlyUpdate();
		Person[] array = Object.FindObjectsOfType<Person>();
		Person[] array2 = array;
		foreach (Person person in array2)
		{
			if (person.alive)
			{
				updatePerson(person);
			}
		}
		PetsManager.instance.PetsAging();
	}

	public void updatePerson(Person person)
	{
		updateAge(person);
		updateHealth(person);
		if (person.alive)
		{
			updateEducation(person);
			updateRelationships(person);
			updateBills(person);
			updateWork(person);
			updateNetWorth(person);
		}
	}

	private void updateAge(Person person)
	{
		if (person.name != "Player")
		{
			person.age++;
		}
	}

	private void updateEducation(Person person)
	{
		if (person.name != "Player")
		{
			if (person.age == 16)
			{
				person.secondarySchool = true;
				GetGrades(person);
			}
			if (person.age == 18 && person.GCSEAmount >= 4)
			{
				person.college = true;
				GetGrades(person);
			}
			if (person.age == 21 && person.ALevelAmount >= 2)
			{
				person.university = true;
				GetDegree(person);
			}
		}
	}

	public void GetGrades(Person person)
	{
		int gCSEAmount = person.intelligence / 10;
		int aLevelAmount = Random.Range(2, 5);
		string text = string.Empty;
		string text2 = string.Empty;
		Person component = GameObject.Find("Player").GetComponent<You>();
		if (person.intelligence >= 0 && person.intelligence <= 15)
		{
			text = "U";
		}
		if (person.intelligence >= 16 && person.intelligence <= 25)
		{
			text = "F";
		}
		else if (person.intelligence >= 26 && person.intelligence <= 35)
		{
			text = "E";
		}
		else if (person.intelligence >= 36 && person.intelligence <= 45)
		{
			text = "D";
		}
		else if (person.intelligence >= 46 && person.intelligence <= 65)
		{
			text = "C";
		}
		else if (person.intelligence >= 66 && person.intelligence <= 75)
		{
			text = "B";
		}
		else if (person.intelligence >= 76 && person.intelligence <= 87)
		{
			text = "A";
		}
		else if (person.intelligence >= 88 && person.intelligence <= 100)
		{
			text = "A*";
		}
		if (person.secondarySchool && person.college)
		{
			person.ALevelAmount = aLevelAmount;
			person.ALevelGrade = text;
			text2 = "college";
		}
		else if (person.secondarySchool)
		{
			text2 = "secondary school";
			person.GCSEAmount = gCSEAmount;
			person.GCSEGrade = text;
		}
		CVRank(person);
		for (int i = 0; i < component.children.Count; i++)
		{
			if (person == component.children[i])
			{
				string text3 = ((!(component.children[i].gender == "Male")) ? "daughter" : "son");
				if (SettingsHandler.instance.familyNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nMy " + text3 + ", " + component.children[i].GetFirstName() + ", graduated from " + text2 + ".", false);
				}
			}
		}
		for (int j = 0; j < component.siblings.Count; j++)
		{
			if (person == component.siblings[j])
			{
				string text4 = ((!(component.siblings[j].gender == "Male")) ? "sister" : "brother");
				if (SettingsHandler.instance.familyNofitications.isOn && You.instance.age > 0)
				{
					EventHandler.instance.GenericEvent("\nMy " + text4 + ", " + component.siblings[j].GetFirstName() + ", graduated from " + text2 + ".", false);
				}
			}
		}
	}

	private void CVRank(Person person)
	{
		if (person.college && person.university && person.yearsOfExperience >= 10 && person.degreeList.Count >= 5)
		{
			person._CVRank += "Genius";
		}
		else if (person.college && person.university && person.yearsOfExperience >= 10)
		{
			person._CVRank += "High";
		}
		else if (person.college && person.university)
		{
			person._CVRank += "Medium";
		}
		else if (person.college)
		{
			person._CVRank += "Low";
		}
		else if (person.secondarySchool)
		{
			person._CVRank += "Low";
		}
		else if (!person.secondarySchool && !person.drivingLicense)
		{
		}
	}

	public void GetDegree(Person person)
	{
		Person component = GameObject.Find("Player").GetComponent<You>();
		string text = string.Empty;
		if (person.intelligence >= 0 && person.intelligence <= 39)
		{
			text = "Fail";
		}
		else if (person.intelligence >= 40 && person.intelligence <= 49)
		{
			text = "Third";
		}
		else if (person.intelligence >= 50 && person.intelligence <= 59)
		{
			text = "2:2";
		}
		else if (person.intelligence >= 60 && person.intelligence <= 69)
		{
			text = "2:1";
		}
		else if (person.intelligence >= 70 && person.intelligence <= 100)
		{
			text = "First";
		}
		person.degree = GameObject.FindGameObjectWithTag("Handlers").GetComponent<EducationHandler>().dialogLines[Random.Range(0, GameObject.FindGameObjectWithTag("Handlers").GetComponent<EducationHandler>().dialogLines.Length)];
		person.degreeClassification = text;
		degreeStatBonuses(person);
		for (int i = 0; i < component.children.Count; i++)
		{
			if (person == component.children[i])
			{
				string text2 = ((!(component.children[i].gender == "Male")) ? "daughter" : "son");
				if (SettingsHandler.instance.familyNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nMy " + text2 + ", " + component.children[i].GetFirstName() + ", graduated from university with a " + text + " in " + component.children[i].degree + ".", false);
				}
			}
		}
		for (int j = 0; j < component.siblings.Count; j++)
		{
			if (person == component.siblings[j])
			{
				string text3 = ((!(component.siblings[j].gender == "Male")) ? "sister" : "brother");
				if (SettingsHandler.instance.familyNofitications.isOn && You.instance.age > 0)
				{
					EventHandler.instance.GenericEvent("\nMy " + text3 + ", " + component.siblings[j].GetFirstName() + ", graduated from university with a " + text + " in " + component.siblings[j].degree + ".", false);
				}
			}
		}
	}

	private void degreeStatBonuses(Person person)
	{
		int num = Random.Range(5, 10);
		int num2 = Random.Range(1, 5);
		if (person.degree.Contains("Art"))
		{
			person.painting += num;
		}
		else if (person.degree.Contains("Busi"))
		{
			person._CVRank += "Business";
		}
		else if (person.degree.Contains("Compu") || person.degree.Contains("Hardware") || person.degree.Contains("Software"))
		{
			person._CVRank += "Computer";
		}
		else if (person.degree.Contains("Edu") || person.degree.Contains("Teach"))
		{
			person._CVRank += "Education";
		}
		else if (person.degree.Contains("Health") || person.degree.Contains("Medical") || person.degree.Contains("Nursing"))
		{
			person._CVRank += "Medical";
		}
		else if (person.degree.Contains("Music"))
		{
			person.musical += num;
		}
		else if (person.degree.Contains("Physical") || person.degree.Contains("Sport"))
		{
			person.fitness += num;
		}
		else if (person.degree.Contains("Science") || person.degree.Contains("Bio") || person.degree.Contains("Chemistry"))
		{
			person._CVRank += "Science";
		}
		person._CVRank += "Graduate";
	}

	private void updateRelationships(Person person)
	{
		if (person.relationshipStatus == BasePerson.RelationshipStatus.Taken || person.relationshipStatus == BasePerson.RelationshipStatus.Married)
		{
			person.yearsTogether++;
		}
	}

	private void updateWork(Person person)
	{
		Person component = GameObject.Find("Player").GetComponent<You>();
		if (person == component)
		{
			jobH.UpdatePlayerCompany();
		}
		jobH.UpdateAllCompanies();
		int num = Random.Range(0, 22);
		if (person.age < 65 && person.age >= 18 && num == 5 && person.name != "Player" && !person.retired)
		{
			person.unemployed = false;
			jobH.GenerateJobs();
			int index = Random.Range(0, jobH.jobs.Count);
			if (JobsHandler.instance.jobs[index].jobTitle.Contains("VP") && person.yearsOfExperience < 25)
			{
				return;
			}
			if (person.currentJob.annualSalary < jobH.jobs[index].annualSalary)
			{
				person.currentJob = jobH.jobs[index];
				person.currentJob.company = jobH.companies[Random.Range(0, jobH.companies.Count)];
				if (person == component.mother)
				{
					if (SettingsHandler.instance.familyNofitications.isOn)
					{
						EventHandler.instance.GenericEvent("\nMy Mother got a new job as a " + person.currentJob.jobTitle + " at " + person.currentJob.company.name + ".", false);
						You.instance.mother.unemployed = false;
					}
				}
				else if (person == component.father)
				{
					if (SettingsHandler.instance.familyNofitications.isOn)
					{
						EventHandler.instance.GenericEvent("\nMy Father got a new job as a " + person.currentJob.jobTitle + " at " + person.currentJob.company.name + ".", false);
						You.instance.father.unemployed = false;
					}
				}
				else if (person == component.partner)
				{
					if (SettingsHandler.instance.familyNofitications.isOn)
					{
						EventHandler.instance.GenericEvent("\nMy partner got a new job as a " + person.currentJob.jobTitle + " at " + person.currentJob.company.name + ".", false);
					}
				}
				else
				{
					for (int i = 0; i < component.children.Count; i++)
					{
						if (person == component.children[i])
						{
							string text = ((!(component.children[i].gender == "Male")) ? "daughter" : "son");
							if (SettingsHandler.instance.familyNofitications.isOn)
							{
								EventHandler.instance.GenericEvent("\nMy " + text + ", " + component.children[i].GetFirstName() + ", got a new job as a " + person.currentJob.jobTitle + " at " + person.currentJob.company.name + ".", false);
							}
						}
					}
					for (int j = 0; j < component.siblings.Count; j++)
					{
						if (person == component.siblings[j])
						{
							string text2 = ((!(component.siblings[j].gender == "Male")) ? "sister" : "brother");
							if (SettingsHandler.instance.familyNofitications.isOn)
							{
								EventHandler.instance.GenericEvent("\nMy " + text2 + ", " + component.siblings[j].GetFirstName() + ", got a new job as a " + person.currentJob.jobTitle + " at " + person.currentJob.company.name + ".", false);
							}
						}
					}
				}
			}
		}
		if (person.age >= person.CountryLivingIn.retirementAgeFemale && person.gender == "Female" && person.name != "Player" && !person.retired)
		{
			if (!person.unemployed)
			{
				person.SetUnemployed(person);
			}
			if (person.currentJob.jobTitle != null && person.currentJob.jobTitle.Contains("CEO"))
			{
				GameObject.FindGameObjectWithTag("Handlers").GetComponent<JobsHandler>().CEORetire(person);
			}
			person.retired = true;
			person.unemployed = false;
			person.happiness += 25;
			if (person == component.mother)
			{
				if (SettingsHandler.instance.familyNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nMy Mother retired.", false);
				}
			}
			else if (person == component.partner)
			{
				if (SettingsHandler.instance.familyNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nMy partner retired.", false);
				}
			}
			else
			{
				for (int k = 0; k < component.children.Count; k++)
				{
					if (person == component.children[k])
					{
						string text3 = ((!(component.children[k].gender == "Male")) ? "daughter" : "son");
						if (SettingsHandler.instance.familyNofitications.isOn)
						{
							EventHandler.instance.GenericEvent("\nMy " + text3 + ", " + component.children[k].GetFirstName() + ", retired.", false);
						}
					}
				}
				for (int l = 0; l < component.siblings.Count; l++)
				{
					if (person == component.siblings[l])
					{
						string text4 = ((!(component.siblings[l].gender == "Male")) ? "sister" : "brother");
						if (SettingsHandler.instance.familyNofitications.isOn)
						{
							EventHandler.instance.GenericEvent("\nMy " + text4 + ", " + component.siblings[l].GetFirstName() + ", retired.", false);
						}
					}
				}
			}
		}
		if (person.age >= person.CountryLivingIn.retirementAgeMale && person.gender == "Male" && person.name != "Player" && !person.retired)
		{
			if (!person.unemployed)
			{
				person.SetUnemployed(person);
			}
			if (person.currentJob.jobTitle != null && person.currentJob.jobTitle.Contains("CEO"))
			{
				GameObject.FindGameObjectWithTag("Handlers").GetComponent<JobsHandler>().CEORetire(person);
			}
			person.retired = true;
			person.unemployed = false;
			person.happiness += 25;
			if (person == component.father)
			{
				if (SettingsHandler.instance.familyNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nMy Father retired.", false);
				}
			}
			else if (person == component.partner)
			{
				if (SettingsHandler.instance.familyNofitications.isOn)
				{
					EventHandler.instance.GenericEvent("\nMy partner retired.", false);
				}
			}
			else
			{
				for (int m = 0; m < component.children.Count; m++)
				{
					if (person == component.children[m])
					{
						string text5 = ((!(component.children[m].gender == "Male")) ? "daughter" : "son");
						if (SettingsHandler.instance.familyNofitications.isOn)
						{
							EventHandler.instance.GenericEvent("\nMy " + text5 + ", " + component.children[m].GetFirstName() + ", retired.", false);
						}
					}
				}
				for (int n = 0; n < component.siblings.Count; n++)
				{
					if (person == component.siblings[n])
					{
						string text6 = ((!(component.siblings[n].gender == "Male")) ? "sister" : "brother");
						if (SettingsHandler.instance.familyNofitications.isOn)
						{
							EventHandler.instance.GenericEvent("\nMy " + text6 + ", " + component.siblings[n].GetFirstName() + ", retired.", false);
						}
					}
				}
			}
		}
		if (num >= 2 || person.currentJob.timeInRole < 2 || person.currentJob.internalRank >= 7 || !(person.name != "Player") || !person.unemployed)
		{
		}
		if (!person.unemployed)
		{
			setTaxRate(person);
			int num2 = 0;
			if (person.taxRate != 0)
			{
				int num3 = person.currentJob.annualSalary * person.taxRate / 100;
				num2 = person.currentJob.annualSalary - num3;
			}
			else
			{
				num2 = person.currentJob.annualSalary;
			}
			person.bankBalance += num2;
			if (person.partner != null && (person.livingWithPartner || person.relationshipStatus == BasePerson.RelationshipStatus.Married))
			{
				person.bankBalance += person.partner.currentJob.annualSalary;
			}
			person.yearsOfExperience++;
			person.currentJob.timeInRole++;
			if (person.yearsOfExperience == 10 && person.degreeClassification != string.Empty)
			{
				person._CVRank += "Experienced";
			}
			if (person.yearsOfExperience == 25 && person.degreeClassification != string.Empty)
			{
				person._CVRank += "Xtreme";
			}
		}
		if (num <= 22 || num > 23)
		{
			return;
		}
		foreach (JobsHandler.Company company in jobH.companies)
		{
			if (company.CEO == null)
			{
				if (!(component.currentJob.company.name == company.name) || component.currentJob.internalRank != 6)
				{
					jobH.NewCEO(jobH.CEOGenerate(company));
				}
				break;
			}
		}
	}

	private void setTaxRate(Person person)
	{
		if (person.currentJob.annualSalary < 11000 || person.unemployed)
		{
			person.taxRate = 0;
		}
		else if (person.currentJob.annualSalary >= 11000 && person.currentJob.annualSalary < 43000)
		{
			person.taxRate = 20;
		}
		else if (person.currentJob.annualSalary >= 43000 && person.currentJob.annualSalary < 150000)
		{
			person.taxRate = 40;
		}
		else if (person.currentJob.annualSalary > 150000)
		{
			person.taxRate = 45;
		}
	}

	private void updateHealth(Person person)
	{
		if (Random.Range(0, 100) <= 1)
		{
			person.health -= Random.Range(5, 15);
		}
		else
		{
			person.health -= Random.Range(0, 3);
		}
		if (person.health <= 10 && !person.unemployed && !person.retired && person.fitToWork)
		{
			if (person.name == "Player" && !person.currentJob.jobTitle.Contains("CEO"))
			{
				if (Random.Range(0, 4) == 0)
				{
					jobH.QuitJobHealth();
				}
			}
			else if (person.name == "Player" && person.currentJob.jobTitle.Contains("CEO") && Random.Range(0, 4) == 0)
			{
				jobH.CEOHealthResign(person);
			}
		}
		if (person.health <= 0 && person.illnesses.Count == 0)
		{
			if (person.age < 70)
			{
				if (person.timesDrugged >= 5)
				{
					person.death(person, "a history of drug use");
					return;
				}
				if (person.timesSmoked >= 5)
				{
					person.death(person, "a history of smoking");
					return;
				}
				if (person.timesDrunk >= 5)
				{
					person.death(person, "a history of alcohol abuse");
					return;
				}
				switch (Random.Range(0, 11))
				{
				case 0:
					person.death(person, "hypertrophic cardiomyopathy");
					break;
				case 1:
					person.death(person, "coronary artery abnormalities");
					break;
				case 2:
					person.death(person, "long QT syndrome");
					break;
				case 3:
					person.death(person, "brugada syndrome");
					break;
				case 4:
					person.death(person, "Wolff-Parkinson-White syndrome");
					break;
				case 5:
					person.death(person, "a brain aneurysm");
					break;
				case 6:
					person.death(person, "aortic dissection");
					break;
				case 7:
					person.death(person, "a pulmonary embolism");
					break;
				case 8:
					person.death(person, "acute myocardial infarction");
					break;
				case 9:
					person.death(person, "intracranial hemorrhage");
					break;
				case 10:
					person.death(person, "sudden death syndrome");
					break;
				}
			}
			else
			{
				person.death(person, "natural causes");
			}
			return;
		}
		IllnessHandler.Illness[] array = person.illnesses.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			IllnessHandler.Illness illness = array[i];
			if (illness.name == "coronary heart disease" && Random.Range(0, 100) < 10)
			{
				illyH.HeartAttack(person);
			}
			if (illness.name == "depression" && person.depressed && person.happiness >= 25)
			{
				person.depressed = false;
				illyH.cureIllness(illness, person);
			}
			if (illness.endAge == person.age)
			{
				illyH.cureIllness(illness, person);
				continue;
			}
			person.health -= Random.Range(illness.minHealthRisk, illness.maxHealthRisk);
			if (person.health > 0)
			{
				continue;
			}
			if (illness.fatal)
			{
				person.death(person, illness.name);
			}
			else if (person.age < 70)
			{
				if (person.timesDrugged >= 5)
				{
					person.death(person, "a history of drug use");
					break;
				}
				if (person.timesSmoked >= 5)
				{
					person.death(person, "a history of smoking");
					break;
				}
				if (person.timesDrunk >= 5)
				{
					person.death(person, "a history of alcohol abuse");
					break;
				}
				switch (Random.Range(0, 11))
				{
				case 0:
					person.death(person, "hypertrophic cardiomyopathy");
					break;
				case 1:
					person.death(person, "coronary artery abnormalities");
					break;
				case 2:
					person.death(person, "long QT syndrome");
					break;
				case 3:
					person.death(person, "brugada syndrome");
					break;
				case 4:
					person.death(person, "Wolff-Parkinson-White syndrome");
					break;
				case 5:
					person.death(person, "a brain aneurysm");
					break;
				case 6:
					person.death(person, "aortic dissection");
					break;
				case 7:
					person.death(person, "a pulmonary embolism");
					break;
				case 8:
					person.death(person, "acute myocardial infarction");
					break;
				case 9:
					person.death(person, "intracranial hemorrhage");
					break;
				case 10:
					person.death(person, "sudden death syndrome");
					break;
				default:
					continue;
				}
			}
			else
			{
				person.death(person, "natural causes");
			}
			break;
		}
		if (person.name == "Player")
		{
			illyH.GiveIllness(person);
		}
		if (You.instance.father != null && You.instance.mother != null && !You.instance.father.alive && !You.instance.mother.alive)
		{
			You.instance.parentsAlive = false;
		}
	}

	private void updateBills(Person person)
	{
		person.outgoingsDetail.Clear();
		person.monthlyOutgoings = 0;
		if (!person.unemployed && person.movedOutOfParents)
		{
			int num = Economy.Price(Random.Range(400, 600));
			person.monthlyOutgoings += num;
			person.outgoingsDetail.Add("Cost of Living (Alone): " + num.ToString("N0"));
		}
		else if (!person.unemployed && person.parentsAlive)
		{
			int num2 = Economy.Price(Random.Range(200, 300));
			person.monthlyOutgoings += num2;
			person.outgoingsDetail.Add("Cost of Living (With Parents): " + num2.ToString("N0"));
		}
		if (person.partner != null)
		{
			int num3 = Economy.Price(Random.Range(100, 200));
			person.monthlyOutgoings += num3;
			person.outgoingsDetail.Add("Having a Partner: " + num3.ToString("N0"));
		}
		if (person.partner != null && person.livingWithPartner)
		{
			int num4 = Economy.Price(Random.Range(100, 200));
			person.monthlyOutgoings += num4;
			person.outgoingsDetail.Add("Having a Partner (Living Together): " + num4.ToString("N0"));
		}
		if (!person.unemployed && !person.movedOutOfParents && person.parentsAlive)
		{
			int num5 = Economy.Price(200);
			person.monthlyOutgoings += num5;
			person.outgoingsDetail.Add("Living With Parents (Rent): " + num5.ToString("N0"));
		}
		int num6 = 0;
		for (int i = 0; i < person.children.Count; i++)
		{
			if (!person.children[i].movedOutOfParents)
			{
				int childCost = Economy.Price(200);
				person.monthlyOutgoings += childCost;
				num6 += childCost;
			}
		}
		if (person.children.Count == 1)
		{
			person.outgoingsDetail.Add(person.children.Count + " Child Living With You: " + num6.ToString("N0"));
		}
		else if (person.children.Count > 1)
		{
			person.outgoingsDetail.Add(person.children.Count + " Children Living With You: " + num6.ToString("N0"));
		}
		int num7 = 0;
		if (You.instance.university && You.instance.inEducation)
		{
			if (EducationHandler.instance.parentsPayingForUniversity || EducationHandler.instance.universityGrant)
			{
				num7 = num7;
				person.outgoingsDetail.Add("University Fees (Grant / Parents are paying): " + num7.ToString("N0"));
			}
			else if (EducationPlus.Data.studentLoan)
			{
				person.outgoingsDetail.Add("University Fees (Student loan): 0");
			}
			else
			{
				num7 += EducationPlus.MonthlyFees();
				person.monthlyOutgoings += num7;
				person.outgoingsDetail.Add((EducationPlus.Data.scholarship > 0 ? "University Fees (" + EducationPlus.Data.scholarship + "% scholarship): " : "University Fees: ") + num7.ToString("N0"));
			}
		}
		if (person == You.instance)
		{
			int loanRepayment = EducationPlus.LoanMonthlyRepayment();
			if (loanRepayment > 0)
			{
				person.monthlyOutgoings += loanRepayment;
				person.outgoingsDetail.Add("Student Loan Repayment: " + loanRepayment.ToString("N0"));
			}
		}
		int num8 = 0;
		for (int j = 0; j < person.houses.Count; j++)
		{
			person.monthlyOutgoings += person.houses[j].bills;
			num8 += person.houses[j].bills;
			person.monthlyOutgoings += person.houses[j].annualTax / 12;
			num8 += person.houses[j].annualTax / 12;
			if (person.houses[j].mortgage.repaymentTerm <= 0 || person.houses[j].owned)
			{
				continue;
			}
			HouseHandler.House value = person.houses[j];
			value.mortgage.totalPaid += value.mortgage.monthlyAmount * 12;
			value.mortgage.mortgageLeft = value.value - value.mortgage.totalPaid;
			value.mortgage.monthlyAmount = value.mortgage.mortgageLeft / value.mortgage.repaymentTerm / 12;
			value.mortgage.repaymentTerm--;
			person.houses[j] = value;
			person.monthlyOutgoings += person.houses[j].mortgage.monthlyAmount;
			num8 += person.houses[j].mortgage.monthlyAmount;
			person.monthlyOutgoings += person.houses[j].mortgage.monthlyAmount * value.mortgage.interestRate / 100;
			num8 += person.houses[j].mortgage.monthlyAmount * value.mortgage.interestRate / 100;
			if (value.mortgage.repaymentTerm != 0)
			{
				continue;
			}
			person.bankBalance -= value.mortgage.mortgageLeft;
			value.mortgage.totalPaid += value.mortgage.mortgageLeft;
			if (person.name == "Player")
			{
				EventHandler.instance.GenericEvent("\nI've paid off my mortgage for the house (" + value.name + ")", false);
				person.happiness += 50;
				HouseHandler.House value2 = person.houses[j];
				value2.owned = true;
				value2.mortgage.bankWarnings = 0;
				person.GetComponent<You>().amountOfOwnedHouses++;
				person.houses[j] = value2;
				if (person.GetComponent<You>().amountOfOwnedHouses >= 5 && !CustomCharacterHandler.instance.disableAchievements)
				{
					LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQGA", 100.0, (bool success) =>
					{
					});
				}
			}
		}
		if (person.houses.Count > 0)
		{
			person.outgoingsDetail.Add("Property Costs: " + num8.ToString("N0"));
		}
		if (person.cars.Count >= 1)
		{
			int num9 = 0;
			for (int num10 = 0; num10 < person.cars.Count; num10++)
			{
				num9 += Random.Range(200, 300);
			}
			person.monthlyOutgoings += num9;
			person.outgoingsDetail.Add("Cost for " + person.cars.Count.ToString("N0") + " vehicles: " + num9.ToString("N0"));
		}
		int num11 = 0;
		bool flag = false;
		if (leisureH.artClass)
		{
			person.monthlyOutgoings += 60;
			num11 += 60;
			flag = true;
		}
		if (leisureH.gym)
		{
			person.monthlyOutgoings += 100;
			num11 += 100;
			flag = true;
		}
		if (leisureH.musicLessons)
		{
			person.monthlyOutgoings += 80;
			num11 += 80;
			flag = true;
		}
		if (flag)
		{
			person.outgoingsDetail.Add("Memberships: " + num11.ToString("N0"));
		}
		if (person.ownedPets.Count >= 1)
		{
			int num12 = 0;
			for (int num13 = 0; num13 < person.ownedPets.Count; num13++)
			{
				num12 += Random.Range(100, 200);
			}
			person.monthlyOutgoings += num12;
			person.outgoingsDetail.Add("Cost for " + person.ownedPets.Count.ToString("N0") + " pets: " + num12.ToString("N0"));
		}
		person.bankBalance -= person.monthlyOutgoings * 12;
	}

	public void updateNetWorth(Person person)
	{
		person.netWorth = 0L;
		person.netWorth += person.bankBalance;
		person.netWorth += person.currentJob.annualSalary;
		if (person == You.instance)
		{
			person.netWorth += (long)StockMarket.PortfolioValue();
		}
		if (person.houses.Count > 0)
		{
			for (int i = 0; i < person.houses.Count; i++)
			{
				person.netWorth += person.houses[i].value;
			}
		}
		if (person.cars.Count > 0)
		{
			for (int j = 0; j < person.cars.Count; j++)
			{
				person.netWorth += person.cars[j].value;
			}
		}
		if (person.name == "Player" && person.netWorth >= 1000000 && !CustomCharacterHandler.instance.disableAchievements)
		{
			LocalAchievements.ReportProgress("CgkI_7LkieQEEAIQCw", 100.0, (bool success) =>
			{
			});
		}
	}
}
