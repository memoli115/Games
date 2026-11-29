using Assets.ScriptsEmlakOyunu;
using Photon.Pun;
using System.Collections;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AccessUtility;

public class ControlPanelManager : MonoBehaviour
{
    PhotonView pv;
    public static ControlPanelManager Instance;

    [SerializeField] private GameObject pnlControlPanel;
    [Header("Transportation")]
    [SerializeField] private TMP_Dropdown ddTransportPlayers;
    [SerializeField] private TMP_Dropdown ddTransportPlanes;
    [SerializeField] private Button btnTransport;
    [Header("Turn")]
    [SerializeField] private TMP_Dropdown ddTurnPlayers;
    [SerializeField] private Button btnTurnSet;
    [Header("Global Economy")]
    [SerializeField] private TMP_InputField infCentralBank;
    [SerializeField] private TMP_InputField infCurrencyCur;
    [SerializeField] private TMP_InputField infGoldCur;
    [SerializeField] private Button btnSetGlobalEconomy;
    [Header("Tour")]
    [SerializeField] private TMP_InputField infTour;
    [SerializeField] private Button btnSetTour;
    [Header("Entity Management")]
    [SerializeField] private TMP_Dropdown ddEntityPlayers;
    [SerializeField] private TMP_InputField infTL;
    [SerializeField] private TMP_InputField infCurrency;
    [SerializeField] private TMP_InputField infGold;
    [SerializeField] private Button btnSetEntities;
    [Header("Handover Lands & Seaports")]
    [SerializeField] private TMP_Dropdown ddHandoverPlayers;
    [SerializeField] private TMP_Dropdown ddHandoverLandsAndSeaports;
    [SerializeField] private Button btnHandover;
    [Header("Handover Estates")]
    [SerializeField] private TMP_Dropdown ddHandoverEstatePlayers;
    [SerializeField] private TMP_Dropdown ddHandoverLandEstates;
    [SerializeField] private Button btnHandoverEstate;
    [Header("Window Buttons")]
    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnRefreshWindow;
    [SerializeField] private Button btnRefreshUI;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        pv = GetComponent<PhotonView>();
    }

    IEnumerator Start()
    {
        yield return new WaitUntil(() => Bootstrap.BootIsOver && pnlControlPanel.activeInHierarchy);

        RefreshWindow();

        //DROPDOWN EVENTS
        ddEntityPlayers.onValueChanged.RemoveAllListeners();
        ddEntityPlayers.onValueChanged.AddListener((val) => { LoadPlayerEntities(); });

        //BUTTON EVENTS
        btnTransport.onClick.RemoveAllListeners();
        btnTransport.onClick.AddListener(Transport);

        btnTurnSet.onClick.RemoveAllListeners();
        btnTurnSet.onClick.AddListener(SetPlayerTurn);

        btnSetGlobalEconomy.onClick.RemoveAllListeners();
        btnSetGlobalEconomy.onClick.AddListener(SetGlobalEconomy);

        btnSetTour.onClick.RemoveAllListeners();
        btnSetTour.onClick.AddListener(SetTour);

        btnSetEntities.onClick.RemoveAllListeners();
        btnSetEntities.onClick.AddListener(SetEntities);

        btnHandover.onClick.RemoveAllListeners();
        btnHandover.onClick.AddListener(Handover);

        btnHandoverEstate.onClick.RemoveAllListeners();
        btnHandoverEstate.onClick.AddListener(HandoverEstate);

        btnClose.onClick.RemoveAllListeners();
        btnClose.onClick.AddListener(CloseControlPanel);

        btnRefreshWindow.onClick.RemoveAllListeners();
        btnRefreshWindow.onClick.AddListener(RefreshWindow);

        btnRefreshUI.onClick.RemoveAllListeners();
        btnRefreshUI.onClick.AddListener(() => { UIManager.Instance.RefreshUI(); });
    }

    public void RefreshWindow()
    {
        pnlControlPanel.transform.GetChild(0).transform.GetChild(4).transform.GetChild(0).transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
        var players = (from player in PlayerList select player.Name).ToList();
        var planes = (from plane in Planes select plane.GameObject.name).ToList();
        var lands = (from l in Lands select l.GameObject.name).ToList();
        var seaports = (from s in Seaports select s.GameObject.name).ToList();
        var estates = (from l in Lands where l.Estate != null select l.GameObject.name + "/" + EstateNamesByEnum[l.Estate.Type]).ToList();

        //DROPDOWNS
        ddTransportPlayers.ClearOptions();
        ddTransportPlayers.AddOptions(players);

        ddHandoverPlayers.ClearOptions();
        ddHandoverPlayers.AddOptions(players);

        ddTurnPlayers.ClearOptions();
        ddTurnPlayers.AddOptions(players);

        ddEntityPlayers.ClearOptions();
        ddEntityPlayers.AddOptions(players);

        ddTransportPlanes.ClearOptions();
        ddTransportPlanes.AddOptions(planes);

        ddHandoverLandsAndSeaports.ClearOptions();
        ddHandoverLandsAndSeaports.AddOptions(lands);
        ddHandoverLandsAndSeaports.AddOptions(seaports);

        ddHandoverEstatePlayers.ClearOptions();
        ddHandoverEstatePlayers.AddOptions(players);

        ddHandoverLandEstates.ClearOptions();
        ddHandoverLandEstates.AddOptions(estates);

        infCentralBank.text = CentralBank.ToString();
        infCurrencyCur.text = CurrencyManager.TlToCurrency.ToString("N2", new CultureInfo("tr-TR"));
        infGoldCur.text = CurrencyManager.TlToGold.ToString("N2", new CultureInfo("tr-TR"));

        LoadPlayerEntities();
    }

    private void Transport()
    {
        var selectedTargetName = ddTransportPlayers.options[ddTransportPlayers.value].text;
        var targetPlayer = PlayerList.FirstOrDefault(p => p.Name == selectedTargetName);

        var selectedPlaneName = ddTransportPlanes.options[ddTransportPlanes.value].text;
        var targetPlane = Planes.FirstOrDefault(p => p.Name == selectedPlaneName);

        MovementManager.Instance.Move(targetPlayer, targetPlane, 0f, true);
        RefreshWindow();
    }

    private void SetPlayerTurn()
    {
        var selectedTargetName = ddTurnPlayers.options[ddTurnPlayers.value].text;
        var targetPlayer = PlayerList.FirstOrDefault(p => p.Name == selectedTargetName);

        TurnManager.Instance.SwitchTurn(targetPlayer);
        RefreshWindow();
    }

    private void SetGlobalEconomy()
    {
        if (!int.TryParse(infCentralBank.text, out int centralBank) || centralBank < 0 || centralBank > 500000) return;
        if (!float.TryParse(infCurrencyCur.text, out float currencyCur) || currencyCur <= 0 || currencyCur > 500) return;
        if (!float.TryParse(infGoldCur.text, out float goldCur) || goldCur <= 0 || goldCur > 10000) return;

        pv.RPC(nameof(SetGlobalEconomyRPC), RpcTarget.All, centralBank, currencyCur, goldCur);
        RefreshWindow();
    }
    [PunRPC]
    public void SetGlobalEconomyRPC(int centralBank, float currencyCur, float goldCur)
    {
        CentralBank = centralBank;
        CurrencyManager.TlToCurrency = currencyCur;
        CurrencyManager.TlToGold = goldCur;
        UIManager.Instance.RefreshUI();
    }

    private void SetTour()
    {
        if (!int.TryParse(infTour.text, out int tour) || tour <= 0 || tour > 10000) return;
        pv.RPC(nameof(SetTourRPC), RpcTarget.All, tour);
        RefreshWindow();
    }
    [PunRPC]
    public void SetTourRPC(int tour)
    {
        GlobalEraManager.CurrentGlobalTurn = tour;
        UIManager.Instance.RefreshUI();
    }

    private void SetEntities()
    {
        var selectedTargetName = ddEntityPlayers.options[ddEntityPlayers.value].text;
        var targetPlayer = PlayerList.FirstOrDefault(p => p.Name == selectedTargetName);

        if (!int.TryParse(infTL.text, out int tl) || tl < int.MinValue || tl > int.MaxValue) return;
        if (!int.TryParse(infCurrency.text, out int currency) || currency < int.MinValue || currency > int.MaxValue) return;
        if (!int.TryParse(infGold.text, out int gold) || gold < int.MinValue || gold > int.MaxValue) return;

        pv.RPC(nameof(SetEntitiesRPC), RpcTarget.All, targetPlayer.Index, tl, currency, gold);
        RefreshWindow();
    }
    [PunRPC]
    public void SetEntitiesRPC(int playerIndex, int tl, int currency, int gold)
    {
        var player = PlayerList.First(p => p.Index == playerIndex);

        player.Entities.Tl = tl;
        player.Entities.Currency = currency;
        player.Entities.Gold = gold;
        UIManager.Instance.RefreshUI();
    }

    private void Handover()
    {
        var selectedTargetName = ddHandoverPlayers.options[ddHandoverPlayers.value].text;
        var targetPlayer = PlayerList.FirstOrDefault(p => p.Name == selectedTargetName);

        var selectedLandOrSeaport = ddHandoverLandsAndSeaports.value;

        pv.RPC(nameof(HandoverRPC), RpcTarget.All, targetPlayer.Index, selectedLandOrSeaport);
        RefreshWindow();
    }
    [PunRPC]
    public void HandoverRPC(int playerIndex, int selectedIndex)
    {
        var targetPlayer = PlayerList.First(p => p.Index == playerIndex);
        if (selectedIndex < Lands.Count)
        {
            var land = Lands[selectedIndex];
            land.Owner = targetPlayer;
            targetPlayer.Lands.Add(land);
        }
        else
        {
            var seaport = Seaports[selectedIndex - Lands.Count];
            seaport.Owner = targetPlayer;
            targetPlayer.Seaports.Add(seaport);
        }
        UIManager.Instance.RefreshUI();
    }
    private void HandoverEstate()
    {
        var selectedTargetName = ddHandoverEstatePlayers.options[ddHandoverEstatePlayers.value].text;
        var targetPlayer = PlayerList.FirstOrDefault(p => p.Name == selectedTargetName);

        var selectedEstate = ddHandoverLandEstates.options[ddHandoverLandEstates.value].text;

        pv.RPC(nameof(HandoverEstateRPC), RpcTarget.All,targetPlayer.Index, selectedEstate);
        RefreshWindow();
    }
    [PunRPC]
    public void HandoverEstateRPC(int targetPlayerIndex, string selectedEstate)
    {
        Debug.Log("selectedEstate: " + selectedEstate);
        var player = PlayerList.First(p=>p.Index  == targetPlayerIndex);
        Debug.Log("player: "+player.Name);
        var landName = selectedEstate.Split('/')[0];
        Debug.Log("landName: " + landName);
        var land = Lands.First(l=>l.GameObject.name == landName);
        Debug.Log("land.Name: " + land.Name);
        Debug.Log("land.GameObject.name: " + land.GameObject.name);
        Debug.Log("land.Estate.Type: " + land.Estate.Type.ToString());

        if (land.Estate != null) land.Estate.Owner = player;
        Debug.Log("land.Estate.Owner.Name: " + land.Estate.Owner.Name);
        UIManager.Instance.RefreshUI();
    }

    private void LoadPlayerEntities()
    {
        var selectedTargetName = ddEntityPlayers.options[ddEntityPlayers.value].text;
        var targetPlayer = PlayerList.FirstOrDefault(p => p.Name == selectedTargetName);

        infTL.text = targetPlayer.Entities.Tl.ToString();
        infCurrency.text = targetPlayer.Entities.Currency.ToString();
        infGold.text = targetPlayer.Entities.Gold.ToString();
    }
    private void CloseControlPanel() => pnlControlPanel.SetActive(false);
}
