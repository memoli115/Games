using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Messages : MonoBehaviour
{
    [Header("UI Objects")]
    [SerializeField] private GameObject messagepanel;
    [SerializeField] private GameObject answerpanel;
    private GameObject messageprefab;
    [SerializeField] private Transform messagecontent;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private TMP_InputField answercontent;
    [SerializeField] private GameObject loadingpanel;
    [SerializeField] private GameObject doublecheck;

    Dictionary<string, string> usernameToID = new();
    Dictionary<string, string> idToUsername = new();
    private FirebaseFirestore db;
    private FirebaseAuth auth;
    void Awake()
    {
        messageprefab = Resources.Load<GameObject>("Prefabs/UIPrefabs/message");
        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
    }

    //private async Task AddTestMessages()
    //{
    //    var messages = new List<Message>
    //    {
    //        new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 " +
    //            "vd67ffreuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 vd67f"
    //        },new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 " +
    //            "vd67ffreuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 vd67f"
    //        },new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 " +
    //            "vd67ffreuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 vd67f"
    //        },new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 " +
    //            "vd67ffreuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 vd67f"
    //        },new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 " +
    //            "vd67ffreuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 vd67f"
    //        },new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 " +
    //            "vd67ffreuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 vd67f"
    //        },new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 " +
    //            "vd67ffreuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 vd67f"
    //        },new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 " +
    //            "vd67ffreuo edfdf ghtour fyurt6d b765tf hutýrrrty vbut6 ghtu tughfffhgjhýr gte54srd43ssd5fkh98j vgt4 vd67f"
    //        },new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo edfdf ghtour fyurt6d b765tf hutýrrrt"
    //        },
    //        new Message
    //        {
    //            Username = "mehmet3",
    //            Content = "freuo"
    //        }
    //    };
    //    var userId = auth.CurrentUser.UserId;
    //    var docref = db.Collection("users").Document(userId);
    //    var ss = await docref.GetSnapshotAsync();
    //    PlayerProfile playerprofile = null;
    //    if (ss.Exists)
    //    {
    //        playerprofile = ss.ConvertTo<PlayerProfile>();
    //        playerprofile.Messages = messages;
    //        await docref.SetAsync(playerprofile);
    //    }
    //}

    private async void Start()
    {
        var snapshot = await db.Collection("usernames").GetSnapshotAsync();

        foreach (DocumentSnapshot doc in snapshot.Documents)
        {
            string username = doc.Id;
            string userID = doc.GetValue<string>("UserID");

            usernameToID[username] = userID;
            idToUsername[userID] = username;
        }
        await GetUserMessages();
    }

    public void ShowMessagePanel(int messageindex, string username, string content, DateTime date)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, () =>
        {
            messagepanel.SetActive(true);
            var messpanel = messagepanel.transform.GetChild(0).gameObject.transform;
            messpanel.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = username + ";";
            messpanel.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = date.AddHours(3).ToString();
            messpanel.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = content;
            var delete = messpanel.GetChild(3).gameObject.GetComponent<Button>();
            delete.onClick.RemoveAllListeners();
            delete.onClick.AddListener(() => { DeleteMessage(messageindex); });
            var markasread = messpanel.GetChild(4).gameObject.GetComponent<Button>();
            markasread.onClick.RemoveAllListeners();
            markasread.onClick.AddListener(() => { MarkAsRead(messageindex); });
            var answer = messpanel.GetChild(5).gameObject.GetComponent<Button>();
            answer.onClick.RemoveAllListeners();
            answer.onClick.AddListener(() => { ShowAnswerPanel(username); });
            return Task.CompletedTask;
        });
    }
    public void ShowAnswerPanel(string username)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var usrnm = db.Collection("usernames").Document(username);
            var usrnmss = await usrnm.GetSnapshotAsync();
            if (!usrnmss.Exists)
            {
                messagepanel.SetActive(false);
                ShowInfoNotification("Could not answer message. Because this user changed the username", 2.5f);
                return;
            }
            answerpanel.SetActive(true);
            var anspanel = answerpanel.transform.GetChild(0).gameObject;
            anspanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "To " + username + ":";
            anspanel.transform.GetChild(1).GetComponent<TMP_InputField>().text = string.Empty;
            var send = anspanel.transform.GetChild(2).gameObject.GetComponent<Button>();
            send.onClick.RemoveAllListeners();
            send.onClick.AddListener(() => { AnswerMessage(username); });
            HideMessagePanel();
        });
    }

    public void HideMessagePanel() => messagepanel.SetActive(false);
    public void HideAnswerPanel() => answerpanel.SetActive(false);
    public void DeleteMessage(int messageindex)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            List<Message> messages = null;
            if (ss.Exists)
            {
                messages = ss.GetValue<List<Message>>("Messages");
                messages.RemoveAt(messageindex);
                Destroy(messagecontent.transform.GetChild(messageindex).gameObject);
                await docref.UpdateAsync("Messages", messages);
            }
            await GetUserMessages();
            HideMessagePanel();
        });
    }
    public void AnswerMessage(string username)
    {
        if (answercontent.text.Length <= 0)
        {
            HideAnswerPanel();
            ShowInfoNotification("You can not empty message!", 1.5f);
            return;
        }
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var x = db.Collection("usernames").Document(username);
            var xss = await x.GetSnapshotAsync();
            string xuserID = "";
            if (xss.Exists) xuserID = xss.GetValue<string>("UserID");
            var docref = db.Collection("users").Document(xuserID);
            var ss = await docref.GetSnapshotAsync();
            List<Message> messages = null;
            if (ss.Exists)
            {
                messages = ss.GetValue<List<Message>>("Messages");
                if (messages.Count >= 50)
                {
                    var username = ss.GetValue<string>("Username");
                    ShowInfoNotification($"{username}'s message box is full.", 2f);
                    return;
                }
                messages.Add(new Message
                {
                    UserId = auth.CurrentUser.UserId,
                    Content = answercontent.text,
                    Date = DateTime.UtcNow,
                    IsRead = false
                });
                await docref.UpdateAsync("Messages", messages);
                ShowInfoNotification("Answer sent successfuly.");
            }

            HideAnswerPanel();
        });
    }
    public void MarkAsRead(int messageindex)
    {
        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            List<Message> messages = null;
            if (ss.Exists)
            {
                messages = ss.GetValue<List<Message>>("Messages");
                var isread = messages[messageindex].IsRead;
                messages[messageindex].IsRead = !isread;
                await docref.UpdateAsync("Messages", messages);
            }
            await GetUserMessages();
            HideMessagePanel();
        });
    }
    public void DeleteAllMessages()
    {
        Utilities.ShowDoubleCheck(doublecheck, () => { }, () =>
        {
            Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            List<Message> messages = null;
            if (ss.Exists)
            {
                messages = ss.GetValue<List<Message>>("Messages");
                messages.Clear();
                for (var i = 0; i < messagecontent.transform.childCount; i++) Destroy(messagecontent.transform.GetChild(i).gameObject);
                await docref.UpdateAsync("Messages", messages);
            }
            await GetUserMessages();
        });
        });
    }

    private Task GetUserMessages()
    {
        foreach (Transform child in messagecontent)
            Destroy(child.gameObject);

        Utilities.RunWithLoadingAsync(loadingpanel, async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var dbusers = db.Collection("users");
            var docref = dbusers.Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var playerprofile = ss.ConvertTo<PlayerProfile>();
                if (playerprofile == null) infotext.text = "Can not access to your Player profile info.";
                if (playerprofile.Messages.Count <= 0)
                {
                    infotext.text = "You have not any message.";
                    return;
                }
                else infotext.text = "Deleting old messages, gain performance to your device.";

                for (int i = playerprofile.Messages.Count - 1; i >= 0; i--)
                {
                    Message mess = playerprofile.Messages[i];
                    string frusername = idToUsername[mess.UserId];
                    var index = i;
                    var messagepre = Instantiate(messageprefab);
                    messagepre.transform.SetParent(messagecontent.transform, false);
                    messagepre.transform.GetChild(1).gameObject.SetActive(!mess.IsRead);
                    if (mess.IsRead) messagepre.GetComponent<Image>().color = new Color(0.6f, 0.6f, 0.6f, 0.55f);
                    messagepre.transform.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = $"<b>{frusername} :  </b>{mess.Content}";
                    messagepre.transform.GetChild(3).gameObject.GetComponent<TextMeshProUGUI>().text = mess.Date.AddHours(3).ToString();
                    var messagebutton = messagepre.GetComponent<Button>();
                    messagebutton.onClick.RemoveAllListeners();
                    messagebutton.onClick.AddListener(() => ShowMessagePanel(index, frusername, mess.Content, mess.Date));
                }
            }

            messagecontent.transform.position = new Vector3(messagecontent.transform.position.x, -5000f, 0);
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
    public void Back() => SceneManager.LoadScene("MainMenu");
}
