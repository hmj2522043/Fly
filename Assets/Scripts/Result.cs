using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Result : MonoBehaviour
{
	public TextMeshProUGUI resultText; // Editor‚ÅŠ„‚è“–‚Ä‚é

	private void Start()
	{
		resultText.gameObject.SetActive(false);
	}
	public void ShowResult(float highestJumpMeters)
	{
		Debug.Log("showResultŒÄ‚Î‚ê‚½");
		string message = GetResultMessage(highestJumpMeters);
		resultText.text = message;
		resultText.gameObject.SetActive(true);
	}

	private string GetResultMessage(float height)
	{
		if (height < 20f)
			return "wwwww";
		else if (height < 40f)
			return "oh...";
		else if (height < 100f)
			return "Good!";
		else if (height < 400f)
			return "Exelent!!";
		else
			return "Are you Human??";
	}

	public void HideResult()
	{
		resultText.gameObject.SetActive(false);
	}
}
