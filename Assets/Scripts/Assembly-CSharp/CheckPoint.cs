using System.Linq;
using EVP;
using UnityEngine;

public class CheckPoint : bs
{
	public MeshCollider mc;

	public static CheckPoint lastCheckPoint;

	private const int CHECKPOINT_REWARD = 50;

	public void Awake()
	{
	}

	public void Start()
	{
		if (!bs._Loader.RaceOrPursuit)
		{
			base.gameObject.SetActive(value: false);
		}
		if (base.survival && mc != null)
		{
			mc.enabled = false;
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		VehicleController component = other.transform.root.GetComponent<VehicleController>();
		if (component == bs._Player.m_Car && ((!bs._Loader.Race) ? (lastCheckPoint != this) : (bs._Game.checkPoints.FirstOrDefault() == this)) && !bs._Player.cop)
		{
			lastCheckPoint = this;
			bs._Game.checkPoints.Remove(this);
			if (bs._Game.checkPoints.Count == 0)
			{
				bs._Game.ResetCheckPoints();
			}
			component.pl.pv.AddScore(1f);
			int value = PlayerPrefs.GetInt("Money", 0) + 50;
			PlayerPrefs.SetInt("Money", value);
			if (bs._Game != null)
			{
				bs._Game.roundEarnings += 50;
				Debug.Log("[CheckPoint] roundEarnings now = " + bs._Game.roundEarnings);
			}
			PlayerPrefs.Save();
			bs._Hud.centerText("CheckPoint +1 + $" + 50);
			bs.PlayOneShotGui(bs.res.checkPoint);
		}
	}
}
