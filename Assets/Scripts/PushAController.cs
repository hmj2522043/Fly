using UnityEngine;
using TMPro;

public class PushAController : MonoBehaviour
{
	public TextMeshProUGUI pushAText;

	private bool hasPressedA = false;

	void Start()
	{
		// 最初は表示しておく
		pushAText.gameObject.SetActive(true);
	}

	void Update()
	{
		if (!hasPressedA && Input.GetKeyDown(KeyCode.A))
		{
			hasPressedA = true;

			// Aキーが押されたら非表示にする
			pushAText.gameObject.SetActive(false);
		}
	}
}

