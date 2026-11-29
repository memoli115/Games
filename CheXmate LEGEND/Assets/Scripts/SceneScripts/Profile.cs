using Assets.Scripts;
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

public class Profile : MonoBehaviour
{

    [Header("UI Objects")]
    [SerializeField] private GameObject changeavatarpanel;
    [SerializeField] private GameObject changeusernamepanel;
    [SerializeField] private GameObject changeachievementspanel;
    [SerializeField] private GameObject profilepanel;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private Image avatarimage;
    [SerializeField] private Image avatarprevimage;
    [SerializeField] private Image rankimage;
    private Sprite emptyimage;
    [SerializeField] private GameObject usernametext;
    [SerializeField] private List<GameObject> achievementObjects;
    [SerializeField] private List<Image> profileAchievements;
    [SerializeField] private TextMeshProUGUI ranktext;
    [SerializeField] List<Image> avatarimages;
    [SerializeField] List<Image> achievementimages;
    [SerializeField] private GameObject loadingpanel;


    [Header("Sprites")]
    private List<Sprite> avatarlist;
    private List<Sprite> ranklist;
    private List<Sprite> achImagelist;

    private FirebaseFirestore db;
    private FirebaseAuth auth;
    private string myusername;
    private int selectedAchId;

    void Awake()
    {
        avatarlist = Utilities.avatarlist;
        ranklist = Utilities.ranklist;
        achImagelist = avatarlist.GetRange(1, avatarlist.Count - 1);
        emptyimage = Utilities.emptyimage;
        for (int i = 0; i < avatarimages.Count; i++)
        {
            avatarimages[i].sprite = avatarlist[i];
        }
        for (int i = 0; i != achievementimages.Count; i++)
        {
            achievementimages[i].sprite = achImagelist[i];
        }
        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
        GetProfileInfo();
    }

    private async void GetProfileInfo()
    {
        profilepanel.SetActive(false);

        var userprofile = await Utilities.GetUserProfile(auth.CurrentUser.UserId);
        usernametext.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = userprofile.username;
        myusername = userprofile.username;
        avatarimage.sprite = avatarlist.FirstOrDefault(a => a.name == userprofile.avatarName);
        rankimage.sprite = ranklist[userprofile.rankNumber];
        ranktext.text = Utilities.ranknamelist[userprofile.rankNumber];
        ranktext.color = Utilities.rankTextColors[userprofile.rankNumber];

        //achievements getting
        var shownachlist = await Utilities.GetShownAchievements(auth.CurrentUser.UserId);
        for (int i = 0; i < 3; i++)
        {
            var img = profileAchievements[i].GetComponent<Image>();
            if (shownachlist[i] >= 0)
            {
                img.sprite = achImagelist[shownachlist[i]];
            }
            else if (shownachlist[i] == -1)
            {
                img.sprite = emptyimage;
            }
        }
        profilepanel.SetActive(true);

    }




