using System;
using System.Collections.Generic;
using System.Linq;
using EVP;
using UnityEngine;
using UnityEngine.AI;

public class Player : bsNetwork
{
	public float ping;

	internal float avrVel;

	internal bool bot2;

	public PlayerView pv;

	public Transform fire;

	public Transform smoke;

	public Renderer lodRenderer;

	public Renderer lodCop;

	public Renderer lodRacer;

	public ParticleSystem[] nitroParticles;

	private AudioSource nitroAudio;

	public Transform weapons;

	private bool nitroDown;

	private float goBackTime;

	public float distToPl;

	private static Spawn used;

	public float lifeGrow;

	public static List<KeyCode> unpressKey = new List<KeyCode>();

	public static List<KeyCode> pressedKey = new List<KeyCode>();

	private float averVel;

	private float reverseTime;

	public bool lod;

	public float lodTime;

	private float maxLerp;

	private float handbrakeValue;

	private float reverseValue;

	private float forwardValue;

	private float steerValue;

	private KeyCode[] useKeys = new KeyCode[9]
	{
		KeyCode.A,
		KeyCode.D,
		KeyCode.W,
		KeyCode.S,
		KeyCode.Space,
		KeyCode.LeftShift,
		KeyCode.X,
		KeyCode.Mouse0,
		KeyCode.R
	};

	public bool[] keys = new bool[400];

	private static float GEARSPEEDMIN = 0.2f;

	public string carSet = string.Empty;

	public float life = 100f;

	private float botSpawnTime;

	internal float lastHitTime;

	private Player killedBy;

	internal float nitro = 3f;

	public float velm;

	private float dieTime;

	public TextMesh playerNameTxt;

	internal float collisionTime;

	private float damageAc;

	public static float lastTimeKill;

	public static int megaKill;

	public Player revenge;

	public static bool firstBlood = true;

	private Vector3 syncPos;

	private Quaternion syncRot;

	private Vector3 syncVel;

	private Vector3 syncAng;

	private Vector3 offsetPos;

	private Quaternion offsetRot;

	public int clampMax = 10;

	internal bool active = true;

	public float distWent;

	public float hitTime;

	internal VehicleAudio m_CarSound;

	private CarSettings m_CarSettings;

	internal VehicleController m_Car;

	internal Transform transformCar;

	internal new Rigidbody rigidbody;

	public Transform transform2;

	public int carId;

	private bool m_bBrakeRelease;

	public bool isAndroid;

	public Weapon rocketLauncher;

	public WeaponMachineGun machineGun;

	internal Vector3 distanceToCursor2;

	private Vector3 distanceToCursor;

	internal Vector3 turretDirection;

	internal Vector3 shootDirection;

	public int TargetPlayerId;

	public Bullet rocket;

	private static Transform m_tempTr;

	internal bool bot
	{
		get
		{
			if (bot2)
			{
				return base.IsMine;
			}
			return false;
		}
	}

	public bool cop
	{
		get
		{
			if (base.pursuit)
			{
				return pv.teamEnum == TeamEnum.Blue;
			}
			return false;
		}
	}

	public TeamEnum teamEnum
	{
		get
		{
			return replay.teamEnum;
		}
		set
		{
			replay.teamEnum = value;
		}
	}

	public PlayerView replay => pv;

	public new Vector3 pos
	{
		get
		{
			return transform.position;
		}
		set
		{
			transform.position = value;
		}
	}

	public Vector3 posUp => transform.position + transform.up;

	public new Quaternion rot
	{
		get
		{
			return transform.rotation;
		}
		set
		{
			transform.rotation = value;
		}
	}

	public Team team => bs._Game.teams[(int)pv.teamEnum];

	public string playerName => pv.playerName;

	public Vector3 vel
	{
		get
		{
			return rigidbody.velocity;
		}
		set
		{
			rigidbody.velocity = value;
		}
	}

	internal bool dead => life < 0f;

	internal MeshTest meshTest => m_Car.m_CarDamage.meshTest;

	internal VehicleController model => m_Car;

	public VehicleController cc => m_Car;

	internal new Transform transform
	{
		get
		{
			if (lod)
			{
				return transform2;
			}
			return transformCar;
		}
	}

	public bool inited => m_Car;

	public bool pcVsAndroid
	{
		get
		{
			if (!bs.android || isAndroid)
			{
				return Paypal.haveCar;
			}
			return true;
		}
	}

	public Weapon curWeapon => rocketLauncher;

	public static Transform tempTr
	{
		get
		{
			if (!m_tempTr)
			{
				return m_tempTr = new GameObject("tempTr").transform;
			}
			return m_tempTr;
		}
	}

	public void OnValidate()
	{
		if (Application.isPlaying && base.gameObject.activeInHierarchy)
		{
			if (!bs._Player && !bot2)
			{
				bs._Player = this;
			}
			bs._Game.players[base.viewId] = this;
		}
	}

	public void OnDestroy()
	{
		if ((bool)this)
		{
			bs._Game.playersList.Remove(this);
			if (m_Car != null)
			{
				bs._Pool.Save(m_Car.gameObject);
			}
			if (playerNameTxt != null)
			{
				UnityEngine.Object.Destroy(playerNameTxt.gameObject);
			}
		}
	}

	public void Awake()
	{
		if (!bs._Loader.dm)
		{
			weapons.gameObject.SetActive(value: false);
		}
		base.enabled = false;
		bs._Game.playersList.Add(this);
		OnValidate();
		playerNameTxt.anchor = TextAnchor.MiddleCenter;
		playerNameTxt.alignment = TextAlignment.Center;
	}

