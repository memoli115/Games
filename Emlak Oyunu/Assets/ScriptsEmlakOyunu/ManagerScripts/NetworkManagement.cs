using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NetworkManagement : MonoBehaviourPunCallbacks
{
    [SerializeField] private Button btnCreateRoom;
    [SerializeField] private Button btnJoinRoom;
    [SerializeField] private Button btnStartGame;
    [SerializeField] private Button btnLeaveRoom;
    [SerializeField] private Button btnReconnect;
    [SerializeField] private Button btnRoomSettings;
    [SerializeField] private TMP_InputField infRoomcode;
    [SerializeField] private TMP_InputField infUsername;
    [SerializeField] private TextMeshProUGUI txtInfo;
    [SerializeField] private TextMeshProUGUI txtplayerList;
    [SerializeField] private TMP_Dropdown ddPieceName;
    [SerializeField] private GameObject pnlRoomSettings;
    [SerializeField] private GameObject pnlRoomSettingsHelp;

    [Header("Game Settings")]
    [SerializeField] private TMP_Dropdown ddStartingEntities;
    [SerializeField] private TMP_Dropdown ddEraDeltaTime;
    [SerializeField] private TMP_Dropdown ddControlPanel;
    [SerializeField] private TMP_Dropdown ddLend;
    [SerializeField] private TMP_Dropdown ddVibration;
    [SerializeField] private TMP_Dropdown ddRezervAmount;
    [SerializeField] private TMP_Dropdown ddLandPrices;
    [SerializeField] private TMP_Dropdown ddCollect3Colors;
    [SerializeField] private TMP_Dropdown ddSurprizeStarting;
    [SerializeField] private TMP_Dropdown ddLandNames;
    [SerializeField] private Button btnRoomSettingsHelp;
    [SerializeField] private Button btnSaveRoomSettings;

    [Header("Game Mods")]
    [SerializeField] private TMP_Dropdown ddGameMods;
    [SerializeField] private TMP_Dropdown ddBankruptBrink;
    [SerializeField] private TMP_Dropdown ddRichesCalculationTour;
    [SerializeField] private TMP_Dropdown ddRichesBrink;

    public static int MyPlayerIndex;
    private PhotonView pv;
    private void Awake()
    {
        pv = GetComponent<PhotonView>();
    }
    void Start()
    {
        SetButtonsInteractable(false);
        txtInfo.text = "Sunucuya baðlanýlýyor...";

        btnCreateRoom.onClick.AddListener(CreateRoom);
        btnJoinRoom.onClick.AddListener(JoinRoom);
        btnStartGame.onClick.AddListener(StartGame);
        btnLeaveRoom.onClick.AddListener(LeaveRoom);
        btnReconnect.onClick.AddListener(ConnectServer);
        btnRoomSettings.onClick.AddListener(ShowRoomSettings);
        btnSaveRoomSettings.onClick.AddListener(SaveRoomSettings);
        btnRoomSettingsHelp.onClick.AddListener(ShowRoomSettingsHelp);

        ddGameMods.onValueChanged.AddListener((val) => ChangeGameMode(val));
        ddBankruptBrink.interactable = ddGameMods.value == 0;
        ddRichesCalculationTour.interactable = ddGameMods.value == 1;
        ddRichesBrink.interactable = ddGameMods.value == 2;

        infUsername.text = FileManager.ReadPlayerInfo().username;
        infUsername.onEndEdit.RemoveAllListeners();
        infUsername.onEndEdit.AddListener((val) => SavePlayerInfo());

        ddPieceName.value = FileManager.ReadPlayerInfo().pieceColor;

        ConnectServer();
    }

    public void ConnectServer()
    {
        if (!PhotonNetwork.IsConnectedAndReady)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
        else if (!PhotonNetwork.InLobby)
        {
            PhotonNetwork.JoinLobby();
        }
        else
        {
            OnJoinedLobby();
        }
    }

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        SetButtonsInteractable(true);
        btnStartGame.interactable = false;
        btnLeaveRoom.interactable = false;
        txtInfo.text = "Sunucuya baðlanýldý. Lobi hazýr.";
    }

    public void CreateRoom()
    {
        if (!ValidateInputs()) return;
        var roomOps = new RoomOptions { MaxPlayers = 8, IsOpen = true, IsVisible = true };
        PhotonNetwork.CreateRoom(infRoomcode.text.Trim(), roomOps, TypedLobby.Default);
        txtInfo.text = "Oda kuruluyor...";
    }

    public void JoinRoom()
    {
        if (!ValidateInputs()) return;

        PhotonNetwork.JoinRoom(infRoomcode.text.Trim());
        txtInfo.text = "Odaya giriliyor...";
    }

    private bool ValidateInputs()
    {
        if (string.IsNullOrEmpty(infRoomcode.text))
        {
            txtInfo.text = "Oda kodu boþ olamaz!";
            return false;
        }
        if (string.IsNullOrEmpty(infUsername.text))
        {
            txtInfo.text = "Kullanýcý adý boþ olamaz!";
            return false;
        }
        return true;
    }

    public override void OnCreatedRoom()
    {
        txtInfo.text = "Oda kuruldu.";
        btnRoomSettings.interactable = true;
        ShowRoomSettings();
    }

    public override void OnJoinedRoom()
    {
        txtInfo.text = "Odaya girildi.";

        SetButtonsInteractable(false);
        btnRoomSettings.interactable = true;
        btnLeaveRoom.interactable = true;
        // ARTIK HATA YAPMA ÝHTÝMALÝ YOK:
        // 1. Oyuncu (Host) = (1 - 1) = 0
        // 2. Oyuncu        = (2 - 1) = 1
        // 3. Oyuncu        = (3 - 1) = 2
        MyPlayerIndex = PhotonNetwork.LocalPlayer.ActorNumber - 1;

        string username = infUsername.text.Trim();
        PhotonNetwork.NickName = username;

        PhotonNetwork.LocalPlayer.SetCustomProperties(new ExitGames.Client.Photon.Hashtable
            {
                { "PlayerIndex", MyPlayerIndex },
                { "Username", username },
                { "PieceIndex", ddPieceName.value }
            });

        if (PhotonNetwork.IsMasterClient) PhotonNetwork.CurrentRoom.SetCustomProperties(new Hashtable { { "BunkruptBrink", ddBankruptBrink.value } });

        SavePlayerInfo();
        UpdatePlayerListUI();
    }

    // Odada çakýþmayan boþ bir slot (0, 1, 2, ...) bulur
    private int GetFirstAvailablePlayerIndex()
    {
        var usedIndices = new HashSet<int>();
        foreach (var player in PhotonNetwork.PlayerList)
        {
            if (player != PhotonNetwork.LocalPlayer &&
                player.CustomProperties.TryGetValue("PlayerIndex", out object idx))
            {
                usedIndices.Add((int)idx);
            }
        }

        for (int i = 0; i < 8; i++)
        {
            if (!usedIndices.Contains(i)) return i;
        }
        return 0;
    }

    public override void OnLeftRoom()
    {
        ConnectServer();
        txtplayerList.text = string.Empty;
        txtInfo.text = "Odadan ayrýldýnýz.";
        SetButtonsInteractable(true);
        btnStartGame.interactable = false;
        btnLeaveRoom.interactable = false;
    }

    // Oyuncu girdiðinde, çýktýðýnda veya ismi güncellendiðinde UI'ý yenile
    public override void OnPlayerEnteredRoom(Photon.Realtime.Player newPlayer) => UpdatePlayerListUI();
    public override void OnPlayerLeftRoom(Photon.Realtime.Player otherPlayer) => UpdatePlayerListUI();
    public override void OnPlayerPropertiesUpdate(Photon.Realtime.Player targetPlayer, Hashtable changedProps) => UpdatePlayerListUI();

    private void UpdatePlayerListUI()
    {
        if (!PhotonNetwork.InRoom)
        {
            txtplayerList.text = string.Empty;
            return;
        }

        var sb = new System.Text.StringBuilder();
        var indexCounter = 1;
        foreach (var p in PhotonNetwork.PlayerList)
        {
            string pName = p.CustomProperties.ContainsKey("Username") ? (string)p.CustomProperties["Username"] : p.NickName;
            string pIndex = p.CustomProperties.ContainsKey("PlayerIndex") ? p.CustomProperties["PlayerIndex"].ToString() : "?";
            var masterSymbol = PhotonNetwork.MasterClient == p ? "[M]" : "";

            sb.AppendLine($">> Oyuncu {indexCounter}: {pName} {masterSymbol}");
            indexCounter++;
        }
        txtplayerList.text = "<b>         Oda Listesi</b>\n\n" + sb.ToString();

        // Baþlat butonu sadece MasterClient ve en az 1 oyuncu varsa aktif olur
        btnStartGame.interactable = PhotonNetwork.IsMasterClient && PhotonNetwork.PlayerList.Length >= 1;
    }

    public void LeaveRoom() => PhotonNetwork.LeaveRoom();

    void SavePlayerInfo()
    {
        if (string.IsNullOrEmpty(infUsername.text)) return;
        string username = infUsername.text.Trim();
        int pieceName = ddPieceName.value;
        FileManager.SavePlayerInfo(MyPlayerIndex.ToString(), username, pieceName);
    }

    void ChangeGameMode(int value)
    {
        AccessUtility.GameMode = value switch
        {
            0 => GameMode.Survivor,
            1 => GameMode.Richest,
            2 => GameMode.FirstRich,
            3 => GameMode.Fun,
            _ => GameMode.Fun,
        };
        ddBankruptBrink.interactable = ddGameMods.value == 0;
        ddRichesCalculationTour.interactable = ddGameMods.value == 1;
        ddRichesBrink.interactable = ddGameMods.value == 2;
    }

    void ShowRoomSettings()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (!PlayerPrefs.HasKey("ddStartingEntities") || !PlayerPrefs.HasKey("ddEraDeltaTime") || !PlayerPrefs.HasKey("ddRezervAmount")
            || !PlayerPrefs.HasKey("ddControlPanel") || !PlayerPrefs.HasKey("ddLend") || !PlayerPrefs.HasKey("ddVibration")|| !PlayerPrefs.HasKey("ddGameMods")
            || !PlayerPrefs.HasKey("ddLandPrices") || !PlayerPrefs.HasKey("ddCollect3Colors") || !PlayerPrefs.HasKey("ddSurprizeStarting") || !PlayerPrefs.HasKey("ddGameMods")
            || !PlayerPrefs.HasKey("ddBankruptBrink") || !PlayerPrefs.HasKey("ddRichesCalculationTour") || !PlayerPrefs.HasKey("ddRichesBrink")|| !PlayerPrefs.HasKey("ddLandNames"))
        {
            PlayerPrefs.SetInt("ddStartingEntities", 1);
            PlayerPrefs.SetInt("ddEraDeltaTime", 2);
            PlayerPrefs.SetInt("ddControlPanel", 1);
            PlayerPrefs.SetInt("ddLend", 0);
            PlayerPrefs.SetInt("ddVibration", 1);
            PlayerPrefs.SetInt("ddRezervAmount", 1);
            PlayerPrefs.SetInt("ddLandPrices", 1);
            PlayerPrefs.SetInt("ddCollect3Colors", 1);
            PlayerPrefs.SetInt("ddSurprizeStarting", 1);
            PlayerPrefs.SetInt("ddGameMods", 0);
            PlayerPrefs.SetInt("ddLandNames", 0);
            PlayerPrefs.SetInt("ddBankruptBrink", 1);
            PlayerPrefs.SetInt("ddRichesCalculationTour", 2);
            PlayerPrefs.SetInt("ddRichesBrink", 2);
        }
        ddStartingEntities.value = PlayerPrefs.GetInt("ddStartingEntities");
        ddEraDeltaTime.value = PlayerPrefs.GetInt("ddEraDeltaTime");
        ddControlPanel.value = PlayerPrefs.GetInt("ddControlPanel");
        ddLend.value = PlayerPrefs.GetInt("ddLend");
        ddVibration.value = PlayerPrefs.GetInt("ddVibration");
        ddRezervAmount.value = PlayerPrefs.GetInt("ddRezervAmount");
        ddLandPrices.value = PlayerPrefs.GetInt("ddLandPrices");
        ddCollect3Colors.value = PlayerPrefs.GetInt("ddCollect3Colors");
        ddSurprizeStarting.value = PlayerPrefs.GetInt("ddSurprizeStarting");
        ddLandNames.value = PlayerPrefs.GetInt("ddLandNames");
        ddGameMods.value = PlayerPrefs.GetInt("ddGameMods");
        ddBankruptBrink.value = PlayerPrefs.GetInt("ddBankruptBrink");
        ddRichesCalculationTour.value = PlayerPrefs.GetInt("ddRichesCalculationTour");
        ddRichesBrink.value = PlayerPrefs.GetInt("ddRichesBrink");
        pnlRoomSettings.SetActive(true);
    }

    void SaveRoomSettings()
    {
        PlayerPrefs.SetInt("ddStartingEntities", ddStartingEntities.value);
        PlayerPrefs.SetInt("ddEraDeltaTime", ddEraDeltaTime.value);
        PlayerPrefs.SetInt("ddControlPanel", ddControlPanel.value);
        PlayerPrefs.SetInt("ddLend", ddLend.value);
        PlayerPrefs.SetInt("ddVibration", ddVibration.value);
        PlayerPrefs.SetInt("ddRezervAmount", ddRezervAmount.value);
        PlayerPrefs.SetInt("ddLandPrices", ddLandPrices.value);
        PlayerPrefs.SetInt("ddCollect3Colors", ddCollect3Colors.value);
        PlayerPrefs.SetInt("ddSurprizeStarting", ddSurprizeStarting.value);
        PlayerPrefs.SetInt("ddLandNames", ddLandNames.value);
        PlayerPrefs.SetInt("ddGameMods", ddGameMods.value);
        PlayerPrefs.SetInt("ddBankruptBrink", ddBankruptBrink.value);
        PlayerPrefs.SetInt("ddRichesCalculationTour", ddRichesCalculationTour.value);
        PlayerPrefs.SetInt("ddRichesBrink", ddRichesBrink.value);

        PhotonNetwork.CurrentRoom.SetCustomProperties(new Hashtable
        {
            {"StartingEntities" , PlayerPrefs.GetInt("ddStartingEntities") },
            {"EraDeltaTime",PlayerPrefs.GetInt("ddEraDeltaTime") },
            {"ControlPanel",PlayerPrefs.GetInt("ddControlPanel") },
            {"Lend",PlayerPrefs.GetInt("ddLend") },
            {"Vibration", PlayerPrefs.GetInt("ddVibration") },
            {"RezervAmount", PlayerPrefs.GetInt("ddRezervAmount") },
            {"LandPrices", PlayerPrefs.GetInt("ddLandPrices") },
            {"Collect3Colors", PlayerPrefs.GetInt("ddCollect3Colors") },
            {"SurprizeStarting", PlayerPrefs.GetInt("ddSurprizeStarting") },
            {"LandNames", PlayerPrefs.GetInt("ddLandNames") },
            {"GameMods", PlayerPrefs.GetInt("ddGameMods") },
            {"BankruptBrink", PlayerPrefs.GetInt("ddBankruptBrink") },
            {"RichesCalculationTour", PlayerPrefs.GetInt("ddRichesCalculationTour") },
            {"RichesBrink", PlayerPrefs.GetInt("ddRichesBrink") }
        });
        pnlRoomSettings.SetActive(false);
    }
    void ShowRoomSettingsHelp()
    {
        pnlRoomSettingsHelp.transform.GetChild(0).transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
        pnlRoomSettingsHelp.transform.GetChild(0).transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() =>
        {
            pnlRoomSettingsHelp.SetActive(false);
        });
        pnlRoomSettingsHelp.SetActive(true);
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        txtInfo.text = $"Odaya girilemedi: {message}\nÝnternet baðlantýnýzý kontrol edin ve baþka bir odaya girmeyi deneyin.";
        Debug.LogError($"JOIN ROOM FAILED | Code: {returnCode} | Message: {message}");
    }

    // DOÐRU VE SENKRONÝZE OYUN BAÞLATMA
    public void StartGame()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        pv.RPC(nameof(StartGameRPC), RpcTarget.All);
    }
    [PunRPC]
    public void StartGameRPC()
    {
        txtInfo.text = "Oyun baþlatýlýyor, sahne yükleniyor...";


        SetButtonsInteractable(false);
        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.LoadLevel("EmlakOyunu");
    }

    private void SetButtonsInteractable(bool state)
    {
        btnCreateRoom.interactable = state;
        btnJoinRoom.interactable = state;
        infUsername.interactable = state;
        infRoomcode.interactable = state;
        btnRoomSettings.interactable = state;
        ddPieceName.interactable = state;
        btnReconnect.interactable = state;
    }
}

public enum GameMode
{
    Survivor,
    Richest,
    FirstRich,
    Fun
}