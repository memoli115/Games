using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviourPunCallbacks
{
    [Header("UI Objects")]
    [SerializeField] private Image avatarimage;
    [SerializeField] private Image rankimage;
    [SerializeField] private Image samplerankimage;
    [SerializeField] private TextMeshProUGUI usernametext;
    [SerializeField] private TextMeshProUGUI ranktext;
    [SerializeField] private GameObject rankpanel;

    [SerializeField] private GameObject messagesredicon;
    [SerializeField] private GameObject notificationsredicon;
    [SerializeField] private GameObject gameinvitesredicon;
    private List<Sprite> avatarlist;
    private List<Sprite> ranklist;

    private FirebaseAuth auth;
    string UserId;
    void Awake()
    {
        avatarlist = Utilities.avatarlist;
        ranklist = Utilities.ranklist;  
        auth = FirebaseAuth.DefaultInstance;
        UserId = auth.CurrentUser.UserId;
        GetUserInfo();
        PresenceManager.instance.Init(auth.CurrentUser.UserId);
    }
    IEnumerator Start()
    {
        yield return StartCoroutine(ConnectToPhoton());
    }
    private IEnumerator ConnectToPhoton()
    {
        if (!PhotonNetwork.IsConnected)
        {
            AuthenticationValues authValues = new AuthenticationValues();
            authValues.UserId = auth.CurrentUser.UserId;
            PhotonNetwork.AuthValues = authValues;

            PhotonNetwork.ConnectUsingSettings();
        }
        while (!PhotonNetwork.IsConnectedAndReady)
        {
            yield return null;
        }

        if (!PhotonNetwork.InLobby)
        {
            PhotonNetwork.JoinLobby();

            while (!PhotonNetwork.InLobby)
            {
                yield return null;
            }
        }
    }
    public void tg_RankPanel() => rankpanel.SetActive(!rankpanel.activeSelf);
    public void Messages() => SceneManager.LoadScene("Messages");
    public void Notifications() => SceneManager.LoadScene("Notifications");
    public void GameInvites() => SceneManager.LoadScene("GameInvites");
    public void SceneRouter(string scenename) => SceneManager.LoadScene(scenename);
    public void GotoVsAI()
    {
        PlayerPrefs.SetInt("isonline", 0);
        if (!PlayerPrefs.HasKey("aiDepth")) PlayerPrefs.SetInt("aiDepth", 1);
        if (!PlayerPrefs.HasKey("aiPersonality")) PlayerPrefs.SetInt("aiPersonality", 0);
        SceneManager.LoadScene("Room");
    }
    public void GoToPVP()
    {
        PlayerPrefs.SetInt("isonline", 1);
        SceneManager.LoadScene("Pvp");
    }
    private async void GetUserInfo()
    {
        var (username, avatarName, rankNumber) = await Utilities.GetUserProfile(UserId);
        usernametext.text = username;
        avatarimage.sprite = avatarlist.FirstOrDefault(a => a.name == avatarName);
        rankimage.sprite = ranklist[rankNumber];
        samplerankimage.sprite = ranklist[rankNumber];
        ranktext.text = Utilities.ranknamelist[rankNumber];
        ranktext.color = Utilities.rankTextColors[rankNumber];
        Update_Msg_Not_GI();

    }
    private async void Update_Msg_Not_GI()
    {
        var m_allreaded = true;
        var n_allreaded = true;
        DocumentReference userRef = FirebaseFirestore.DefaultInstance.Collection("users").Document(UserId);
        var ss = await userRef.GetSnapshotAsync();
        if (ss.Exists)
        {
            var pp = ss.ConvertTo<PlayerProfile>();
            foreach (var m in pp.Messages)
            {
                if (!m.IsRead)
                {
                    m_allreaded = false;
                    break;
                }
            }
            if(!messagesredicon.IsDestroyed()) messagesredicon.SetActive(!m_allreaded);
            foreach (var n in pp.Notifications)
            {
                if (!n.IsRead)
                {
                    n_allreaded = false;
                    break;
                }
            }
            if (!notificationsredicon.IsDestroyed()) notificationsredicon.SetActive(!n_allreaded);
            if (!gameinvitesredicon.IsDestroyed()) gameinvitesredicon.SetActive(pp.GameInvites.Count > 0);

        }
    }
}
