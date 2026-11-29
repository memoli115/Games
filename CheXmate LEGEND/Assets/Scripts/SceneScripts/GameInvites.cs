using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameInvites : MonoBehaviourPunCallbacks
{
    [Header("UI Objects")]
    private GameObject gameinviteprefab;
    [SerializeField] private Transform gameinvitecontent;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private Button btnDeleteAll;
    [SerializeField] private GameObject loadingpanel;
    [SerializeField] private GameObject doublecheck;

    private FirebaseFirestore db;
    private FirebaseAuth auth;
    private string selectedroomname;
    async void Awake()
    {
        gameinviteprefab = Resources.Load<GameObject>("Prefabs/UIPrefabs/gameinvite");

        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
        //await AddTestGameInvites();
        await GetUserGameInvites();
    }
    private IEnumerator Start()
    {
        PlayerPrefs.SetInt("isonline", 1);
        if (!PhotonNetwork.IsConnected)
        {
            AuthenticationValues authValues = new AuthenticationValues();
            authValues.UserId = auth.CurrentUser.UserId;
            PhotonNetwork.AuthValues = authValues;
            infotext.text = "Connecting to server...";
            PhotonNetwork.ConnectUsingSettings();
        }
        while (!PhotonNetwork.IsConnectedAndReady)
        {
            yield return null;
        }

        if (!PhotonNetwork.InLobby)
        {
            infotext.text = "Joining to lobby...";
            PhotonNetwork.JoinLobby();

            while (!PhotonNetwork.InLobby)
            {
                yield return null;
            }
        }
    }
    //private async Task AddTestGameInvites()
    //{
    //    var gameinvites = new List<GameInvite>
    //    {
    //        new GameInvite
    //        {
    //            Username = "olala",RoomName = "18932132"
    //        },
    //        new GameInvite
    //        {
    //            Username = "olregfrd",RoomName = "12323132"
    //        },
    //        new GameInvite
    //        {
    //            Username = "olala",RoomName = "18932132"
    //        },
    //        new GameInvite
    //        {
    //            Username = "olregfrd",RoomName = "12323132"
    //        },
    //        new GameInvite
    //        {
    //            Username = "olala",RoomName = "18932132"
    //        },
    //        new GameInvite
    //        {
    //            Username = "olregfrd",RoomName = "12323132"
    //        },
    //        new GameInvite
    //        {
    //            Username = "olala",RoomName = "18932132"
    //        },
    //        new GameInvite
    //        {
    //            Username = "olregfrd",RoomName = "12323132"
    //        },
    //    };
    //    var userId = auth.CurrentUser.UserId;
    //    var docref = db.Collection("users").Document(userId);
    //    var ss = await docref.GetSnapshotAsync();
    //    PlayerProfile playerprofile = null;
    //    if (ss.Exists)
    //    {
    //        playerprofile = ss.ConvertTo<PlayerProfile>();
    //        playerprofile.GameInvites = gameinvites;
    //        await docref.SetAsync(playerprofile);
    //    }
    //}

    public void DeleteGameInvite(int giindex)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            List<GameInvite> gameinvites = null;
            if (ss.Exists)
            {
                gameinvites = ss.GetValue<List<GameInvite>>("GameInvites");
                if (gameinvites == null) infotext.text = "Can not access to your Player profile info.";
                gameinvites.RemoveAt(giindex);
                for (var i = 0; i < gameinvitecontent.transform.childCount; i++) Destroy(gameinvitecontent.transform.GetChild(i).gameObject);
                await docref.UpdateAsync("GameInvites", gameinvites);
            }
            await GetUserGameInvites();
        });
    }
    public void JoinGameInvite(int giindex, string roomname)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            List<GameInvite> gameinvites = null;
            if (!PhotonNetwork.IsConnectedAndReady || !PhotonNetwork.InLobby)
            {
                await GetUserGameInvites();
                ShowInfoNotification("Reconnected. Please try join again...", 3f);
                StartCoroutine(Start());
            }
            else if (ss.Exists && PhotonNetwork.IsConnectedAndReady && PhotonNetwork.InLobby)
            {
                infotext.text = "Joining the room...";
                SetRoomName(roomname);
                gameinvites = ss.GetValue<List<GameInvite>>("GameInvites");
                gameinvites.RemoveAt(giindex);
                Destroy(gameinvitecontent.transform.GetChild(giindex).gameObject);
                await docref.UpdateAsync("GameInvites", gameinvites);
                PhotonNetwork.JoinRoom(roomname);
            }
            await GetUserGameInvites();
        });
    }

    public void DeleteAllGameInvites()
    {
        Utilities.ShowDoubleCheck(doublecheck, () => { }, () =>
        {
            Utilities.RunWithLoadingAsync(loadingpanel, async () =>
            {
                var userId = auth.CurrentUser.UserId;
                var docref = db.Collection("users").Document(userId);
                var ss = await docref.GetSnapshotAsync();
                List<GameInvite> gameinvites = null;
                if (ss.Exists)
                {
                    gameinvites = ss.GetValue<List<GameInvite>>("GameInvites");
                    if (gameinvites == null) infotext.text = "Can not access to your Player profile info.";
                    gameinvites.Clear();
                    for (var i = 0; i < gameinvitecontent.transform.childCount; i++) Destroy(gameinvitecontent.transform.GetChild(i).gameObject);
                    await docref.UpdateAsync("GameInvites", gameinvites);
                }
                await GetUserGameInvites();
            });
        });
    }

    private void SetRoomName(string roomname) => selectedroomname = roomname;
    private Task GetUserGameInvites()
    {
        foreach (Transform child in gameinvitecontent)
            Destroy(child.gameObject);
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var gameinvites = ss.GetValue<List<GameInvite>>("GameInvites");
                if (gameinvites.Count <= 0)
                {
                    infotext.text = "You have not any game invite.";
                    return;
                }
                else infotext.text = string.Empty;

                for (int i = gameinvites.Count - 1; i >= 0; i--)
                {
                    GameInvite gi = gameinvites[i];
                    var index = i;
                    var gipre = Instantiate(gameinviteprefab).transform;
                    gipre.SetParent(gameinvitecontent.transform, false);
                    gipre.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = gi.Username;
                    var deletebutton = gipre.GetChild(2).gameObject.GetComponent<Button>();
                    deletebutton.onClick.RemoveAllListeners();
                    deletebutton.onClick.AddListener(() => DeleteGameInvite(index));
                    var joinbutton = gipre.GetChild(3).gameObject.GetComponent<Button>();
                    joinbutton.onClick.RemoveAllListeners();
                    joinbutton.onClick.AddListener(() => JoinGameInvite(index, gi.RoomName));
                }
            }

            gameinvitecontent.transform.position = new Vector3(gameinvitecontent.transform.position.x, -5000f, 0);
        });
        return Task.CompletedTask;
    }
    public void Back() => SceneManager.LoadScene("MainMenu");
    public override void OnJoinedLobby()
    {
        infotext.text = string.Empty;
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
    public override void OnJoinedRoom()
    {
        PhotonNetwork.LoadLevel("Room");
    }
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        switch (returnCode)
        {
            case ErrorCode.GameDoesNotExist:
                ShowInfoNotification("Room can not found! May be it was closed.", 2f);
                break;
            case ErrorCode.GameClosed:
                ShowInfoNotification("Room is closed!", 2f);
                break;
            case ErrorCode.GameFull:
                ShowInfoNotification("Room is already full.", 2f);
                break;
            default:
                ShowInfoNotification("Join room failed!", 2f);
                break;
        }
    }
    IEnumerator WaitAndProceed(Action action, float time = 1f)
    {
        yield return new WaitForSeconds(time);
        action.Invoke();
    }

}
