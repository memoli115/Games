using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Firestore;
using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScreen : MonoBehaviour
{
    [SerializeField] private GameObject hamburgermenu;
    [SerializeField] private Button startbutton;
    [SerializeField] private GameObject bg;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private GameObject loadingpanel;
    private FirebaseAuth auth;
    private FirebaseFirestore db;

    private void Awake()
    {
        Utilities.Initialize();
    }
    private async void Start()
    {
        Utilities.avatarlist = new();
        Utilities.ranklist = new();
        Utilities.avatarlist.Add(Resources.Load<Sprite>($"Images/Avatars/av_def"));
        for (int i = 0; i < 25; i++)
        {
            Utilities.avatarlist.Add(Resources.Load<Sprite>($"Images/Avatars/av_{i}"));
        }
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/pawn"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/knight"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/rook"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/tactician"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/queensguard"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/strategist"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/candidatemaster"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/master"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/internationalmaster"));
        Utilities.ranklist.Add(Resources.Load<Sprite>($"Images/RankImages/grandmaster"));

        startbutton.interactable = false;
        try
        {
            var status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status == DependencyStatus.Available) startbutton.interactable = true;
        }
        catch (FirebaseException fe)
        {
            Debug.LogError(fe.Message);
            startbutton.interactable = false;
        }

        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;
        //fps initializing
        Application.targetFrameRate = Utilities.GetSettings().GraphicSettings.FPS;
           
        if(auth == null || auth.CurrentUser == null || auth.CurrentUser.UserId == null)
        {
            PlayerPrefs.DeleteKey("email");
            PlayerPrefs.DeleteKey("password");
        }
    }
    public void LogOut()
    {
        tg_HamburgerMenu();
        var soundtrackloaded = PlayerPrefs.GetInt("soundtrackloaded");
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("soundtrackloaded", soundtrackloaded);
        if (auth == null || db == null) return;
        if (auth.CurrentUser != null && auth.CurrentUser.UserId != null)
        {
            Utilities.RunWithLoadingAsync(loadingpanel,async () =>
            {
                var docref = db.Collection("users").Document(auth.CurrentUser.UserId);
                var ss = await docref.GetSnapshotAsync();
                if (ss.Exists)
                {
                    await docref.UpdateAsync("ActiveDeviceId", "");
                    auth.SignOut();
                    if (Photon.Pun.PhotonNetwork.IsConnected)
                    {
                        Photon.Pun.PhotonNetwork.Disconnect();
                    }
                    ShowInfoNotification("\nLog out is succeffull!", 1.5f);
                }
            });
        }
    }
    

    public void tg_HamburgerMenu()
    {
        var ctrl = hamburgermenu.activeSelf;
        hamburgermenu.SetActive(!ctrl);
        bg.GetComponent<Image>().color = ctrl == false ? new Color(0.7f, 0.7f, 0.7f) : Color.white;
    }

    public void DataTransfer() => SceneManager.LoadScene("Login");
    public void GraphicSettings() => SceneManager.LoadScene("GraphicSettings");

    public void StartGame()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            ShowInfoNotification("Please connect the net!", 1.5f);
            return;
        }
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            if (hamburgermenu.activeSelf) { tg_HamburgerMenu(); return; }
            else
            {
                if (!PlayerPrefs.HasKey("email") || !PlayerPrefs.HasKey("password"))
                {
                    SceneManager.LoadScene("SignIn");
                }
                var email = PlayerPrefs.GetString("email");
                var password = PlayerPrefs.GetString("password");
                if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(password))//boþsa
                {
                    SceneManager.LoadScene("SignIn");
                }
                else if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password))//doluysa
                {
                    await auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(async t =>
                    {
                        if (t.IsCanceled || t.IsFaulted)
                        {
                            if (Application.internetReachability != NetworkReachability.NotReachable) SceneManager.LoadScene("Login");
                        }
                        else
                        {
                            var docref = db.Collection("users").Document(auth.CurrentUser.UserId);
                            try
                            {
                                var ss = await docref.GetSnapshotAsync();
                                if (!ss.Exists)
                                {
                                    SceneManager.LoadScene("CreateAccount");
                                    return;
                                }
                                CheckDeviceSessionAndSceneRoute();
                            }
                            catch
                            {

                                Debug.Log("ss pp sýkýntýlý");
                            }
                        }
                    });
                }
            }
        });
    }
    private async void CheckDeviceSessionAndSceneRoute()
    {
        string myDeviceId = SystemInfo.deviceUniqueIdentifier;
        string userId = auth.CurrentUser.UserId;

        var docRef = db.Collection("users").Document(userId);

        try
        {
            DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

            if (snapshot.Exists)
            {
                if (snapshot.ContainsField("ActiveDeviceId"))
                {
                    string activeIdInDb = snapshot.GetValue<string>("ActiveDeviceId");

                    if (activeIdInDb == myDeviceId)
                    {
                        SceneManager.LoadScene("MainMenu");
                    }
                    else
                    {
                        SceneManager.LoadScene("Login");
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Oturum kontrolü hatasý: " + ex.Message);
        }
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