	private void Start()
	{
		base.name = "Player " + base.ownerName + " " + base.viewId;
		playerNameTxt.transform.parent = null;
		playerNameTxt.gameObject.hideFlags = HideFlags.HideInHierarchy;
		playerNameTxt.GetComponent<Renderer>().enabled = false;
		lodRenderer.enabled = false;
		nitroAudio = InitSound(bs.res.nitro, play: false);
		transform2 = base.gameObject.transform;
		if (bot2 && !base.online)
		{
			weapons.gameObject.SetActive(value: false);
		}
	}

	private AudioSource InitSound(AudioClip audioClip, bool play = true)
	{
		AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
		audioSource.clip = audioClip;
		audioSource.loop = true;
		audioSource.spatialBlend = 1f;
		audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
		audioSource.minDistance = 5f;
		audioSource.maxDistance = 50f;
		audioSource.dopplerLevel = 1f;
		if (this == bs._Player)
		{
			audioSource.priority = 0;
		}
		audioSource.playOnAwake = true;
		audioSource.enabled = !play;
		return audioSource;
	}

	public void Update()
	{
		if (!active)
		{
			return;
		}
		UpdateValues();
		UpdateLod();
		if (bs._Loader.dm && !dead)
		{
			lifeGrow += Time.deltaTime * 2f;
			if (lifeGrow > 10f && life < 100f)
			{
				life = Mathf.Min(life + lifeGrow * Time.deltaTime, bs._Loader.room.lifeDef);
			}
		}
		if (cop)
		{
			nitro = Mathf.MoveTowards(nitro, 3f, Time.deltaTime * 0.05f);
		}
		if (base.IsMine && !bot2 && this == bs._Player && (bsInput.Input2.GetKeyDown(KeyCode.R) || Game.ConsumeVitaFlip()))
		{
			RaycastHit hitInfo;
			if (Physics.Raycast(bs._Player.posUp, Vector3.down, out hitInfo, 3f, Layer.levelMask))
			{
				Vector3 forward = bs._Player.transform.forward;
				bs._Player.transform.up = hitInfo.normal;
				bs._Player.transform.forward = forward;
			}
			AddLife(-10f, -1);
		}
		if (nitroDown)
		{
			nitro -= Time.deltaTime;
		}
		ParticleSystem[] array = nitroParticles;
		for (int i = 0; i < array.Length; i++)
		{
			ParticleSystem.EmissionModule emission = array[i].emission;
			emission.enabled = nitroDown;
		}
		nitroAudio.enabled = nitroDown;
		if (nitroDown)
		{
			rigidbody.AddForce(transform.forward * bs.settings.nitroForce * rigidbody.mass);
		}
		fire.gameObject.SetActive(life < 0f);
		smoke.gameObject.SetActive(life < 40f && (bs.highQuality || !bs.android));
		fire.up = Vector3.up;
		smoke.up = Vector3.up;
		if (bot)
		{
			NavMeshHit _;
			if (m_Car == null || !m_Car.gameObject.activeInHierarchy || !bot || !NavMesh.SamplePosition(pos, out _, 1f, -1))
			{
				return;
			}
			NavMeshPath navMeshPath = new NavMeshPath();
			NavMesh.CalculatePath(pos, bs._Player.pos, -1, navMeshPath);
			if (navMeshPath.corners.Length < 2)
			{
				return;
			}
			Vector3 normalized = (navMeshPath.corners[1] - transform.position).normalized;
			float num = Vector3.Dot(transform.forward, normalized);
			float num2 = Vector3.Dot(transform.right, normalized);
			float deltaTime = Time.deltaTime;
			float target = ((num2 < -0.1f) ? (-1f) : ((num2 > 0.1f) ? 1f : 0f));
			steerValue = Mathf.MoveTowards(steerValue, target, deltaTime * 2f);
			m_Car.steerInput = steerValue;
			bool flag = num < 0f;
			forwardValue = Mathf.MoveTowards(forwardValue, (!flag) ? 1f : 0f, deltaTime * 3f);
			reverseValue = Mathf.MoveTowards(reverseValue, flag ? 1f : 0f, deltaTime * 3f);
			if (flag)
			{
				m_Car.gearInput = -1;
				m_Car.throttleInput = 0f - reverseValue;
				m_Car.brakeInput = forwardValue;
			}
			else
			{
				m_Car.gearInput = 1;
				m_Car.throttleInput = forwardValue;
				m_Car.brakeInput = reverseValue;
			}
			m_Car.handbrakeInput = 0f;
			Debug.DrawRay(transform.position, normalized * 5f, Color.cyan);
			Debug.Log($"[Bot] Gear: {m_Car.gearInput}, Throttle: {m_Car.throttleInput:F2}, Brake: {m_Car.brakeInput:F2}, Steer: {m_Car.steerInput:F2}");
		}
		else if (base.IsMine)
		{
			if (m_Car != null)
			{
				VehicleFollowInput2 component = m_Car.GetComponent<VehicleFollowInput2>();
				if (component != null && component.enabled)
				{
					component.enabled = false;
				}
			}
			KeyCode[] array2 = useKeys;
			foreach (KeyCode keyCode in array2)
			{
				bool flag2 = (bsInput.Input2.GetKey(keyCode) || pressedKey.Contains(keyCode)) && !unpressKey.Contains(keyCode);
				if (keys[(int)keyCode] != flag2)
				{
					CallRPC(SetKey, (int)keyCode, flag2);
				}
			}
			pressedKey.Clear();
			unpressKey.Clear();
		}
		if (!dead && bs._Game.started)
		{
			m_bBrakeRelease = UpdateInput(m_Car, false, m_bBrakeRelease);
		}
		else
		{
			DisableCar();
		}
		if (base.IsMine)
		{
			FallCheck();
		}
		UpdateText();
		UpdateDm();
		if (base.survival && !cop && !dead)
		{
			bs._Game.playerWin = this;
		}
		if (bs._Player == this && !dead)
		{
			RaycastHit hitInfo2 = default(RaycastHit);
			if (Vector3.Dot(transform.up, Vector3.up) > 0.1f || !Physics.Raycast(bs._Player.posUp, Vector3.down, out hitInfo2, 3f, Layer.levelMask))
			{
				reverseTime = Time.time;
			}
			if (Time.time - reverseTime > 3f)
			{
				Vector3 forward2 = bs._Player.transform.forward;
				bs._Player.transform.up = hitInfo2.normal;
				bs._Player.transform.forward = forward2;
				bs._Player.rigidbody.angularVelocity = Vector3.zero;
				reverseTime = Time.time;
			}
		}
		avrVel = Mathf.Lerp(avrVel, velm, Time.deltaTime);
	}

