using System;
using UnityEngine;

public class AntiSpeedHack : bs
{
	private DateTime olddt;

	private long oldTick;

	private int errorCount;

	public void Start()
	{
		// PS Vita: DateTime.Now does not advance (every net_log line read 00:00:00), so
		// the clock comparison below saw 0 ms vs 2000 ticks on every check and left the
		// room ~17 s into every online game (back to the menu). No speed hacks on the Vita.
		if (!base.online || Application.platform == RuntimePlatform.PSP2)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		olddt = DateTime.Now;
		oldTick = Environment.TickCount;
		InvokeRepeating("invSH", 5f, 2f);
	}

	public void invSH()
	{
		TimeSpan timeSpan = DateTime.Now - olddt;
		olddt = DateTime.Now;
		long num = Environment.TickCount - oldTick;
		oldTick = Environment.TickCount;
		if (timeSpan.TotalMilliseconds * 1.2999999523162842 < (double)num)
		{
			errorCount++;
		}
		if (errorCount > 5)
		{
			errorCount = 0;
			Debug.LogWarning("SH detected");
			if (PhotonNetwork.room != null)
			{
				PhotonNetwork.LeaveRoom();
			}
		}
	}
}
