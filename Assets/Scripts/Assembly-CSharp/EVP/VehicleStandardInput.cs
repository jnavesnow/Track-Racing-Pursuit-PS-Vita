using UnityEngine;

namespace EVP
{
	public class VehicleStandardInput : MonoBehaviour
	{
		public enum ThrottleAndBrakeInput
		{
			SingleAxis = 0,
			SeparateAxes = 1
		}

		public VehicleController target;

		public bool continuousForwardAndReverse = true;

		public ThrottleAndBrakeInput throttleAndBrakeInput;

		public string steerAxis = "Horizontal";

		public string throttleAndBrakeAxis = "Vertical";

		public string throttleAxis = "Fire2";

		public string brakeAxis = "Fire3";

		public string handbrakeAxis = "Jump";

		public KeyCode resetVehicleKey = KeyCode.Return;

		private bool m_doReset;

		private void OnEnable()
		{
			target = GetComponent<VehicleController>();
		}

		private void Update()
		{
			if (!(target == null) && VitaInput.GetKeyDown(resetVehicleKey))
			{
				m_doReset = true;
			}
		}

		private void FixedUpdate()
		{
			if (target == null)
			{
				return;
			}
			float steerInput = Mathf.Clamp(VitaInput.GetAxis(steerAxis) + RightLeft.instance.horizontal, -1f, 1f);
			float handbrakeInput = Mathf.Clamp01(VitaInput.GetAxis(handbrakeAxis));
			float num = 0f;
			float num2 = 0f;
			if (throttleAndBrakeInput == ThrottleAndBrakeInput.SeparateAxes)
			{
				num = Mathf.Clamp01(VitaInput.GetAxis(throttleAxis));
				num2 = Mathf.Clamp01(VitaInput.GetAxis(brakeAxis));
			}
			else
			{
				num = Mathf.Clamp01(VitaInput.GetAxis(throttleAndBrakeAxis) + ForwardBackward.instance.vertical);
				num2 = Mathf.Clamp01(0f - VitaInput.GetAxis(throttleAndBrakeAxis) - ForwardBackward.instance.vertical);
			}
			float throttleInput = 0f;
			float brakeInput = 0f;
			if (continuousForwardAndReverse)
			{
				float num3 = 0.1f;
				float num4 = 0.1f;
				if (target.speed > num3)
				{
					throttleInput = num;
					brakeInput = num2;
				}
				else if (num2 > num4)
				{
					throttleInput = 0f - num2;
					brakeInput = 0f;
				}
				else if (num > num4)
				{
					if (target.speed < 0f - num3)
					{
						throttleInput = 0f;
						brakeInput = num;
					}
					else
					{
						throttleInput = num;
						brakeInput = 0f;
					}
				}
			}
			else if (!VitaInput.GetKey(KeyCode.LeftControl) && !VitaInput.GetKey(KeyCode.RightControl))
			{
				throttleInput = num;
				brakeInput = num2;
			}
			else
			{
				throttleInput = 0f - num2;
				brakeInput = 0f;
			}
			target.steerInput = steerInput;
			target.throttleInput = throttleInput;
			target.brakeInput = brakeInput;
			target.handbrakeInput = handbrakeInput;
			if (m_doReset)
			{
				target.ResetVehicle();
				m_doReset = false;
			}
		}
	}
}
