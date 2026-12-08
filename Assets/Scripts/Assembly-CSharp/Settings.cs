using UnityEngine;

public class Settings : bs
{
	public class CarPhys
	{
		public bool useTractionV4;

		public bool useTractionV5;

		public bool useTractionV6;

		public float supression = 6000f;

		public float supression2 = 9000f;

		public float magLimit = 10f;

		public float lerpMove = 3f;

		public float lerpRot = 3f;

		public float nitroForce = 10f;

		public float colV2Factor = 1f;
	}

	public bool old;

	public int photonVersion = 2;

	public ServSettings serv;

	public CarPhys carPhys;

	public bool haveCar;

	public bool release;

	public int version = 8;

	[SerializeField]
	[HideInInspector]
	private int _mpVersion = 10;

	public bool megaLife;

	public GameType gameType;

	public float lerpMove = 3f;

	public float lerpRot = 3f;

	public bool offline;

	public float nitroForce = 40f;

	public bool m_isDebug;

	public bool enableGuiEdit;

	public bool useLan;

	public bool disableTranslate;

	public bool androidTest;

	public bool oldServer;

	public TextAsset[] assetDictionaries;

	public int androidMapVersion;

	public int MapVersion;

	public string versionDate;

	public string[] appIds;

	public string settingsTxt;

	public bool fastLoad;

	public bool disablePool;

	public int mpVersion
	{
		get
		{
			return 10;
		}
		set
		{
			_mpVersion = 10;
		}
	}

	public bool free => true;

	public bool disPlayerPrefs2 => fastLoad;

	private void Awake()
	{
		_mpVersion = 10;
	}

	public void InitSettings()
	{
		_mpVersion = 10;
		if (!Application.isEditor)
		{
			haveCar = (disablePool = (oldServer = (androidTest = (disableTranslate = (useLan = (m_isDebug = false))))));
		}
		if (!bs.isDebug)
		{
			megaLife = (fastLoad = false);
		}
		bs.android = androidTest || Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.WP8Player || Application.platform == RuntimePlatform.IPhonePlayer;
	}
}
