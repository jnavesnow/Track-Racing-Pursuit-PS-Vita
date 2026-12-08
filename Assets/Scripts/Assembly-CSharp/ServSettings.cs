using System;

[Serializable]
public class ServSettings
{
	public class Device
	{
		public int minVer;

		internal string[] linksButtons = new string[2] { "Download for android", "https://kiskofa2006.serv00.net/tm/mobile" };
	}

	public string redirectUrl = "https://kiskofa2006.serv00.net";

	public string redirectText = "New game version available! Please run game from {0}";

	public string[] blocksites = new string[0];

	public string[] appIds = new string[1] { "35d8975d-c46f-4f89-a5f2-d7f068d79079" };

	public string warntext;

	public Device android = new Device();

	public Device pc = new Device();

	public string jsUrl = "/web2/runJsUnity.js";

	public string music = "https://kiskofa2006.serv00.net/cops/cops.mp3";

	public string[] warnSites;

	public string[] ownSites = new string[1] { "kiskofa2006.serv00.net" };

	public string facebookFeedUrl = "dmrace";

	public string facebookAccessToken = "261172830687941|d5mN7DtR-LQoNlBW9JFBL7gM_h4";

	public string vkFeedUrl = "trackracing";

	internal Device curDev
	{
		get
		{
			if (!bs.android)
			{
				return pc;
			}
			return android;
		}
	}
}