	public void UpdateValues()
	{
		velm = rigidbody.velocity.magnitude;
		if (base.IsMine || !bs.lowQuality || !((pos - bs.CameraMainTransform.position).magnitude > (float)((!bs.android) ? 60 : 30)) || bot)
		{
			lodTime = Time.time;
		}
		lod = Time.time - lodTime > 1f;
		distToPl = (bs._Player.pos - pos).magnitude;
	}

	private void UpdateLod()
	{
		cc.gameObject.SetActive(!lod);
		if (lodRenderer.enabled != lod)
		{
			if (!lod)
			{
				transform.position = transform2.position;
				transform.rotation = transform2.rotation;
			}
			lodRenderer.enabled = lod;
		}
		if (lod)
		{
			transform2.position += vel * Time.deltaTime;
			transform2.Rotate(syncAng * Time.deltaTime);
		}
		else
		{
			transform2.position = transform.position;
			transform2.rotation = transform.rotation;
		}
	}

	public void FixedUpdate()
	{
		if (!lod && active)
		{
			if (!base.IsMine && Time.time - collisionTime > 0.3f)
			{
				maxLerp = Mathf.Clamp(distToPl / 5f, 1f, 3f);
				Vector3 vector = Vector3.MoveTowards(Vector3.zero, offsetPos, Time.deltaTime * bs.settings.lerpMove * maxLerp);
				offsetPos -= vector;
				rigidbody.MovePosition(pos + vector);
				Quaternion quaternion = Quaternion.Slerp(Quaternion.identity, offsetRot, Time.deltaTime * bs.settings.lerpRot * maxLerp);
				offsetRot *= Quaternion.Inverse(quaternion);
				rigidbody.MoveRotation(quaternion * rot);
			}
			RaycastHit hitInfo;
			if (bot2 && Physics.Raycast(pos, Vector3.down, out hitInfo, 100f, Layer.levelMask))
			{
				Vector3 eulerAngles = Quaternion.FromToRotation(transform.up, hitInfo.normal).eulerAngles;
				eulerAngles = ext.ClampAngle(eulerAngles);
				rigidbody.AddTorque(eulerAngles * 0.1f * rigidbody.mass);
			}
			distWent += velm;
		}
	}

	[PunRPC]
	private void SetKey(int a, bool k)
	{
		keys[a] = k;
	}

