using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Notifications : MonoBehaviour
{
    [Header("UI Objects")]
    [SerializeField] private GameObject notificationpanel;
    private GameObject notificationprefab;
    [SerializeField] private Transform notificationcontent;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private GameObject loadingpanel;
    [SerializeField] private GameObject doublecheck;

    private FirebaseFirestore db;
    private FirebaseAuth auth;

    async void Awake()
    {
        notificationprefab = Resources.Load<GameObject>("Prefabs/UIPrefabs/notification");

        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
        //await AddTestNotifications();
        await GetUserNotifications();
    }
    //private async Task AddTestNotifications()
    //{
    //    var notifications = new List<Notification>
    //    {
    //        new Notification
    //        {
    //            Header = "New Season Update!",
    //            Content = "We're developing on new season update while 21.02.2025. And update has finished! Details in description...",
    //            Date = new DateTime(2025,09,17,8,52,20)
    //        },
    //        new Notification
    //        {
    //            Header = "New Season Update!",
    //            Content = "We're developing on new season update while 21.02.2025. And update has finished! Details in description...",
    //            Date = new DateTime(2025,08,17,8,52,20)
    //        },
    //        new Notification
    //        {
    //            Header = "New Season Update!",
    //            Content = "We're developing on new season update while 21.02.2025. And update has finished! Details in description...",
    //            Date = new DateTime(2025,07,17,8,52,20)
    //        },
    //        new Notification
    //        {
    //            Header = "New Season Update!",
    //            Content = "We're developing on new season update while 21.02.2025. And update has finished! Details in description...",
    //            Date = new DateTime(2025,06,17,8,52,20)
    //        },
    //        new Notification
    //        {
    //            Header = "New Season Update!",
    //            Content = "We're developing on new season update while 21.02.2025. And update has finished! Details in description...",
    //            Date = new DateTime(2025,05,17,8,52,20)
    //        },
    //        new Notification
    //        {
    //            Header = "New Season Update!",
    //            Content = "We're developing on new season update while 21.02.2025. And update has finished! Details in description...",
    //            Date = new DateTime(2025,04,17,8,52,20)
    //        },
    //    };
    //    var userId = auth.CurrentUser.UserId;
    //    var docref = db.Collection("users").Document(userId);
    //    var ss = await docref.GetSnapshotAsync();
    //    PlayerProfile playerprofile = null;
    //    if (ss.Exists)
    //    {
    //        playerprofile = ss.ConvertTo<PlayerProfile>();
    //        playerprofile.Notifications = notifications;
    //        await docref.SetAsync(playerprofile);
    //    }
    //}

    public void ShowNotificationPanel(int notindex, string header, string content, DateTime date)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, () =>
        {
            notificationpanel.SetActive(true);
            var notpanel = notificationpanel.transform.GetChild(0).gameObject.transform;
            notpanel.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = header;
            notpanel.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = date.ToString();
            notpanel.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = content;
            var delete = notpanel.GetChild(3).gameObject.GetComponent<Button>();
            delete.onClick.RemoveAllListeners();
            delete.onClick.AddListener(() => { DeleteNotification(notindex); });
            var markasread = notpanel.GetChild(4).gameObject.GetComponent<Button>();
            markasread.onClick.RemoveAllListeners();
            markasread.onClick.AddListener(() => { MarkAsRead(notindex); });
            return Task.CompletedTask;
        });
    }
    public void HideNotificationPanel() => notificationpanel.SetActive(false);
    public void DeleteNotification(int notindex)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            List<Notification> nots = null;
            if (ss.Exists)
            {
                nots = ss.GetValue<List<Notification>>("Notifications");
                nots.RemoveAt(notindex);
                Destroy(notificationcontent.transform.GetChild(notindex).gameObject);
                await docref.UpdateAsync("Notifications", nots);
            }
            await GetUserNotifications();

            HideNotificationPanel();
        });
    }
    public void DeleteAllNotifications()
    {
        Utilities.ShowDoubleCheck(doublecheck, () => { }, () =>
        {
            Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            List<Notification> nots = null;
            if (ss.Exists)
            {
                nots = ss.GetValue<List<Notification>>("Notifications");
                nots.Clear();
                for (var i = 0; i < notificationcontent.transform.childCount; i++) Destroy(notificationcontent.transform.GetChild(i).gameObject);
                await docref.UpdateAsync("Notifications", nots);
            }
            await GetUserNotifications();
        });
        });
    }

    public void MarkAsRead(int notindex)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            List<Notification> nots = null;
            if (ss.Exists)
            {
                nots = ss.GetValue<List<Notification>>("Notifications");
                nots[notindex].IsRead = true;
                await docref.UpdateAsync("Notifications", nots);
            }
            await GetUserNotifications();
            HideNotificationPanel();
        });
    }
    private Task GetUserNotifications()
    {
        foreach (Transform child in notificationcontent)
            Destroy(child.gameObject);
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var nots = ss.GetValue<List<Notification>>("Notifications");
                if (nots.Count <= 0)
                {
                    infotext.text = "You have not any notification.";
                    return;
                }
                else infotext.text = string.Empty;
                for (int i = nots.Count - 1; i >= 0; i--)
                {
                    Notification not = nots[i];
                    var index = i;
                    var notpre = Instantiate(notificationprefab);
                    notpre.transform.SetParent(notificationcontent.transform, false);
                    notpre.transform.GetChild(1).gameObject.SetActive(!not.IsRead);
                    if (not.IsRead) notpre.GetComponent<Image>().color = new Color(0.6f, 0.6f, 0.6f, 0.55f);
                    notpre.transform.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = $"<b>{not.Header} :  </b>{not.Content}";
                    notpre.transform.GetChild(3).gameObject.GetComponent<TextMeshProUGUI>().text = not.Date.ToString();
                    var notbutton = notpre.GetComponent<Button>();
                    notbutton.onClick.RemoveAllListeners();
                    notbutton.onClick.AddListener(() => ShowNotificationPanel(index, not.Header, not.Content, not.Date));
                }

            }
            notificationcontent.transform.position = new Vector3(notificationcontent.transform.position.x, -5000f, 0);
        });
        return Task.CompletedTask;
    }
    public void Back() => SceneManager.LoadScene("MainMenu");

}
