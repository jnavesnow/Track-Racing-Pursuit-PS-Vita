using Photon;
using UnityEngine;

public class NicknameAboveOtherPlayer : Photon.MonoBehaviour
{
	public GameObject player;

	public TextMesh nicknameTextMesh;

	public Vector3 offset = new Vector3(0f, 2f, 0f);

	private void Start()
	{
		if (base.photonView.isMine)
		{
			nicknameTextMesh.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (!base.photonView.isMine && player != null && nicknameTextMesh != null)
		{
			nicknameTextMesh.transform.position = player.transform.position + offset;
			Camera main = Camera.main;
			if (main != null)
			{
				nicknameTextMesh.transform.LookAt(main.transform);
				nicknameTextMesh.transform.rotation = Quaternion.LookRotation(main.transform.forward);
			}
		}
	}
}
