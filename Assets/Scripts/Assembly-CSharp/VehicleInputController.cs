using EVP;
using UnityEngine;

public class VehicleInputController : MonoBehaviour
{
	private VehicleStandardInput standardInput;

	private VehicleFollowInput2 randomInput;

	public bool isPlayerControlled = true;

	private void Start()
	{
		standardInput = GetComponent<VehicleStandardInput>();
		randomInput = GetComponent<VehicleFollowInput2>();
		if (standardInput == null)
		{
			Debug.LogError("VehicleStandardInput script not found on the vehicle!");
		}
		if (randomInput == null)
		{
			Debug.LogError("VehicleRandomInput script not found on the vehicle!");
		}
		SetControlMode(isPlayerControlled);
	}

	private void Update()
	{
		// C is aliased to Cross on PSP2, which is the accelerator. Do not
		// switch the car to AI when the player accelerates.
		if (Application.platform != RuntimePlatform.PSP2 && VitaInput.GetKeyDown(KeyCode.C))
		{
			isPlayerControlled = !isPlayerControlled;
			SetControlMode(isPlayerControlled);
		}
	}

	private void SetControlMode(bool isPlayerControlled)
	{
		if (isPlayerControlled)
		{
			if (standardInput != null)
			{
				standardInput.enabled = true;
			}
			if (randomInput != null)
			{
				randomInput.enabled = false;
			}
			Debug.Log("Switched to player control (VehicleStandardInput).");
		}
		else
		{
			if (standardInput != null)
			{
				standardInput.enabled = false;
			}
			if (randomInput != null)
			{
				randomInput.enabled = true;
			}
			Debug.Log("Switched to AI control (VehicleRandomInput).");
		}
	}
}
