using Firebase.Auth;
using Firebase.Firestore;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Pvp : MonoBehaviourPunCallbacks
{
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private GameObject searchroompanel;
    [SerializeField] private TMP_InputField if_roomcode;
    [SerializeField] private Button btn_search;
    [SerializeField] private Button btn_createroom;
    [SerializeField] private Button btn_joinroom;
    [SerializeField] private Button btn_quickmatch;
    FirebaseAuth auth;


    private void Awake()
    {
        auth = FirebaseAuth.DefaultInstance;
    }
    private IEnumerator Start()
    {
        PlayerPrefs.SetInt("isonline", 1);
        while (!PhotonNetwork.IsConnectedAndReady)
        {
            btn_createroom.interactable = false;
            btn_joinroom.interactable = false;
            btn_quickmatch.interactable = false;
            btn_search.interactable = false;
            yield return null;
        }
        if (PhotonNetwork.IsConnectedAndReady)
        {
            btn_createroom.interactable = true;
            btn_joinroom.interactable = true;
            btn_quickmatch.interactable = true;
            btn_search.interactable = true;
        }
    }

    public void SceneRouter(string scenename) => SceneManager.LoadScene(scenename);
    public void Back() => SceneManager.LoadScene("MainMenu");

    public void CREATE_ROOM()
    {
        PlayerPrefs.SetInt("israndom", 0);
        if (!PhotonNetwork.IsConnectedAndReady || Application.internetReachability == NetworkReachability.NotReachable)
        {
            ShowInfoNotification("Please check the connection and try again.", 2f);
            return;
        }
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            ShowInfoNotification("Please try again.", 1.5f);
            return;
        }
        infotext.text = "Creating room...";
        var roomOps = new ExitGames.Client.Photon.Hashtable
            {
                { "timeLimit", 0 },
                { "timeIncrement", 0 },
                { "isWhite", true },
                { "gameMode", GameMode.Fun },
                { "allowRematch", true },
            };
        PhotonNetwork.CreateRoom(CreateRoomName(), new RoomOptions { MaxPlayers = 2, IsOpen = true, PublishUserId = true, IsVisible = true, CustomRoomProperties = roomOps }, TypedLobby.Default);
    }
    public void JOIN_ROOM()
    {
        PlayerPrefs.SetInt("israndom", 0);
        if (!PhotonNetwork.IsConnectedAndReady || Application.internetReachability == NetworkReachability.NotReachable)
        {
            ShowInfoNotification("Please check the connection and try again.", 2f);
            return;
        }
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            ShowInfoNotification("Please try again.", 1.5f);
            return;
        }
        btn_search.interactable = false;
        if (string.IsNullOrEmpty(if_roomcode.text) || if_roomcode.text.Length != 8)
        {
            ShowInfoNotification("Room code must be 8 characters!");
            btn_search.interactable = true;
            return;
        }
        try
        {
            if (PhotonNetwork.IsConnectedAndReady) PhotonNetwork.JoinRoom(if_roomcode.text);
            else
            {
                AuthenticationValues authValues = new AuthenticationValues();
                authValues.UserId = auth.CurrentUser.UserId;
                PhotonNetwork.AuthValues = authValues;
                PhotonNetwork.ConnectUsingSettings();
                btn_search.interactable = true;
                ShowInfoNotification("Join room failed! Please check the connection and try again.", 2f);
            }
        }
        catch
        {
        }
    }
    public void QUICK_MATCH()
    {
        PlayerPrefs.SetInt("israndom", 1);
        if (!PhotonNetwork.IsConnectedAndReady || Application.internetReachability == NetworkReachability.NotReachable)
        {
            ShowInfoNotification("Please check the connection and try again.", 2f);
            return;
        }
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            ShowInfoNotification("Please try again.", 1.5f);
            return;
        }

        if (PhotonNetwork.IsConnectedAndReady)
        {
            var roomOps = new ExitGames.Client.Photon.Hashtable
            {
                { "timeLimit", 300 },
                { "timeIncrement", 5 },
                { "isWhite", true },
                { "gameMode", GameMode.Fun },
                { "allowRematch", true },
            };
            PhotonNetwork.JoinRandomOrCreateRoom(roomOptions: new RoomOptions { MaxPlayers = 2, IsOpen = true, PublishUserId = true, IsVisible = true, CustomRoomProperties = roomOps }, typedLobby: TypedLobby.Default);
        }
        else
        {
            AuthenticationValues authValues = new AuthenticationValues();
            authValues.UserId = auth.CurrentUser.UserId;
            PhotonNetwork.AuthValues = authValues;
            PhotonNetwork.ConnectUsingSettings();
            ShowInfoNotification("Quick match failed! Please check the connection and try again.", 2f);
        }
    }
    public void ShowSearchRoomcode() => searchroompanel.SetActive(true);
    public void HideSearchRoom() => searchroompanel.SetActive(false);


    private string CreateRoomName()
    {
        var result = string.Empty;
        for (int i = 0; i < 8; i++)
        {
            result += UnityEngine.Random.Range(0, 10);
        }
        return result;
    }
    public override void OnJoinedRoom()
    {
        var israndom = PlayerPrefs.GetInt("israndom");
        if (israndom == 0) PhotonNetwork.LoadLevel("Room");
        else if (israndom == 1) PhotonNetwork.LoadLevel("Match");
    }


    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        ShowInfoNotification("Create room failed! Please try again.");
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        ShowInfoNotification("Quick match failed! Please try again.");
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        btn_search.interactable = true;
        // Photon'un hata kodlarýna (returnCode) göre kullanýcýya Türkçe bilgi veriyoruz:
        if (returnCode == ErrorCode.GameDoesNotExist) // Kod: 32758 (Oda Yok)
        {
            ShowInfoNotification("Can not found room has this code!", 2f);
        }
        else if (returnCode == ErrorCode.GameFull) // Kod: 32765 (Oda Dolu)
        {
            ShowInfoNotification("Room is already full, player count is 2/2", 2f);
        }
        else if (returnCode == ErrorCode.GameClosed) // Kod: 32764 (Oda Kapalý)
        {
            ShowInfoNotification("Room closed. Please try different room code.", 2f);
        }
        else
        {
            ShowInfoNotification("Connection error: " + message, 2f);
        }

    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        ShowInfoNotification("Connection was broken. Please check the internet connection!", 1.7f);
    }

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }
    public override void OnJoinedLobby()
    {
        infotext.text = string.Empty;
        btn_createroom.interactable = true;
        btn_joinroom.interactable = true;
        btn_quickmatch.interactable = true;
        btn_search.interactable = true;
    }




    private void ShowInfoNotification(string message, float time = 1f)
    {
        infotext.gameObject.SetActive(true);
        infotext.text = message;
        StartCoroutine(WaitAndProceed(() =>
        {
            infotext.gameObject.SetActive(false);
        }, time));
    }
    IEnumerator WaitAndProceed(Action action, float time = 1f)
    {
        yield return new WaitForSeconds(time);
        action.Invoke();
    }
}
