using UnityEngine;

namespace EVP
{
	public class VehicleTelemetry : MonoBehaviour
	{
		public enum DataMode
		{
			TireSlipAndForce = 0,
			GroundMaterial = 1
		}

		public VehicleController target;

		public DataMode dataMode;

		public Font font;

		public KeyCode toggleKey = KeyCode.Y;

		public bool show = true;

		public bool gizmos;

		public bool gizmosAtPhysicsPos;

		private string m_telemetryText = "";

		private GUIStyle m_style = new GUIStyle();

		private void OnEnable()
		{
			m_style.font = font;
			m_style.fontSize = 10;
			m_style.normal.textColor = Color.white;
			if (target == null)
			{
				target = GetComponent<VehicleController>();
			}
		}

		private void Update()
		{
			if (target != null && show)
			{
				m_telemetryText = DoTelemetry();
			}
			if (target != null && gizmos)
			{
				DrawGizmos();
			}
			if (!VitaInput.GetKeyDown(toggleKey))
			{
				return;
			}
			if (VitaInput.GetKey(KeyCode.LeftShift) || VitaInput.GetKey(KeyCode.RightShift))
			{
				dataMode++;
				if (dataMode > DataMode.GroundMaterial)
				{
					dataMode = DataMode.TireSlipAndForce;
				}
			}
			else
			{
				show = !show;
			}
		}

		private void OnGUI()
		{
			if (target != null && show)
			{
				GUI.Box(new Rect(8f, 8f, 545f, 180f), "Telemetry");
				GUI.Label(new Rect(16f, 28f, 400f, 270f), m_telemetryText, m_style);
			}
		}

		private string DoTelemetry()
		{
			string text = $"V: {target.speed,5:0.0} m/s  {target.speed * 3.6f,5:0.0} km/h {target.speed * 2.237f,5:0.0} mph  {target.speedAngle,5:0.0}º\n\n";
			float suspensionForce = 0f;
			WheelData[] wheelData = target.wheelData;
			foreach (WheelData wd in wheelData)
			{
				text += GetWheelTelemetry(wd, ref suspensionForce);
			}
			text += $"\n     ΣF:{suspensionForce,6:0.}  Perceived mass:{(0f - suspensionForce) / Physics.gravity.y,7:0.0}\n                Rigidbody mass:{target.cachedRigidbody.mass,7:0.0}\n";
			VehicleAudio component = target.GetComponent<VehicleAudio>();
			if (component != null)
			{
				text += $"\nAudio gear/rpm:{component.simulatedGear,2:0.} {component.simulatedEngineRpm,5:0.}";
			}
			VehicleDamage component2 = target.GetComponent<VehicleDamage>();
			if (component2 != null)
			{
				text += string.Format("\nDamage mesh/collider/node:{0,5:0.00} {1,4:0.00} {2,4:0.00}  {3}", component2.meshDamage, component2.colliderDamage, component2.nodeDamage, component2.isRepairing ? "REPAIRING" : "");
			}
			if (target.debugText != "")
			{
				text = text + "\n\n" + target.debugText;
			}
			return text;
		}

		private string GetWheelTelemetry(WheelData wd, ref float suspensionForce)
		{
			bool flag = !(wd.collider.motorTorque > 0f);
			string text = string.Format("{0,-10}{1}{2,5:0.} rpm  ", wd.collider.gameObject.name, flag ? "×" : ":", wd.angularVelocity * VehicleController.WToRpm);
			if (wd.grounded)
			{
				text += $"C:{wd.suspensionCompression,5:0.00}  ";
				switch (dataMode)
				{
				case DataMode.TireSlipAndForce:
					text += $"F:{wd.downforce,5:0.}  ";
					text += $"Sx:{wd.tireSlip.x,6:0.00} Sy:{wd.tireSlip.y,6:0.00} ";
					text += $"Fx:{wd.tireForce.x,5:0.} Fy:{wd.tireForce.y,5:0.}  ";
					break;
				case DataMode.GroundMaterial:
					text += $"F:{wd.downforceRatio,4:0.0} %  ";
					text += $"Slip:{wd.combinedTireSlip,4:0.0}  ";
					if (wd.groundMaterial != null)
					{
						text += string.Format("Grip:{0,4:0.0} Drag:{1,4:0.0}  [{2}]", wd.groundMaterial.grip, wd.groundMaterial.drag, (wd.groundMaterial.physicMaterial != null) ? wd.groundMaterial.physicMaterial.name : "no mat");
					}
					break;
				}
				suspensionForce += wd.hit.force;
			}
			else
			{
				text += $"C: 0.--  ";
			}
			return text + "\n";
		}

		private void DrawGizmos()
		{
			CommonTools.DrawCrossMark(target.cachedTransform.TransformPoint(target.cachedRigidbody.centerOfMass), target.cachedTransform, Color.white);
			WheelData[] wheelData = target.wheelData;
			foreach (WheelData wd in wheelData)
			{
				DrawWheelGizmos(wd);
			}
		}

		private void DrawWheelGizmos(WheelData wd)
		{
			RaycastHit hitInfo = default(RaycastHit);
			bool flag;
			if (gizmosAtPhysicsPos)
			{
				flag = wd.grounded;
				hitInfo.point = wd.hit.point;
				hitInfo.normal = wd.hit.normal;
			}
			else
			{
				bool flag2 = Physics.Raycast(wd.transform.TransformPoint(wd.collider.center), -wd.transform.up, out hitInfo, wd.collider.suspensionDistance + wd.collider.radius, -5);
				flag = wd.grounded && flag2;
			}
			if (flag)
			{
				Debug.DrawLine(hitInfo.point, hitInfo.point + wd.transform.up * (wd.downforce / 10000f), (wd.suspensionCompression > 0.99f) ? Color.magenta : Color.white);
				CommonTools.DrawCrossMark(wd.transform.position, wd.transform, Color.Lerp(Color.green, Color.gray, 0.5f));
				Vector3 sidewaysForceAppPoint = target.GetSidewaysForceAppPoint(wd, hitInfo.point);
				CommonTools.DrawCrossMark(sidewaysForceAppPoint, wd.transform, Color.Lerp(Color.yellow, Color.gray, 0.5f));
				Vector3 val = wd.hit.forwardDir * wd.tireForce.y + wd.hit.sidewaysDir * wd.tireForce.x;
				Debug.DrawLine(sidewaysForceAppPoint, sidewaysForceAppPoint + CommonTools.Lin2Log(val) * 0.1f, Color.green);
				Vector3 val2 = wd.hit.forwardDir * wd.tireSlip.y + wd.hit.sidewaysDir * wd.tireSlip.x;
				Debug.DrawLine(hitInfo.point, hitInfo.point + CommonTools.Lin2Log(val2) * 0.5f, Color.cyan);
			}
		}
	}
}
