using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    public TextMeshProUGUI cInfoText;
    public TextMeshProUGUI jInfoText;
    public TMP_InputField cRoomInputField;
    public TMP_InputField cUsernameInputField;
    public TMP_InputField jRoomInputField;
    public TMP_InputField jUsernameInputField;
    public GameObject TimeInfoPanel;
    public Button btnDisconnect;
    public Button btnReconnect;
    public TMP_Dropdown dd_time;
    private bool amICreater;
    private Timer TimerIns;
    private void Start()
    {
        btnDisconnect.interactable = false;
        btnReconnect.interactable = false;
        cUsernameInputField.text = PlayerPrefs.GetString("nickname") ?? "";
        jUsernameInputField.text = PlayerPrefs.GetString("nickname") ?? "";
        amICreater = true;
        TimerIns = new Timer();
    }

    public override void OnConnectedToMaster()
    {
        if(amICreater) cInfoText.text = "Joining to loby...";
        else jInfoText.text = "Joining to loby...";
        PhotonNetwork.JoinLobby();
    }
    public override void OnJoinedLobby()
    {
        if (amICreater)
        {
            if (TimerIns.Time == 0) TimerIns.Time = 300;
            var ht = new ExitGames.Client.Photon.Hashtable { { "time", TimerIns.Time } };
            cInfoText.text = "Creating room...";
            PhotonNetwork.CreateRoom(cRoomInputField.text.Trim(), new RoomOptions { MaxPlayers = 2, IsOpen = true, IsVisible = true,CustomRoomProperties= ht}, TypedLobby.Default);
        }
        else
        {
            jInfoText.text = "Joining to room...";
            PhotonNetwork.JoinRoom(jRoomInputField.text.Trim());
        }
    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        if (PhotonNetwork.PlayerList.Length > 1)
        {
            StartCoroutine(WaitAndProceed(() =>
            {
                if(amICreater){
                    PhotonNetwork.NickName = cUsernameInputField.text;
                }
                else {
                    PhotonNetwork.NickName = jUsernameInputField.text;
                }
                PlayerPrefs.SetString("nickname", PhotonNetwork.NickName);
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }));
        }
    }
    public override void OnJoinedRoom()
    {
        
        StartCoroutine(WaitAndProceed(() =>
        {
            if(amICreater) cInfoText.text = "Other player waiting...";

            if (PhotonNetwork.PlayerList.Length > 1)
            {
                jInfoText.text = "Initializing...";
                StartCoroutine(WaitAndProceed(() =>
                {
                    if (amICreater) {
                        PhotonNetwork.NickName = cUsernameInputField.text;
                    }
                    else {
                        PhotonNetwork.NickName = jUsernameInputField.text;
                    }
                    PlayerPrefs.SetString("nickname", PhotonNetwork.NickName);
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                }));
            }
            btnDisconnect.interactable = true;
        }));
    }

    public void CREATE_ROOM()
    {
        btnDisconnect.interactable = false;
        if (string.IsNullOrEmpty(cRoomInputField.text))
        {
            cInfoText.text = "Please enter the room name!";
            return;
        }
        if (string.IsNullOrEmpty(cUsernameInputField.text))
        {
            cInfoText.text = "Please enter the username!";
            return;
        }
        cInfoText.text = "Connecting to server...";
        btnDisconnect.interactable = true;
        btnReconnect.interactable = true;
        amICreater = true;
        PhotonNetwork.Disconnect();
        PhotonNetwork.ConnectUsingSettings();
    }
    public void JOIN_ROOM()
    {
        btnDisconnect.interactable = false;
        if (string.IsNullOrEmpty(jRoomInputField.text))
        {
            jInfoText.text = "Please enter the room name!";
            return;
        }
        if (string.IsNullOrEmpty(jUsernameInputField.text))
        {
            jInfoText.text = "Please enter the username!";
            return;
        }
        jInfoText.text = "Connecting to server...";
        amICreater = false;
        btnDisconnect.interactable = true;
        btnReconnect.interactable = true;
        PhotonNetwork.Disconnect();
        PhotonNetwork.ConnectUsingSettings();
    }


    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        btnDisconnect.interactable = true;
        cInfoText.text = "Create room failed.";
    }
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        btnDisconnect.interactable = true;
        jInfoText.text = "Join room failed.";
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        if (amICreater) cInfoText.text = "Disconnected due to: " + cause;
        else jInfoText.text = "Disconnected due to: " + cause;
        StartCoroutine(WaitAndProceed(() => {
            if (amICreater) cInfoText.text = "";
            else jInfoText.text = "";
        },3f));
    }

    public void Disconnect()
    {
        PhotonNetwork.Disconnect();
    }
    public void Reconnect()
    {
        if (amICreater) CREATE_ROOM();
        else JOIN_ROOM();
    }

    public void SetTime()
    {
        var seconds = 300;
        seconds = dd_time.value switch
        {
            0 => 300,
            1 => 600,
            2 => 1200,
            3 => 1800,
            4 => 3600,
            5 => 7200,
            6 => 18000,
            _ => 300,
        };
        TimerIns.Time = seconds;
        TimeInfoPanel.SetActive(true);
        var description = seconds < 3600 ? $"Timer setted {seconds / 60} minute" : $"Timer setted {seconds / 3600} hour";
        TimeInfoPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = description;
        StartCoroutine(WaitAndProceed(() => {
            TimeInfoPanel.SetActive(false);
        }));
    }

    IEnumerator WaitAndProceed(Action action, float time = 1f)
    {
        yield return new WaitForSeconds(time);
        action?.Invoke();
    }
}
