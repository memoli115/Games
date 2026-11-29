using Assets.Scripts;
using Firebase.Auth;
using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public enum GameState
{
    None = 0,
    WinCheckmate = 1,
    WinResignation = 2,
    WinTimeout = 4,
    WinConnectionLost = 8,
    DrawStalemate = 16,
    DrawInsufficientMaterial = 32,
    DrawMove50Rule = 64,
    DrawRepetition = 128,
    DrawAgreement = 256
}
public class GameManager : MonoBehaviourPunCallbacks
{
    PhotonView pv;
    public int TimeLimit;
    public int move50counter;
    public static GameManager Instance;
    public bool TurnAtAI;

    // Eðer True ise oyuncu Beyazdýr, AI Siyahtýr. Eðer False ise oyuncu Siyahtýr, AI Beyazdýr.
    public bool PlayerIsWhite { get; set; }

    public bool IsOnline { get; set; }
    public bool wsRok { get; set; }
    public bool wlRok { get; set; }
    public bool bsRok { get; set; }
    public bool blRok { get; set; }
    public GameState gameState { get; set; }
    public int wKingTileIndex { get; set; }
    public int bKingTileIndex { get; set; }
    //public Dictionary<string, string> VB { get; set; }
    public List<int> VB { get; set; }
    public List<GameObject> TilesDic { get; set; }
    public bool WhiteTurn { get; set; }
    public bool BlackTurn { get; set; }
    public List<int> Bag1 { get; set; } = new();
    public List<int> Bag2 { get; set; } = new();

    public bool IsWhitePlayer { get; set; }
    [SerializeField] TextMeshProUGUI infotext;
    [SerializeField] Button btnRematch;
    [SerializeField] private GameObject player1;
    [SerializeField] private GameObject player2;
    [SerializeField] public GameObject BagObj1;
    [SerializeField] public GameObject BagObj2;

    private GameMode GameMode;
    private GameObject tilePrefab;
    private GameObject wKingPrefab;
    private GameObject bKingPrefab;
    private GameObject wRookPrefab;
    private GameObject bRookPrefab;
    private GameObject wBishopPrefab;
    private GameObject bBishopPrefab;
    private GameObject wKnightPrefab;
    private GameObject bKnightPrefab;
    private GameObject wQueenPrefab;
    private GameObject bQueenPrefab;
    private GameObject wPawnPrefab;
    private GameObject bPawnPrefab;
    FirebaseAuth auth;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        pv = GetComponent<PhotonView>();
        auth = FirebaseAuth.DefaultInstance;

        tilePrefab = Resources.Load<GameObject>($"Prefabs/Tile");
        wKingPrefab = Resources.Load<GameObject>($"Prefabs/wKing");
        wRookPrefab = Resources.Load<GameObject>($"Prefabs/wRook");
        wBishopPrefab = Resources.Load<GameObject>($"Prefabs/wBishop");
        wKnightPrefab = Resources.Load<GameObject>($"Prefabs/wKnight");
        wQueenPrefab = Resources.Load<GameObject>($"Prefabs/wQueen");
        wPawnPrefab = Resources.Load<GameObject>($"Prefabs/wPawn");
        bKingPrefab = Resources.Load<GameObject>($"Prefabs/bKing");
        bRookPrefab = Resources.Load<GameObject>($"Prefabs/bRook");
        bBishopPrefab = Resources.Load<GameObject>($"Prefabs/bBishop");
        bKnightPrefab = Resources.Load<GameObject>($"Prefabs/bKnight");
        bQueenPrefab = Resources.Load<GameObject>($"Prefabs/bQueen");
        bPawnPrefab = Resources.Load<GameObject>($"Prefabs/bPawn");

