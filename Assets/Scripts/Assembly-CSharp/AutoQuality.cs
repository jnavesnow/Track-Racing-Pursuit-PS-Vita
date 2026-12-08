using UnityEngine;

public class AutoQuality : GuiClasses
{
	internal float fps;

	internal bool stop;

	public bool? m_autoQuality;

	public int? m_globalQuality;

	public int? m_quality;

	public int? m_textureQuality;

	public int? m_graphQuality;

	public int? m_physQuality;

	public int? m_destrQuality;

	public bool? m_skidmarks;

	public float? m_drawDistance;

	public bool? m_particles;

	public bool? m_motionblur;

	private bool safeMode;

	internal float fixedDeltaTime = 0.005f;

	public bool autoQuality
	{
		get
		{
			bool? flag = m_autoQuality;
			if (flag.HasValue)
			{
				return flag.Value;
			}
			bool? flag2 = (m_autoQuality = PlayerPrefsGetBool("autoQuality2", b: true));
			return flag2.Value;
		}
		set
		{
			bool? flag = (m_autoQuality = value);
			PlayerPrefsSetBool("autoQuality2", flag.Value);
		}
	}

	public int globalQuality
	{
		get
		{
			int? num = m_globalQuality;
			if (num.HasValue)
			{
				return num.Value;
			}
			int? num2 = (m_globalQuality = PlayerPrefs.GetInt("globalQuality", 2));
			return num2.Value;
		}
		set
		{
			int? num = (m_globalQuality = value);
			PlayerPrefs.SetInt("globalQuality", num.Value);
		}
	}

	public int quality
	{
		get
		{
			int? num = m_quality;
			if (num.HasValue)
			{
				return num.Value;
			}
			int? num2 = (m_quality = PlayerPrefs.GetInt("quality3", (!bs.android) ? Q2.High : Q2.Low));
			return num2.Value;
		}
		set
		{
			int? num = (m_quality = value);
			PlayerPrefs.SetInt("quality3", num.Value);
		}
	}

	public int textureQuality
	{
		get
		{
			int? num = m_textureQuality;
			if (num.HasValue)
			{
				return num.Value;
			}
			int? num2 = (m_textureQuality = PlayerPrefs.GetInt("textureQuality", 2));
			return num2.Value;
		}
		set
		{
			int? num = (m_textureQuality = value);
			PlayerPrefs.SetInt("textureQuality", num.Value);
		}
	}

	public int graphQuality
	{
		get
		{
			int? num = m_graphQuality;
			if (num.HasValue)
			{
				return num.Value;
			}
			int? num2 = (m_graphQuality = PlayerPrefs.GetInt("graphQuality", 2));
			return num2.Value;
		}
		set
		{
			int? num = (m_graphQuality = value);
			PlayerPrefs.SetInt("graphQuality", num.Value);
		}
	}

	public int physQuality
	{
		get
		{
			int? num = m_physQuality;
			if (num.HasValue)
			{
				return num.Value;
			}
			int? num2 = (m_physQuality = PlayerPrefs.GetInt("physQuality", 2));
			return num2.Value;
		}
		set
		{
			int? num = (m_physQuality = value);
			PlayerPrefs.SetInt("physQuality", num.Value);
		}
	}

	public int destrQuality
	{
		get
		{
			int? num = m_destrQuality;
			if (num.HasValue)
			{
				return num.Value;
			}
			int? num2 = (m_destrQuality = PlayerPrefs.GetInt("destrQuality", 2));
			return num2.Value;
		}
		set
		{
			int? num = (m_destrQuality = value);
			PlayerPrefs.SetInt("destrQuality", num.Value);
		}
	}

	public bool skidmarks
	{
		get
		{
			bool? flag = m_skidmarks;
			if (flag.HasValue)
			{
				return flag.Value;
			}
			bool? flag2 = (m_skidmarks = PlayerPrefsGetBool("skidmarks", b: true));
			return flag2.Value;
		}
		set
		{
			bool? flag = (m_skidmarks = value);
			PlayerPrefsSetBool("skidmarks", flag.Value);
		}
	}

	public float drawDistance
	{
		get
		{
			float? num = m_drawDistance;
			if (num.HasValue)
			{
				return num.Value;
			}
			float fallback = (Application.platform == RuntimePlatform.PSP2) ? 300f : 600f;
			float value = PlayerPrefs.GetFloat("drawDistance", fallback);
			if (Application.platform == RuntimePlatform.PSP2)
			{
				value = Mathf.Min(value, 300f);
			}
			float? num2 = (m_drawDistance = value);
			return num2.Value;
		}
		set
		{
			float? num = (m_drawDistance = value);
			PlayerPrefs.SetFloat("drawDistance", num.Value);
		}
	}

