using UIWidgets;
using UnityEngine;

public class MoneyHandler : MonoBehaviour
{
	public static MoneyHandler instance;

	public Dialog dialogBox;

	private void Awake()
	{
		instance = this;
	}

	public void CantAfford(int price)
	{
		Dialog dialog = dialogBox.Clone();
		string title = "$$ :(";
		string message = "You can't afford to do this as it costs: " + price.ToString("n0") + ".";
		DialogActions buttons = new DialogActions { 
		{
			"Okay",
			Dialog.Close
		} };
		string focusButton = "Okay";
		Color? modalColor = new Color(0f, 0f, 0f, 0.8f);
		dialog.Show(title, message, buttons, focusButton, null, null, true, null, modalColor);
	}

	public void ViewOutgoings()
	{
		string text = string.Empty;
		foreach (string item in You.instance.outgoingsDetail)
		{
			text += item;
			text += "\n";
		}
		if (You.instance.outgoingsDetail.Count == 0)
		{
			text = "No outgoings :)";
		}
		EventHandler.instance.GeneralAlert("Monthly Outgoings", text);
	}
}
