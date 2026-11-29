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
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Match : MonoBehaviourPunCallbacks
{
    [SerializeField] private GameObject loadingformatch;
    [SerializeField] private GameObject player1;
    [SerializeField] private GameObject player2;
    private Sprite aiImage;
    [SerializeField] private Button btn_back;

    FirebaseAuth auth;
    FirebaseFirestore db;
    bool isOnline;
    bool israndom;
    int aiDepth;
    Sprite emptyimage;
    List<Sprite> achImageList;

    private List<Sprite> avatarlist;
    private List<Sprite> ranklist;

    private void Awake()
    {
        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
        avatarlist = Utilities.avatarlist;
        achImageList = avatarlist.GetRange(1, avatarlist.Count - 1);
        ranklist = Utilities.ranklist;
        aiImage = Utilities.aiimage;
        emptyimage = Utilities.emptyimage;
    }
    private void Start()
    {
        btn_back.interactable = false;
        isOnline = PlayerPrefs.GetInt("isonline") == 1;
        israndom = PlayerPrefs.GetInt("israndom") == 1;
        aiDepth = PlayerPrefs.GetInt("aiDepth");
        var userId = auth.CurrentUser.UserId;

        if (isOnline)
        {
            loadingformatch.SetActive(false);//ne olur ne olmaz diye 
            if (PhotonNetwork.InRoom)
            {
                if (israndom)
                {
                    var playerCount = PhotonNetwork.CurrentRoom.PlayerCount;

                    if (playerCount != 1 && playerCount != 2) SceneManager.LoadScene("Pvp");
                    else if (playerCount == 1)
                    {
                        PhotonNetwork.LocalPlayer.CustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;
                        SetPlayerProfile(player1, userId);
                        loadingformatch.SetActive(true);
                        btn_back.interactable = true;
                    }
                    else if (playerCount == 2)
                    {
                        PhotonNetwork.LocalPlayer.CustomProperties = PhotonNetwork.CurrentRoom.CustomProperties;
                        btn_back.interactable = false;
                        Debug.Log(PhotonNetwork.PlayerListOthers[0]);
                        SetPlayerProfile(player2, userId);
                        SetPlayerProfile(player1, PhotonNetwork.PlayerListOthers[0].UserId);


                        PhotonNetwork.PlayerList[0].SetCustomProperties(
                            new ExitGames.Client.Photon.Hashtable
                            {
            { "isWhite", true }
                            });

                        PhotonNetwork.PlayerList[1].SetCustomProperties(
                            new ExitGames.Client.Photon.Hashtable
                            {
            { "isWhite", false }
                            });

                        GoMatch();
                    }
                }
                else
                {
                    btn_back.interactable = false;
                    if (PhotonNetwork.IsMasterClient)
                    {
                        SetPlayerProfile(player1, userId);
                        if (PhotonNetwork.PlayerListOthers.Length > 0)
                        {
                            SetPlayerProfile(player2, PhotonNetwork.PlayerListOthers[0].UserId);
                        }
                    }
                    else
                    {
                        SetPlayerProfile(player2, userId);
                        if (PhotonNetwork.PlayerListOthers.Length > 0)
                        {
                            SetPlayerProfile(player1, PhotonNetwork.PlayerListOthers[0].UserId);
                        }
                    }
                    GoMatch();
                }
            }
        }
        else
        {
            btn_back.interactable = true;
            SetPlayerProfile(player1, userId);
            var pl1t = player2.transform;
            var aiRankNumber = Utilities.aiRankIndexList[aiDepth - 1];
            pl1t.GetChild(0).GetComponent<Image>().sprite = aiImage;
            pl1t.GetChild(1).GetComponent<TextMeshProUGUI>().text = "Player AI";
            pl1t.GetChild(2).GetComponent<Image>().sprite = ranklist[aiRankNumber];
            pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[aiRankNumber];
            pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[aiRankNumber];
            pl1t.GetChild(4).gameObject.SetActive(false);
            pl1t.GetChild(5).gameObject.SetActive(false);
            pl1t.GetChild(6).gameObject.SetActive(false);
            GoMatch();
        }
    }
    private async void SetPlayerProfile(GameObject player, string userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            Debug.LogWarning($"{player.name} için gelen userId boþ! Profil yükleme iptal edildi.");
            return;
        }
        if (userId == auth.CurrentUser.UserId)
        {
            var (username, avatarName, rankNumber) = await Utilities.GetUserProfile(userId);
            var pl1t = player.transform;
            pl1t.GetChild(0).GetComponent<Image>().sprite = avatarlist.FirstOrDefault(a => a.name == avatarName);
            pl1t.GetChild(1).GetComponent<TextMeshProUGUI>().text = username;
            pl1t.GetChild(2).GetComponent<Image>().sprite = ranklist[rankNumber];
            pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[rankNumber];
            pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[rankNumber];

            var shownachlist = await Utilities.GetShownAchievements(auth.CurrentUser.UserId);
            for (int i = 0; i < 3; i++)
            {
                var img = pl1t.GetChild(i + 4).GetComponent<Image>();
                if (shownachlist[i] >= 0)
                {
                    img.sprite = achImageList[shownachlist[i]];
                }
                else if (shownachlist[i] == -1)
                {
                    img.sprite = emptyimage;
                }
            }
            return;
        }
        var docref = db.Collection("users").Document(userId);

        try
        {
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var pp = ss.ConvertTo<PlayerProfile>();
                var pl2t = player.transform;
                pl2t.GetChild(0).GetComponent<Image>().sprite = avatarlist.FirstOrDefault(a => a.name == pp.AvatarName);
                pl2t.GetChild(1).GetComponent<TextMeshProUGUI>().text = pp.Username;
                pl2t.GetChild(2).GetComponent<Image>().sprite = ranklist[pp.RankNumber];
                pl2t.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[pp.RankNumber];
                pl2t.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[pp.RankNumber];
                var shownachlist = pp.ShownAchievements;
                for (int i = 0; i < 3; i++)
                {
                    var img = pl2t.GetChild(i + 4).GetComponent<Image>();
                    if (shownachlist[i] >= 0)
                    {
                        img.sprite = achImageList[shownachlist[i]];
                    }
                    else if (shownachlist[i] == -1)
                    {
                        img.sprite = emptyimage;
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.Log(e);
        }
    }
    void GoMatch()
    {
        loadingformatch.SetActive(false);
        if (isOnline)
        {

            StartCoroutine(WaitAndProceed(() =>
            {
                PhotonNetwork.LoadLevel("Game");
            }, 2f));
        }
        else
        {
            StartCoroutine(WaitAndProceed(() =>
            {
                SceneManager.LoadScene("Game");
            }, 2f));
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        SetPlayerProfile(player2, PhotonNetwork.PlayerListOthers[0].UserId);
        GoMatch();
    }

    IEnumerator WaitAndProceed(Action action, float time = 1f)
    {
        yield return new WaitForSeconds(time);
        action?.Invoke();
    }
    public void Back() => SceneManager.LoadScene("MainMenu");
}
