using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pengin : MonoBehaviour
{
	[SerializeField] public Result resultDisplay;

	private float previousY;
	private float currentJumpMaxY;
	private float gameHighestJumpY = 0f;
	private bool isFalling = false;

	// 追加：ジャンプごとに結果表示を一度だけにするためのフラグ
	private bool hasShownResultThisJump = false;

	void Start()
	{
		previousY = transform.position.y;
		currentJumpMaxY = transform.position.y;
	}

	void Update()
	{
		float currentY = transform.position.y;

		// 上昇中
		if (currentY > previousY)
		{
			isFalling = false;
			hasShownResultThisJump = false;  // 上昇開始でリセット

			if (currentY > currentJumpMaxY)
			{
				currentJumpMaxY = currentY;
			}
		}
		// 下降に転じた瞬間
		else if (!isFalling && currentY < previousY)
		{
			isFalling = true;

			if (!hasShownResultThisJump)
			{
				float currentHeightInMeters = currentJumpMaxY / 4f;

				if (resultDisplay != null)
				{
					resultDisplay.ShowResult(currentHeightInMeters);
				}
				else
				{
					Debug.LogWarning("resultDisplayがセットされていません！");
				}

				if (currentJumpMaxY > gameHighestJumpY)
				{
					gameHighestJumpY = currentJumpMaxY;
					Debug.Log("新記録！最高高度: " + currentHeightInMeters.ToString("F2") + " m");
				}
				else
				{
					Debug.Log("今回のジャンプ高度: " + currentHeightInMeters.ToString("F2") + " m");
				}

				hasShownResultThisJump = true;
			}

			currentJumpMaxY = currentY;
		}

		previousY = currentY;
	}


}
