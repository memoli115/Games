
using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreateAccount : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernametext;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private Image Avatar;
    [SerializeField] private Button btnContinue; // Butonu Inspector'dan atayýn
    [SerializeField] List<Image> avatarimages;
    [SerializeField] private GameObject loadingpanel;

    private string avatarname = "av_def";
    private FirebaseFirestore db;
    private FirebaseAuth auth;

    private void Awake()
    {
        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
        for (int i = 0; i < avatarimages.Count; i++)
        {
            avatarimages[i].sprite = Utilities.avatarlist[i];
        }
    }

    public void SetAvatar(string aname)
    {
        avatarname = aname;
        Avatar.sprite = GameObject.Find(avatarname).GetComponent<Image>().sprite;
    }


    public void Continue()
    {
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            btnContinue.interactable = false;
            infotext.text = "Checking username...";

            if (auth.CurrentUser == null)
            {
                infotext.text = "You are not signed in. Please go back.";
                btnContinue.interactable = true;
                return;
            }

            string username = usernametext.text;
            if (string.IsNullOrEmpty(username) || username.Length < 6 || username.Length > 16 || username.Contains(" "))
            {
                infotext.text = "Username must be 6-16 characters and no spaces.";
                btnContinue.interactable = true;
                return;
            }

            var userID = auth.CurrentUser.UserId;
            var userDocRef = db.Collection("users").Document(userID);
            var usernameDocRef = db.Collection("usernames").Document(username);

            try
            {
                await db.RunTransactionAsync(async transaction =>
                {
                    DocumentSnapshot usernameSnapshot = await transaction.GetSnapshotAsync(usernameDocRef);

                    if (usernameSnapshot.Exists)
                    {
                        throw new FirestoreException(FirestoreError.AlreadyExists);
                    }
                    PlayerProfile newPlayer = new PlayerProfile
                    {
                        Username = username,
                        AvatarName = avatarname,
                        LastSeen = Timestamp.GetCurrentTimestamp(),
                        RankNumber = 0,
                        Friends = new List<Friend>(),
                        FriendRequests = new List<Friend>(),
                        GameInvites = new List<GameInvite>(),
                        Messages = new List<Message>(),
                        Notifications = new List<Notification>(),
                        PlayerStats = new Stats(),
                        Achievements = Utilities.defaultachievementlist,
                        ShownAchievements = new List<int> { -1, -1, -1},
                        ActiveDeviceId = SystemInfo.deviceUniqueIdentifier
                    };
                    var usernameData = new Dictionary<string, object> { { "UserID", userID } };

                    transaction.Set(userDocRef, newPlayer);
                    transaction.Set(usernameDocRef, usernameData);
                });

                infotext.text = "Account created successfully!";
                SaveProfileAndComplete();
            }
            catch (FirestoreException e)
            {
                if (e.ErrorCode == FirestoreError.AlreadyExists)
                {
                    infotext.text = "This username already exists.";
                }
                else
                {
                    infotext.text = "An error occurred. Please try again.";
                }
                btnContinue.interactable = true;
            }
            catch (Exception)
            {
                infotext.text = "An unexpected error occurred.";
                btnContinue.interactable = true;
            }
        });
    }

    public async void SaveProfileAndComplete()
    {
        try
        {
            await auth.CurrentUser.SendEmailVerificationAsync();
            auth.SignOut();
            ShowInfoNotification("Profile created! We sent a verification email. Please verify it and log in.", 2.5f);
            StartCoroutine(WaitAndProceed(() =>
            {
                SceneManager.LoadScene("Login");
            }, 2.5f));
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Hata: " + ex.Message);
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
    public void Back() => SceneManager.LoadScene("SignIn");
}