using UnityEngine;

public class CarMain : Base
{
	public CarControl[] Cars;

	public int startupCar;

	public CameraControl MainCamera;

	public Light MainLight;

	public bool reverseRequiresstop;

	public Rigidbody Payload;

	public float slowTime = 0.25f;

	public bool showHelp;

	public bool guiEnabled = true;

	public GUIStyle BigTextStyle;

	public GUIStyle TextStyle;

	public GUIStyle BoxStyle;

	public GUISkin guiSkin;

	private int m_currentCar;

	private CarControl m_Car;

	private CarTelemetry m_CarTelemetry;

	private CarSettings m_CarSettings;

	private CarCameras m_CarCameras;

	internal CarSound m_CarSound;

	private bool m_bBrakeRelease;

	private static float GEARSPEEDMIN = 0.2f;

	public CarControl getSelectedCar()
	{
		return Cars[m_currentCar];
	}

	private void Start()
	{
		m_CarTelemetry = GetComponent<CarTelemetry>();
		m_currentCar = startupCar;
		if (m_currentCar >= Cars.Length)
		{
			m_currentCar = Cars.Length - 1;
		}
		for (int i = 0; i < Cars.Length; i++)
		{
			DisableCar(Cars[i]);
		}
		SelectCar(Cars[m_currentCar]);
	}