	public bool particles
	{
		get
		{
			bool? flag = m_particles;
			if (flag.HasValue)
			{
				return flag.Value;
			}
			bool? flag2 = (m_particles = PlayerPrefsGetBool("particles", b: true));
			return flag2.Value;
		}
		set
		{
			bool? flag = (m_particles = value);
			PlayerPrefsSetBool("particles", flag.Value);
		}
	}

	public bool motionblur
	{
		get
		{
			bool? flag = m_motionblur;
			if (flag.HasValue)
			{
				return flag.Value;
			}
			bool? flag2 = (m_motionblur = PlayerPrefsGetBool("motionblur", b: true));
			return flag2.Value;
		}
		set
		{
			bool? flag = (m_motionblur = value);
			PlayerPrefsSetBool("motionblur", flag.Value);
		}
	}

	public void OnLevelWasLoaded2()
	{
		if (autoQuality)
		{
			SetQuality(Q2.Low);
		}
		else
		{
			UpdateQuality();
		}
		stop = !autoQuality;
		base.enabled = true;
		fps = 0f;
	}

	public void Awake()
	{
		MonoBehaviour.print("AutoQUality Awake " + base.enabled);
		QualitySettings.vSyncCount = (Application.isEditor ? 1 : (-1));
	}

	public void Update()
	{
		if (KeyDebug(KeyCode.L))
		{
			QualitySettings.vSyncCount = -1;
			Application.targetFrameRate = 10;
		}
		if (bs._Loader.deltaTime != 0f)
		{
			fps = Mathf.Lerp(fps, 1f / bs._Loader.deltaTime, (!(bs._Loader.deltaTime * (1f / bs._Loader.deltaTime) > fps)) ? 0.01f : 1f);
		}
		bs.LogScreen((!bs.isDebug) ? Mathf.Round(1f / bs._Loader.deltaTime) : fps);
		if (!stop && fps > 40f && autoQuality && globalQuality < ((!bs.android) ? Q2.High : Q2.normal))
		{
			SetQuality(globalQuality + 1);
		}
		if (fps < 35f && globalQuality > Q2.Low && autoQuality)
		{
			SetQuality(globalQuality - 1);
			MonoBehaviour.print("Auto quality stop");
			stop = true;
		}
	}

	public void DrawSetQuality()
	{
		bs.win.SetupWindow(500f, 500f);
		Label("Graphics Quality", "label");
		safeMode = Toggle(safeMode, "Safe Mode");
		GUI.enabled = !safeMode;
		Label("Quality Preset");
		GUILayout.BeginHorizontal();
		bool changed = false;
		autoQuality = GlowButton("Auto", autoQuality) || autoQuality;
		int num = ((!autoQuality) ? globalQuality : (-1));
		int num2 = Toolbar(num, (!bs.android) ? new string[4] { "Lowest", "Low", "normal", "High" } : new string[4] { "Normal", "High", "Ultra", null }, false, false, 99, -1, false);
		GUILayout.EndHorizontal();
		graphQuality = Toolbar(graphQuality, new string[3] { "low", "Normal", "high" }, ref changed, "Shader Quality");
		quality = Toolbar(quality, new string[4] { "lowest", "low", "normal", "high" }, ref changed, "Game Quality");
		destrQuality = Toolbar(destrQuality, new string[3] { "Off", "normal", "high" }, true, false, 99, -1, true, "Destruction Quality");
		physQuality = Toolbar(physQuality, new string[3] { "low", "normal", "high" }, ref changed, "Physics Quality");
		textureQuality = Toolbar(textureQuality, new string[3] { "low", "normal", "high" }, ref changed, "Texture Quality");
		skidmarks = Toggle(skidmarks, "SkidMarks", ref changed);
		particles = Toggle(particles, "particles", ref changed);
		motionblur = Toggle(motionblur, "motionblur ", ref changed);
		GUILayout.BeginHorizontal();
		if (Button("Smaller Resolution"))
		{
			Screen.SetResolution(Screen.currentResolution.width / 2, Screen.currentResolution.height / 2, fullscreen: true);
		}
		if (Button("Bigger Resolution"))
		{
			Screen.SetResolution(Screen.currentResolution.width * 2, Screen.currentResolution.height * 2, fullscreen: true);
		}
		GUILayout.EndHorizontal();
		float num3 = HorizontalSlider("Draw Distance", drawDistance, 0f, 1000f);
		if (num3 != drawDistance)
		{
			changed = true;
		}
		drawDistance = num3;
		if (num != num2 && num2 != -1)
		{
			autoQuality = false;
			SetQuality(num2);
		}
		else if (changed)
		{
			UpdateQuality();
		}
		GUI.enabled = true;
	}

