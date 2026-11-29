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
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class UIManager : MonoBehaviourPunCallbacks
{

    PhotonView pv;
    //settings > options
    public bool anim_check;
    public float sfx_level;
    public static UIManager Instance;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI gameOverText;
    public GameObject player1;
    public GameObject player2;
    public GameObject GameUI;
    public GameObject PawnExcPanel;
    public GameObject GameOverPanel;
    public GameObject PausePanel;
    private GameObject MoveLogPanel;
    public GameObject checktext;
    private TextMeshProUGUI moveLogToggleText;
    public TMP_InputField moveLogsText;
    public TextMeshProUGUI move50text;
    public TextMeshProUGUI aithinkingtext;
    public GameObject timer;
    public GameObject playerchecker;
    public GameObject rematchinfopanel;
    public Button btnRematch;
    public Button btnHideBag1;
    public Button btnHideBag2;
    FirebaseAuth auth;
    FirebaseFirestore db;
    private int remainingTime = 60;
    private Coroutine timerCoroutine;
    [Header("Images for Bag")]
    private GameObject imagePref;
    [SerializeField] private Image turnlight1;
    [SerializeField] private Image turnlight2;
    [SerializeField] private GameObject agreementpanel;
    List<Sprite> avatarlist;
    List<Sprite> ranklist;
    Sprite aiimage;
    public Sprite bBishopImg;
    public Sprite bKnightImg;
    public Sprite bRookImg;
    public Sprite bPawnImg;
    public Sprite bQueenImg;
    public Sprite wBishopImg;
    public Sprite wKnightImg;
    public Sprite wRookImg;
    public Sprite wPawnImg;
    public Sprite wQueenImg;
    public void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        pv = GetComponent<PhotonView>();

        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;
        avatarlist = Utilities.avatarlist;
        ranklist = Utilities.ranklist;
        imagePref = Resources.Load<GameObject>($"Prefabs/ImagePre");
        bBishopImg = Resources.Load<Sprite>($"Images/PieceImages/black_bishop");
        bKnightImg = Resources.Load<Sprite>($"Images/PieceImages/black_knight");
        bRookImg = Resources.Load<Sprite>($"Images/PieceImages/black_rook");
        bPawnImg = Resources.Load<Sprite>($"Images/PieceImages/black_pawn");
        bQueenImg = Resources.Load<Sprite>($"Images/PieceImages/black_queen");
        wBishopImg = Resources.Load<Sprite>($"Images/PieceImages/white_bishop");
        wKnightImg = Resources.Load<Sprite>($"Images/PieceImages/white_knight");
        wRookImg = Resources.Load<Sprite>($"Images/PieceImages/white_rook");
        wPawnImg = Resources.Load<Sprite>($"Images/PieceImages/white_pawn");
        wQueenImg = Resources.Load<Sprite>($"Images/PieceImages/white_queen");
    }
    private void Start()
    {
        GetSettings();
        aiimage = Utilities.aiimage;
        avatarlist = Utilities.avatarlist;
        ranklist = Utilities.ranklist;



        agreementpanel.transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
        agreementpanel.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() => { TouchManager.Instance.AcceptAgreement(); });
        agreementpanel.transform.GetChild(1).GetComponent<Button>().onClick.RemoveAllListeners();
        agreementpanel.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(() => { TouchManager.Instance.RejectAgreement(); });
    }
    private void GetSettings()
    {
        var settings = Utilities.GetSettings();
        anim_check = settings.AnimationSettings.CheckAnimation;
        sfx_level = settings.SoundSettings.SFXLevel;
    }
    public void ShowGameOverPanel(GameState cause, int winner)
    {
        SetIsReady(false);
        GameUI.SetActive(false);
        TouchManager.Instance.tg_Pieces(true, false);
        TouchManager.Instance.tg_Pieces(false, false);

        var gameovertext = cause switch
        {
            GameState.None => "GAME OVER",
            GameState.WinCheckmate => "CHECKMATE",
            GameState.WinResignation => "RESIGNATION",
            GameState.WinConnectionLost => "CONNECTION LOST",
            GameState.WinTimeout => "TIMEOUT",
            GameState.DrawStalemate => "STALEMATE",
            GameState.DrawInsufficientMaterial => "INSUFFICIENT MATERIAL",
            GameState.DrawMove50Rule => "50 MOVE OVER",
            GameState.DrawRepetition => "REPETITION",
            GameState.DrawAgreement => "AGREEMENT",
            _ => "GAME OVER"
        };
        gameOverText.text = gameovertext;
        IndicatePlayerState(winner);
        GameOverPanel.SetActive(true);
        Camera.main.fieldOfView = 75f;
    }
    public void ShowPEPanel()
    {
        PawnExcPanel.SetActive(true);
        GameUI.SetActive(false);
    }
    public void HidePEPanel()
    {
        PawnExcPanel.SetActive(false);
        GameUI.SetActive(true);
    }
    public void ShowPausePanel()
    {
        PausePanel.SetActive(true);
        GameUI.SetActive(false);
        MoveMethods.HideAllTiles();
    }
    public void HidePausePanel()
    {
        PausePanel.SetActive(false);
        GameUI.SetActive(true);
        MoveMethods.HideAllTiles();
    }
    public void ShowCheckText()
    {
        checktext.SetActive(true);
        StartCoroutine(WaitAndProceed(() =>
        {
            checktext.SetActive(false);
        }, 1.2f));
    }
    public void AssertIfHasNoOps(int piece, bool isOnline)
    {
        int frkt;
        if (isOnline) frkt = piece > 0 ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
        else frkt = GameManager.Instance.TurnAtAI ? GameManager.Instance.bKingTileIndex : GameManager.Instance.wKingTileIndex;
        var tilelist = GameObject.FindGameObjectsWithTag("tile").Select(t => t.GetComponent<Renderer>().material.color).ToList();
        if (tilelist.All(c => Utilities.AreColorsSimilar(c, Color.white)))
        {
            AudioManager.Instance.PlaySFX_NoOpAssert(sfx_level);
        }
    }
    public void UpdateMove50() => move50text.text = "Move count = " + GameManager.Instance.move50counter.ToString() + "/50";
    public void UpdateMoveLogs(string log)
    {
        moveLogsText.text = ">> " + log + moveLogsText.text;
        moveLogsText.verticalScrollbar.value = 0f;
    }

    public void ReduceMoveLog()
    {
        string text = moveLogsText.text;

        int index = text.IndexOf('\n');

        if (index >= 0)
        {
            moveLogsText.text = text.Substring(index + 1);
        }
    }

    public void UpdateTurnText(bool myturn)
    {
        if (myturn)
        {
            turnlight1.color = Color.green;
            turnlight2.color = Color.red;
        }
        else
        {
            turnlight1.color = Color.red;
            turnlight2.color = Color.green;
        }
    }

    public void ShowAgreementPanel()
    {
        agreementpanel.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"'{player2.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text}' sent a draw agreement...";
        agreementpanel.SetActive(true);
    }

    public void HideAgreementPanel() => agreementpanel.SetActive(false);
    public void SetAIProfile(GameObject player)
    {
        var aiDepth = PlayerPrefs.GetInt("aiDepth");
        var pl1t = player.transform;
        var aiRankNumber = Utilities.aiRankIndexList[aiDepth - 1];
        pl1t.GetChild(0).GetComponent<Image>().sprite = aiimage;
        pl1t.GetChild(1).GetComponent<TextMeshProUGUI>().text = "Player AI";
        pl1t.GetChild(2).GetComponent<Image>().sprite = ranklist[aiRankNumber];
        pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[aiRankNumber];
        pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[aiRankNumber];
    }
    public async void SetPlayerProfile(GameObject player, string userId)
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
            return;
        }
        var docref = db.Collection("users").Document(userId);

        try
        {
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var pp = ss.ConvertTo<PlayerProfile>();
                var pl1t = player.transform;
                pl1t.GetChild(0).GetComponent<Image>().sprite = avatarlist.FirstOrDefault(a => a.name == pp.AvatarName);
                pl1t.GetChild(1).GetComponent<TextMeshProUGUI>().text = pp.Username;
                pl1t.GetChild(2).GetComponent<Image>().sprite = ranklist[pp.RankNumber];
                pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.ranknamelist[pp.RankNumber];
                pl1t.GetChild(3).GetComponent<TextMeshProUGUI>().color = Utilities.rankTextColors[pp.RankNumber];

            }
        }
        catch (Exception e)
        {
            Debug.Log(e);
        }
    }
    public void UpdateBags(bool bagIsMy)
    {
        if (bagIsMy)
        {
            var trn = GameManager.Instance.BagObj1.transform;
            trn.GetChild(5).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag1.Count(p => Math.Abs(p) == 1);
            trn.GetChild(6).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag1.Count(p => Math.Abs(p) == 2);
            trn.GetChild(7).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag1.Count(p => Math.Abs(p) == 3);
            trn.GetChild(8).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag1.Count(p => Math.Abs(p) == 4);
            trn.GetChild(9).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag1.Count(p => Math.Abs(p) == 5);
        }
        else
        {
            var trn = GameManager.Instance.BagObj2.transform;
            trn.GetChild(5).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag2.Count(p => Math.Abs(p) == 1);
            trn.GetChild(6).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag2.Count(p => Math.Abs(p) == 2);
            trn.GetChild(7).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag2.Count(p => Math.Abs(p) == 3);
            trn.GetChild(8).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag2.Count(p => Math.Abs(p) == 4);
            trn.GetChild(9).GetComponent<TextMeshProUGUI>().text = "x" + GameManager.Instance.Bag2.Count(p => Math.Abs(p) == 5);
        }
    }

    public void ReduceBag(int piece,bool isYourBag)
    {
        var bag = GameManager.Instance.Bag2;
        if (isYourBag) bag = GameManager.Instance.Bag1;
        bag.Remove(piece);
        UpdateBags(isYourBag);

        Debug.Log(bag + "'dan " + piece + " cikarildi");
    }

    public void StartAIThinkingInfo()
    {
        aithinkingtext.text = "AI Thinking.";
        StartCoroutine(AIThinking(aithinkingtext));
    }

    public void IndicatePlayerState(int winner)
    {

        if (winner == 0)
        {
            var wintext1 = player1.transform.GetChild(4);
            var wintext2 = player2.transform.GetChild(4);
            wintext1.GetComponent<TextMeshProUGUI>().text = "DRAW";
            wintext1.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.97f, 0.13f);
            wintext1.gameObject.transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 0.97f, 0.13f);
            wintext2.GetComponent<TextMeshProUGUI>().text = "DRAW";
            wintext2.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.97f, 0.13f);
            wintext2.gameObject.transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 0.97f, 0.13f);
        }
        else if (winner == 1)
        {
            var wintext1 = player1.transform.GetChild(4);
            var wintext2 = player2.transform.GetChild(4);
            wintext1.GetComponent<TextMeshProUGUI>().text = "WINNER";
            wintext1.GetComponent<TextMeshProUGUI>().color = new Color(0.1f, 0.87f, 0f);
            wintext1.gameObject.transform.GetChild(0).GetComponent<Image>().color = new Color(0.1f, 0.87f, 0f);

            wintext2.GetComponent<TextMeshProUGUI>().text = "LOST";
            wintext2.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.17f, 0.17f);
            wintext2.gameObject.transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 0.17f, 0.17f);
        }
        else if (winner == 2)
        {
            var wintext1 = player1.transform.GetChild(4);
            var wintext2 = player2.transform.GetChild(4);
            wintext1.GetComponent<TextMeshProUGUI>().text = "LOST";
            wintext1.GetComponent<TextMeshProUGUI>().color = new Color(1f, 0.17f, 0.17f);
            wintext1.gameObject.transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 0.17f, 0.17f);

            wintext2.GetComponent<TextMeshProUGUI>().text = "WINNER";
            wintext2.GetComponent<TextMeshProUGUI>().color = new Color(0.1f, 0.87f, 0f);
            wintext2.gameObject.transform.GetChild(0).GetComponent<Image>().color = new Color(0.1f, 0.87f, 0f);
        }
    }

    public void Rematch()
    {
        if (GameManager.Instance.IsOnline)
        {
            if (PhotonNetwork.PlayerListOthers.Length == 0)
            {
                ShowInfoNotification("Please wait other player!");
                btnRematch.interactable = false;
                return;
            }

            btnRematch.interactable = false;
            rematchinfopanel.SetActive(true);
            rematchinfopanel.transform.GetChild(0).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "You are ready, please wait for other player...";
            SetIsReady(true);
            pv.RPC(nameof(SendMessageRPC), RpcTarget.Others, "Rematch offer received!", 3f);
            ShowInfoNotification("Rematch offer sent!", 3f);
        }
        else
        {
            PhotonNetwork.LoadLevel("Match");
        }
    }
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (changedProps.ContainsKey("isReady"))
        {
            CheckPlayerCount();
        }
    }

    [PunRPC]
    public void SendMessageRPC(string message, float time)
    {
        ShowInfoNotification(message, time);
    }
    public void SetIsReady(bool val)
    {
        PhotonNetwork.LocalPlayer.SetCustomProperties(
            new Hashtable
            {
                { "isReady", val }
            });
    }
    private void CheckPlayerCount()
    {
        if (PhotonNetwork.CurrentRoom.PlayerCount < 2) return;
        Player player1 = PhotonNetwork.PlayerList[0];
        Player player2 = PhotonNetwork.PlayerList[1];

        bool p1Ready = player1.CustomProperties.ContainsKey("isReady") && (bool)player1.CustomProperties["isReady"];
        bool p2Ready = player2.CustomProperties.ContainsKey("isReady") && (bool)player2.CustomProperties["isReady"];

        if (!p1Ready && !p2Ready)
        {
            timer.SetActive(false);
            playerchecker.SetActive(false);
            rematchinfopanel.SetActive(false);
        }
        else if ((p1Ready && !p2Ready) || (!p1Ready && p2Ready))
        {
            if (timerCoroutine != null)
            {
                StopCoroutine(timerCoroutine);
                timerCoroutine = null;
            }
            playerchecker.SetActive(true);
            playerchecker.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "1/2";
            timer.SetActive(true);
            timer.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "60";
            remainingTime = 60;
            timerCoroutine = StartCoroutine(StartWaitingTimer());
        }
        else if (p1Ready && p2Ready)
        {
            PhotonNetwork.LoadLevel("Match");
        }

    }

    IEnumerator StartWaitingTimer()
    {
        var waitasecond = new WaitForSecondsRealtime(1);

        while (remainingTime > 0)
        {
            if (PhotonNetwork.PlayerListOthers.Count() == 0)
            {
                BackToGame();
                btnRematch.interactable = false;
                yield break;
            }
            timer.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = remainingTime.ToString("D2");

            yield return waitasecond;

            remainingTime--;
        }

        if (remainingTime <= 0)
        {
            timer.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "00";
            OnTimerExpired();
        }
        else
        {
            SceneManager.LoadScene("Match");
        }
    }
    private void OnTimerExpired()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }//yukarýdaki if, nolur nolmaz kontrolü
        BackToGame();

    }
    public void BackToGame()
    {
        SetIsReady(false);
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
        timer.SetActive(false);
        playerchecker.SetActive(false);
        rematchinfopanel.SetActive(false);
        btnRematch.interactable = true;
    }
    IEnumerator AIThinking(TextMeshProUGUI aithinkingtext)
    {
        var timer = 0f;
        while (aithinkingtext.text.Length > 0)
        {
            timer += Time.deltaTime;
            if (timer >= 0.5)
            {
                timer = 0f;
                if (aithinkingtext.text == "AI Thinking.") aithinkingtext.text = "AI Thinking..";
                else if (aithinkingtext.text == "AI Thinking..") aithinkingtext.text = "AI Thinking...";
                else if (aithinkingtext.text == "AI Thinking...") aithinkingtext.text = "AI Thinking.";

            }
            yield return null;
        }
    }
    public void ShowInfoNotification(string message, float time = 1f)
    {
        infoText.gameObject.SetActive(true);
        infoText.text = message;
        StartCoroutine(WaitAndProceed(() =>
        {
            infoText.gameObject.SetActive(false);
        }, time));
    }
    IEnumerator WaitAndProceed(Action action, float time = 1f)
    {
        yield return new WaitForSeconds(time);
        action?.Invoke();
    }
}