	private void Update()
	{
		if (!m_CarSettings.externalInput)
		{
			m_bBrakeRelease = SendInput(m_Car, reverseRequiresstop, m_bBrakeRelease);
		}
		bool flag = VitaInput.GetKey(KeyCode.LeftShift) || VitaInput.GetKey(KeyCode.RightShift);
		if (VitaInput.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
		}
		if (VitaInput.GetKeyDown(KeyCode.P))
		{
			Debug.Break();
		}
		if (VitaInput.GetKeyDown(KeyCode.T))
		{
			if (Time.timeScale < 1f)
			{
				Time.timeScale = 1f;
			}
			else
			{
				Time.timeScale = slowTime;
			}
		}
		if (VitaInput.GetKeyDown(KeyCode.E) && (bool)Payload)
		{
			Payload.GetComponent<Rigidbody>().AddForce(new Vector3(0f, 6f, 0f), ForceMode.VelocityChange);
		}
		if (VitaInput.GetKeyDown(KeyCode.R) && !flag)
		{
			Application.LoadLevel(0);
		}
		if (VitaInput.GetKeyDown(KeyCode.PageUp))
		{
			SwitchCar(-1);
		}
		if (VitaInput.GetKeyDown(KeyCode.PageDown))
		{
			SwitchCar(1);
		}
		if (VitaInput.GetKeyDown(KeyCode.Return))
		{
			m_Car.rigidbody.velocity = Vector3.zero;
			m_Car.rigidbody.angularVelocity = Vector3.zero;
			m_Car.transform.localEulerAngles = new Vector3(0f, m_Car.transform.localEulerAngles.y, 0f);
			m_Car.transform.position += new Vector3(0f, 1.6f, 0f);
		}
		if (VitaInput.GetKeyDown(KeyCode.R) && flag)
		{
			CarDamage component = m_Car.GetComponent<CarDamage>();
			if ((bool)component)
			{
				component.meshTest.Reset(local: true);
			}
		}
		if (VitaInput.GetKeyDown(KeyCode.Alpha1))
		{
			m_CarSettings.abs = !m_CarSettings.abs;
		}
		if (VitaInput.GetKeyDown(KeyCode.Alpha2))
		{
			m_CarSettings.tc = !m_CarSettings.tc;
		}
		if (VitaInput.GetKeyDown(KeyCode.Alpha3))
		{
			m_CarSettings.esp = !m_CarSettings.esp;
		}
		if (VitaInput.GetKeyDown(KeyCode.Alpha4))
		{
			m_CarSettings.tractionAxle++;
		}
		if (VitaInput.GetKeyDown(KeyCode.Alpha5))
		{
			m_CarSettings.stabilizerMode++;
		}
		if (VitaInput.GetKeyDown(KeyCode.I))
		{
			m_CarSettings.externalInput = !m_CarSettings.externalInput;
		}
		// On PSP2 Cross is the accelerator; VitaInput aliases C to Cross.
		// Camera cycling is handled once from Game.Update on Triangle.
		if (Application.platform != RuntimePlatform.PSP2 && VitaInput.GetKeyDown(KeyCode.C))
		{
			MainCamera.Next();
		}
		if (VitaInput.GetKeyDown(KeyCode.F1))
		{
			MainCamera.SwitchTo(0);
		}
		if (VitaInput.GetKeyDown(KeyCode.F2))
		{
			MainCamera.SwitchTo(1);
		}
		if (VitaInput.GetKeyDown(KeyCode.F3))
		{
			MainCamera.SwitchTo(2);
		}
		if (VitaInput.GetKeyDown(KeyCode.F4))
		{
			MainCamera.SwitchTo(3);
		}
		if (VitaInput.GetKeyDown(KeyCode.F5))
		{
			MainCamera.SwitchTo(4);
		}
		if (VitaInput.GetKeyDown(KeyCode.F6))
		{
			MainCamera.SwitchTo(5);
		}
		if (VitaInput.GetKeyDown(KeyCode.M))
		{
			MainCamera.ToggleMap();
		}
		if (VitaInput.GetKeyDown(KeyCode.V))
		{
			m_CarCameras.Next();
		}
		if (VitaInput.GetKeyDown(KeyCode.N))
		{
			MainCamera.showMirrors = !MainCamera.showMirrors;
		}
		if ((bool)m_CarTelemetry && VitaInput.GetKeyDown(KeyCode.B))
		{
			if (!flag)
			{
				m_CarTelemetry.Enabled = !m_CarTelemetry.Enabled;
			}
			else
			{
				m_CarTelemetry.Curves = !m_CarTelemetry.Curves;
			}
		}
		if (VitaInput.GetKeyDown(KeyCode.H) || VitaInput.GetKeyDown(KeyCode.Escape))
		{
			showHelp = !showHelp;
		}
		if (VitaInput.GetKeyDown(KeyCode.F12))
		{
			if (MainLight.GetComponent<Light>().shadows != LightShadows.None)
			{
				MainLight.GetComponent<Light>().shadows = LightShadows.None;
				MainCamera.enableImageEffects = false;
			}
			else
			{
				MainLight.GetComponent<Light>().shadows = LightShadows.Soft;
				MainCamera.enableImageEffects = true;
			}
		}
	}

	private void SwitchCar(int iDir)
	{
		if (Cars.Length >= 2)
		{
			DisableCar(Cars[m_currentCar]);
			m_currentCar += (int)Mathf.Sign(iDir);
			if (m_currentCar < 0)
			{
				m_currentCar = Cars.Length - 1;
			}
			else if (m_currentCar >= Cars.Length)
			{
				m_currentCar = 0;
			}
			SelectCar(Cars[m_currentCar]);
		}
	}

	private void DisableCar(CarControl Car)
	{
		Car.GetComponent<CarCameras>().showFixedCams = false;
		Car.motorInput = 0f;
		Car.brakeInput = 1f;
		CarSettings component = Car.GetComponent<CarSettings>();
		if ((bool)component)
		{
			component.bypassABS = true;
		}
		Car.readUserInput = false;
	}

	private void SelectCar(CarControl Car)
	{
		if ((bool)m_Car)
		{
			MainCamera.Target2 = m_CarCameras.CameraLookAtPoint;
		}
		m_Car = Car;
		m_CarSettings = m_Car.GetComponent<CarSettings>();
		m_CarCameras = m_Car.GetComponent<CarCameras>();
		m_CarSound = m_Car.GetComponent<CarSound>();
		MainCamera.Target = m_Car.transform;
		m_CarCameras.showFixedCams = true;
		m_CarSettings.bypassABS = false;
		if ((bool)m_CarTelemetry)
		{
			m_CarTelemetry.Target = Car;
		}
	}

