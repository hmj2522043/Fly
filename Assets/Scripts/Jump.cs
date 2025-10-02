using TMPro;
using UnityEngine;

public class Jump : MonoBehaviour
{
	public Rigidbody rb;
	public PowerGage powerGage;
	public TextMeshProUGUI JumpPowerText;

	private bool hasPressedSpace;

	void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	void FixedUpdate()
	{
		if (!hasPressedSpace && Input.GetKeyDown(KeyCode.Space))
		{
			if (powerGage != null)
			{
				hasPressedSpace = true;
				int power = powerGage.power;
				Debug.Log("ジャンプパワー（スペース押下時）: " + power);
				JumpPowerText.text = power.ToString();

				rb.AddForce(Vector3.up * power, ForceMode.Impulse);
			}
		}
	}
}