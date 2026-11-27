using System;
using UnityEngine;

[Serializable]
public class Person : BasePerson
{
	public void EducationUpToSpeed(Person person)
	{
		if (person.age < 16)
		{
			return;
		}
		if (person.age > 16 && person.age < 18)
		{
			person.secondarySchool = true;
			GameObject.FindGameObjectWithTag("Handlers").GetComponent<WorldHandler>().GetGrades(person);
			return;
		}
		if (person.age > 18 && person.age < 21 && person.GCSEAmount >= 4)
		{
			person.college = true;
			GameObject.FindGameObjectWithTag("Handlers").GetComponent<WorldHandler>().GetGrades(person);
			return;
		}
		if (person.age > 21 && person.ALevelAmount >= 2)
		{
			person.university = true;
			GameObject.FindGameObjectWithTag("Handlers").GetComponent<WorldHandler>().GetDegree(person);
			return;
		}
		person.secondarySchool = true;
		GameObject.FindGameObjectWithTag("Handlers").GetComponent<WorldHandler>().GetGrades(person);
		if (person.GCSEAmount >= 4)
		{
			person.college = true;
			GameObject.FindGameObjectWithTag("Handlers").GetComponent<WorldHandler>().GetGrades(person);
		}
		if (person.ALevelAmount >= 2)
		{
			person.university = true;
			GameObject.FindGameObjectWithTag("Handlers").GetComponent<WorldHandler>().GetDegree(person);
		}
	}
}
