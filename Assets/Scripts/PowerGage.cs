using UnityEngine;
using TMPro;
using System.Collections;

public class PowerGage : MonoBehaviour
{
	public TextMeshPro randomNumberText;
	[SerializeField] public int minValue = 1;
	[SerializeField] public int maxValue = 100;

	private int currentNumber;
	private bool hasPressedA;
	public int power = 0;  // ← 初期値が0

	private void Start()
	{
		StartCoroutine(UpdateRandomNumber());
	}

	private IEnumerator UpdateRandomNumber()
	{
		while (true)
		{
			// 1000が出る確率（例：1%）
			float specialChance = 0.1f;

			// 0.0～1.0のランダムな小数を生成して、確率判定
			if (Random.value < specialChance)
			{
				currentNumber = 1000;
			}
			else
			{
				currentNumber = Random.Range(minValue, maxValue + 1); // 通常の1〜100
			}

			randomNumberText.text = currentNumber.ToString();
			yield return new WaitForSeconds(0.075f);
		}
	}

	private void Update()
	{
		if (!hasPressedA && Input.GetKeyDown(KeyCode.A))
		{
			power = currentNumber;
			hasPressedA = true;
			Debug.Log("Aキーで記録したパワー: " + power);
		}
	}
}