        IsOnline = Convert.ToBoolean(PlayerPrefs.GetInt("isonline"));
    }

    void Start()
    {
        StartGame();
    }
    private IEnumerator ReconnectTheNet()
    {
        while (Application.internetReachability == NetworkReachability.NotReachable)
        {
            yield return null;
        }
        infotext.color = Color.green;
        infotext.text = string.Empty;
        ShowInfoNotification("Reconnected successfuly!", 2f);
    }
    private void Update()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            if (IsOnline && PhotonNetwork.InRoom)
            {
                PhotonNetwork.LeaveRoom();
                EndGame(GameState.WinConnectionLost, 2);
            }
            else
            {
                infotext.color = Color.red;
                infotext.text = "Connection lost! Please connect the internet...";
                StartCoroutine(ReconnectTheNet());
            }
        }
    }
    void StartGame()
    {
        gameState = GameState.None;
        move50counter = 0;

        //rok setting
        wsRok = true;
        wlRok = true;
        bsRok = true;
        blRok = true;

        VB = new List<int>(64);
        TilesDic = new List<GameObject>(64);


        InstantiateTiles();
        InstantiatePieces();

        IsOnline = PlayerPrefs.GetInt("isonline") == 1;
        UIManager.Instance.SetPlayerProfile(player1, auth.CurrentUser.UserId);
        UIManager.Instance.SetPlayerProfile(UIManager.Instance.player1, auth.CurrentUser.UserId);
        if (IsOnline)
        {
            SetIsReady(false);
            var timeLimit = (int)PhotonNetwork.LocalPlayer.CustomProperties["timeLimit"];
            var timeIncrement = (int)PhotonNetwork.LocalPlayer.CustomProperties["timeIncrement"];
            var isWhite = (bool)PhotonNetwork.LocalPlayer.CustomProperties["isWhite"];
            var gameMode = (GameMode)PhotonNetwork.LocalPlayer.CustomProperties["gameMode"];
            var allowRematch = (bool)PhotonNetwork.LocalPlayer.CustomProperties["allowRematch"];
            TimeLimit = timeLimit;
            IsWhitePlayer = isWhite;
            PlayerIsWhite = isWhite;
            GameMode = gameMode;
            if (allowRematch) btnRematch.interactable = true;
            else btnRematch.interactable = false;

            UIManager.Instance.SetPlayerProfile(player2, PhotonNetwork.PlayerListOthers[0].UserId);
            UIManager.Instance.SetPlayerProfile(UIManager.Instance.player2, PhotonNetwork.PlayerListOthers[0].UserId);

            Camera.main.depthTextureMode = DepthTextureMode.Depth;

            //turn on white
            SetCameraPosition();
            WhiteTurn = true;
            BlackTurn = false;

            //turn setting
            bool myturn = IsWhitePlayer ? WhiteTurn : BlackTurn;
            UIManager.Instance.UpdateTurnText(myturn);

            //timer settings
            if (timeLimit > 0)
            {
                _ = new Timer();
                Timer.Instance.Time = timeLimit;
                Timer.Instance.TimeIncrement = timeIncrement;
                Timer.Instance.Initialize();
                if (IsWhitePlayer)
                {
                    Timer.Instance.StartFirstTurn();
                }
            }
        }
        if (!IsOnline)
        {
            var color = PlayerPrefs.GetInt("aiColor");
            if (color == 0) IsWhitePlayer = UnityEngine.Random.Range(0, 50) % 2 == 0;
            else if (color == 1) IsWhitePlayer = true;
            else if (color == 2) IsWhitePlayer = false;
            else IsWhitePlayer = true;
            PlayerIsWhite = IsWhitePlayer;
            UIManager.Instance.SetAIProfile(player2);
            UIManager.Instance.SetAIProfile(UIManager.Instance.player2);
            MoveGen.InitializeZobrist();
            MoveGen.ClearBoardHistory();
            MoveGen.RecordBoardState(VB);
            SetCameraPosition();
            TurnAtAI = !PlayerIsWhite;

        }


        var bag1objtra = BagObj1.transform;
        bag1objtra.GetChild(0).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.bPawnImg : UIManager.Instance.wPawnImg;
        bag1objtra.GetChild(1).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.bKnightImg : UIManager.Instance.wKnightImg;
        bag1objtra.GetChild(2).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.bBishopImg : UIManager.Instance.wBishopImg;
        bag1objtra.GetChild(3).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.bRookImg : UIManager.Instance.wRookImg;
        bag1objtra.GetChild(4).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.bQueenImg : UIManager.Instance.wQueenImg;

        var bag2objtra = BagObj2.transform;
        bag2objtra.GetChild(0).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.wPawnImg : UIManager.Instance.bPawnImg;
        bag2objtra.GetChild(1).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.wKnightImg : UIManager.Instance.bKnightImg;
        bag2objtra.GetChild(2).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.wBishopImg : UIManager.Instance.bBishopImg;
        bag2objtra.GetChild(3).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.wRookImg : UIManager.Instance.bRookImg;
        bag2objtra.GetChild(4).GetComponent<Image>().sprite = PlayerIsWhite ? UIManager.Instance.wQueenImg : UIManager.Instance.bQueenImg;
    }
    void SetCameraPosition()
    {
        if (IsWhitePlayer) Camera.main.transform.SetPositionAndRotation(new Vector3(4.5f, 8f, -1f), Quaternion.Euler(60f, 0f, 0f));
        else Camera.main.transform.SetPositionAndRotation(new Vector3(4.5f, 8f, 10f), Quaternion.Euler(60f, 180f, 0f));
    }

    void InstantiateTiles()
    {
        var list = new List<string> { "a", "b", "c", "d", "e", "f", "g", "h" };
        for (int j = 8; j > 0; j--)
        {
            for (int i = 0; i < 8; i++)
            {
                var pos = new Vector3(i + 1, 0f, j);
                var tile = Instantiate(tilePrefab, pos, Quaternion.identity);
                tile.name = list[i] + j.ToString();
                tile.GetComponent<Tile>().Index = 8 * (8 - j) + i;
                TilesDic.Add(tile);
                VB.Add(0);
            }
        }
    }

    void InstantiatePieces()
    {
        for (int i = 0; i < 8; i++)
        {
            var tile = TilesDic[i + 48];
            InstantiateOnePiece(tile, wPawnPrefab, "wPawn" + (i + 1).ToString(), i + 48, 1);
            tile = TilesDic[i + 8];
            InstantiateOnePiece(tile, bPawnPrefab, "bPawn" + (i + 1).ToString(), i + 8, -1);
        }

        InstantiateOnePiece(TilesDic[56], wRookPrefab, "wRook1", 56, 4);
        InstantiateOnePiece(TilesDic[63], wRookPrefab, "wRook2", 63, 4);
        InstantiateOnePiece(TilesDic[0], bRookPrefab, "bRook1", 0, -4);
        InstantiateOnePiece(TilesDic[7], bRookPrefab, "bRook2", 7, -4);

        InstantiateOnePiece(TilesDic[57], wKnightPrefab, "wKnight1", 57, 2);
        InstantiateOnePiece(TilesDic[62], wKnightPrefab, "wKnight2", 62, 2);
        InstantiateOnePiece(TilesDic[1], bKnightPrefab, "bKnight1", 1, -2);
        InstantiateOnePiece(TilesDic[6], bKnightPrefab, "bKnight2", 6, -2);

        InstantiateOnePiece(TilesDic[58], wBishopPrefab, "wBishop1", 58, 3);
        InstantiateOnePiece(TilesDic[61], wBishopPrefab, "wBishop2", 61, 3);
        InstantiateOnePiece(TilesDic[2], bBishopPrefab, "bBishop1", 2, -3);
        InstantiateOnePiece(TilesDic[5], bBishopPrefab, "bBishop2", 5, -3);

        InstantiateOnePiece(TilesDic[60], wKingPrefab, "wKing", 60, 6);
        InstantiateOnePiece(TilesDic[4], bKingPrefab, "bKing", 4, -6);
        InstantiateOnePiece(TilesDic[59], wQueenPrefab, "wQueen", 59, 5);
        InstantiateOnePiece(TilesDic[3], bQueenPrefab, "bQueen", 3, -5);

        wKingTileIndex = 60;
        bKingTileIndex = 4;
    }

    void InstantiateOnePiece(GameObject tile, GameObject piecePrefab, string pieceName, int vbIndex, int vbValue)
    {
        var piece = Instantiate(piecePrefab);
        piece.name = pieceName;
        piece.GetComponent<IPiece>().Name = pieceName;
        piece.GetComponent<IPiece>().CurrentTile = tile;
        tile.GetComponent<Tile>().CurrentPiece = piece;
        piece.transform.SetParent(tile.transform, true);
        piece.transform.localPosition = Vector3.zero + new Vector3(0, 16f, 0);
        VB[vbIndex] = vbValue;
    }
    public void Rematch()
    {
        UIManager.Instance.Rematch();
    }
    private void SetIsReady(bool val)
    {
        PhotonNetwork.LocalPlayer.SetCustomProperties(
            new Hashtable
            {
                { "isReady", val }
            });
    }
    public void Resignation()
    {
        UIManager.Instance.HidePausePanel();
        gameState = GameState.WinResignation;
        TouchManager.Instance.Resignation();
    }
    public void Agreement()
    {
        UIManager.Instance.HidePausePanel();
        ShowInfoNotification("Agreement offer sent.", 1.5f);
        if (IsOnline) pv.RPC(nameof(SendAgreementOffer), RpcTarget.Others);
        else
        {
            StartCoroutine(WaitAndProceed(() =>
            {
                if (MoveGen.CheckAgreementOffer()) EndGame(GameState.DrawAgreement, 0);
                else
                {
                    ShowInfoNotification("Agreement offer rejected.", 2.5f);
                }
            }, 1.5f));
        }
    }

    [PunRPC]
    public void SendAgreementOffer()
    {
        UIManager.Instance.ShowAgreementPanel();
    }
    public void QuitMatch()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
        PhotonNetwork.LoadLevel("MainMenu");
    }
    public void EndGame(GameState gameStateCause, int winner)
    {
        if (UIManager.Instance.GameOverPanel.activeSelf) return;
        gameState = gameStateCause;
        UIManager.Instance.ShowGameOverPanel(gameStateCause, winner);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (PhotonNetwork.InRoom) PhotonNetwork.LeaveRoom();
        EndGame(GameState.WinConnectionLost, 1);
        btnRematch.interactable = false;
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        if (IsOnline && PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            EndGame(GameState.WinConnectionLost, 2);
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