    public async void ShowChangeAchievements()
    {
        changeachievementspanel.SetActive(true);
        profilepanel.SetActive(false);
        var shownachlist = await Utilities.GetShownAchievements(auth.CurrentUser.UserId);
        for (int i = 0; i < 3; i++)
        {
            var img = achievementObjects[i].GetComponent<Image>();
            if (shownachlist[i] >= 0)
            {
                img.sprite = achImagelist[shownachlist[i]];
            }
            else if (shownachlist[i] == -1)
            {
                img.sprite = emptyimage;
            }
        }
    }
    public void ChangeAchievement(int id)
    {

        Debug.Log(id);
        if (selectedAchId != 1 && selectedAchId != 2 && selectedAchId != 3) return;
        achievementObjects[selectedAchId - 1].GetComponent<Image>().sprite = achImagelist.FirstOrDefault(a => a.name == "av_" + id);
        var l123 = new List<int>(3) { 1, 2, 3 };
        l123.RemoveAt(selectedAchId - 1);
        if (PlayerPrefs.GetInt("shownach" + l123[0]) == id)
        {
            PlayerPrefs.SetInt("shownach" + l123[0], -1);
            achievementObjects[l123[0] - 1].GetComponent<Image>().sprite = emptyimage;
        }
        else if (PlayerPrefs.GetInt("shownach" + l123[1]) == id)
        {
            PlayerPrefs.SetInt("shownach" + l123[1], -1);
            achievementObjects[l123[1] - 1].GetComponent<Image>().sprite = emptyimage;
        }
        PlayerPrefs.SetInt("shownach" + selectedAchId, id);
    }
    public void HideChangeAchievements()
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var docref = db.Collection("users").Document(auth.CurrentUser.UserId);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var shownachlist = ss.GetValue<List<int>>("ShownAchievements");
                var currlist = await Utilities.GetShownAchievements(auth.CurrentUser.UserId);
                if (shownachlist != null)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        var img = profileAchievements[i].GetComponent<Image>();
                        if (currlist[i] >= 0)
                        {
                            img.sprite = achImagelist[currlist[i]];
                        }
                        else if (currlist[i] == -1)
                        {
                            img.sprite = emptyimage;
                        }
                        shownachlist[i] = currlist[i];
                    }
                    await docref.UpdateAsync("ShownAchievements", shownachlist);
                }
            }
        });
        selectedAchId = -1;
        changeachievementspanel.SetActive(false);
        profilepanel.SetActive(true);
    }

    public void SelectAchievement123(int id)
    {
        selectedAchId = id;
    }

    public void RemoveAchievement()
    {
        if (selectedAchId != 1 && selectedAchId != 2 && selectedAchId != 3) return;
        var img = achievementObjects[selectedAchId - 1].GetComponent<Image>();
        img.sprite = emptyimage;
        PlayerPrefs.SetInt("shownach" + selectedAchId, -1);
    }

    public void ShowChangeUsername()
    {
        changeusernamepanel.SetActive(true);
        profilepanel.SetActive(false);
        changeusernamepanel.transform.GetChild(1).GetComponent<TMP_InputField>().text = myusername;
    }
    public void HideChangeUsername()
    {
        changeusernamepanel.SetActive(false);
        profilepanel.SetActive(true);
    }
    public void ChangeUsername()
    {
        var username = changeusernamepanel.transform.GetChild(1).GetComponent<TMP_InputField>().text;
        if (string.IsNullOrEmpty(username) || username.Length < 6 || username.Length > 16 || username.Contains(" "))
        {
            infotext.text = "Username must be 6-16 characters and no spaces.";
            return;
        }
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var oldUsername = PlayerPrefs.GetString("username");
                var newUsernameDoc = await db.Collection("usernames").Document(username).GetSnapshotAsync();
                if (oldUsername == username)
                {
                    ShowInfoNotification("This username already your!");
                    return;
                }
                if (newUsernameDoc.Exists)
                {
                    ShowInfoNotification("This username already exists!");
                    return;
                }
                WriteBatch batch = db.StartBatch();
                batch.Delete(db.Collection("usernames").Document(oldUsername));
                batch.Set(db.Collection("usernames").Document(username), new Dictionary<string, object> { { "UserID", userId } });
                batch.Update(db.Collection("users").Document(userId), "Username", username);
                await batch.CommitAsync();
                myusername = username;
                PlayerPrefs.SetString("username", username);
                ShowInfoNotification("Username changed.");
                usernametext.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = username;
                HideChangeUsername();

            }
        });
    }
    public void ShowChangeAvatar()
    {
        avatarprevimage.sprite = avatarimage.sprite;
        changeavatarpanel.SetActive(true);
        profilepanel.SetActive(false);
    }
    public void ChangeAvatar(string name)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                await docref.UpdateAsync("AvatarName", name);
                PlayerPrefs.SetString("avatarname", name);
                ShowInfoNotification("Avatar changed.");
            }
        });
        avatarimage.sprite = avatarlist.FirstOrDefault(a => a.name == name);
        avatarprevimage.sprite = avatarlist.FirstOrDefault(a => a.name == name);
        changeavatarpanel.SetActive(false);
        profilepanel.SetActive(true);
    }

    public void Back() => SceneManager.LoadScene("MainMenu");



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
