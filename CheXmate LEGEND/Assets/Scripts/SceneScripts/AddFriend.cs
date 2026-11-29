using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AddFriend:MonoBehaviour
{
    [SerializeField] private Image avatarimage;
    [SerializeField] private Image rankimage;
    [SerializeField] private TMP_InputField ifusername;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private TextMeshProUGUI usernametext;
    [SerializeField] private TextMeshProUGUI ranktext;
    [SerializeField] private Button sendrequest;
    [SerializeField] private GameObject loadingpanel;
    private FirebaseFirestore db;
    private FirebaseAuth auth;
    private string selectedfrID;

    private List<Sprite> avatarlist;
    private List<Sprite> ranklist;
    private Sprite emptyimage;

    private void Awake()
    {
        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;

        avatarlist = Utilities.avatarlist;
        ranklist = Utilities.ranklist;
        emptyimage = Utilities.emptyimage;

    }
    public void SearchUser()
    {
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            //self username control
            var myuserýd = auth.CurrentUser.UserId;
            var mydocref = db.Collection("users").Document(myuserýd);
            var myss = await mydocref.GetSnapshotAsync();
            var myusername = string.Empty;
            if (myss.Exists)
            {
                myusername = myss.GetValue<string>("Username");
            }
            if(myusername.Trim() == ifusername.text.Trim())
            {
                ShowInfoNotification("You can not request to yourself :D", 2f);
                return;
            }
            if(string.IsNullOrEmpty(ifusername.text))
            {
                ShowInfoNotification("Please enter the friend's username.", 2.5f);
                return;
            }
            var docref = db.Collection("usernames").Document(ifusername.text);
            var ss = await docref.GetSnapshotAsync();
            if (!ss.Exists)
            {
                ShowInfoNotification("User not found!", 1.5f);
                return;
            }
            if (ss.ContainsField("UserID"))
            {
                selectedfrID = ss.GetValue<string>("UserID");//setting founded friend id
                GetUserInfo();
                
            }
        });
    }
    private void GetUserInfo()
    {
        void clearUserInfoPanel()
        {
            usernametext.text = string.Empty;
            avatarimage.sprite = emptyimage;
            rankimage.sprite = emptyimage;
            ranktext.text = string.Empty;
        }
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            var docref = db.Collection("users").Document(selectedfrID);
            var frss = await docref.GetSnapshotAsync();
            var mydocref = db.Collection("users").Document(auth.CurrentUser.UserId);
            var ss = await mydocref.GetSnapshotAsync();
            if (frss.Exists && ss.Exists)
            {
                var frfriends = frss.GetValue<List<Friend>>("Friends");
                var friends = ss.GetValue<List<Friend>>("Friends");
                var frfriendrequests = frss.GetValue<List<Friend>>("FriendRequests");
                var friendrequests = ss.GetValue<List<Friend>>("FriendRequests");
                if (frfriends.Any(f => f.UserID == auth.CurrentUser.UserId) || friends.Any(f=>f.UserID == selectedfrID))
                {
                    clearUserInfoPanel();
                    infotext.text = "You are already friends.";
                    return;
                }
                else if (frfriendrequests.Any(f => f.UserID == auth.CurrentUser.UserId))
                {
                    clearUserInfoPanel();
                    infotext.text = "You have already sent a friend request.";
                    return;
                }
                else if (friendrequests.Any(r=>r.UserID == selectedfrID))
                {
                    clearUserInfoPanel();
                    infotext.text = "You have already request from this user. Please check your requests.";
                    return;
                }
                usernametext.text = frss.GetValue<string>("Username");
                avatarimage.sprite = avatarlist.FirstOrDefault(a => a.name == frss.GetValue<string>("AvatarName"));
                var frRankNaumber = frss.GetValue<int>("RankNumber");
                rankimage.sprite = ranklist[frRankNaumber];
                ranktext.text = Utilities.ranknamelist[frRankNaumber];
                ranktext.color = Utilities.rankTextColors[frRankNaumber];
                infotext.text = "User founded. You can send the request.";
                sendrequest.interactable = true;
            }
        });
    }

    public void SendFriendRequest()
    {
        void clearUserInfoPanel()
        {
            usernametext.text = string.Empty;
            avatarimage.sprite = emptyimage;
            rankimage.sprite = emptyimage;
            ranktext.text = string.Empty;
        }
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            var docref = db.Collection("users").Document(selectedfrID);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var fr = ss.GetValue<List<Friend>>("FriendRequests");
                fr.Add(new Friend { UserID = auth.CurrentUser.UserId });
                await docref.UpdateAsync("FriendRequests",fr);
                ShowInfoNotification("Request sended successfuly.",1.5f);
                StartCoroutine(WaitAndProceed(() =>
                {
                    clearUserInfoPanel();
                },1.5f));
            }
            sendrequest.interactable = false;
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
    public void Back() => SceneManager.LoadScene("Friends");
}
