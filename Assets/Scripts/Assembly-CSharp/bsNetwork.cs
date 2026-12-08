using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class bsNetwork : bsInput
{
	private PhotonPlayer ToPhotonPlayer;

	private bool? m_IsMine;

	public bool IsMaster => PhotonNetwork.isMasterClient;

	public int myId => bs._Player.playerId;

	public int viewId
	{
		get
		{
			return base.photonView.viewID;
		}
		set
		{
			base.photonView.viewID = value;
		}
	}

	public string ownerName
	{
		get
		{
			if (base.photonView.owner != null)
			{
				return base.photonView.owner.name;
			}
			return $"Bot{viewId}";
		}
	}

	public bool IsMine
	{
		get
		{
			if (!m_IsMine.HasValue)
			{
				m_IsMine = base.photonView.isMine;
			}
			return m_IsMine.Value;
		}
	}

	public int playerId
	{
		get
		{
			return base.photonView.viewID;
		}
		set
		{
			base.photonView.viewID = value;
		}
	}

	public void CallRPC(Action n)
	{
		CallRPC(n.Method.Name);
	}

	public void CallRPC<T>(Action<T> n, T p)
	{
		CallRPC(n.Method.Name, p);
	}

	public void CallRPC<T, T2>(Action<T, T2> n, T p, T2 p2)
	{
		CallRPC(n.Method.Name, p, p2);
	}

	public void CallRPC<T, T2, T3>(Action<T, T2, T3> n, T p, T2 p2, T3 p3)
	{
		CallRPC(n.Method.Name, p, p2, p3);
	}

	public void CallRPC<T, T2, T3, T4>(Action<T, T2, T3, T4> n, T p, T2 p2, T3 p3, T4 p4)
	{
		CallRPC(n.Method.Name, p, p2, p3, p4);
	}

	public void CallRPCTo(Action n)
	{
		CallRPCTo(n.Method.Name);
	}

	public void CallRPCTo<T>(Action<T> n, T p)
	{
		CallRPCTo(n.Method.Name, p);
	}

	private void CallRPC(string mn, params object[] p)
	{
		try
		{
			if (base.photonView == null)
			{
				Debug.LogError("PhotonView is null. Ensure a PhotonView component is attached to the GameObject.");
				return;
			}
			MethodInfo method = GetType().GetMethod(mn, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method == null)
			{
				Debug.LogError("Method '" + mn + "' not found in type " + GetType().Name);
				return;
			}
			if (p.Length < method.GetParameters().Length)
			{
				p = p.Concat(new object[1]
				{
					new PhotonMessageInfo()
				}).ToArray();
			}
			if (!base.online)
			{
				Debug.Log("Invoking method '" + mn + "' locally with parameters: " + VitaCompat.Join(", ", p));
				method.Invoke(this, p);
				return;
			}
			Debug.Log("Sending RPC '" + mn + "' to " + ((ToPhotonPlayer != null) ? ToPhotonPlayer.ToString() : "All") + " with parameters: " + VitaCompat.Join(", ", p));
			if (ToPhotonPlayer != null)
			{
				base.photonView.RPC(mn, ToPhotonPlayer, p);
			}
			else
			{
				base.photonView.RPC(mn, PhotonTargets.All, p);
			}
		}
		catch (TargetParameterCountException ex)
		{
			Debug.LogError("Parameter count mismatch for RPC '" + mn + "': " + ex.Message);
		}
		catch (Exception ex2)
		{
			Debug.LogError("Exception in CallRPC '" + mn + "': " + ex2.Message + "\n" + ex2.StackTrace);
		}
	}

	public void CallRPCTo(string mn, params object[] p)
	{
		if (base.photonView == null || ToPhotonPlayer == null)
		{
			Debug.LogError("Cannot send RPC: PhotonView or ToPhotonPlayer is null.");
			return;
		}
		try
		{
			Debug.Log(string.Format("Sending RPC '{0}' to specific player {1} with parameters: {2}", mn, ToPhotonPlayer, VitaCompat.Join(", ", p)));
			base.photonView.RPC(mn, ToPhotonPlayer, p);
		}
		catch (Exception ex)
		{
			Debug.LogError("Exception in CallRPCTo '" + mn + "': " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	public void OnPhotonPlayerConnected(PhotonPlayer player)
	{
		ToPhotonPlayer = player;
		if (PhotonNetwork.isMasterClient)
		{
			try
			{
				OnPlConnected();
			}
			catch (Exception ex)
			{
				Debug.LogError("Error in OnPlConnected: " + ex.Message);
			}
		}
		ToPhotonPlayer = null;
	}

	public virtual void OnPlConnected()
	{
		Debug.Log("Player connected.");
	}
}

public static class VitaCompat
{
	public static bool IsNullOrWhiteSpace(string value)
	{
		if (value == null)
		{
			return true;
		}

		for (int i = 0; i < value.Length; i++)
		{
			if (!char.IsWhiteSpace(value[i]))
			{
				return false;
			}
		}

		return true;
	}

	public static string Join(string separator, object[] values)
	{
		if (values == null)
		{
			return string.Empty;
		}

		string[] parts = new string[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			parts[i] = (values[i] == null) ? null : values[i].ToString();
		}

		return string.Join(separator, parts);
	}
}