	public bool InputGetKey(KeyCode keyCode)
	{
		if (bs.isDebug)
		{
			bool flag = false;
			KeyCode[] array = useKeys;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == keyCode)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DebugLog("Key not found " + keyCode);
			}
		}
		return keys[(int)keyCode];
	}

	public override void OnPlConnected()
	{
		InitNetwork();
		base.OnPlConnected();
	}

	public void InitNetwork()
	{
		CallRPC(SetTeam, (int)team.team);
		CallRPC(SetBot, bot2);
		if (!string.IsNullOrEmpty(carSet))
		{
			CallRPC(SetCar2, carSet);
		}
		if (isAndroid)
		{
			CallRPC(SetAndroid, isAndroid);
		}
		CallRPC(Reset);
		CallRPC(SetActive, active);
		CallRPC(SetEnabled);
	}

	[PunRPC]
	public void SetAndroid(bool b)
	{
		isAndroid = b;
	}

	[PunRPC]
	public void SetBot(bool bot)
	{
		bot2 = bot;
	}

	[PunRPC]
	public void SetCar2(string s)
	{
		carSet = s;
	}

	[PunRPC]
	public void SetEnabled()
	{
		DebugLog(base.IsMine + " SetEnabled", base.gameObject);
		base.enabled = true;
		if (base.IsMine)
		{
			CallRPC(Test);
		}
	}

	[PunRPC]
	public void Test()
	{
		DebugLog(base.IsMine + " Test", base.gameObject);
	}

	private void DebugLog(object S, GameObject GameObject = null)
	{
	}

	internal void AddLife(float nlife, int killerId)
	{
		CallRPC(SetLife, life + nlife, killerId);
	}

	[PunRPC]
	internal void SetLife(float nlife, int killerId)
	{
		if (dead)
		{
			return;
		}
		lifeGrow = 0f;
		killedBy = bs._Game.players.TryGet(killerId);
		float num = life - nlife;
		life = nlife;
		if (killedBy != null)
		{
			if (base.IsMine)
			{
				killedBy.lastHitTime = Time.time;
			}
			else if (killedBy.IsMine)
			{
				lastHitTime = Time.time;
			}
			if (killedBy == bs._Player)
			{
				if (bs._Loader.pursuit)
				{
					bs._Player.nitro += 0.1f * num;
				}
				if (num > 1f)
				{
					bs._Hud.PlayScore((int)num, Color.blue);
				}
			}
			if (this == bs._Player && killedBy != bs._Player)
			{
				bs._Hud.damageAnim.Rewind();
				bs._Hud.damageAnim.Play();
				float y = Quaternion.LookRotation(killedBy.pos - pos).eulerAngles.y;
				y = Mathf.DeltaAngle(y, bs.CameraMainTransform.eulerAngles.y);
				bs._Hud.damage.eulerAngles = new Vector3(0f, 0f, y);
			}
		}
		if (life < 0f)
		{
			Die();
		}
	}

	public void Die()
	{
		dieTime = Time.time;
		DisableCar();
		fire.gameObject.SetActive(value: true);
		GameObject obj = UnityEngine.Object.Instantiate(bs.res.explosion);
		UnityEngine.Object.Destroy(obj, 5f);
		obj.transform.position = pos;
		StartCoroutine(bs.AddMethod(6f, delegate
		{
			if (dead && base.IsMine)
			{
				if (!bs._Loader.dm)
				{
					CallRPC(SetTeam, 0);
				}
				CallRPC(Reset);
			}
		}));
		bs._Hud.killText.chat((!(killedBy == this) && !(killedBy == null)) ? (killedBy.pv.getText() + " killed " + pv.getText()) : (pv.getText() + " died"));
		if (killedBy != null)
		{
			if (this == bs._Player)
			{
				if (killedBy.revenge == bs._Player)
				{
					bs.PlayOneShotGui(bs.res.revenge, 2f);
				}
				pv.AddDeaths(1);
				if (killedBy != null)
				{
					if (killedBy == this)
					{
						bs._Hud.centerText(bs.Tr("Suicided"));
					}
					else
					{
						bs._Hud.centerText(string.Format(bs.Tr("{0} killed You"), killedBy.pv.playerName), 3);
					}
				}
			}
			else if (killedBy == bs._Player)
			{
				if (Time.time - lastTimeKill > 10f)
				{
					megaKill = 0;
				}
				lastTimeKill = Time.time;
				megaKill++;
				killedBy.pv.AddKills(1);
				killedBy.pv.AddScore(3f);
				int num = PlayerPrefs.GetInt("Money", 0) + 100;
				PlayerPrefs.SetInt("Money", num);
				if (bs._Game != null)
				{
					bs._Game.roundEarnings += 100;
					Debug.Log("[Player] roundEarnings now = " + bs._Game.roundEarnings);
				}
				PlayerPrefs.Save();
				bs._Hud.centerText($"+${100} (Cash: ${num})", 2);
				if (this == bs._Player.revenge && megaKill < 2)
				{
					bs.PlayOneShotGui(bs.res.revenge, 2f);
				}
				else
				{
					bs.PlayOneShotGui((megaKill == 1) ? bs.res.kill1.Random() : ((megaKill == 2) ? bs.res.kill2 : ((megaKill != 3) ? bs.res.kill4 : bs.res.kill3)));
				}
				killedBy.pv.AddScore(3f);
				bs._Hud.centerText(string.Format(bs.Tr("You killed {0}"), pv.playerName, 10), 3);
			}
			revenge = killedBy;
		}
		if (!firstBlood && base.online)
		{
			bs.PlayOneShotGui(bs.res.firstBlood, 3f);
		}
		firstBlood = true;
	}

	public void RefreshText()
	{
		playerNameTxt.text = pv.getText();
	}

	public void UpdateText()
	{
		if (!base.IsMine && !bot2)
		{
			float magnitude = (bs._Player.pos - pos).magnitude;
			int num = 200;
			bool flag = pv.ally || !base.dm || Time.time - lastHitTime < 3f || Time.time - bs._Game.stateChangeTime < 10f;
			playerNameTxt.GetComponent<Renderer>().enabled = flag;
			if (flag)
			{
				float num2 = 2f;
				Vector3 vector = transformCar.position + Vector3.up * num2;
				playerNameTxt.transform.position = vector;
				Vector3 forward = vector - bs.CameraMainTransform.position;
				playerNameTxt.transform.rotation = Quaternion.LookRotation(forward);
				playerNameTxt.fontSize = (int)Mathf.Lerp(16f, 8f, magnitude / (float)num);
				playerNameTxt.color = ((pv.teamEnum == TeamEnum.Red) ? Color.red : Color.blue);
			}
		}
		else
		{
			playerNameTxt.GetComponent<Renderer>().enabled = false;
		}
	}

	public bool IsEnemy(Player other)
	{
		if (other == null)
		{
			return true;
		}
		if (other == this)
		{
			return false;
		}
		if (other.pv.ally)
		{
			return false;
		}
		if (team.cop && other.team.cop)
		{
			return false;
		}
		return true;
	}

	[PunRPC]
	public void Reset()
	{
		DebugLog(base.IsMine + " Reset", base.gameObject);
		life = ((!bs.settings.megaLife) ? (bs._Loader.room.lifeDef * (float)((!base.survival) ? 1 : 3) * (float)((!cop || !base.online) ? 1 : 3)) : 1000f);
		LoadCar();
		RefreshText();
		nitro = ((!cop) ? 3 : 4);
	}

	protected void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (!rigidbody)
		{
			return;
		}
		if (stream.isWriting)
		{
			syncPos = rigidbody.position;
			syncRot = rigidbody.rotation;
			syncVel = rigidbody.velocity;
			syncAng = rigidbody.angularVelocity;
		}
		stream.Serialize(ref syncPos);
		stream.Serialize(ref syncRot);
		stream.Serialize(ref syncVel);
		stream.Serialize(ref syncAng);
		if (bs._Loader.dm)
		{
			stream.Serialize(ref distanceToCursor2);
			stream.Serialize(ref TargetPlayerId);
		}
		if (stream.isReading)
		{
			if (Vector3.Distance(rigidbody.position, syncPos) > (float)clampMax && Time.time - collisionTime > 1f)
			{
				transform.position = syncPos;
				transform.rotation = syncRot;
			}
			syncPos += syncVel * Mathf.Min(0.2f, ping);
			Debug.DrawLine(pos, syncPos, Color.yellow, 2f);
			rigidbody.velocity = syncVel;
			rigidbody.angularVelocity = syncAng;
			offsetPos = syncPos - pos;
			if (Mathf.Abs(offsetPos.y) < 0.1f)
			{
				offsetPos.y = 0f;
			}
			offsetRot = syncRot * Quaternion.Inverse(rot);
		}
		ping = Mathf.Lerp(ping, Mathf.Max(0f, (float)(PhotonNetwork.time - info.timestamp)), 0.1f);
	}

	[PunRPC]
	public void SetTeam(int t)
	{
		DebugLog(base.IsMine + " SetTeam", base.gameObject);
		pv.teamEnum = (TeamEnum)t;
	}

	[PunRPC]
	public void SetActive(bool b)
	{
		active = b;
		m_Car.gameObject.SetActive(b);
	}

	public void Hit(Vector3 point, float cnt = 10f, int max = 20, bool skip = false)
	{
		if (bs._AutoQuality.destrQuality == 0)
		{
			return;
		}
		if (Time.time - dieTime < 1f && bs.highQuality)
		{
			cnt *= 3f;
		}
		if ((bs.highQuality || Time.time - hitTime > 0.5f) && bs.checkVisible(point))
		{
			hitTime = Time.time;
			meshTest.Hit(point, m_Car.GetComponent<Rigidbody>().velocity * 0.5f, cnt, max);
			// PSP2: Damage() walks every vertex 3x and re-uploads vertices+colours
			// on each hit; skip it on Vita (debris from Hit() above still spawns).
			if (bs._AutoQuality.destrQuality == 2 && !skip && Application.platform != RuntimePlatform.PSP2)
			{
				meshTest.Damage(point);
			}
		}
	}

	[PunRPC]
	private void SetPv(int Obj)
	{
		if (base.online)
		{
			pv = PhotonView.Find(Obj).GetComponent<PlayerView>();
		}
	}

	public void SetPv2()
	{
		if (base.online)
		{
			base.photonView.RPC("SetPv", PhotonTargets.AllBufferedViaServer, pv.photonView.viewID);
		}
	}

	private void DisableCar(bool brake = true)
	{
		m_Car.GetComponent<CarCameras>().showFixedCams = false;
		m_Car.motorInput = 0f;
		m_Car.throttleInput = 0f;
		m_Car.steerInput = 0f;
		m_Car.handbrakeInput = 0f;
		m_Car.brakeInput = ((!brake) ? 0f : 1f);
		CarSettings component = m_Car.GetComponent<CarSettings>();
		if ((bool)component)
		{
			component.bypassABS = true;
		}
		m_Car.readUserInput = false;
		nitroDown = false;
	}

	private void SelectCar()
	{
	}

	private void LoadSkin()
	{
	}

	private void LoadCar()
	{
		DebugLog(base.IsMine + " LoadCar");
		if ((bool)m_Car)
		{
			bs._Pool.Save(m_Car.gameObject);
		}
		string path = ((!bs._Game.newModels) ? ((!cop) ? "Sport Coupe" : "Pickup Truck (GTA style)") : (cop ? "police" : (string.Equals(carSet, "revo", StringComparison.OrdinalIgnoreCase) ? "revo" : "racer")));
		Spawn spawnStartPos = GetSpawnStartPos();
		Vector3 carSpawnPos = SnapSpawnToGround(spawnStartPos.pos);
		Quaternion carSpawnRot = LevelSpawnRotation(spawnStartPos.rot);
		m_Car = bs._Pool.Load2(Resources.Load(path), carSpawnPos, carSpawnRot).GetComponent<VehicleController>();
		Rigidbody carRigidbody = m_Car.GetComponent<Rigidbody>();
		if ((bool)carRigidbody)
		{
			carRigidbody.position = carSpawnPos;
			carRigidbody.rotation = carSpawnRot;
			carRigidbody.velocity = Vector3.zero;
			carRigidbody.angularVelocity = Vector3.zero;
		}
		if ((bool)m_Car.m_CarDamage.meshTest)
		{
			m_Car.m_CarDamage.meshTest.Reset(this == bs._Player);
		}
		m_Car.name = "Player Car " + pv.playerName;
		transformCar = m_Car.transform;
		rigidbody = m_Car.GetComponent<Rigidbody>();
		rigidbody.solverIterations = 6;
		m_CarSettings = m_Car.GetComponent<CarSettings>();
		m_CarSound = m_Car.GetComponent<VehicleAudio>();
		m_CarSettings.bypassABS = false;
		m_Car.pl = this;
		OnQualityChanged();
		int priority = ((!(this == bs._Player)) ? 130 : 100);
		AudioSource[] components = GetComponents<AudioSource>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].priority = priority;
		}
		components = m_Car.audioSources;
		for (int i = 0; i < components.Length; i++)
		{
			components[i].priority = priority;
		}
		if (base.IsMine && !bot2)
		{
			bs._Game.MainCamera.Target = m_Car.transform;
			m_Car.SetGrip(VehicleController.GripSetting);
			m_Car.SetClassicPhysics(VehicleController.ClassicSetting);
		}
		Renderer obj = lodRacer;
		bool flag = false;
		lodCop.enabled = flag;
		obj.enabled = flag;
		lodRenderer = ((!cop) ? lodRacer : lodCop);
	}

	public override void OnQualityChanged()
	{
		Light[] lights = m_Car.lights;
		for (int i = 0; i < lights.Length; i++)
		{
			lights[i].gameObject.SetActive(bs._AutoQuality.graphQuality > 0 || bs._Player == this);
		}
	}

	protected void Collide()
	{
	}

	// The old PSP2 City arcade fallback drive and y>=0.74 clamp were removed:
	// WheelColliders were never grounding because (1) City's "bounds" shell and
	// other static MeshColliders had been flipped to convex, turning the map into
	// a solid hull around the cars, and (2) each car's coolboxdown BoxCollider
	// overlapped its wheel suspension rays. Both are fixed in the assets, so EVP
	// drives the car normally again. See Tools/CityVerify/COLLISION_BIBLE.md.
	private void FallCheck()
	{
		if (pos.y < -100f)
		{
			Spawn spawn = GetSpawnStartPos();
			pos = SnapSpawnToGround(spawn.pos);
			transform.rotation = LevelSpawnRotation(spawn.rot);
			vel = Vector3.zero;
			rigidbody.angularVelocity = Vector3.zero;
		}
	}

	public void OnCollision(Vector3 force, Vector3 point, Player other)
	{
		if (bs._Player == this)
		{
			bs._MainCamera.m_scrSmoothFollow.shake = Mathf.Min(2f, force.magnitude) * 0.6f;
		}
		if (!(other != null))
		{
			return;
		}
		collisionTime = Time.time;
		if (base.IsMine && IsEnemy(other) && !other.dead)
		{
			damageAc += Mathf.Min((!other.pcVsAndroid) ? 60 : 20, force.magnitude * (float)((!other.pcVsAndroid) ? 20 : 5));
			if (damageAc > 3f)
			{
				CallRPC(SetLife, life - damageAc, (!other) ? (-1) : other.viewId);
				damageAc = 0f;
			}
		}
	}

	private static Quaternion LevelSpawnRotation(Quaternion spawnRot)
	{
		float yaw = (spawnRot == Quaternion.identity) ? 0f : spawnRot.eulerAngles.y;
		return Quaternion.Euler(0f, yaw, 0f);
	}

	private static Vector3 SnapSpawnToGround(Vector3 spawnPos)
	{
		RaycastHit[] hits = Physics.RaycastAll(spawnPos + Vector3.up * 30f, Vector3.down, 80f, ~0, QueryTriggerInteraction.Ignore);
		RaycastHit roadHit = default(RaycastHit);
		RaycastHit groundHit = default(RaycastHit);
		bool foundRoad = false;
		bool foundGround = false;
		float roadScore = float.MaxValue;
		float groundScore = float.MaxValue;
		for (int i = 0; i < hits.Length; i++)
		{
			RaycastHit hit = hits[i];
			if (hit.collider == null || hit.normal.y <= 0.4f)
			{
				continue;
			}
			// City has overhead Part_* colliders above the race-grid spawns.
			// Ignore surfaces above the authored spawn height so the car lands
			// on the road instead of snapping to a roof.
			if (hit.point.y > spawnPos.y + 1.25f)
			{
				continue;
			}
			string name = hit.collider.name;
			bool isTrack = name.Equals("Test_track", StringComparison.OrdinalIgnoreCase) ||
				name.Equals("Road", StringComparison.OrdinalIgnoreCase) ||
				name.Equals("Ramp", StringComparison.OrdinalIgnoreCase);
			bool isRoad = isTrack || name.StartsWith("Part", StringComparison.OrdinalIgnoreCase) ||
				name.StartsWith("Road", StringComparison.OrdinalIgnoreCase);
			bool isGround = isTrack || name.StartsWith("Ground", StringComparison.OrdinalIgnoreCase);
			float score = Mathf.Abs(hit.point.y - spawnPos.y);
			if (isRoad && score < roadScore)
			{
				roadHit = hit;
				roadScore = score;
				foundRoad = true;
			}
			else if (isGround && score < groundScore)
			{
				groundHit = hit;
				groundScore = score;
				foundGround = true;
			}
		}
		RaycastHit best = default(RaycastHit);
		bool found = false;
		// The racer's underbody collider hangs below the root transform. A
		// smaller offset starts it already intersecting the surface, and PSP2
		// physics can eject it downward through the ground. Start high enough
		// that the collider clears the surface, then let suspension settle it.
		float heightOffset = 1.5f;
		if (foundRoad)
		{
			best = roadHit;
			found = true;
			heightOffset = 0.65f;
		}
		else if (foundGround)
		{
			best = groundHit;
			found = true;
		}
		if (!found)
		{
			float bestDistance = float.MaxValue;
			for (int i = 0; i < hits.Length; i++)
			{
				if (hits[i].collider != null && hits[i].normal.y > 0.4f && hits[i].distance < bestDistance)
				{
					best = hits[i];
					bestDistance = hits[i].distance;
					found = true;
				}
			}
		}
		if (found)
		{
			spawnPos.y = best.point.y + heightOffset;
		}
		return spawnPos;
	}

	public Spawn GetSpawnStartPos()
	{
		// Vita ships City only. The random spawn set includes the far ramp area,
		// where the city's roads and buildings are not visible. Start the local
		// player on the central race-grid spawn instead, which is already aimed
		// down the city street.
		if (Application.platform == RuntimePlatform.PSP2 && base.IsMine && !bot2)
		{
			Vector3 target = new Vector3(19.236f, 0f, 88f);
			Spawn citySpawn = bs._Game.raceSpawns
				.OrderBy((Spawn a) => Vector3.Distance(a.pos, target))
				.FirstOrDefault();
			if (citySpawn != null)
			{
				return citySpawn;
			}
		}
		// Locally spawned bots also report IsMine. Give each Vita bot a distinct
		// race-grid slot instead of stacking every police car on the player spawn.
		if (Application.platform == RuntimePlatform.PSP2 && bot2 && bs._Game.raceSpawns != null && bs._Game.raceSpawns.Length > 0)
		{
			int botIndex = bs._Game.bots.IndexOf(this);
			if (botIndex < 0)
			{
				botIndex = bs._Game.playersList.IndexOf(this);
			}
			if (botIndex >= 0)
			{
				return bs._Game.raceSpawns[(botIndex + 1) % bs._Game.raceSpawns.Length];
			}
		}
		if ((team.cop || bs._Loader.dm) && !bs.isDebug)
		{
			Player alli = bs._Game.playersList.FirstOrDefault((Player a) => a.pv.ally);
			if (alli != null)
			{
				return bs._Game.spawns.OrderBy((Spawn a) => Vector3.Distance(a.pos, alli.pos)).FirstOrDefault();
			}
			return bs._Game.spawns.Random();
		}
		List<PhotonPlayer> list = (from a in PhotonNetwork.playerList
			where a != null
			orderby a.ID
			select a).ToList();
		return bs._Game.raceSpawns[list.IndexOf(base.photonView.owner)];
	}

	public bool UpdateInput(VehicleController Car, bool reverseRequiresStop, bool brakeRelease)
	{
		if (!bot && base.IsMine && nitro <= 0f)
		{
			unpressKey.Add(KeyCode.LeftShift);
		}
		if (bsInput.Input2.GetKey(KeyCode.LeftShift))
		{
			pressedKey.Add(KeyCode.W);
		}
		nitroDown = InputGetKey(KeyCode.LeftShift);
		float deltaTime = Time.deltaTime;
		bool flag = InputGetKey(KeyCode.A);
		bool flag2 = InputGetKey(KeyCode.D);
		bool flag3 = InputGetKey(KeyCode.Space);
		bool flag4 = InputGetKey(KeyCode.W) || nitroDown;
		bool flag5 = InputGetKey(KeyCode.S);
		steerValue = Lerp(steerValue, flag ? (-1) : (flag2 ? 1 : 0), deltaTime);
		forwardValue = Lerp(forwardValue, flag4 ? 1 : 0, deltaTime * 3f);
		reverseValue = Lerp(reverseValue, flag5 ? 1 : 0, deltaTime * 3f);
		if (flag4)
		{
			reverseValue = 0f;
		}
		if (flag5)
		{
			forwardValue = 0f;
		}
		handbrakeValue = (flag3 ? 1 : 0);
		float num = Vector3.Dot(Car.rigidbody.velocity, Car.transform.forward);
		float num2 = Vector3.Dot(Car.rigidbody.velocity, Car.transform.right);
		float magnitude = Car.rigidbody.angularVelocity.magnitude;
		float num3 = num * num;
		num2 *= num2;
		float num4 = 0f;
		float num5 = 0f;
		if (reverseRequiresStop)
		{
			if (num3 < GEARSPEEDMIN && forwardValue == 0f && reverseValue == 0f)
			{
				brakeRelease = true;
				Car.gearInput = 0;
			}
			if (brakeRelease)
			{
				if (num3 < GEARSPEEDMIN)
				{
					if (reverseValue > 0f)
					{
						Car.gearInput = -1;
					}
					if (forwardValue > 0f)
					{
						Car.gearInput = 1;
					}
				}
				else if (num2 < GEARSPEEDMIN && magnitude < GEARSPEEDMIN)
				{
					if (num > 0f && Car.gearInput <= 0 && (forwardValue > 0f || reverseValue > 0f))
					{
						Car.gearInput = 1;
					}
					if (num < 0f && Car.gearInput >= 0 && (forwardValue > 0f || reverseValue > 0f))
					{
						Car.gearInput = -1;
					}
				}
			}
			if (Car.gearInput < 0)
			{
				num4 = reverseValue;
				num5 = forwardValue;
			}
			else
			{
				num4 = forwardValue;
				num5 = reverseValue;
			}
			if (num5 > 0f)
			{
				brakeRelease = false;
			}
		}
		else
		{
			if (num > GEARSPEEDMIN)
			{
				Car.gearInput = 1;
				num4 = forwardValue;
				num5 = reverseValue;
			}
			else if (num <= GEARSPEEDMIN && reverseValue > GEARSPEEDMIN)
			{
				Car.gearInput = -1;
				num4 = reverseValue;
				num5 = 0f;
			}
			else if (forwardValue > GEARSPEEDMIN && reverseValue <= 0f)
			{
				Car.gearInput = 1;
				num4 = forwardValue;
				num5 = 0f;
			}
			else if (forwardValue > GEARSPEEDMIN)
			{
				Car.gearInput = 1;
			}
			else if (reverseValue > GEARSPEEDMIN)
			{
				Car.gearInput = -1;
			}
			else
			{
				Car.gearInput = 0;
			}
			brakeRelease = false;
		}
		Car.steerInput = steerValue;
		Car.throttleInput = ((Car.gearInput < 0) ? (0f - num4) : num4);
		Car.brakeInput = num5;
		Car.handbrakeInput = handbrakeValue;
		return brakeRelease;
	}

	private float Lerp(float SteerValue, int i, float factor)
	{
		return Mathf.Clamp(Mathf.MoveTowards(SteerValue, i, factor), (i < 0) ? (-1) : 0, (i > 0) ? 1 : 0);
	}

	public static bool inFrontInvisible(Vector3 pos)
	{
		Vector3 point = bs.CameraMain.WorldToViewportPoint(pos);
		Transform cameraMainTransform = bs.CameraMainTransform;
		if (!new Rect(0f, 0f, 1f, 1f).Contains(point) || !(point.z > 0f))
		{
			return false;
		}
		int num;
		RaycastHit hitInfo;
		if (Physics.Linecast(cameraMainTransform.position, pos, out hitInfo, Layer.allmask) && Physics.Linecast(cameraMainTransform.position, pos + cameraMainTransform.right, out hitInfo, Layer.allmask))
		{
			num = (Physics.Linecast(cameraMainTransform.position, pos - cameraMainTransform.right, out hitInfo, Layer.allmask) ? 1 : 0);
			if (num != 0)
			{
				Debug.DrawRay(hitInfo.point, Vector3.one, Color.red, 10f);
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public void UpdateDm()
	{
		if (!bs._Loader.dm)
		{
			return;
		}
		if (base.IsMine)
		{
			Player player = FirstOrDefault();
			TargetPlayerId = ((!(player != null)) ? (-1) : player.viewId);
			distanceToCursor2 = ((!(player != null)) ? curWeapon.turretCannon.forward : player.distanceToCursor);
			return;
		}
		Vector3 vector = pos;
		Plane plane = new Plane((bs._Player.curWeapon.turretCannon.position - vector).normalized, vector);
		tempTr.position = vector;
		tempTr.forward = bs._Player.curWeapon.turretCannon.position - vector;
		Ray ray = new Ray(bs._Player.curWeapon.turretCannon.position, bs._Player.curWeapon.turretCannon.forward);
		float enter;
		if (!plane.Raycast(ray, out enter))
		{
			distanceToCursor = bs._Player.curWeapon.turretCannon.forward * 99999f;
		}
		else
		{
			Vector3 point = ray.GetPoint(enter);
			Debug.DrawLine(point, vector);
			distanceToCursor = tempTr.InverseTransformPoint(point);
		}
		UpdateTurretEuler();
	}

	private static Player FirstOrDefault()
	{
		Player player = null;
		foreach (Player listOfPlayer in bs._Game.listOfPlayers)
		{
			if (listOfPlayer.active && !Physics.Linecast(bs.CameraMainTransform.position, listOfPlayer.posUp, Layer.levelMask) && bs._Player.IsEnemy(listOfPlayer) && !listOfPlayer.dead && listOfPlayer.enabled && listOfPlayer.distanceToCursor.magnitude < 50f && (player == null || listOfPlayer.distanceToCursor.magnitude < player.distanceToCursor.magnitude))
			{
				player = listOfPlayer;
			}
		}
		return player;
	}

	public void ZeroY(int max = 5)
	{
		Rigidbody obj = rigidbody;
		Vector3 velocity = obj.velocity;
		obj.velocity = new Vector3(velocity.x, Mathf.Min(velocity.y, max), velocity.z);
	}

	[PunRPC]
	public void Explode(Vector3 pos)
	{
		if (rocket != null)
		{
			rocket.Explode(pos);
		}
	}

	public void UpdateTurretEuler(bool shooting = false)
	{
		Transform turretCannon = rocketLauncher.turretCannon;
		if (!(distanceToCursor2 != Vector3.zero))
		{
			return;
		}
		if (!bs._Game.players.TryGet(TargetPlayerId))
		{
			turretDirection = (shootDirection = distanceToCursor2);
			return;
		}
		tempTr.position = bs._Game.players[TargetPlayerId].pos;
		tempTr.forward = turretCannon.position - tempTr.position;
		turretDirection = (shootDirection = tempTr.TransformPoint(distanceToCursor2) - turretCannon.position);
		if (shooting)
		{
			Debug.DrawRay(turretCannon.position, shootDirection, Color.red, 5f);
		}
		else
		{
			Debug.DrawRay(turretCannon.position, shootDirection);
		}
	}

	[PunRPC]
	public void Shoot(int plId, Vector3 dist, Vector3 pos, Quaternion rot)
	{
		rocketLauncher.Shoot(plId, dist, pos, rot);
	}

	[PunRPC]
	public void SetShoot(bool Obj)
	{
		rocketLauncher.SetShoot(Obj);
	}

	[PunRPC]
	public void TakeRocket()
	{
		rocketLauncher.bullets = 1f;
	}

	private void CalculatePath(Vector3 apos, Vector3 bpos, NavMeshPath path)
	{
		NavMesh.CalculatePath(apos, bpos, 1, path);
	}
}


