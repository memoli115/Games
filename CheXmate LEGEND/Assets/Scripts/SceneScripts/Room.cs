using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class Room : MonoBehaviourPunCallbacks
{
    [SerializeField] private GameObject player1;
    [SerializeField] private GameObject player2;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private TextMeshProUGUI roomcode;
    [SerializeField] private GameObject invitefriendpanel;
    [SerializeField] private GameObject invitefriendprefab;
    [SerializeField] private Transform invitefriendcontent;
    [SerializeField] private GameObject btn_invitefriend;
    [SerializeField] private GameObject playeraipanel;
    [SerializeField] private GameObject timer;
    [SerializeField] private GameObject playerchecker;
    [SerializeField] private GameObject matchinfopanel;
    [SerializeField] private GameObject offlineroomsettingspanel;
    [SerializeField] private GameObject onlineroomsettingspanel;
    [SerializeField] private GameObject btn_copyroomcode;
    [SerializeField] private GameObject btn_roomsettings;
    [SerializeField] private Button btn_go;
    [SerializeField] private GameObject doublecheck;
    [SerializeField] private GameObject loadingpanel;

    private Sprite ontoggleimg;
    private Sprite offtoggleimg;
    [Header("Online Room Properties")]
    [SerializeField] private TMP_Dropdown ddtimelimit;
    [SerializeField] private TMP_Dropdown ddtimeincrement;
    [SerializeField] private TMP_Dropdown ddcolor;
    [SerializeField] private TMP_Dropdown ddgamemode;
    [SerializeField] private Button tgallowrematch;

    [Header("Offline Room Properties")]
    [SerializeField] private TMP_Dropdown ddtimelimitoff;
    [SerializeField] private TMP_Dropdown ddtimeincrementoff;
    [SerializeField] private TMP_Dropdown ddcoloroff;
    [SerializeField] private TMP_Dropdown ddgamemodeoff;
    [SerializeField] private TMP_Dropdown ddaidifficultyoff;
    [SerializeField] private TMP_Dropdown ddaipersonalityoff;

    private FirebaseFirestore db;
    private FirebaseAuth auth;
    private int remainingTime = 60;
    private Coroutine timerCoroutine;
    private bool isOnline;
    private int aiDepth;
    private int aiPersonality;

    private List<Sprite> avatarlist;
    private List<Sprite> ranklist;

    private void Awake()
    {
        avatarlist = Utilities.avatarlist;
        ranklist = Utilities.ranklist;
        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
        ontoggleimg = Resources.Load<Sprite>("Images/Icons/onicon");
        offtoggleimg = Resources.Load<Sprite>("Images/Icons/officon");
    }
    private void Start()
    {
        tgallowrematch.onClick.RemoveAllListeners();
        tgallowrematch.onClick.AddListener(() => { Toggle(tgallowrematch.image); });

        ddtimelimit.onValueChanged.RemoveAllListeners();
        ddtimelimit.onValueChanged.AddListener((val) => { ToggleTimeLimit(val); });
        ddtimeincrement.interactable = ddtimelimit.value > 0;

        ddtimelimitoff.onValueChanged.RemoveAllListeners();
        ddtimelimitoff.onValueChanged.AddListener((val) => { ToggleTimeLimitOff(val); });
        ddtimeincrementoff.interactable = ddtimelimitoff.value > 0;

        isOnline = PlayerPrefs.GetInt("isonline") == 1;
        var userId = auth.CurrentUser.UserId;
        StartCoroutine(SetRoomcode());
        if (isOnline)
        {
            playeraipanel.SetActive(false);
            if (PhotonNetwork.InRoom)
            {
                PhotonNetwork.LocalPlayer.CustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;
                if (PhotonNetwork.IsMasterClient)
                {
                    SetPlayerProfile(player1, userId);
                    if (PhotonNetwork.PlayerListOthers.Length > 0)
                    {
                        btn_invitefriend.SetActive(false);
                        player2.SetActive(true);
                        SetPlayerProfile(player2, PhotonNetwork.PlayerListOthers[0].UserId);
                    }

                    btn_roomsettings.GetComponent<Button>().interactable = true;
                }
                else
                {
                    btn_invitefriend.SetActive(false);
                    player2.SetActive(true);
                    SetPlayerProfile(player2, userId);
                    if (PhotonNetwork.PlayerListOthers.Length > 0)
                    {
                        var masterUserId = PhotonNetwork.PlayerListOthers[0].UserId;
                        SetPlayerProfile(player1, masterUserId);
                    }

                    btn_roomsettings.GetComponent<Button>().interactable = false;
                }
                SetIsReady(false);
            }
        }
        else
        {
            if (!PlayerPrefs.HasKey("aiColor"))
                PlayerPrefs.SetInt("aiColor", 0);

            if (!PlayerPrefs.HasKey("aiGameMode"))
                PlayerPrefs.SetInt("aiGameMode", 0);

            if (!PlayerPrefs.HasKey("aiPersonality"))
                PlayerPrefs.SetInt("aiPersonality", 0);

            if (!PlayerPrefs.HasKey("aiDepth"))
                PlayerPrefs.SetInt("aiDepth", 1);

            aiDepth = PlayerPrefs.GetInt("aiDepth");
            aiPersonality = PlayerPrefs.GetInt("aiPersonality");
            SetPlayerProfile(player1, userId);
            roomcode.text = string.Empty;
            btn_copyroomcode.SetActive(false);
            player2.SetActive(false);
            btn_invitefriend.SetActive(false);
            playeraipanel.SetActive(true);
        }
    }
    public void SetIsReady(bool val)
    {
        PhotonNetwork.LocalPlayer.SetCustomProperties(
            new Hashtable
            {
                { "isReady", val }
            });
    }
    public void ToggleTimeLimit(int val) => ddtimeincrement.interactable = val > 0;
    public void ToggleTimeLimitOff(int val) => ddtimeincrementoff.interactable = val > 0;
    public void Toggle(Image image) => image.sprite = image.sprite == ontoggleimg ? offtoggleimg : ontoggleimg;
    IEnumerator SetRoomcode()
    {
        while (!PhotonNetwork.InRoom)
        {
            yield return null;
        }
        roomcode.text = PhotonNetwork.CurrentRoom.Name;
    }

    private async void SetPlayerProfile(GameObject player, string userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            Debug.LogWarning($"{player.name} için gelen userId boþ! Profil yükleme iptal edildi.");
            return;
        }
        var docref = db.Collection("users").Document(userId);

        if (userId == auth.CurrentUser.UserId)
        {
            var (username, avatarName, rankNumber) = await Utilities.GetUserProfile(userId);
            var pl1t = player.transform;
            pl1t.GetChild(0).GetComponent<Image>().sprite = avatarlist.FirstOrDefault(a => a.name == avatarName);
            pl1t.GetChild(1).GetComponent<TextMeshProUGUI>().text = username;
            pl1t.GetChild(2).GetComponent<Image>().sprite = ranklist[rankNumber];
            pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[rankNumber];
            pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[rankNumber];
            return;
        }
        try
        {
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var pp = ss.ConvertTo<PlayerProfile>();
                var pl1t = player.transform;
                pl1t.GetChild(0).GetComponent<Image>().sprite = avatarlist.FirstOrDefault(a => a.name == pp.AvatarName);
                pl1t.GetChild(1).GetComponent<TextMeshProUGUI>().text = pp.Username;
                pl1t.GetChild(2).GetComponent<Image>().sprite = ranklist[pp.RankNumber];
                pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[pp.RankNumber];
                pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[pp.RankNumber];

            }
        }
        catch (Exception e)
        {
            Debug.Log(e);
        }
    }
    public void Back()
    {
        if (isOnline)
        {
            var question = PhotonNetwork.IsMasterClient ? "Do you want to close room?" : "Do you want to leave room?";
            Utilities.ShowDoubleCheck(doublecheck, () => { }, () =>
            {
                PhotonNetwork.LeaveRoom();
            }, question);
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
    public void Go()
    {
        if (isOnline)
        {
            if (PhotonNetwork.PlayerListOthers.Length == 0)
            {
                ShowInfoNotification("Please wait other player!");
                return;
            }

            btn_go.interactable = false;
            matchinfopanel.SetActive(true);
            matchinfopanel.transform.GetChild(0).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "You are ready, please wait for other player...";
            SetIsReady(true);
        }
        else
        {
            PhotonNetwork.LoadLevel("Match");
        }
    }
    public void BackToRoom()
    {
        SetIsReady(false);
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
        timer.SetActive(false);
        playerchecker.SetActive(false);
        matchinfopanel.SetActive(false);
        btn_go.interactable = true;
    }
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (changedProps.ContainsKey("isReady"))
        {
            CheckPlayerCount();
        }
    }

    private void CheckPlayerCount()
    {
        if (PhotonNetwork.CurrentRoom.PlayerCount < 2) return;
        Player player1 = PhotonNetwork.PlayerList[0];
        Player player2 = PhotonNetwork.PlayerList[1];

        bool p1Ready = player1.CustomProperties.ContainsKey("isReady") && (bool)player1.CustomProperties["isReady"];
        bool p2Ready = player2.CustomProperties.ContainsKey("isReady") && (bool)player2.CustomProperties["isReady"];

        if (!p1Ready && !p2Ready)
        {
            timer.SetActive(false);
            playerchecker.SetActive(false);
            matchinfopanel.SetActive(false);
        }
        else if ((p1Ready && !p2Ready) || (!p1Ready && p2Ready))
        {
            if (timerCoroutine != null)
            {
                StopCoroutine(timerCoroutine);
                timerCoroutine = null;
            }
            playerchecker.SetActive(true);
            playerchecker.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "1/2";
            timer.SetActive(true);
            timer.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "60";
            remainingTime = 60;
            timerCoroutine = StartCoroutine(StartWaitingTimer());
        }
        else if (p1Ready && p2Ready)
        {
            PhotonNetwork.LoadLevel("Match");
        }

    }

    IEnumerator StartWaitingTimer()
    {
        var waitasecond = new WaitForSecondsRealtime(1);

        while (remainingTime > 0)
        {
            timer.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = remainingTime.ToString("D2");

            yield return waitasecond;

            remainingTime--;
        }

        if (remainingTime <= 0)
        {
            timer.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "00";
            OnTimerExpired();
        }
        else
        {
            SceneManager.LoadScene("Match");
        }
    }
    private void OnTimerExpired()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }//yukarýdaki if, nolur nolmaz kontrolü
        BackToRoom();

    }
    public void CopyRoomName()
    {
        GUIUtility.systemCopyBuffer = roomcode.text.Trim();
        ShowInfoNotification("Room code copied", .8f);
    }
    public void ShowRoomSettings()
    {
        if (isOnline)
        {
            if (PhotonNetwork.IsMasterClient) ShowOnlineRoomSettings();
        }
        else ShowOfflineRoomSettings();
    }
    public void ShowOfflineRoomSettings()
    {
        offlineroomsettingspanel.SetActive(true);
        //ddtimelimitoff.value = PlayerPrefs.GetInt("aiTimeLimit");
        //ddtimeincrementoff.value = PlayerPrefs.GetInt("aiTimeIncrement");
        ddcoloroff.value = PlayerPrefs.GetInt("aiColor");
        ddgamemodeoff.value = PlayerPrefs.GetInt("aiGameMode");
        ddaipersonalityoff.value = PlayerPrefs.GetInt("aiPersonality");
        ddaidifficultyoff.value = PlayerPrefs.GetInt("aiDepth")-1;
    }
    public void SaveOfflineRoomSettings()
    {
        //PlayerPrefs.SetInt("aiTimeLimit", ddtimelimitoff.value);
        //PlayerPrefs.SetInt("aiTimeIncrement",ddtimeincrementoff.value );
        PlayerPrefs.SetInt("aiColor",ddcoloroff.value );
        PlayerPrefs.SetInt("aiGameMode",ddgamemodeoff.value );
        PlayerPrefs.SetInt("aiPersonality", ddaipersonalityoff.value);
        PlayerPrefs.SetInt("aiDepth", ddaidifficultyoff.value+1);
        aiDepth = ddaidifficultyoff.value + 1;
        aiPersonality = ddaipersonalityoff.value;
        PlayerPrefs.Save();
    }
    public void ShowOnlineRoomSettings()
    {
        onlineroomsettingspanel.SetActive(true);
        var roomProps = PhotonNetwork.PlayerList[0].CustomProperties;

        ddtimelimit.value = roomProps["timeLimit"] switch
        {
            0 => 0,
            1 => 1,
            3 * 60 => 2,
            5 * 60 => 3,
            10 * 60 => 4,
            15 * 60 => 5,
            30 * 60 => 6,
            _ => 0,
        };

        ddtimeincrement.value = roomProps["timeIncrement"] switch
        {
            0 => 0,
            1 => 1,
            2 => 2,
            5 => 3,
            10 => 4,
            _ => 0,
        };

        var colorisrandom = PlayerPrefs.GetInt("colorisrandom");
        if (colorisrandom == 1)
        {
            ddcolor.value = 0;
        }
        else
        {
            ddcolor.value = roomProps["isWhite"] switch
            {
                true => 1,
                false => 2,
                _ => 0,
            };
        }

        ddgamemode.value = roomProps["gameMode"] switch
        {
            GameMode.Fun => 0,
            GameMode.Ranked => 1,
            _ => 0
        };
        foreach (var prop in roomProps)
        {

            Debug.Log(prop.Key + " => " + prop.Value);
        }
        tgallowrematch.GetComponent<Image>().sprite = (bool)roomProps["allowRematch"] ? ontoggleimg : offtoggleimg;
    }
    
    //public void SetAIDepth(int value)
    //{
    //    PlayerPrefs.SetInt("aiDepth", value + 1);
    //    aiDepth = value + 1;
    //}
    //public void SetAIPersonality(int value)
    //{
    //    PlayerPrefs.SetInt("aiPersonality", value);
    //    aiPersonality = value;
    //}

    public void HideRoomSettings()
    {
        onlineroomsettingspanel.SetActive(false);
        offlineroomsettingspanel.SetActive(false);
        if (isOnline)
        {
            SaveOnlineRoomSettings();
            BackToRoom();
        }
        else
        {
            SaveOfflineRoomSettings();
        }
    }

    private void SaveOnlineRoomSettings()
    {
        var timeLimit = GetTimeLimit(ddtimelimit.value);
        var timeIncrement = GetTimeIncrement(ddtimeincrement.value);
        var color = AssignColorType(ddcolor.value);
        var gameMode = GetGameMode(ddgamemode.value);
        var allowrematch = tgallowrematch.GetComponent<Image>().sprite == ontoggleimg;

        if (ddcolor.value == 0) PlayerPrefs.SetInt("colorisrandom", 1);
        else PlayerPrefs.SetInt("colorisrandom", 0);

        var roomOps = new ExitGames.Client.Photon.Hashtable
            {
                { "timeLimit", timeLimit },
                { "timeIncrement", timeIncrement },
                { "isWhite", color },
                { "gameMode", gameMode },
                { "allowRematch", allowrematch },
            };
        PhotonNetwork.PlayerList[0].SetCustomProperties(roomOps);

        if (PhotonNetwork.PlayerListOthers.Length > 0)
        {
            roomOps["isWhite"] = !color;
            PhotonNetwork.PlayerList[1].SetCustomProperties(roomOps);
        }

    }

    int GetTimeLimit(int val)
    {
        return val switch
        {
            0 => 0,
            1 => 1 * 60,
            2 => 3 * 60,
            3 => 5 * 60,
            4 => 10 * 60,
            5 => 15 * 60,
            6 => 30 * 60,
            _ => 0
        };
    }
    int GetTimeIncrement(int val)
    {
        return val switch
        {
            0 => 0,
            1 => 1,
            2 => 2,
            3 => 5,
            4 => 10,
            _ => 0
        };
    }
    bool AssignColorType(int val)
    {
        return val switch
        {
            0 => UnityEngine.Random.Range(0, 100) % 2 == 0,
            1 => true,
            2 => false,
            _ => true
        };
    }

    GameMode GetGameMode(int val)
    {
        return val switch
        {
            0 => GameMode.Ranked,
            1 => GameMode.Fun,
            _ => GameMode.Fun
        };
    }

    public async void ShowFriendInvite()
    {
        await GetUserFriends();
    }
    public void HideFriendInvite() => invitefriendpanel.SetActive(false);

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        btn_invitefriend.SetActive(false);
        player2.SetActive(true);
        SetPlayerProfile(player2, newPlayer.UserId);
        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.CurrentRoom.IsVisible = false;
    }
    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            player2.SetActive(false);
            btn_invitefriend.SetActive(true);
            PhotonNetwork.CurrentRoom.IsOpen = true;
            PhotonNetwork.CurrentRoom.IsVisible = true;
        }
    }
    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        PhotonNetwork.LeaveRoom();
        SceneManager.LoadScene("MainMenu");
    }



    private Task GetUserFriends()
    {
        foreach (Transform child in invitefriendcontent)
            Destroy(child.gameObject);
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (!ss.Exists)
            {
                infotext.text = "Can not access to your Player profile info! Please reload scene.";
                return;
            }


            var friends = ss.GetValue<List<Friend>>("Friends");

            if (friends.Count <= 0)
            {
                infotext.text = "You have not any friends.";
                return;
            }
            else infotext.text = string.Empty;

            // Bütün friend snapshotlarýný paralel al
            var tasks = friends.Select(async fr =>
            {
                var frdocref = db.Collection("users").Document(fr.UserID);
                var frss = await frdocref.GetSnapshotAsync();
                if (frss.Exists)
                {
                    var friendpre = Instantiate(invitefriendprefab, invitefriendcontent).transform;
                    var rankNumber = frss.GetValue<int>("RankNumber");
                    friendpre.GetChild(0).GetComponent<Image>().sprite = avatarlist.FirstOrDefault(a => a.name == frss.GetValue<string>("AvatarName"));
                    friendpre.GetChild(1).GetComponent<Image>().sprite = ranklist[rankNumber];
                    friendpre.GetChild(2).GetComponent<TextMeshProUGUI>().text = frss.GetValue<string>("Username");
                    friendpre.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[rankNumber];
                    friendpre.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[rankNumber];

                    var unfriend = friendpre.GetChild(4).GetComponent<Button>();
                    unfriend.onClick.RemoveAllListeners();
                    unfriend.onClick.AddListener(() => SendGameInvite(fr.UserID, roomcode.text));

                    friendpre.GetChild(5).GetComponent<Image>().color = Utilities.IsOnline(frss.GetValue<Timestamp>("LastSeen")) ? Color.green : Color.red;
                    if (friendpre.GetChild(5).GetComponent<Image>().color == Color.green)
                    {
                        friendpre.SetSiblingIndex(0);
                    }
                }
            });
            await Task.WhenAll(tasks);
            invitefriendcontent.transform.position = new Vector3(invitefriendcontent.transform.position.x, -5000f, 0);
            invitefriendpanel.SetActive(true);
        });
        return Task.CompletedTask;
    }

    private void SendGameInvite(string fruserid, string roomcode)
    {

        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var frdocref = db.Collection("users").Document(fruserid);
            var frss = await frdocref.GetSnapshotAsync();
            var docref = db.Collection("users").Document(auth.CurrentUser.UserId);
            var ss = await docref.GetSnapshotAsync();
            if (frss.Exists)
            {
                var frgameinvites = frss.GetValue<List<GameInvite>>("GameInvites");
                var frusername = frss.GetValue<string>("Username");
                var inviter = ss.GetValue<string>("Username");
                frgameinvites.RemoveAll(g => g.Username == inviter);
                if (frgameinvites.Count >= Utilities.MaxGameInviteCount)
                {
                    ShowInfoNotification($"{frusername}'s game invite box is full.");
                    return;
                }
                frgameinvites.Add(new GameInvite
                {
                    RoomName = roomcode,
                    Username = inviter
                });
                await frdocref.UpdateAsync("GameInvites", frgameinvites);
                ShowInfoNotification($"'{frusername}' successfuly invited.", 2f);
            }
            HideFriendInvite();
        });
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
public enum ColorType
{
    White,
    Black,
    Random
}
public enum GameMode
{
    Fun,
    Ranked
}
//public class OnlineRoomSettings
//{
//    public int TimeLimit;
//    public int TimeIncrement;
//    public ColorType ColorType;
//    public GameMode GameMode;
//    public bool AllowRematch;
//}
