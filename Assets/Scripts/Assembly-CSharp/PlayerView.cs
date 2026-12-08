using System.Text;
using UnityEngine;

public class PlayerView : bsNetwork
{
	public enum LeadState
	{
		Lost = 0,
		Tie = 1,
		Taken = 2
	}

	internal int kills;

	internal int deaths;

	internal float score;

	internal float totalScore;

	internal TeamEnum teamEnum = TeamEnum.Red;

	public Player pl;

	public string playerName;

	public int version;

	public static LeadState leadState;

	public bool ally;

	public Team team => bs._Game.teams[(int)teamEnum];

	public int scoreInt => (int)score;

	public new string name => playerName;

	public void Awake()
	{
		if (bs._Loader.Race)
		{
			teamEnum = TeamEnum.Red;
		}
		OnValidate();
	}

	private void OnValidate()
	{
		if (Application.isPlaying && base.gameObject.activeInHierarchy)
		{
			bs._Game.playerViews[base.viewId] = this;
			if (!bs._PlayerView)
			{
				bs._PlayerView = this;
			}
		}
	}

	public void Start()
	{
		base.name = "PlayerView " + base.ownerName;
	}

	public void InitNetwork()
	{
		CallRPC(SetVersion, version);
		CallRPC(SetName, playerName);
		CallRPC(SetDeaths, deaths);
		CallRPC(SetKills, kills);
		CallRPC(SetScore, score, totalScore);
	}

	[PunRPC]
	private void SetName(string s)
	{
		playerName = s;
		pl.RefreshText();
	}

	[PunRPC]
	private void SetPl(int Obj)
	{
		if (base.online)
		{
			pl = PhotonView.Find(Obj).GetComponent<Player>();
		}
	}

	public void SetPl2()
	{
		if (base.online)
		{
			base.photonView.RPC("SetPl", PhotonTargets.AllBufferedViaServer, pl.photonView.viewID);
		}
	}

	[PunRPC]
	public void SetDeaths(int Obj)
	{
		deaths = Obj;
	}

	[PunRPC]
	public void SetVersion(int Obj)
	{
		version = Obj;
	}

	[PunRPC]
	public void SetKills(int Obj)
	{
		kills = Obj;
	}

	public void AddDeaths(int Obj)
	{
		CallRPC(SetDeaths, deaths + Obj);
	}

	public void AddKills(int I)
	{
		CallRPC(SetKills, kills + I);
	}

	public void AddScore(float Obj)
	{
		CallRPC(SetScore, score + Obj, totalScore + Obj);
	}

	public void ResetScore()
	{
		kills = 0;
		deaths = 0;
		score = 0f;
	}

	[PunRPC]
	public void SetScore(float Obj, float total)
	{
		score = Obj;
		totalScore = total;
		pl.distWent = 0f;
	}

	public override void OnPlConnected()
	{
		InitNetwork();
		base.OnPlConnected();
	}

	public string getText(bool B = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<color=").Append(ally ? "green" : ((teamEnum != TeamEnum.Red) ? "blue" : "red")).Append(">")
			.Append(playerName)
			.Append("</color>");
		return stringBuilder.ToString();
	}
}
