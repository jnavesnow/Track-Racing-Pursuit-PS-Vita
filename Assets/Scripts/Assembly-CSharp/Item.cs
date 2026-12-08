using System;
using System.Linq;
using EVP;
using UnityEngine;

public class Item : bsNetwork
{
	public GameObject ammo;

	public GameObject rocket;

	public GameObject nitro;

	public GameObject life;

	public ItemEnum itemEnum;

	[PunRPC]
	public void SetItem(int item2)
	{
		ItemEnum itemEnum = (this.itemEnum = (ItemEnum)item2);
		ammo.SetActive(itemEnum == ItemEnum.Ammo);
		rocket.SetActive(itemEnum == ItemEnum.Rocket);
		nitro.SetActive(itemEnum == ItemEnum.Nitro);
		life.SetActive(itemEnum == ItemEnum.Life);
		if (itemEnum == ItemEnum.None)
		{
			bs._Game.disabledItems.Add(this);
		}
		else
		{
			bs._Game.disabledItems.Remove(this);
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		VehicleController component = other.transform.root.GetComponent<VehicleController>();
		if (!component || !component.pl.IsMine)
		{
			return;
		}
		Player pl = component.pl;
		Action action = delegate
		{
			Item item = bs._Game.disabledItems.FirstOrDefault();
			if (item != null)
			{
				item.CallRPC(item.SetItem, UnityEngine.Random.Range(0, 3));
			}
			pl.PlayOneShot(bs.res.pickup.Random(), 2f);
			bs.PlayOneShotGui(bs.res.item[(int)itemEnum], 4f);
			CallRPC(SetItem, 0);
		};
		float num = bs._Loader.room.lifeDef + 100f;
		if (itemEnum == ItemEnum.Life && pl.life < num)
		{
			pl.life = Mathf.Max(100f, pl.life) + 50f;
			pl.life = Mathf.Min(num, pl.life);
			action();
			pl.meshTest.Reset(pl == bs._Player);
		}
		WeaponMachineGun machineGun = pl.machineGun;
		int num2 = machineGun.maxBullets * 3;
		if (itemEnum == ItemEnum.Ammo && machineGun.bullets < (float)num2)
		{
			machineGun.bullets = Mathf.Max(machineGun.bullets, machineGun.maxBullets) + 100f;
			machineGun.bullets = Mathf.Min(num2, machineGun.bullets);
			action();
		}
		int num3 = 4;
		if (itemEnum == ItemEnum.Nitro && pl.nitro < (float)num3)
		{
			pl.nitro += 2f;
			pl.nitro = Mathf.Min(pl.nitro, num3);
			action();
		}
		if (itemEnum == ItemEnum.Rocket && pl.rocketLauncher.bullets < 1f)
		{
			pl.CallRPC(pl.TakeRocket);
			action();
		}
	}

	public override void OnPlConnected()
	{
		CallRPC(SetItem, (int)itemEnum);
		base.OnPlConnected();
	}

	public void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "bag.psd", allowScaling: true);
	}
}
