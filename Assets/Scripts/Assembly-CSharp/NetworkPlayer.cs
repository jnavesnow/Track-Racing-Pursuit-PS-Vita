using Photon;
using UnityEngine;

public class NetworkPlayer : Photon.MonoBehaviour
{
	public GameObject localCam;

	private Collider[] Colliders;

	private void Start()
	{
		if (!base.photonView.isMine)
		{
			localCam.SetActive(value: false);
			UnityEngine.MonoBehaviour[] components = GetComponents<UnityEngine.MonoBehaviour>();
			for (int i = 0; i < components.Length; i++)
			{
				if (!(components[i] is NetworkPlayer) && !(components[i] is PhotonView))
				{
					components[i].enabled = false;
				}
			}
		}
		else
		{
			Colliders = GetComponentsInChildren<Collider>();
			DisableColliders();
			Invoke("EnableColliders", 1f);
		}
	}

	private void EnableColliders()
	{
		for (int i = 0; i < Colliders.Length; i++)
		{
		}
	}

	private void DisableColliders()
	{
		for (int i = 0; i < Colliders.Length; i++)
		{
			Colliders[i].enabled = false;
		}
	}
}
