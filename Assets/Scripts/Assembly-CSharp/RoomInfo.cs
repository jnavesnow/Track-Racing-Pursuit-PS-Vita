using ExitGames.Client.Photon;

public class RoomInfo
{
	public int maxPlayers2 = 4;

	private bool? m_collFix;

	private GameType? m_gameType;

	private Hashtable customPropertiesField = new Hashtable();

	protected byte maxPlayersField;

	protected bool openField = true;

	protected bool visibleField = true;

	protected bool autoCleanUpField = PhotonNetwork.autoCleanUpPlayerObjects;

	protected string nameField;

	protected internal int masterClientIdField;

	public float matchTime
	{
		get
		{
			return (float)customProperties.TryGet("matchTime", 180f);
		}
		set
		{
			Set("matchTime", value);
		}
	}

	public float lifeDef
	{
		get
		{
			return (float)customProperties.TryGet("lifeDef", 100f);
		}
		set
		{
			Set("lifeDef", value);
		}
	}

	// Room-wide game speed (Time.timeScale for every player), set by the host.
	// Rooms without the property (older clients) run at 1x.
	public const float GameSpeedMin = 0.5f;

	public const float GameSpeedMax = 2f;

	public float gameSpeed
	{
		get
		{
			object value = customProperties.TryGet("speed", 1f);
			float speed = (value is float) ? ((float)value) : 1f;
			return UnityEngine.Mathf.Clamp(speed, GameSpeedMin, GameSpeedMax);
		}
		set
		{
			Set("speed", UnityEngine.Mathf.Clamp(value, GameSpeedMin, GameSpeedMax));
		}
	}

	public int version
	{
		get
		{
			return (int)customProperties.TryGet("version", 0);
		}
		set
		{
			Set("version", value);
		}
	}

	public bool android
	{
		get
		{
			return (bool)customProperties.TryGet("android", false);
		}
		set
		{
			Set("android", value);
		}
	}

	public bool privateRoom
	{
		get
		{
			return (bool)customProperties.TryGet("privateRoom", false);
		}
		set
		{
			Set("privateRoom", value);
		}
	}

	public float gravity
	{
		get
		{
			return (float)customProperties.TryGet("gravity");
		}
		set
		{
			Set("gravity", value);
		}
	}

	public bool collFix
	{
		get
		{
			bool? flag = m_collFix;
			if (flag.HasValue)
			{
				return flag.Value;
			}
			bool? flag2 = (m_collFix = (bool)customProperties.TryGet("collFix", true));
			return flag2.Value;
		}
		set
		{
			bool? flag = (m_collFix = value);
			Set("collFix", flag.Value);
		}
	}

	public GameType gameType
	{
		get
		{
			GameType? gameType = m_gameType;
			if (gameType.HasValue)
			{
				return gameType.Value;
			}
			GameType? gameType2 = (m_gameType = (GameType)(int)customProperties.TryGet("gameType", GameType.pursuitRace));
			return gameType2.Value;
		}
		set
		{
			GameType? gameType = (m_gameType = value);
			Set("gameType", gameType.Value);
		}
	}

	public bool removedFromList { get; internal set; }

	protected internal bool serverSideMasterClient { get; private set; }

	public Hashtable customProperties => customPropertiesField;

	public string name => nameField;

	public int playerCount { get; private set; }

	public bool isLocalClientInside { get; set; }

	public byte maxPlayers => maxPlayersField;

	public bool open => openField;

	public bool visible => visibleField;

	private void Set(string Flags, object value)
	{
		bool num = customProperties[Flags] != value;
		customProperties[Flags] = value;
		if (num && this == PhotonNetwork.room)
		{
			((Room)this).SetCustomProperties(customProperties);
		}
	}

	protected internal RoomInfo(string roomName, Hashtable properties)
	{
		InternalCacheProperties(properties);
		nameField = roomName;
	}

	public override bool Equals(object p)
	{
		Room room = p as Room;
		if (room != null)
		{
			return nameField.Equals(room.nameField);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return nameField.GetHashCode();
	}

	public override string ToString()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.", nameField, visibleField ? "visible" : "hidden", openField ? "open" : "closed", maxPlayersField, playerCount);
	}

	public string ToStringFull()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.\ncustomProps: {5}", nameField, visibleField ? "visible" : "hidden", openField ? "open" : "closed", maxPlayersField, playerCount, customPropertiesField.ToStringFull());
	}

	protected internal void InternalCacheProperties(Hashtable propertiesToCache)
	{
		if (propertiesToCache == null || propertiesToCache.Count == 0 || customPropertiesField.Equals(propertiesToCache))
		{
			return;
		}
		if (propertiesToCache.ContainsKey((byte)251))
		{
			removedFromList = (bool)propertiesToCache[(byte)251];
			if (removedFromList)
			{
				return;
			}
		}
		if (propertiesToCache.ContainsKey(byte.MaxValue))
		{
			maxPlayersField = (byte)propertiesToCache[byte.MaxValue];
		}
		if (propertiesToCache.ContainsKey((byte)253))
		{
			openField = (bool)propertiesToCache[(byte)253];
		}
		if (propertiesToCache.ContainsKey((byte)254))
		{
			visibleField = (bool)propertiesToCache[(byte)254];
		}
		if (propertiesToCache.ContainsKey((byte)252))
		{
			playerCount = (byte)propertiesToCache[(byte)252];
		}
		if (propertiesToCache.ContainsKey((byte)249))
		{
			autoCleanUpField = (bool)propertiesToCache[(byte)249];
		}
		if (propertiesToCache.ContainsKey((byte)248))
		{
			serverSideMasterClient = true;
			bool num = masterClientIdField != 0;
			masterClientIdField = (int)propertiesToCache[(byte)248];
			if (num)
			{
				PhotonNetwork.networkingPeer.UpdateMasterClient();
			}
		}
		customPropertiesField.MergeStringKeys(propertiesToCache);
	}
}