	public static bool SendInput(CarControl Car, bool reverseRequiresStop, bool brakeRelease)
	{
		float steerInput = Mathf.Clamp(VitaInput.GetAxis("Horizontal"), -1f, 1f);
		float num = Mathf.Clamp(VitaInput.GetAxis("Vertical"), 0f, 1f);
		float num2 = -1f * Mathf.Clamp(VitaInput.GetAxis("Vertical"), -1f, 0f);
		float handbrakeInput = Mathf.Clamp(VitaInput.GetAxis("Jump"), 0f, 1f);
		float num3 = Vector3.Dot(Car.rigidbody.velocity, Car.transform.forward);
		float num4 = Vector3.Dot(Car.rigidbody.velocity, Car.transform.right);
		float magnitude = Car.rigidbody.angularVelocity.magnitude;
		float num5 = num3 * num3;
		num4 *= num4;
		float motorInput = 0f;
		float num6 = 0f;
		if (reverseRequiresStop)
		{
			if (num5 < GEARSPEEDMIN && num == 0f && num2 == 0f)
			{
				brakeRelease = true;
				Car.gearInput = 0;
			}
			if (brakeRelease)
			{
				if (num5 < GEARSPEEDMIN)
				{
					if (num2 > 0f)
					{
						Car.gearInput = -1;
					}
					if (num > 0f)
					{
						Car.gearInput = 1;
					}
				}
				else if (num4 < GEARSPEEDMIN && magnitude < GEARSPEEDMIN)
				{
					if (num3 > 0f && Car.gearInput <= 0 && (num > 0f || num2 > 0f))
					{
						Car.gearInput = 1;
					}
					if (num3 < 0f && Car.gearInput >= 0 && (num > 0f || num2 > 0f))
					{
						Car.gearInput = -1;
					}
				}
			}
			if (Car.gearInput < 0)
			{
				motorInput = num2;
				num6 = num;
			}
			else
			{
				motorInput = num;
				num6 = num2;
			}
			if (num6 > 0f)
			{
				brakeRelease = false;
			}
		}
		else
		{
			if (num3 > GEARSPEEDMIN)
			{
				Car.gearInput = 1;
				motorInput = num;
				num6 = num2;
			}
			else if (num3 <= GEARSPEEDMIN && num2 > GEARSPEEDMIN)
			{
				Car.gearInput = -1;
				motorInput = num2;
				num6 = 0f;
			}
			else if (num > GEARSPEEDMIN && num2 <= 0f)
			{
				Car.gearInput = 1;
				motorInput = num;
				num6 = 0f;
			}
			else if (num > GEARSPEEDMIN)
			{
				Car.gearInput = 1;
			}
			else if (num2 > GEARSPEEDMIN)
			{
				Car.gearInput = -1;
			}
			else
			{
				Car.gearInput = 0;
			}
			brakeRelease = false;
		}
		Car.steerInput = steerInput;
		Car.motorInput = motorInput;
		Car.brakeInput = num6;
		Car.handbrakeInput = handbrakeInput;
		return brakeRelease;
	}

	private Rect ScrRect(float x, float y, float wd, float ht)
	{
		return new Rect(x * (float)Screen.width, y * (float)Screen.height, wd * (float)Screen.width, ht * (float)Screen.height);
	}

	private void GUIBoxedText(Rect pos, string text, GUIStyle textStyle, Color textColor)
	{
		GUI.Box(pos, string.Empty);
		Color textColor2 = textStyle.normal.textColor;
		textStyle.normal.textColor = textColor;
		GUI.Label(pos, text, textStyle);
		textStyle.normal.textColor = textColor2;
	}
}
