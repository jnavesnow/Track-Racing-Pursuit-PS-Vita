using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public class bs : Base
{
	public static MonoBehaviour corObj;

	public static bool repaint;

	public const int MinValue = -99999;

	public const int MaxValue = 99999;

	public static StringBuilder sbuilder = new StringBuilder();

	public static StringBuilder sbuilder2 = new StringBuilder();

	public static AutoQuality _AutoQuality;

	public static Pool _Pool;

	public static Settings settings;

	public static GuiSkins guiSkins;

	public static Res res;

	private Transform m_transform;

	private Animation m_animation;

	private Renderer m_renderer;

	private Collider m_collider;

	private Rigidbody m_rigidbody;

	private AudioSource m_audio;

	private Light m_light;

	public static bool android;

	public static Game _Game;

	public static Window win;

	public static LoaderGui _LoaderGui;

	public static LoaderHud _LoaderHud;

	public static Hud _Hud;

	public static GameGui _GameGui;

	public static Player _Player;

	public static PlayerView _PlayerView;

	public static Loader _Loader;

	public static ChatGui _ChatGui;

	public static CameraControl _MainCamera;

	public static LoaderShop _LoaderShop;

	public static Paypal _Paypal;

	public static Camera CameraMain;

	public static Transform CameraMainTransform;

	public static Room hostRoom;

	public static string m_platformPrefix;

	public static bool skipNext;

	public static Dictionary<string, string> trcache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static Dictionary<string, string> m_dict;

	private static Dictionary<string, string> tooltips = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public static bool standAlone
	{
		get
		{
			if (Application.platform != RuntimePlatform.WindowsPlayer)
			{
				return Application.platform == RuntimePlatform.LinuxPlayer;
			}
			return true;
		}
	}

	public static PhotonPlayer localPlayer => PhotonNetwork.player;

	public new Transform transform
	{
		get
		{
			if ((bool)m_transform)
			{
				return m_transform;
			}
			return m_transform = base.transform;
		}
	}

	public Animation animation
	{
		get
		{
			if ((bool)m_animation)
			{
				return m_animation;
			}
			return m_animation = GetComponent<Animation>();
		}
	}

	public Renderer renderer
	{
		get
		{
			if ((bool)m_renderer)
			{
				return m_renderer;
			}
			return m_renderer = GetComponent<Renderer>();
		}
	}

	public Collider collider
	{
		get
		{
			if ((bool)m_collider)
			{
				return m_collider;
			}
			return m_collider = GetComponent<Collider>();
		}
	}

	public Rigidbody rigidbody
	{
		get
		{
			if ((bool)m_rigidbody)
			{
				return m_rigidbody;
			}
			return m_rigidbody = GetComponent<Rigidbody>();
		}
	}

	public AudioSource audio
	{
		get
		{
			if ((bool)m_audio)
			{
				return m_audio;
			}
			return m_audio = GetComponent<AudioSource>();
		}
	}

	public Light light
	{
		get
		{
			if ((bool)m_light)
			{
				return m_light;
			}
			return m_light = GetComponent<Light>();
		}
	}

	public static string deviceUniqueIdentifier => SystemInfo.deviceUniqueIdentifier;

	public Vector3 pos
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

	public Quaternion rot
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

	public Room room
	{
		get
		{
			if (PhotonNetwork.offlineMode)
			{
				return hostRoom;
			}
			return PhotonNetwork.room ?? hostRoom;
		}
	}

	public bool pursuit
	{
		get
		{
			if (room.gameType != GameType.pursuitRace)
			{
				return room.gameType == GameType.survival;
			}
			return true;
		}
	}

	public bool pursuitOrDm
	{
		get
		{
			if (!pursuit)
			{
				return room.gameType == GameType.DeathMatch;
			}
			return true;
		}
	}

	public bool dm
	{
		get
		{
			if (room.gameType != GameType.DeathMatch)
			{
				return !online;
			}
			return true;
		}
	}

	public bool RaceOrPursuit
	{
		get
		{
			if (room.gameType != GameType.RaceOld)
			{
				return pursuit;
			}
			return true;
		}
	}

	public bool Race => room.gameType == GameType.RaceOld;

	public bool survival => room.gameType == GameType.survival;

	public static bool isMaster => PhotonNetwork.isMasterClient;

	public static bool isDebug => settings.m_isDebug;

	public bool online => !PhotonNetwork.offlineMode;

	public static bool highQuality => _AutoQuality.quality >= Q2.High;

	public static bool lowQuality => _AutoQuality.quality <= Q2.Low;

	public static bool lowestQuality => _AutoQuality.quality == Q2.Lowest;

	public static string platformPrefix2 => platformPrefix + ((!(platformPrefix == "android")) ? settings.MapVersion : settings.androidMapVersion);

	public static string platformPrefix
	{
		get
		{
			if (m_platformPrefix == null)
			{
				return m_platformPrefix = "dm" + ((Application.platform == RuntimePlatform.WP8Player) ? "wp8" : ((Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.IPhonePlayer) ? "ios" : ((Application.platform == RuntimePlatform.Android) ? "android" : ((Application.platform != RuntimePlatform.FlashPlayer) ? "web" : "flash"))));
			}
			return m_platformPrefix;
		}
	}

	private static Dictionary<string, string> dict
	{
		get
		{
			if (m_dict == null)
			{
				LoadTranslate();
			}
			return m_dict;
		}
		set
		{
			m_dict = value;
		}
	}

	public static TextAsset assetDictionary => settings.assetDictionaries[Mathf.Max(0, curDict)];

	protected static int curDict
	{
		get
		{
			return PlayerPrefs.GetInt("Dict", 0);
		}
		set
		{
			if (value == curDict)
			{
				return;
			}
			PlayerPrefs.SetInt("Dict", value);
			dict = null;
			trcache.Clear();
			foreach (EasyFontTextMesh textMesh in EasyFontTextMesh.textMeshes)
			{
				textMesh.isDirty = true;
			}
		}
	}

	public static YieldInstruction Download(string url, Action<WebReq> success = null, Action<string> fail = null, bool post = false, params object[] prms)
	{
		return corObj.StartCoroutine(DownloadCor2(url, success, fail, post, prms));
	}

	public static IEnumerator DownloadCor2(string url, Action<WebReq> success = null, Action<string> fail = null, bool post = false, params object[] prms)
	{
		if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("file", StringComparison.OrdinalIgnoreCase))
		{
			if (url.StartsWith("/"))
			{
				url = url.Substring(1);
			}
			url = "https://kiskofa2006.serv00.net/tm/" + url;
		}
		if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
		{
			url = "https://" + url.Substring("http://".Length);
		}
		url = VitaNet.Url(url);
		url = Uri.EscapeUriString(url);
		StringBuilder stringBuilder = new StringBuilder();
		List<object> list = new List<object>(prms);
		WebReq w;
		if (list.Count > 0)
		{
			WWWForm wWWForm = new WWWForm();
			for (int i = 0; i < list.Count; i += 2)
			{
				if (post)
				{
					if (list[i + 1] is byte[])
					{
						wWWForm.AddBinaryData(list[i].ToString(), (byte[])list[i + 1]);
					}
					else
					{
						wWWForm.AddField(list[i].ToString(), list[i + 1].ToString());
					}
				}
				stringBuilder.Append((i == 0) ? "?" : "&");
				stringBuilder.Append(list[i]?.ToString() + "=" + WWW.EscapeURL(list[i + 1].ToString()));
			}
			w = ((!post) ? WebReq.WWW(url + stringBuilder) : WebReq.WWW(url, wWWForm));
		}
		else
		{
			w = WebReq.WWW(url);
		}
		StackTraceUtility.ExtractStackTrace();
		yield return w;
		if (string.IsNullOrEmpty(w.error))
		{
			success?.Invoke(w);
			yield break;
		}
		string obj = w.error ?? ("Failed to Parse\n" + w.text);
		fail?.Invoke(obj);
	}

	public static void LogScreen(object s)
	{
		if (Time.deltaTime == Time.fixedDeltaTime)
		{
			sbuilder2.Append(string.Concat(s, "\r\n"));
		}
		else
		{
			sbuilder.Append(string.Concat(s, "\r\n"));
		}
	}

	public static float Mod(float a, float n)
	{
		return (a % n + n) % n;
	}

	public static int Mod(int a, int n)
	{
		return (a % n + n) % n;
	}

	public static Vector3 ZeroY(Vector3 v, float a = 0f)
	{
		v.y *= a;
		return v;
	}

	public static IEnumerator AddMethod(float seconds, Action act)
	{
		yield return new WaitForSeconds(seconds);
		act();
	}

	public IEnumerator AddMethodCor(float seconds, Func<IEnumerator> act)
	{
		yield return new WaitForSeconds(seconds);
		yield return StartCoroutine(act());
	}

	public static IEnumerator AddMethod(Action act)
	{
		yield return null;
		act();
	}

	public static IEnumerator AddMethod(YieldInstruction y, Action act)
	{
		yield return y;
		act();
	}

	public static IEnumerator AddMethod(Func<bool> y, Action act)
	{
		while (!y())
		{
			yield return null;
		}
		act();
	}

	public bool KeyDebug(KeyCode key, string desc = null)
	{
		if (isDebug || Application.isEditor)
		{
			if (VitaInput.GetKeyDown(key))
			{
				return VitaInput.GetKey(KeyCode.LeftShift);
			}
			return false;
		}
		return false;
	}

	public static string TimeToStr(float s, bool miliseconds = true, bool draw = false)
	{
		float num = Mathf.Abs(s);
		StringBuilder stringBuilder = new StringBuilder().Append((s < 0f) ? "-" : ((!draw) ? string.Empty : "+")).Append((int)num / 60).Append(":")
			.Append(((int)(num % 60f)).ToString().PadLeft(2, '0'));
		if (miliseconds)
		{
			stringBuilder.Append("." + ((int)(num % 1f * 100f)).ToString().PadLeft(2, '0'));
		}
		return stringBuilder.ToString();
	}

	public bool FramesElapsed(int tm, int random = 0)
	{
		if ((Time.frameCount + random) % tm != 0)
		{
			return Time.timeScale == 0f;
		}
		return true;
	}

	public bool TimeElapsed(float seconds, float offset = 0f)
	{
		float num = Time.deltaTime + offset;
		if (num > seconds || seconds == 0f)
		{
			return true;
		}
		if (Time.time % seconds < (Time.time - num) % seconds)
		{
			return true;
		}
		return false;
	}

	public static bool checkVisible(Vector3 pos)
	{
		Camera cameraMain = CameraMain;
		if ((cameraMain.transform.position - pos).magnitude < 30f)
		{
			return true;
		}
		Vector3 point = cameraMain.WorldToViewportPoint(pos);
		if (new Rect(0f, 0f, 1f, 1f).Contains(point) && point.z > 0f)
		{
			return !Physics.Linecast(cameraMain.transform.position, pos + Vector3.up * 0.2f, Layer.levelMask);
		}
		return false;
	}

	public static Vector3 ProjectPointLine(Vector3 point, Vector3 lineStart, Vector3 lineEnd)
	{
		Vector3 rhs = point - lineStart;
		Vector3 vector = lineEnd - lineStart;
		float magnitude = vector.magnitude;
		Vector3 vector2 = vector;
		if (magnitude > 1E-06f)
		{
			vector2 /= magnitude;
		}
		float num = Mathf.Clamp(Vector3.Dot(vector2, rhs), 0f, magnitude);
		return lineStart + vector2 * num;
	}

	public static void PlayOneShotGui(AudioClip sound, float volume = 1f)
	{
		_Loader.audio.PlayOneShot(sound, volume * res.volumeFactor);
	}

	public void PlayOneShot(AudioClip a, float volume = 1f, bool forcePlay = true, float pitch = 1f)
	{
		if (!audio.isPlaying || forcePlay)
		{
			audio.clip = a;
			audio.pitch = pitch;
			audio.volume = res.volumeFactor;
			audio.Play();
		}
	}

	public static void PlayClipAtPoint(AudioClip clip, Vector3 position, float volume = 1f)
	{
		if (clip == null)
		{
			return;
		}
		GameObject obj = new GameObject("One shot audio");
		obj.transform.position = position;
		AudioSource obj2 = (AudioSource)obj.AddComponent(typeof(AudioSource));
		obj2.clip = clip;
		obj2.volume = volume;
		float magnitude = (CameraMainTransform != null) ? (CameraMainTransform.position - position).magnitude : 0f;
		obj2.priority = 128 + (int)magnitude;
		obj2.priority = ((!(magnitude < 20f)) ? (128 + (int)magnitude) : 128);
		obj2.Play();
		UnityEngine.Object.Destroy(obj, Mathf.Max(0.1f, clip.length * Time.timeScale));
	}

	public static string Tr(string s, bool sk = false, bool save = true)
	{
		if (!settings || settings.disableTranslate || string.IsNullOrEmpty(s) || !Application.isPlaying)
		{
			return s;
		}
		if (skipNext)
		{
			skipNext = sk;
			return s;
		}
		skipNext = sk;
		if (string.IsNullOrEmpty(s) || s.Length > 300)
		{
			return s;
		}
		string value;
		if (trcache.TryGetValue(s, out value))
		{
			return value;
		}
		string s2 = s;
		string start;
		string end;
		s2 = Trim(s2, out start, out end);
		if (string.IsNullOrEmpty(s2))
		{
			return s;
		}
		string value2;
		dict.TryGetValue(s2, out value2);
		string text = ((!string.IsNullOrEmpty(value2)) ? (start + unescape(value2) + end) : s);
		trcache[s] = text;
		return text;
	}

	public string Trs(string s)
	{
		return Tr(s, sk: true);
	}

	public string Trn(string s)
	{
		return Tr(s, sk: false, save: false);
	}

	public static string unescape(string d)
	{
		return d;
	}

	private static string Trim(string s, out string start, out string end)
	{
		Match match = Regex.Match(s, "[\\w ]+");
		start = s.Substring(0, match.Index);
		int num = match.Index + match.Length;
		end = s.Substring(num, s.Length - num);
		return match.Value;
	}

	public static void LoadTranslate()
	{
		dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		tooltips = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (!((!Application.isEditor) ? (curDict == 0) : settings.disableTranslate))
		{
			LoadDict(assetDictionary);
		}
	}

	private static void LoadDict(TextAsset AssetDictionary)
	{
		string[] array = AssetDictionary.text.Split(new string[1] { ";\r\n" }, StringSplitOptions.RemoveEmptyEntries);
		MonoBehaviour.print("LoadTranslate " + AssetDictionary.name + array.Length);
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(';');
			string text = array3[0];
			if (array3.Length == 1)
			{
				dict[text] = text;
			}
			if (array3.Length >= 2)
			{
				dict[text] = array3[1];
			}
			if (array3.Length >= 3)
			{
				tooltips[text] = array3[2];
			}
		}
	}
}

