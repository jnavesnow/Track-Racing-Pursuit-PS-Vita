using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CarTest : MonoBehaviour
{
	public Transform StartPoint;

	public float SideTestVelocity = 20f;

	public bool PauseOnTest;

	public bool RecordValues;

	public bool WriteFile;

	public bool StopRecordAt1;

	public bool ServiceMode;

	public bool FreezeRotation;

	public GUIStyle Style = new GUIStyle();

	private CarMain m_CarMain;

	private CarControl m_Car;

	private WheelCollider m_Wheel;

	private float m_lastSpeed;

	private float m_lastSpeedLat;

	private float m_speed;

	private float m_accel;

	private float m_speedLat;

	private float m_accelLat;

	private float m_maxSpeed;

	private float m_maxAccel;

	private float m_maxSpeedLat;

	private float m_maxAccelLat;

	private float m_forwardSlope;

	private float m_sidewaysSlope;

	private Vector2 m_sidewaysFrictionPeak = new Vector2(1f, 1f);

	private Vector2 m_sidewaysFrictionMax = new Vector2(1f, 1f);

	private string m_sDescription;

	private bool m_bRecording;

	private List<float> m_recValues = new List<float>();

	private float m_slip10Value;

	private GUICanvas m_Graph;

	private bool m_bShowGraph;

	private void RestartValues()
	{
		m_lastSpeed = 0f;
		m_lastSpeedLat = 0f;
		m_maxSpeed = 0f;
		m_maxAccel = 0f;
		m_maxSpeedLat = 0f;
		m_maxAccelLat = 0f;
	}

	private void CreateGraph(float rangeX, float rangeY)
	{
		m_Graph = new GUICanvas(512, 256, rangeX, rangeY);
		m_Graph.SetAlpha(0.7f);
		m_Graph.Clear(Color.black);
		m_Graph.Grid(1f, 2f, new Color(0f, 0.2f, 0f));
		for (int i = 10; (float)i < rangeY; i += 10)
		{
			m_Graph.LineH(i, new Color(0f, 0.5f, 0f));
		}
		m_Graph.Save();
	}

	private void Start()
	{
		m_CarMain = GetComponent<CarMain>();
		CreateGraph(SideTestVelocity, m_sidewaysFrictionPeak.y * 1.5f);
	}

	private void Update()
	{
		if (VitaInput.GetKeyDown(KeyCode.Alpha8))
		{
			m_Car.rigidbody.AddForce(-m_Car.rigidbody.velocity, ForceMode.VelocityChange);
			m_Car.rigidbody.AddTorque(-m_Car.rigidbody.angularVelocity, ForceMode.VelocityChange);
			m_Car.rigidbody.MovePosition(StartPoint.position);
			m_Car.rigidbody.MoveRotation(StartPoint.rotation);
			StopRecording();
			RestartValues();
		}
		if (VitaInput.GetKeyDown(KeyCode.Alpha9))
		{
			m_Car.rigidbody.AddForce(SideTestVelocity * m_Car.transform.right, ForceMode.VelocityChange);
			if (PauseOnTest)
			{
				Debug.Break();
			}
			if (RecordValues)
			{
				StartRecording();
			}
		}
		if (VitaInput.GetKeyDown(KeyCode.Alpha0))
		{
			StopRecording();
		}
		if (VitaInput.GetKeyDown(KeyCode.KeypadPlus))
		{
			m_Car.motorMax += 0.1f;
		}
		if (VitaInput.GetKeyDown(KeyCode.KeypadMinus))
		{
			m_Car.motorMax -= 0.1f;
		}
		if (VitaInput.GetKeyDown(KeyCode.KeypadMultiply))
		{
			m_Car.brakeMax += 0.1f;
		}
		if (VitaInput.GetKeyDown(KeyCode.KeypadDivide))
		{
			m_Car.brakeMax -= 0.1f;
		}
		if (VitaInput.GetKeyDown(KeyCode.Alpha7))
		{
			if (!m_bShowGraph)
			{
				CreateGraph(SideTestVelocity, m_sidewaysFrictionPeak.y * 1.5f);
				UpdateGraph();
			}
			m_bShowGraph = !m_bShowGraph;
		}
	}

	private void UpdateGraph()
	{
		m_Graph.Restore();
		if (m_recValues.Count > 0)
		{
			m_Graph.Line(new Vector2(0f, m_sidewaysFrictionPeak.y), m_sidewaysFrictionPeak, Color.gray);
			m_Graph.LineV(m_sidewaysFrictionPeak.x, Color.gray);
			m_Graph.LineV(m_sidewaysFrictionMax.x, Color.gray);
			CarWheelFriction.DrawFrictionCurve(m_Graph, CarWheelFriction.MCsideways, m_Car.SidewaysWheelFriction, Color.gray);
			m_Graph.LineGraph(m_recValues.ToArray(), 3);
		}
	}

	private void SetServiceMode(CarControl Car, bool serviceMode, bool freezeRotation)
	{
		Car.serviceMode = serviceMode;
		Car.WheelFL.serviceMode = serviceMode;
		Car.WheelFR.serviceMode = serviceMode;
		Car.WheelRL.serviceMode = serviceMode;
		Car.WheelRR.serviceMode = serviceMode;
		CarSettings component = Car.GetComponent<CarSettings>();
		if ((bool)component)
		{
			component.serviceMode = ServiceMode;
		}
		Car.rigidbody.freezeRotation = freezeRotation;
	}

	private void OnDisable()
	{
		if ((bool)m_Car)
		{
			SetServiceMode(m_Car, serviceMode: false, freezeRotation: false);
		}
	}

	private void FixedUpdate()
	{
		CarControl selectedCar = m_CarMain.getSelectedCar();
		if (m_Car != selectedCar)
		{
			if ((bool)m_Car)
			{
				SetServiceMode(m_Car, serviceMode: false, freezeRotation: false);
			}
			StopRecording();
			RestartValues();
			m_Car = selectedCar;
			m_Wheel = m_Car.WheelRL.getWheelCollider();
		}
		m_sidewaysFrictionPeak = m_Car.WheelRL.getSidewaysPeak();
		m_sidewaysFrictionMax = m_Car.WheelRL.getSidewaysMax();
		SetServiceMode(m_Car, ServiceMode, FreezeRotation);
		m_speed = Mathf.Abs(Vector3.Dot(m_Car.rigidbody.velocity, m_Car.transform.forward));
		m_accel = Mathf.Abs((m_speed - m_lastSpeed) / Time.deltaTime);
		m_speedLat = Mathf.Abs(Vector3.Dot(m_Car.rigidbody.velocity, m_Car.transform.right));
		m_accelLat = Mathf.Abs((m_speedLat - m_lastSpeedLat) / Time.deltaTime);
		if (m_speed > m_maxSpeed)
		{
			m_maxSpeed = m_speed;
		}
		if (m_accel > m_maxAccel)
		{
			m_maxAccel = m_accel;
		}
		if (m_speedLat > m_maxSpeedLat)
		{
			m_maxSpeedLat = m_speedLat;
		}
		if (m_accelLat > m_maxAccelLat)
		{
			m_maxAccelLat = m_accelLat;
		}
		float num = ((!(m_accel < 0.1f)) ? m_accel : 0f);
		m_forwardSlope = 0f;
		m_sidewaysSlope = 0f;
		WheelHit hit = default(WheelHit);
		bool flag = false;
		if (m_Wheel.GetGroundHit(out hit))
		{
			if (Mathf.Abs(hit.forwardSlip) > 0.01f)
			{
				m_forwardSlope = m_accel / Mathf.Abs(hit.forwardSlip);
			}
			if (Mathf.Abs(hit.sidewaysSlip) > 0.01f)
			{
				m_sidewaysSlope = m_accelLat / Mathf.Abs(hit.sidewaysSlip);
			}
			flag = true;
			Mathf.Clamp01(hit.force / m_Wheel.suspensionSpring.spring);
		}
		m_sDescription = $"Spd:{m_speed,5:0.00} m/s  Acc:{m_accel,6:0.000} m/s2  Slp:{m_forwardSlope,6:0.000}\nLat:{m_speedLat,5:0.00} m/s  Acc:{m_accelLat,6:0.000} m/s2  Slp:{m_sidewaysSlope,6:0.000}\n";
		m_sDescription += $"Speed:{m_speed * 3.6f,6:0.0} km/h {m_speed * 2.237f,5:0.0} mph\nAccel:{27.777779f / num,4:0.0} s(0-100km/h) {26.821636f / num,4:0.0} s(0-60mph)\n";
		m_sDescription += $"\nPredicted sideways peak: ({m_sidewaysFrictionPeak.x:0.000}, {m_sidewaysFrictionPeak.y:0.000})\n";
		if (!m_bRecording && m_recValues.Count > 0 && m_slip10Value >= 0f)
		{
			m_sDescription += $"Magic Curve value: {m_slip10Value:0.000} for slope {m_Car.WheelRL.SidewaysWheelFriction.grip:0.}";
		}
		m_lastSpeed = m_speed;
		m_lastSpeedLat = m_speedLat;
		if (!m_bRecording)
		{
			return;
		}
		bool flag2 = false;
		m_sDescription += $"REC: {m_recValues.Count / 3}";
		if (flag)
		{
			m_recValues.Add(Mathf.Abs(hit.sidewaysSlip));
			m_recValues.Add(m_accelLat);
			m_recValues.Add(m_sidewaysSlope);
			if (m_recValues.Count / 3 > 10 && Mathf.Abs(hit.sidewaysSlip) < 0.1f)
			{
				flag2 = true;
			}
		}
		if (m_recValues.Count / 3 > 1000)
		{
			flag2 = true;
		}
		if (m_recValues.Count > 3)
		{
			int num2 = m_recValues.Count / 3 - 1;
			float num3 = m_recValues[num2 * 3];
			float num4 = m_recValues[num2 * 3 + 1];
			float num5 = m_recValues[(num2 - 1) * 3];
			float num6 = m_recValues[(num2 - 1) * 3 + 1];
			if (num5 >= 1f && num3 < 1f)
			{
				m_slip10Value = num4 + (num6 - num4) / (num5 - num3) * (1f - num3);
				if (StopRecordAt1)
				{
					flag2 = true;
				}
			}
		}
		if (flag2)
		{
			StopRecording();
		}
	}

	private void StartRecording()
	{
		m_slip10Value = -1f;
		m_recValues.Clear();
		m_bRecording = true;
	}

	private void StopRecording()
	{
		if (!m_bRecording)
		{
			return;
		}
		m_bRecording = false;
		if (m_recValues.Count < 3)
		{
			return;
		}
		while (m_recValues[0] <= 0.01f || m_recValues[0] > SideTestVelocity)
		{
			m_recValues.RemoveRange(0, 3);
		}
		if (m_recValues.Count < 3)
		{
			return;
		}
		while (m_recValues[(m_recValues.Count / 3 - 1) * 3] <= 0.01f || m_recValues[(m_recValues.Count / 3 - 1) * 3] > SideTestVelocity)
		{
			m_recValues.RemoveRange((m_recValues.Count / 3 - 1) * 3, 3);
		}
		if (m_bShowGraph)
		{
			CreateGraph(SideTestVelocity, m_sidewaysFrictionPeak.y * 1.5f);
			UpdateGraph();
		}
		if (WriteFile)
		{
			StreamWriter streamWriter = new StreamWriter("Telemetry.txt");
			if (m_slip10Value >= 0f)
			{
				streamWriter.WriteLine($"Total values: {m_recValues.Count / 3}");
				streamWriter.WriteLine($"Slip at 1.0: {m_slip10Value:0.000}");
			}
			for (int i = 0; i < m_recValues.Count / 3; i++)
			{
				streamWriter.WriteLine($"{m_recValues[i * 3]:0.000}\t{m_recValues[i * 3 + 1]:0.000}\t{m_recValues[i * 3 + 2]:0.000}");
			}
			streamWriter.Close();
		}
	}

	private void OnGUI()
	{
		GUI.Box(new Rect(8f, 230f, 325f, 125f), "Speed - Acceleration");
		GUI.Label(new Rect(16f, 258f, 340f, 200f), m_sDescription, Style);
		if (m_bShowGraph)
		{
			m_Graph.GUIDraw(450, 8);
		}
	}
}
