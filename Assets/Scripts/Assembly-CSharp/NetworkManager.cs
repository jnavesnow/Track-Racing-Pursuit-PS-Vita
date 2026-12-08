using Photon;
using UnityEngine;
using UnityEngine.UI;

public class NetworkManager : PunBehaviour
{
	public GameObject lobbyCam;

	public Transform spawnPoint;

	public GameObject lobbyUI;

	public Text statusText;

	public const string Version = "1.0";

	public const string RoomName = "Multiplayer";

	public string playerPrefabName = "_car4";

	private void Start()
	{
		PhotonNetwork.ConnectUsingSettings("1.0");
	}

	private void Update()
	{
		statusText.text = PhotonNetwork.connectionStateDetailed.ToString();
	}

	public override void OnConnectionFail(DisconnectCause cause)
	{
		UnityEngine.MonoBehaviour.print("Connection Failed: " + cause);
	}

	public override void OnJoinedLobby()
	{
	}

	public override void OnJoinedRoom()
	{
		lobbyCam.SetActive(value: false);
		lobbyUI.SetActive(value: false);
		PhotonNetwork.Instantiate(playerPrefabName, spawnPoint.position, spawnPoint.rotation, 0);
	}

	public override void OnPhotonPlayerConnected(PhotonPlayer newPlayer)
	{
		UnityEngine.MonoBehaviour.print("New Player Connected");
	}

	public override void OnPhotonPlayerDisconnected(PhotonPlayer otherPlayer)
	{
		UnityEngine.MonoBehaviour.print("Player Disconnected");
	}
}
