using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class FriendRequests : MonoBehaviour
{
    [Header("UI Objects")]
     private GameObject friendrequestprefab;
    [SerializeField] private Transform friendrequestcontent;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private GameObject loadingpanel;

    private List<Sprite> ranklist;
    private List<Sprite> avatarlist;

    private FirebaseFirestore db;
    private FirebaseAuth auth;

    void Awake()
    {
        friendrequestprefab = Resources.Load<GameObject>($"Prefabs/UIPrefabs/friendrequest");
        avatarlist = Utilities.avatarlist;
        ranklist = Utilities.ranklist;
        foreach (Transform child in friendrequestcontent)
            Destroy(child.gameObject);
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            db = FirebaseFirestore.DefaultInstance;
            auth = FirebaseAuth.DefaultInstance;
            //await AddTestFriendRequests();
            await GetUserFriendRequests();
        });
    }

    //private async Task AddTestFriendRequests()
    //{
    //    var friendrequests = new List<Friend>
    //    {
    //        new Friend{ UserID = "EX2boN39TSdmdKWQ9jrodAhy4lf1" },
    //        new Friend{ UserID = "EX2boN39TSdmdKWQ9jrodAhy4lf1" },
    //        new Friend{ UserID = "EX2boN39TSdmdKWQ9jrodAhy4lf1" },
    //        new Friend{ UserID = "EX2boN39TSdmdKWQ9jrodAhy4lf1" },
    //        new Friend{ UserID = "EX2boN39TSdmdKWQ9jrodAhy4lf1" },
    //        new Friend{ UserID = "EX2boN39TSdmdKWQ9jrodAhy4lf1" },
    //        new Friend{ UserID = "EX2boN39TSdmdKWQ9jrodAhy4lf1" }
    //    };
    //    var userId = auth.CurrentUser.UserId;
    //    var docref = db.Collection("users").Document(userId);
    //    var ss = await docref.GetSnapshotAsync();
    //    if (ss.Exists)
    //    {
    //        var playerprofile = ss.ConvertTo<PlayerProfile>();
    //        playerprofile.FriendRequests = friendrequests;
    //        await docref.SetAsync(playerprofile);
    //    }
    //}

    public void RejectRequest(string fruserid)
    {
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            var docref = db.Collection("users").Document(auth.CurrentUser.UserId);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var frs = ss.GetValue<List<Friend>>("FriendRequests");
                frs.RemoveAll(rq => rq.UserID == fruserid);
                await docref.UpdateAsync("FriendRequests",frs);
                infotext.text = "Request rejected.";
            }
            await GetUserFriendRequests();
        });
    }
    public void AcceptRequest(string fruserid)
    {
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            var docref = db.Collection("users").Document(auth.CurrentUser.UserId);
            var frdocref = db.Collection("users").Document(fruserid);
            await db.RunTransactionAsync(async transaction =>
            {
                var ss = await transaction.GetSnapshotAsync(docref);
                var frss = await transaction.GetSnapshotAsync(frdocref);
                if (!ss.Exists || !frss.Exists)
                {
                    infotext.text = "An error occured. Please try again.";
                    return;
                }

                var frs = ss.GetValue<List<Friend>>("FriendRequests");
                frs.RemoveAll(rq => rq.UserID == fruserid);
                transaction.Update(docref,"FriendRequests", frs);
                var fs = ss.GetValue<List<Friend>>("Friends");
                fs.Add(new Friend { UserID = fruserid });
                transaction.Update(docref, "Friends", fs);


                var frfs = frss.GetValue<List<Friend>>("Friends");
                frfs.Add(new Friend { UserID = auth.CurrentUser.UserId });
                transaction.Update(frdocref, "Friends", frfs);
            });
            infotext.text = "Request accepted successfuly.";
            await GetUserFriendRequests();
        });
    }

    private Task GetUserFriendRequests()
    {
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (!ss.Exists)
            {
                infotext.text = "Can not access to your Player profile info.";
                return;
            }

            var playerprofile = ss.ConvertTo<PlayerProfile>();

            if (playerprofile == null)
            {
                infotext.text = "Can not access to your Player profile info.";
                return;
            }
            if (playerprofile.FriendRequests.Count <= 0)
            {
                infotext.text = "You have not any request.";
                return;
            }
            else infotext.text = string.Empty;
            
            var tasks = playerprofile.FriendRequests.Select(async fr =>
            {
                var frdocref = db.Collection("users").Document(fr.UserID);
                var frss = await frdocref.GetSnapshotAsync();
                if (frss.Exists)
                {

                    var friendpre = Instantiate(friendrequestprefab, friendrequestcontent).transform;
                    var rankNumber = frss.GetValue<int>("RankNumber");
                    friendpre.GetChild(0).GetComponent<Image>().sprite = avatarlist.FirstOrDefault(a => a.name == frss.GetValue<string>("AvatarName"));
                    friendpre.GetChild(1).GetComponent<Image>().sprite = ranklist[rankNumber];
                    friendpre.GetChild(2).GetComponent<TextMeshProUGUI>().text = frss.GetValue<string>("Username");
                    friendpre.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[rankNumber];
                    friendpre.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[rankNumber];

                    var reject = friendpre.GetChild(4).GetComponent<Button>();
                    reject.onClick.RemoveAllListeners();
                    reject.onClick.AddListener(() => RejectRequest(fr.UserID));

                    var accept = friendpre.GetChild(5).GetComponent<Button>();
                    accept.onClick.RemoveAllListeners();
                    accept.onClick.AddListener(() => AcceptRequest(fr.UserID));
                }
            });
            await Task.WhenAll(tasks);
            friendrequestcontent.transform.position = new Vector3(friendrequestcontent.transform.position.x, -5000f, 0);
        });
        return Task.CompletedTask;
    }

    public void Back() => SceneManager.LoadScene("Friends");


}

