using System;
using UnityEngine;

public class DamageHandler : MonoBehaviour
{
	public static DamageHandler instance;

	public TextAsset _maleBodyParts;

	public string[] maleBodyParts;

	public TextAsset _femaleBodyParts;

	public string[] femaleBodyParts;

	public TextAsset _organs;

	public string[] organs;

	public TextAsset _damageTypes;

	public string[] damageTypes;

	public TextAsset _damageTypesAgainstPlayer;

	public string[] damageTypesAgainstPlayer;

	public TextAsset _damageTypesArtist;

	public string[] damageTypesArtist;

	public TextAsset _meleeWeapons;

	public string[] meleeWeapons;

	public TextAsset _rangedWeapons;

	public string[] rangedWeapons;

	public You player;

	private void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		LoadMaleBodyParts();
		LoadFemaleBodyParts();
		LoadOrgans();
		LoadDamageTypes();
		LoadDamageTypesArtist();
		LoadDamageTypesAgainstPlayer();
		LoadWeapons();
	}

	public void LoadMaleBodyParts()
	{
		if (_maleBodyParts != null)
		{
			maleBodyParts = _maleBodyParts.text.Split('\n');
		}
		Array.Resize(ref maleBodyParts, maleBodyParts.Length);
	}

	public void LoadFemaleBodyParts()
	{
		if (_femaleBodyParts != null)
		{
			femaleBodyParts = _femaleBodyParts.text.Split('\n');
		}
		Array.Resize(ref femaleBodyParts, femaleBodyParts.Length);
	}

	public void LoadOrgans()
	{
		if (_organs != null)
		{
			organs = _organs.text.Split('\n');
		}
		Array.Resize(ref organs, organs.Length);
	}

	public void LoadDamageTypes()
	{
		if (_damageTypes != null)
		{
			damageTypes = _damageTypes.text.Split('\n');
		}
		Array.Resize(ref damageTypes, damageTypes.Length);
	}

	public void LoadDamageTypesAgainstPlayer()
	{
		if (_damageTypesAgainstPlayer != null)
		{
			damageTypesAgainstPlayer = _damageTypesAgainstPlayer.text.Split('\n');
		}
		Array.Resize(ref damageTypesAgainstPlayer, damageTypesAgainstPlayer.Length);
	}

	public void LoadDamageTypesArtist()
	{
		if (_damageTypesArtist != null)
		{
			damageTypesArtist = _damageTypesArtist.text.Split('\n');
		}
		Array.Resize(ref damageTypesArtist, damageTypesArtist.Length);
	}

	public void LoadWeapons()
	{
		if (_meleeWeapons != null)
		{
			meleeWeapons = _meleeWeapons.text.Split('\n');
		}
		Array.Resize(ref meleeWeapons, meleeWeapons.Length);
		if (_rangedWeapons != null)
		{
			rangedWeapons = _rangedWeapons.text.Split('\n');
		}
		Array.Resize(ref rangedWeapons, rangedWeapons.Length);
	}

	public void getDamage(Person person, int limbAmount, string attackType, string situation, bool selfDefense, string meleeType)
	{
		string empty = string.Empty;
		if (limbAmount == 0)
		{
			meleeType = ((!meleeType.Contains("slap")) ? meleeType.Substring(0, meleeType.Length - 2) : meleeType.Substring(0, meleeType.Length - 3));
			if (attackType == "BeAssaulted")
			{
				EventHandler.instance.GenericEvent("\nTheir " + meleeType + " missed.", true);
				return;
			}
			if (attackType == "AssaultThem")
			{
				EventHandler.instance.GenericEvent("\nMy " + meleeType + " missed.", true);
				return;
			}
		}
		for (int i = 0; i < limbAmount; i++)
		{
			empty = GetBodyPart(person);
			int num = UnityEngine.Random.Range(0, damageTypes.Length);
			if (attackType == "BeAssaulted")
			{
				string text = damageTypesAgainstPlayer[num];
				EventHandler.instance.GenericEvent("My " + empty + " " + GrammarHandler.instance.WasorWere(empty) + text + ".", true);
				injuryAssessmentPlayer(empty, text, attackType, situation);
				IllnessHandler.Injuries item = new IllnessHandler.Injuries
				{
					ageInjured = You.instance.age,
					injuryType = IllnessHandler.Injuries.InjuryType.Assault,
					name = text + " " + empty
				};
				You.instance.injuries.Add(item);
			}
			else if (attackType == "AssaultThem")
			{
				string text2 = damageTypes[num];
				EventHandler.instance.GenericEvent("I " + text2 + " their " + empty + ".", true);
				injuryAssessment(person, empty, text2, attackType, situation, selfDefense);
				if (person.infertile)
				{
					break;
				}
			}
			if (person.health <= 0)
			{
				person.death(person, "injuries from a " + situation);
				break;
			}
			if (!person.alive || !person.alive)
			{
				break;
			}
		}
	}

	public string GetRandomWeapon(string type)
	{
		string result = string.Empty;
		if (type == "melee")
		{
			result = meleeWeapons[UnityEngine.Random.Range(0, meleeWeapons.Length)];
		}
		else if (type == "ranged")
		{
			result = rangedWeapons[UnityEngine.Random.Range(0, rangedWeapons.Length)];
		}
		return result;
	}

	public void injuryAssessment(Person person, string bodyPart, string damageType, string attackType, string situation, bool selfDefense)
	{
		int num = UnityEngine.Random.Range(1, 5);
		int num2 = UnityEngine.Random.Range(1, 5);
		int num3 = UnityEngine.Random.Range(1, 3);
		int num4 = UnityEngine.Random.Range(3, 8);
		int num5 = UnityEngine.Random.Range(0, 2);
		string empty = string.Empty;
		if (person.alive)
		{
			if (bodyPart.Contains("brain"))
			{
				if (damageType.Contains("burst") || damageType.Contains("crushed") || damageType.Contains("detached") || damageType.Contains("impale") || damageType.Contains("invert") || damageType.Contains("perforated") || damageType.Contains("popped") || damageType.Contains("punctured") || damageType.Contains("ripped") || damageType.Contains("severed") || damageType.Contains("shattered") || damageType.Contains("split") || damageType.Contains("squashed") || damageType.Contains("twist"))
				{
					empty = "traumatic brain injury from a " + situation;
					person.alive = false;
				}
			}
			else if (bodyPart.Contains("face"))
			{
				person.appearance -= num5;
			}
			else if (bodyPart.Contains("head"))
			{
				person.health -= num;
				if (damageType.Contains("detached") || damageType.Contains("ripped") || damageType.Contains("sever"))
				{
					empty = "decapitation from a " + situation;
					person.alive = false;
				}
				else if (damageType.Contains("crushed") || damageType.Contains("impaled") || damageType.Contains("popped") || damageType.Contains("shattered") || damageType.Contains("squashed") || damageType.Contains("split"))
				{
					empty = "a smashed head from a " + situation;
					person.alive = false;
				}
			}
			else if (bodyPart.Contains("lung"))
			{
				person.health -= num3;
				if (damageType.Contains("crush"))
				{
					empty = "a collapsed lung from a " + situation;
					person.alive = false;
				}
				else if (damageType.Contains("punctured"))
				{
					empty = "a punctured lung from a " + situation;
					person.alive = false;
				}
			}
			else if (bodyPart.Contains("neck"))
			{
				person.health -= num2;
				if (damageType.Contains("broke") || damageType.Contains("sever") || damageType.Contains("snapped") || damageType.Contains("split"))
				{
					empty = "a broken neck from a " + situation;
					person.alive = false;
				}
			}
			else if (bodyPart.Contains("skull"))
			{
				person.health -= num4;
				if (damageType.Contains("broke") || damageType.Contains("crushed") || damageType.Contains("impaled") || damageType.Contains("shattered"))
				{
					empty = "a smashed skull from a " + situation;
					person.alive = false;
				}
				if (damageType.Contains("detached") || damageType.Contains("ripped") || damageType.Contains("sever"))
				{
					empty = "decapitation from a " + situation;
					person.alive = false;
				}
			}
			else if (bodyPart.Contains("testicles") || bodyPart.Contains("ovaries"))
			{
				person.health -= num5;
				if (damageType.Contains("cracked") || damageType.Contains("crushed") || damageType.Contains("impaled") || damageType.Contains("severed") || damageType.Contains("shattered") || damageType.Contains("smashed") || damageType.Contains("split"))
				{
					person.infertile = true;
					EventHandler.instance.GenericEvent("\nThey have become infertile from their injuries.", false);
					return;
				}
			}
			else if (bodyPart.Contains("torso"))
			{
				person.health -= num3;
				if (damageType.Contains("perf") || damageType.Contains("impaled"))
				{
					empty = "impalement from a " + situation;
					person.alive = false;
				}
			}
			else if (bodyPart.Contains("penis"))
			{
				person.health -= num5;
				if (damageType.Contains("broke") || damageType.Contains("detach") || damageType.Contains("snap"))
				{
					person.infertile = true;
					EventHandler.instance.GenericEvent("\nThey have become infertile from their injuries.", false);
					return;
				}
			}
			else if (bodyPart.Contains("spine"))
			{
				if (damageType.Contains("broken") || damageType.Contains("crushed") || damageType.Contains("fractured") || damageType.Contains("sever") || damageType.Contains("squashed"))
				{
					person.BecomeParalysed(person);
					EventHandler.instance.GenericEvent("\nThey have become paralysed from their injuries.", false);
					return;
				}
			}
			else if (bodyPart.Contains("jugular"))
			{
				if (damageType.Contains("broke") || damageType.Contains("burst") || damageType.Contains("cut") || damageType.Contains("detach") || damageType.Contains("impaled") || damageType.Contains("sever") || damageType.Contains("perf") || damageType.Contains("popped") || damageType.Contains("snap") || damageType.Contains("invert"))
				{
					empty = "exsanguination from a " + situation;
					person.alive = false;
				}
			}
			else
			{
				person.health -= num5;
				if (person.health <= 0)
				{
					EventHandler.instance.GenericEvent("\nThe person I assaulted died from their injuries.", false);
					GameObject.Find("Handlers").GetComponent<PrisonHandler>().Arrested(player, "murder", null);
					person.death(person, "being assaulted");
					return;
				}
			}
		}
		if (!person.alive && attackType == "AssaultThem" && selfDefense)
		{
			EventHandler.instance.GenericEvent("\nThe person I assaulted died from their injuries.", false);
			GameObject.Find("Handlers").GetComponent<PrisonHandler>().Arrested(player, "manslaughter", null);
			person.death(person, "being assaulted");
		}
		else if (!person.alive && attackType == "AssaultThem" && !selfDefense)
		{
			EventHandler.instance.GenericEvent("\nThe person I assaulted died from their injuries.", false);
			GameObject.Find("Handlers").GetComponent<PrisonHandler>().Arrested(player, "murder", null);
			person.death(person, "being assaulted");
		}
	}

	public void injuryAssessmentPlayer(string bodyPart, string damageType, string attackType, string situation)
	{
		int num;
		int num2;
		int num3;
		int num4;
		int num5;
		if (player.age <= 12)
		{
			num = UnityEngine.Random.Range(2, 10);
			num2 = UnityEngine.Random.Range(2, 10);
			num3 = UnityEngine.Random.Range(2, 6);
			num4 = UnityEngine.Random.Range(6, 16);
			num5 = UnityEngine.Random.Range(1, 3);
		}
		else
		{
			num = UnityEngine.Random.Range(1, 5);
			num2 = UnityEngine.Random.Range(1, 5);
			num3 = UnityEngine.Random.Range(1, 3);
			num4 = UnityEngine.Random.Range(3, 8);
			num5 = UnityEngine.Random.Range(0, 2);
		}
		string deathCause = string.Empty;
		if (player.alive)
		{
			if (bodyPart.Contains("brain"))
			{
				player.intelligence -= num5;
				if (damageType.Contains("burst") || damageType.Contains("crushed") || damageType.Contains("detached") || damageType.Contains("impale") || damageType.Contains("invert") || damageType.Contains("perforated") || damageType.Contains("popped") || damageType.Contains("punctured") || damageType.Contains("ripped") || damageType.Contains("severed") || damageType.Contains("shattered") || damageType.Contains("split") || damageType.Contains("squashed") || damageType.Contains("twist"))
				{
					deathCause = "traumatic brain injury from a " + situation;
					player.death(player, deathCause);
				}
			}
			else if (bodyPart.Contains("face"))
			{
				player.appearance -= num5;
			}
			else if (bodyPart.Contains("head"))
			{
				player.health -= num;
				if (damageType.Contains("detached") || damageType.Contains("ripped") || damageType.Contains("sever"))
				{
					deathCause = "decapitation from a " + situation;
					player.death(player, deathCause);
				}
				else if (damageType.Contains("crushed") || damageType.Contains("impaled") || damageType.Contains("popped") || damageType.Contains("shattered") || damageType.Contains("squashed") || damageType.Contains("split"))
				{
					deathCause = "a smashed head from a " + situation;
					player.death(player, deathCause);
				}
			}
			else if (bodyPart.Contains("lung"))
			{
				player.health -= num3;
				if (damageType.Contains("crush"))
				{
					deathCause = "a collapsed lung from a " + situation;
					player.death(player, deathCause);
				}
				else if (damageType.Contains("punctured"))
				{
					deathCause = "a punctured lung from a " + situation;
					player.death(player, deathCause);
				}
			}
			else if (bodyPart.Contains("neck"))
			{
				player.health -= num2;
				if (damageType.Contains("broke") || damageType.Contains("sever") || damageType.Contains("snapped") || damageType.Contains("split"))
				{
					deathCause = "a broken neck from a " + situation;
					player.death(player, deathCause);
				}
			}
			else if (bodyPart.Contains("skull"))
			{
				player.health -= num4;
				if (damageType.Contains("broke") || damageType.Contains("crushed") || damageType.Contains("impaled") || damageType.Contains("shattered"))
				{
					deathCause = "a smashed skull from a " + situation;
					player.death(player, deathCause);
				}
				if (damageType.Contains("detached") || damageType.Contains("ripped") || damageType.Contains("sever"))
				{
					deathCause = "decapitation from a " + situation;
					player.death(player, deathCause);
				}
			}
			else if (bodyPart.Contains("testicles") || bodyPart.Contains("ovaries"))
			{
				player.health -= num5;
				if (damageType.Contains("cracked") || damageType.Contains("crushed") || damageType.Contains("impaled") || damageType.Contains("severed") || damageType.Contains("shattered") || damageType.Contains("smashed") || damageType.Contains("split"))
				{
					player.infertile = true;
					EventHandler.instance.GenericEvent("\nI have become infertile from my injuries.", false);
				}
			}
			else if (bodyPart.Contains("torso"))
			{
				player.health -= num3;
				if (damageType.Contains("perf") || damageType.Contains("impaled"))
				{
					deathCause = "impalement from a " + situation;
					player.death(player, deathCause);
				}
			}
			else if (bodyPart.Contains("penis"))
			{
				player.health -= num5;
				if (damageType.Contains("broke") || damageType.Contains("detach") || damageType.Contains("snap"))
				{
					player.infertile = true;
					EventHandler.instance.GenericEvent("\nI have become infertile from my injuries.", false);
				}
			}
			else if (bodyPart.Contains("spine"))
			{
				if (damageType.Contains("broken") || damageType.Contains("crushed") || damageType.Contains("fractured") || damageType.Contains("sever") || damageType.Contains("squashed"))
				{
					player.BecomeParalysed(player);
					EventHandler.instance.GenericEvent("\nI have become paralysed from my injuries.", false);
					ObituaryEventsHandler.ObituaryEvent obituaryEvent = new ObituaryEventsHandler.ObituaryEvent();
					obituaryEvent.EventDescription = You.instance.GetFirstName() + " was paralysed from a " + situation;
					obituaryEvent.yearOccurance = YearHandler.instance.currentYear;
					ObituaryEventsHandler.instance.obituaryEvents.Add(obituaryEvent);
					if (You.instance.enlistedMilitary)
					{
						MilitaryHandler.instance.MilitaryDischarge("being injured", false);
					}
				}
			}
			else if (bodyPart.Contains("jugular"))
			{
				if (damageType.Contains("broke") || damageType.Contains("burst") || damageType.Contains("cut") || damageType.Contains("detach") || damageType.Contains("impaled") || damageType.Contains("sever") || damageType.Contains("perf") || damageType.Contains("popped") || damageType.Contains("snap") || damageType.Contains("invert"))
				{
					deathCause = "exsanguination from a " + situation;
					player.death(player, deathCause);
				}
			}
			else
			{
				player.health -= num5;
			}
		}
		if (!player.alive && attackType == "BeAssaulted")
		{
			player.death(player, deathCause);
		}
	}

	public string GetBodyPart(Person person)
	{
		string result = string.Empty;
		if (person.gender == "Male")
		{
			int num = UnityEngine.Random.Range(0, maleBodyParts.Length);
			result = maleBodyParts[num];
		}
		if (person.gender == "Female")
		{
			int num2 = UnityEngine.Random.Range(0, femaleBodyParts.Length);
			result = femaleBodyParts[num2];
		}
		return result;
	}
}
