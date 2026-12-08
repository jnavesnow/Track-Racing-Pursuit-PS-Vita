using System.Collections;
using System.Linq;
using System.Text;
using EVP;
using UnityEngine;
using UnityEngine.UI;

public class Hud : bs
{
	public EasyFontTextMesh score;

	public EasyFontTextMesh time;

	public EasyFontTextMesh life;

	public EasyFontTextMesh wrongWay;

	public EasyFontTextMesh players;

	public Text money;

	public Text chatGui;

	public Text killGui;

	public Chat killText = new Chat
	{
		seconds = 5
	};

	private Chat cText = new Chat
	{
		seconds = 1
	};

	public EffectManager m_centerText;

	public EasyFontTextMesh m_centerText2;

	private int counter;

	public TextMesh zombieScore;

	public Animation zombieScoreAnim;

	public Transform damage;

	public Animation damageAnim;

	public int acScore;

	public void centerText2(string s)
	{
		m_centerText2.gameObject.SetActive(value: true);
		m_centerText2.Text = s;
		Animator component = m_centerText2.GetComponent<Animator>();
		component.CrossFade(0, 0f);
		StartCoroutine(disableAfter(component, m_centerText2.gameObject));
	}

	private IEnumerator disableAfter(Animator anim, GameObject go)
	{
		while (anim.IsInTransition(0))
		{
			yield return null;
		}
		while (anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		go.SetActive(value: false);
	}

	public void Awake()
	{
		bs._Hud = this;
		bs._Hud.centerText2(string.Empty);
	}

	public void OnValidate()
	{
		bs._Hud = this;
	}

	public void Update()
	{
		if (money != null)
		{
			money.text = bs.Tr("Money: ") + PlayerPrefs.GetInt("Money", 0);
		}
		if (bs._Player == null || !bs._Player.inited)
		{
			return;
		}
		if (bs._Game.gameState == GameState.none && counter != (int)(bs._Game.timeCountMatch - base.room.matchTime))
		{
			counter = (int)(bs._Game.timeCountMatch - base.room.matchTime);
			centerText2((counter + 1).ToString());
			if (!bs._Loader.dm)
			{
				bs.PlayOneShotGui((counter == 0) ? bs.res.one : ((counter != 1) ? bs.res.three : bs.res.two));
			}
			bs.PlayOneShotGui(bs.res.beep);
		}
		if (!bs.lowestQuality || FramesElapsed(30))
		{
			if (bs.android)
			{
				Renderer component = players.GetComponent<Renderer>();
				bool flag = false;
				players.enabled = flag;
				component.enabled = flag;
				time.Text = bs.Tr("Time:") + bs.TimeToStr(Mathf.Max(0f, bs._Game.timeCountMatch), miliseconds: false);
				life.Text = ((int)bs._Player.life).ToString();
			}
			else
			{
				time.Text = bs.Tr("Time:") + bs.TimeToStr(Mathf.Max(0f, bs._Game.timeCountMatch), miliseconds: false);
				StringBuilder stringBuilder = new StringBuilder();
				if (base.pursuitOrDm)
				{
					stringBuilder.AppendLine(bs.Tr("Life: ") + (int)bs._Player.life);
				}
				VehicleController car = bs._Player.m_Car;
				float magnitude = new Vector2(Vector3.Dot(car.GetComponent<Rigidbody>().velocity, car.transform.forward), Vector3.Dot(car.GetComponent<Rigidbody>().velocity, car.transform.right)).magnitude;
				stringBuilder.AppendLine(bs.Tr("Speed: ") + $"{magnitude * 3.6f:0.}" + " km/h");
				if (base.RaceOrPursuit)
				{
					int simulatedGear = bs._Player.m_CarSound.simulatedGear;
					stringBuilder.AppendLine(bs.Tr("Gear: ") + ((simulatedGear > 0) ? simulatedGear.ToString() : ((simulatedGear >= 0) ? "N" : "R")));
				}
				stringBuilder.AppendLine(bs.Tr("Nitro: ") + (int)bs._Player.nitro);
				if (bs._Loader.dm)
				{
					stringBuilder.AppendLine(bs.Tr("Bullets: ") + (int)bs._Player.machineGun.bullets);
					stringBuilder.AppendLine(bs.Tr("Rockets: ") + (int)bs._Player.rocketLauncher.bullets);
				}
				stringBuilder.AppendLine(bs.Tr("Score: ") + bs._PlayerView.scoreInt);
				life.Text = stringBuilder.ToString();
				if (!bs.lowestQuality || FramesElapsed(30))
				{
					stringBuilder = new StringBuilder();
					int num = 1;
					foreach (Player player in bs._Game.GetPlayers(cops: true, bots: false))
					{
						if (player != bs._Player)
						{
							stringBuilder.Append(" ");
						}
						stringBuilder.Append(((!player.cop) ? num.ToString() : "X") + ". " + player.pv.playerName);
						if (base.room.gameType == GameType.pursuitRace)
						{
							stringBuilder.Append("  " + player.pv.score);
						}
						stringBuilder.AppendLine();
						num++;
					}
					players.Text = stringBuilder.ToString();
				}
			}
		}
		chatGui.text = bs._ChatGui.chatOutput.text;
		killGui.text = killText.text;
		if (base.Race)
		{
			CheckPoint checkPoint = bs._Game.checkPoints.FirstOrDefault();
			wrongWay.gameObject.SetActive(Vector3.Dot(bs._Player.transform.forward, (checkPoint.pos - bs._Player.pos).normalized) < 0f);
		}
	}

	public void PlayScore(int s, Color c, bool important = true)
	{
		if (zombieScore.GetComponent<Animation>().isPlaying)
		{
			acScore += s;
		}
		else
		{
			acScore = s;
		}
		zombieScore.text = ((acScore <= 30 && !important) ? string.Empty : acScore.ToString());
		zombieScore.GetComponent<Renderer>().material.color = c;
		zombieScore.GetComponent<Animation>().Rewind();
		zombieScore.GetComponent<Animation>().Play();
	}

	public void centerText(string s, int i = 0)
	{
		cText.chat(s);
		m_centerText.SetText(cText.text);
		if (m_centerText.Playing)
		{
			m_centerText.PlayAnimation();
			m_centerText.m_animation_timer = 2f;
		}
		else
		{
			m_centerText.PlayAnimation();
		}
	}
}
