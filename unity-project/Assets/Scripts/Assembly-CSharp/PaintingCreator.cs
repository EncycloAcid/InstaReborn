using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class PaintingCreator : MonoBehaviour
{
	public string paintingName;

	public string subject;

	public string artStyle;

	public int yearsToSpendPainting;

	public InputField paintingNameInput;

	public Dropdown subjectDropdown;

	public Dropdown artStyleDropdown;

	public Spinner yearsToSpendPaintingSpinner;

	private string[] names1 = new string[175]
	{
		"Abandoned", "Abstract", "Active", "Amusing", "Anchored", "Ancient", "Arctic", "Aspiring", "Attractive", "Auspicious",
		"Awoken", "Belated", "Bewildered", "Bewitched", "Bizarre", "Blank", "Bountiful", "Bright", "Brilliant", "Broken",
		"Calamitous", "Capricious", "Carefree", "Celebrated", "Changing", "Composed", "Conscious", "Contemplating", "Courteous", "Creative",
		"Crowded", "Crushing", "Dapper", "Defiant", "Delicate", "Delightful", "Diligent", "Disguised", "Distorted", "Divine",
		"Dramatic", "Dynamic", "Ecstatic", "Elated", "Electric", "Elementary", "Eminent", "Enchanted", "Enchanting", "Enlightened",
		"Equable", "Esteemed", "Ethereal", "Euphoric", "Evanescent", "Everlasting", "Exalted", "Exasperated", "Exclusive", "Exhilarated",
		"Exuberant", "Exultant", "False", "Familiar", "Fanatical", "Fickle", "Fluttering", "Forsaken", "Fragile", "Frightening",
		"Frivolous", "Future", "Generous", "Glorious", "Gracious", "Gregarious", "Grieving", "Grim", "Grounded", "Guilty",
		"Guiltless", "Hallowed", "Holistic", "Hollow", "Honorable", "Hypnotic", "Illustrious", "Imminent", "Impure", "Infernal",
		"Infinite", "Internal", "Invincible", "Invisible", "Jealous", "Juvenile", "Lamentable", "Living", "Lone", "Lonely",
		"Macabre", "Majestic", "Malicious", "Marked", "Merciful", "Monstrous", "Muddled", "Nonchalant", "Nonsensical", "Nostalgic",
		"Noxious", "Obedient", "Oblivious", "Obsequious", "Omniscient", "Onerous", "Outrageous", "Overdue", "Paltry", "Peaceful",
		"Perfect", "Perpetual", "Picayune", "Playful", "Pointless", "Pristine", "Psychedelic", "Punctual", "Putrid", "Quiet",
		"Redundant", "Repulsive", "Rightful", "Ruthless", "Scandalous", "Scintillating", "Serene", "Shallow", "Shameless", "Silent",
		"Sniveling", "Spectacular", "Spirited", "Spiritual", "Spurious", "Stained", "Striking", "Stunning", "Tainted", "Tasteless",
		"Tawdry", "Temporary", "Tender", "Thundering", "Tranquil", "Trivial", "Troubled", "Trusting", "Turbulent", "Uncovered",
		"Undesirable", "Unfortunate", "Unwelcome", "Unwritten", "Utopian", "Veiled", "Vicious", "Voiceless", "Volatile", "Wandering",
		"Warped", "Wicked", "Wilted", "Worthless", "Wretched"
	};

	private string[] names2 = new string[321]
	{
		"Accident", "Action", "Adventure", "Aftermath", "Afternoon", "Afterthought", "Ambition", "Anger", "Animal", "Answer",
		"Anxiety", "Apartment", "Appearance", "Appointment", "Approval", "Arrival", "Assistant", "Audience", "Autumn", "Balance",
		"Basis", "Battle", "Beach", "Beast", "Beauty", "Beggar", "Belief", "Blame", "Blood", "Body",
		"Border", "Bother", "Boy", "Boyfriend", "Brain", "Breath", "Brother", "Bubble", "Business", "Candle",
		"Canvas", "Catch", "Celebration", "Cemetery", "Chain", "Chains", "Challenge", "Champion", "Change", "Chaos",
		"Charity", "Child", "Childhood", "City", "Clarity", "Clerk", "Client", "Climate", "Clock", "Clocks",
		"Cloud", "Clouds", "Coast", "Cobweb", "Collar", "Command", "Compassion", "Confidence", "Consequence", "Consequences",
		"Contentment", "Contract", "Conversation", "Country", "Couple", "Courage", "Cover", "Crash", "Creator", "Creature",
		"Crime", "Crown", "Curiosity", "Curtain", "Daughter", "Death", "Deceit", "Decision", "Defeat", "Delight",
		"Demand", "Democracy", "Depression", "Desire", "Despair", "Destruction", "Development", "Dictator", "Dictatorship", "Dimension",
		"Direction", "Discovery", "Display", "Disturbance", "Divide", "Division", "Doll", "Doubt", "Drama", "Dream",
		"Dreams", "Drive", "Dust", "Duty", "Earth", "Edge", "Election", "Emergency", "End", "Enhancement",
		"Entrance", "Entry", "Environment", "Eternity", "Excuse", "Expansion", "Expression", "Extreme", "Extremes", "Faith",
		"Fall", "Family", "Fate", "Father", "Feast", "Feeling", "Fight", "Figure", "Flame", "Flight",
		"Flock", "Flower", "Fluke", "Fortune", "Freedom", "Friction", "Friend", "Friends", "Friendship", "Front",
		"Future", "Garden", "Gift", "Girl", "Girlfriend", "Goal", "Grace", "Guidance", "Guide", "Harmony",
		"Hatred", "Honesty", "Honor", "Humor", "Idea", "Ideal", "Imagination", "Impact", "Incident", "Independence",
		"Infatuation", "Influence", "Insanity", "Instrument", "Integrity", "Invention", "Invitation", "Jewel", "Judgment", "Justice",
		"King", "Knowledge", "Leader", "Leadership", "Lesson", "Lessons", "Liberty", "Love", "Loyalty", "Luck",
		"Luxury", "Magic", "Mask", "Master", "Mercy", "Message", "Might", "Miracle", "Mirror", "Misery",
		"Mistake", "Mistress", "Moment", "Morning", "Mother", "Motion", "Movement", "Nerve", "Network", "Night",
		"Nobody", "Oath", "Obligation", "Omen", "Opinion", "Option", "Parent", "Parents", "Passage", "Perception",
		"Permission", "Perseverance", "Perspective", "Pollution", "Possession", "Possessions", "Potential", "Practice", "Preparation", "Pressure",
		"Price", "Pride", "Priority", "Problem", "Problems", "Process", "Profile", "Protest", "Punishment", "Queen",
		"Question", "Questions", "Reaction", "Reality", "Reception", "Recognition", "Redemption", "Reflection", "Refusal", "Release",
		"Relief", "Request", "Requiem", "Revolution", "Riddle", "Riddles", "Romance", "Sanity", "Satisfaction", "Secret",
		"Security", "Sentence", "Servant", "Service", "Shadow", "Shadows", "Shame", "Shelter", "Sign", "Signal",
		"Singer", "Sister", "Slave", "Slavery", "Smile", "Smoke", "Solution", "Son", "Song", "Sorrow",
		"Spoils", "Spring", "Storm", "Stranger", "Strength", "Stress", "Stretch", "Struggle", "Submission", "Success",
		"Summer", "Support", "Surprise", "Suspect", "Switch", "Sympathy", "Temper", "Tension", "Territory", "Thrill",
		"Throne", "Tolerance", "Tradition", "Traditions", "Treatment", "Union", "Vacation", "Variety", "Vessel", "Visitor",
		"Voyage", "Web", "Weekend", "Weight", "Wild", "Wilderness", "Winter", "Wisdom", "Wonder", "Wound",
		"Wounds"
	};

	private string[] names3 = new string[301]
	{
		"Accidents", "Action", "Adventure", "Aftermath", "Afternoon", "Afterthoughts", "Ambitions", "Anger", "Animals", "Answers",
		"Anxiety", "Approval", "Arrival", "Assistants", "Audience", "Autumn", "Balance", "Basis", "Battles", "Beach",
		"Beasts", "Beauty", "Belief", "Blood", "Bodies", "Borders", "Breath", "Brothers", "Business", "Candles",
		"Canvas", "Celebrations", "Cemetery", "Chain", "Chains", "Challenges", "Champions", "Change", "Chaos", "Charity",
		"Child", "Childhood", "City", "Cities", "Clarity", "Clouds", "Collar", "Command", "Compassion", "Confidence",
		"Consequence", "Consequences", "Contentment", "Contracts", "Conversation", "Conversations", "Country", "Courage", "Cover", "Crash",
		"Creator", "Creature", "Creatures", "Crime", "Crown", "Curiosity", "Curtain", "Curtains", "Daughter", "Death",
		"Deceit", "Decision", "Decisions", "Defeat", "Delight", "Delights", "Demand", "Demands", "Democracy", "Depression",
		"Depressions", "Desire", "Desires", "Despair", "Destruction", "Development", "Dictator", "Dictatorship", "Dimension", "Dimensions",
		"Direction", "Directions", "Discovery", "Display", "Disturbance", "Divide", "Division", "Divisions", "Doll", "Doubt",
		"Drama", "Dream", "Dreams", "Dust", "Duty", "Edge", "Emergency", "End", "Enhancement", "Eternity",
		"Excuse", "Expansion", "Expression", "Extremes", "Faith", "Fall", "Family", "Fate", "Father", "Feast",
		"Feeling", "Fights", "Figures", "Flames", "Flights", "Flock", "Flowers", "Fortunes", "Freedom", "Friend",
		"Friends", "Front", "Fronts", "Future", "Futures", "Garden", "Gardens", "Gift", "Gifts", "Goal",
		"Goals", "Grace", "Guidance", "Guide", "Harmony", "Hatred", "Honesty", "Honor", "Humor", "Idea",
		"Ideas", "Ideal", "Ideals", "Imagination", "Impact", "Incident", "Independence", "Infatuation", "Influence", "Insanity",
		"Instrument", "Instruments", "Integrity", "Invention", "Inventions", "Invitation", "Jewel", "Jewels", "Judgment", "Justice",
		"King", "Kings", "Knowledge", "Leader", "Leaders", "Leadership", "Lesson", "Lessons", "Liberty", "Love",
		"Loyalty", "Luck", "Luxury", "Mask", "Masks", "Master", "Masters", "Mercy", "Message", "Messages",
		"Might", "Miracle", "Miracles", "Mirror", "Mirrors", "Misery", "Miseries", "Mistake", "Mistakes", "Mistress",
		"Moment", "Moments", "Morning", "Mother", "Motion", "Motions", "Movement", "Network", "Night", "Obligation",
		"Omen", "Passage", "Perception", "Permission", "Perseverance", "Perspective", "Pollution", "Possession", "Possessions", "Potential",
		"Pressure", "Price", "Pride", "Priority", "Problem", "Problems", "Process", "Profile", "Profiles", "Protest",
		"Protests", "Punishment", "Queen", "Queens", "Question", "Questions", "Reality", "Recognition", "Redemption", "Reflection",
		"Refusal", "Release", "Relief", "Request", "Requiem", "Revolution", "Satisfaction", "Secret", "Secrets", "Servant",
		"Service", "Shadow", "Shadows", "Shame", "Shelter", "Sign", "Signs", "Signal", "Signals", "Slave",
		"Slavery", "Smile", "Smoke", "Son", "Song", "Sorrow", "Spoils", "Spring", "Storm", "Stranger",
		"Strangers", "Strength", "Struggle", "Submission", "Summer", "Support", "Surprise", "Suspect", "Switch", "Sympathy",
		"Temper", "Tension", "Territory", "Thrill", "Thrills", "Throne", "Tolerance", "Tradition", "Traditions", "Treatment",
		"Union", "Vessel", "Voyage", "Web", "Weight", "Wilderness", "Winter", "Wisdom", "Wonder", "Wound",
		"Wounds"
	};

	private string[] names4 = new string[121]
	{
		"Abuse", "Adventure", "Amazement", "Ambition", "Amusement", "Anger", "Anxiety", "Attraction", "Authority", "Balance",
		"Battle", "Beauty", "Belief", "Birth", "Blood", "Bravery", "Brilliance", "Brutality", "Celebration", "Change",
		"Chaos", "Charity", "Chemistry", "Childhood", "Choice", "Clarity", "Confusion", "Courage", "Creation", "Crime",
		"Culture", "Curiosity", "Darkness", "Death", "Deceit", "Dedication", "Delight", "Design", "Desire", "Despair",
		"Disaster", "Discovery", "Dreams", "Earth", "Education", "Emotion", "Empathy", "Employment", "Eternity", "Evil",
		"Existence", "Faith", "Fate", "Finance", "Fire", "Flame", "Forever", "Fortune", "Fragility", "Frailty",
		"Freedom", "Generosity", "Grace", "Harmony", "Honesty", "Horror", "Ice", "Imagination", "Independence", "Infatuation",
		"Insanity", "Invention", "Jealousy", "Justice", "Language", "Laughter", "Liberty", "Life", "Love", "Luck",
		"Misery", "Mystery", "Nobody", "Opportunity", "Panic", "Parenthood", "Passion", "Patience", "Patriotism", "Perseverance",
		"Perspective", "Philosophy", "Pleasure", "Poverty", "Pride", "Prison", "Psychology", "Purpose", "Reality", "Redemption",
		"Reflection", "Religion", "Rhythm", "Romance", "Self-Control", "Sensitivity", "Service", "Significance", "Solitude", "Spirits",
		"Storms", "Struggle", "Surprise", "Sympathy", "Technology", "Time", "Tomorrow", "Uncertainty", "War", "Weakness",
		"Wonder"
	};

	private void OnEnable()
	{
		paintingNameInput.text = string.Empty;
		subjectDropdown.RefreshShownValue();
		artStyleDropdown.options.Clear();
		artStyleDropdown.captionText.text = string.Empty;
		for (int i = 0; i < ArtistHandler.instance.artStyles.Length; i++)
		{
			artStyleDropdown.options.Add(new Dropdown.OptionData
			{
				text = ArtistHandler.instance.artStyles[i]
			});
		}
		artStyleDropdown.RefreshShownValue();
		yearsToSpendPaintingSpinner.Value = 1;
	}

	private void Update()
	{
		paintingName = paintingNameInput.text;
		subject = subjectDropdown.captionText.text;
		artStyle = artStyleDropdown.captionText.text;
		yearsToSpendPainting = yearsToSpendPaintingSpinner.Value;
	}

	public bool Validate()
	{
		bool flag = paintingNameInput.text.Trim().Length > 0;
		bool flag2 = subjectDropdown.captionText.text.Trim().Length > 0;
		bool flag3 = artStyleDropdown.captionText.text.Trim().Length > 0;
		if (!flag)
		{
			paintingNameInput.Select();
		}
		else if (!flag2)
		{
			subjectDropdown.Select();
		}
		else if (!flag3)
		{
			artStyleDropdown.Select();
		}
		return flag && flag2 && flag3;
	}

	public void RandomPainting()
	{
		string empty = string.Empty;
		int num = Random.Range(0, 10);
		if (num < 6)
		{
			int num2 = Random.Range(0, names2.Length);
			if (num < 3)
			{
				empty = names2[num2];
			}
			else
			{
				int num3 = Random.Range(0, names1.Length);
				empty = names1[num3] + " " + names2[num2];
			}
		}
		else
		{
			int num4 = Random.Range(0, names3.Length);
			int num5 = Random.Range(0, names4.Length);
			empty = names3[num4] + " of " + names4[num5];
		}
		paintingNameInput.text = empty;
		subjectDropdown.captionText.text = subjectDropdown.options[Random.Range(0, subjectDropdown.options.Count)].text;
		artStyleDropdown.captionText.text = artStyleDropdown.options[Random.Range(0, artStyleDropdown.options.Count)].text;
		yearsToSpendPaintingSpinner.Value = Random.Range(yearsToSpendPaintingSpinner.Min, yearsToSpendPaintingSpinner.Max);
	}
}