	public void SetQuality(int q)
	{
		globalQuality = Mathf.Clamp(q, Q2.min, Q2.max);
		bool flag = globalQuality >= Q2.High;
		bool flag2 = globalQuality >= Q2.normal;
		bool flag3 = globalQuality <= Q2.Low;
		bool flag4 = globalQuality == Q2.Lowest;
		quality = Mathf.Clamp((!bs.android) ? (globalQuality + 1) : (globalQuality - 1), Q2.min, Q2.max);
		physQuality = ((!bs.android) ? (flag4 ? 1 : 2) : ((!flag4) ? (flag3 ? 1 : 2) : 0));
		destrQuality = ((!bs.android) ? (flag4 ? 1 : 2) : ((!flag4) ? ((globalQuality <= Q2.normal) ? 1 : 2) : 0));
		graphQuality = (flag ? 2 : (flag2 ? ((!bs.android) ? 1 : 2) : 0));
		textureQuality = 2;
		skidmarks = !flag4;
		particles = !flag4;
		motionblur = !((!bs.android) ? flag4 : flag3);
		drawDistance = (Application.platform == RuntimePlatform.PSP2) ? 300f : 600f;
		UpdateQuality();
	}

	private void UpdateQuality()
	{
		if (safeMode)
		{
			return;
		}
		if (Application.isEditor)
		{
			MonoBehaviour.print("SetQualit " + globalQuality);
		}
		RenderSettings.fog = particles;
		if (Application.platform == RuntimePlatform.PSP2)
		{
			RenderSettings.fogMode = FogMode.ExponentialSquared;
			RenderSettings.fogDensity = 0.0035f;
		}
		if (bs.android)
		{
			QualitySettings.anisotropicFiltering = ((textureQuality == 2) ? AnisotropicFiltering.ForceEnable : ((textureQuality == 1) ? AnisotropicFiltering.Enable : AnisotropicFiltering.Disable));
			QualitySettings.masterTextureLimit = ((textureQuality < 1) ? 1 : 0);
			QualitySettings.shadowDistance = ((graphQuality > 1) ? 30 : 0);
		}
		else
		{
			int qualityLevel = (textureQuality == 2) ? 5 : ((textureQuality == 1) ? ((!bs.android) ? 3 : 2) : 0);
			if (Application.platform == RuntimePlatform.PSP2)
			{
				qualityLevel = 1;
			}
			QualitySettings.SetQualityLevel(qualityLevel, bs._Game == null);
		}
		bs[] array = Object.FindObjectsOfType<bs>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnQualityChanged();
		}
		Object[] array2 = Object.FindObjectsOfType(typeof(AmplifyMotionEffect));
		for (int j = 0; j < array2.Length; j++)
		{
			((MonoBehaviour)array2[j]).enabled = motionblur;
		}
		if ((bool)bs._Game)
		{
			bool psp2 = Application.platform == RuntimePlatform.PSP2;
			bs._Game.MainCamera.enableImageEffects = psp2 ? false : graphQuality >= 1;
			bs._Game.skidmarks.gameObject.SetActive(skidmarks);
			Camera[] allCameras = Camera.allCameras;
			foreach (Camera camera in allCameras)
			{
				camera.renderingPath = psp2 ? RenderingPath.VertexLit : ((graphQuality >= 1) ? RenderingPath.DeferredLighting : RenderingPath.VertexLit);
				if (psp2)
				{
					camera.farClipPlane = Mathf.Min(camera.farClipPlane, drawDistance);
				}
				else if (camera == Camera.main)
				{
					camera.farClipPlane = drawDistance;
				}
			}
		}
		Time.fixedDeltaTime = ((physQuality >= 2) ? 0.02f : ((physQuality != 1) ? 0.07f : 0.04f));
	}

	private bool PlayerPrefsGetBool(string a, bool b)
	{
		return PlayerPrefs.GetInt(a, b ? 1 : 0) == 1;
	}

	private void PlayerPrefsSetBool(string a, bool b)
	{
		PlayerPrefs.SetInt(a, b ? 1 : 0);
	}
}

