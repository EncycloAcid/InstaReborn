using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

public class ArtistDashboardController : MonoBehaviour
{
	public Button CreatePaintingButton;

	public Button ViewPaintingButton;

	public Button SellPaintingButton;

	public ListView paintingsList;

	private void OnEnable()
	{
		ButtonCheck();
		RefreshPaintings();
	}

	private void ButtonCheck()
	{
		if (ArtistHandler.instance.stillPainting)
		{
			CreatePaintingButton.interactable = false;
		}
		else
		{
			CreatePaintingButton.interactable = true;
		}
		if (You.instance.paintings.Count == 0)
		{
			ViewPaintingButton.interactable = false;
			SellPaintingButton.interactable = false;
		}
		else
		{
			ViewPaintingButton.interactable = true;
			SellPaintingButton.interactable = true;
		}
	}

	private void RefreshPaintings()
	{
		paintingsList.Clear();
		foreach (ArtistHandler.Painting painting in You.instance.paintings)
		{
			if (painting.finished)
			{
				paintingsList.Add(painting.paintingName);
			}
		}
	}
}
