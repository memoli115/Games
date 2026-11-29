using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FriendList : MonoBehaviour
{
    [Header("UI Objects")]
    [SerializeField] private GameObject sendmessagepanel;
    private GameObject friendprefab;
    [SerializeField] private Transform friendcontent;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private TMP_InputField messagecontent;
    [SerializeField] private Button sendrequest;
    [SerializeField] private GameObject doublecheck;
    [SerializeField] private GameObject loadingpanel;


    private List<Sprite> avatarlist;
    private List<Sprite> ranklist;

    private FirebaseFirestore db;
    private FirebaseAuth auth;

    void Awake()
    {
        friendprefab = Resources.Load<GameObject>($"Prefabs/UIPrefabs/friend");
        avatarlist = Utilities.avatarlist;
        ranklist = Utilities.ranklist;
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;
        GetUserFriends();
    }

    /*private async Task AddTestFriends()
    {
        var friends = new List<Friend>
            {
                new Friend{ UserID = "EX2boN39TSdmdKWQ9jrodAhy4lf1" },
            };
        var userId = auth.CurrentUser.UserId;
        var docref = db.Collection("users").Document(userId);
        var ss = await docref.GetSnapshotAsync();
        PlayerProfile playerprofile = null;
        if (ss.Exists)
        {
            playerprofile = ss.ConvertTo<PlayerProfile>();
            playerprofile.Friends = friends;
            await docref.SetAsync(playerprofile);
        }
    }*/

    public void ShowSendMessagePanel(string fruserid)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, () =>
        {
            sendmessagepanel.SetActive(true);
            var messpanel = sendmessagepanel.transform.GetChild(0).gameObject;
            messpanel.transform.GetChild(0).GetComponent<TMP_InputField>().text = string.Empty;
            var markasread = messpanel.transform.GetChild(1).gameObject.GetComponent<Button>();
            markasread.onClick.RemoveAllListeners();
            markasread.onClick.AddListener(() => { SendMessageToFriend(fruserid); });
            return Task.CompletedTask;
        });
    }
    public void Unfriend(string fruserid)
    {
        var frusername = "";
        Utilities.ShowDoubleCheck(doublecheck, () => { }, () =>
        {
            Utilities.RunWithLoadingAsync(loadingpanel, async () =>
            {
                var docref = db.Collection("users").Document(auth.CurrentUser.UserId);
                var frdocref = db.Collection("users").Document(fruserid);
                var friend = new Friend();
                await db.RunTransactionAsync(async transaction =>
                {
                    var ss = await transaction.GetSnapshotAsync(docref);
                    var frss = await transaction.GetSnapshotAsync(frdocref);
                    if (!ss.Exists || !frss.Exists)
                    {
                        ShowInfoNotification("An error occured. Please try again.", 1.5f);
                        return;
                    }
                    frusername = frss.GetValue<string>("Username");
                    var frs = ss.GetValue<List<Friend>>("Friends");
                    frs.RemoveAll(f => f.UserID == fruserid);
                    await docref.UpdateAsync("Friends", frs);
                    var frs2 = frss.GetValue<List<Friend>>("Friends");
                    frs2.RemoveAll(f => f.UserID == auth.CurrentUser.UserId);
                    await frdocref.UpdateAsync("Friends", frs2);
                });
                ShowInfoNotification("Friend unfriended successfuly.", 1.5f);
                await GetUserFriends();
            });
        }, "Are you sure you want to remove this friend from your friends?");
    }

    private void SendMessageToFriend(string fruserid)
    {
        if (messagecontent.text.Length <= 0)
        {
            HideSendMessagePanel();
            ShowInfoNotification("You can not empty message!", 1.5f);
            return;
        }
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var frdocref = db.Collection("users").Document(fruserid);
            var frss = await frdocref.GetSnapshotAsync();
            if (frss.Exists)
            {
                var frplayerprofile = frss.ConvertTo<PlayerProfile>();
                if (frplayerprofile.Messages.Count >= Utilities.MaxFriendCount)
                {
                    ShowInfoNotification($"{frplayerprofile.Username}'s message box is full.", 1.5f);
                    return;
                }
                frplayerprofile.Messages.Add(new Message
                {
                    Content = messagecontent.text,
                    Date = System.DateTime.UtcNow,
                    IsRead = false,
                    UserId = auth.CurrentUser.UserId
                });
                await frdocref.SetAsync(frplayerprofile);
                ShowInfoNotification("Message sent successfuly.");
            }
            HideSendMessagePanel();
        });
    }

    public void HideSendMessagePanel() => sendmessagepanel.SetActive(false);

    private Task GetUserFriends()
    {
        foreach (Transform child in friendcontent)
            Destroy(child.gameObject);
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (!ss.Exists)
            {
                ShowInfoNotification("Can not access to your Player profile info.", 1.5f);
                return;
            }
            var friends = ss.GetValue<List<Friend>>("Friends");


            if (friends.Count <= 0)
            {
                infotext.text = "You have not any friends.";
                return;
            }
            else infotext.text = string.Empty;

            // Bütün friend snapshotlarını paralel al
            var tasks = friends.Select(async fr =>
            {
                var frdocref = db.Collection("users").Document(fr.UserID);
                var frss = await frdocref.GetSnapshotAsync();
                if (frss.Exists)
                {
                    var friendpre = Instantiate(friendprefab, friendcontent).transform;
                    var rankNumber = frss.GetValue<int>("RankNumber");
                    friendpre.GetChild(0).GetComponent<Image>().sprite = avatarlist.FirstOrDefault(a => a.name == frss.GetValue<string>("AvatarName"));
                    friendpre.GetChild(1).GetComponent<Image>().sprite = ranklist[rankNumber];
                    friendpre.GetChild(2).GetComponent<TextMeshProUGUI>().text = frss.GetValue<string>("Username");
                    friendpre.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[rankNumber];
                    friendpre.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[rankNumber];

                    var unfriend = friendpre.GetChild(4).GetComponent<Button>();
                    unfriend.onClick.RemoveAllListeners();
                    unfriend.onClick.AddListener(() => Unfriend(fr.UserID));

                    var sendmessage = friendpre.GetChild(5).GetComponent<Button>();
                    sendmessage.onClick.RemoveAllListeners();
                    sendmessage.onClick.AddListener(() => ShowSendMessagePanel(fr.UserID));
                    friendpre.GetChild(6).GetComponent<Image>().color = Utilities.IsOnline(frss.GetValue<Timestamp>("LastSeen")) ? Color.green : Color.red;
                    if (friendpre.GetChild(6).GetComponent<Image>().color == Color.green)
                    {
                        friendpre.SetSiblingIndex(0);
                    }
                }
            });
            await Task.WhenAll(tasks);
            friendcontent.transform.position = new Vector3(friendcontent.transform.position.x, -5000f, 0);
        });
        return Task.CompletedTask;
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
    public void Back() => SceneManager.LoadScene("Friends");

}

