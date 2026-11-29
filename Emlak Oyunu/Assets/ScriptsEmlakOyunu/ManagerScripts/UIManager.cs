using Assets.ScriptsEmlakOyunu;
using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AccessUtility;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Card Objects")]
    [SerializeField] private GameObject CARDOBJ;
    [SerializeField] private GameObject LANDOBJ;
    [SerializeField] private GameObject SEAPORTOBJ;
    [SerializeField] private GameObject LANDDETAILSDOBJ;
    [SerializeField] private GameObject LAND_SMALLOBJ;
    [SerializeField] private GameObject SEAPORT_SMALLOBJ;

    [Header("Other UI Objects")]
    [SerializeField] private GameObject doubleCheck;
    [SerializeField] private GameObject buyEstatePanel;
    [SerializeField] private GameObject offerPanel;
    [SerializeField] public Button btnPlayDie;
    [SerializeField] public GameObject pnlYourTurn;
    [SerializeField] public GameObject pnlJewelery;
    [SerializeField] public GameObject pnlAnnouncement;
    [SerializeField] private GameObject pnlBorrowRequest;
    [SerializeField] private GameObject pnlControlPanel;
    [SerializeField] private GameObject pnlAuction;
    [SerializeField] private GameObject pnlLoan;
    [SerializeField] private GameObject pnlSetAuction;
    [SerializeField] private GameObject pnlHelp;
    [SerializeField] private GameObject pnlLoanBook;
    [SerializeField] private GameObject pnlLost;
    [SerializeField] private GameObject pnlWin;
    [SerializeField] public TextMeshProUGUI txtCentralBank;
    [SerializeField] public TextMeshProUGUI txtCurrency;
    [SerializeField] public TextMeshProUGUI txtGold;
    [SerializeField] public TextMeshProUGUI txtEra;
    [SerializeField] public TextMeshProUGUI txtTour;
    [SerializeField] public TextMeshProUGUI txtTurnInfo;
    [SerializeField] public TextMeshProUGUI txtLeaderboard;
    [SerializeField] public TextMeshProUGUI txtSynergy;
    [SerializeField] public TextMeshProUGUI txtGameModeInfo;
    [SerializeField] public GameObject pnlNotification;
    [SerializeField] public GameObject notificationTLObj;
    [SerializeField] public GameObject notificationCurrencyObj;
    [SerializeField] public GameObject notificationGoldObj;
    [SerializeField] public Sprite eyeOn;
    [SerializeField] public Sprite eyeOff;

    [Header("OwnershipImages")]
    [SerializeField] private Sprite landImg;
    [SerializeField] private Sprite estateImg;
    [SerializeField] private Sprite estateActiveImg;
    [SerializeField] private Sprite estateDeactiveImg;
    [SerializeField] private Sprite emptyImg;

    [Header("Entities")]
    [SerializeField] private TextMeshProUGUI tlText;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private TextMeshProUGUI goldText;

    private Player Me;
    private PhotonView pv;
    private int _selectedLandIndex;

    // Teklif için geçici deðiþkenler
    private Land currentOfferLand;
    private Seaport currentOfferSeaport;
    private Land currentOfferEstateLand;

    private Transform not0Trn;
    private Transform not1Trn;
    private Transform not2Trn;

    private Auction CurrentAuction;

    public int BankruptCounter;

    NumberFormatInfo nfi = new()
    {
        NumberGroupSeparator = ".",    // Binlik ayracý kesinlikle nokta
        NumberDecimalSeparator = ","   // Kuruþ ayracý kesinlikle virgül
    };

    private Coroutine[] notifCoroutines = new Coroutine[3];

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        pv = GetComponent<PhotonView>();
    }

    IEnumerator Start()
    {
        BankruptCounter = 0;
        not0Trn = pnlNotification.transform.GetChild(0).transform;
        not1Trn = pnlNotification.transform.GetChild(1).transform;
        not2Trn = pnlNotification.transform.GetChild(2).transform;

        // Oyuncularýn ve tahtanýn hazýr olmasýný bekle

        yield return new WaitUntil(() => Bootstrap.BootIsOver);
        RefreshUI();
        // SADECE SIRASI OLAN OYUNCU ÝÇÝN AÇ, DÝÐERLERÝNE KÝTLE:
        btnPlayDie.interactable = Utilities.PlayerIsMe(TurnedOnPlayer);

        // Butona týklandýðý an çift basmayý önlemek için anýnda kitle:
        btnPlayDie.onClick.RemoveAllListeners();
        btnPlayDie.onClick.AddListener(() =>
        {
            btnPlayDie.interactable = false; // Basýldýðý salise kitle!
            DieManager.Instance.YourTurnPlayDie();
        });

    }

    public void RefreshUI()
    {
        UpdateEntities();
        UpdateCurrencyValues();
        RefreshTurnUI();
        UpdateEraAndTour();
        UpdateNetWorthLeaderboard();
        UpdateAllPlanesOwnership();
        UpdateSynergyInfo();
        UpdateGameModeInfo();
    }

    public void UpdateEntities()
    {
        Me = Utilities.Me();
        if (Me == null || Me.Entities == null) return;

        txtCentralBank.text = CentralBank.ToString("N0", new CultureInfo("tr-TR")) + " TL";
        tlText.text = Me.Entities.Tl.ToString("N0", new CultureInfo("tr-TR"));
        currencyText.text = Me.Entities.Currency.ToString("N0", new CultureInfo("tr-TR"));
        goldText.text = Me.Entities.Gold.ToString("N0", new CultureInfo("tr-TR"));
    }

    public void UpdateSynergyInfo()
    {
        Me = Utilities.Me();
        if (Me == null) return;

        txtSynergy.text = SynergyManager.HasAnySynergy(Me) ? "SÝNERJÝ\n" : "";
        txtSynergy.text += SynergyManager.HasAgroSynergy(Me) ? "<color=#FF9F00>•Toprak Karteli•</color>\n" : "";
        txtSynergy.text += SynergyManager.HasHeavyIndustrySynergy(Me) ? "<color=#B0BEC5>•Aðýr Sanayi Aðý•</color>\n" : "";
        txtSynergy.text += SynergyManager.HasOilExportSynergy(Me) ? "<color=#42D5F5>•Petrol Ýhracatý•</color>\n" : "";
        txtSynergy.text += SynergyManager.HasEnergyMonopolySynergy(Me) ? "<color=#AA1744>•Enerji Tekeli•</color>\n" : "";
        txtSynergy.text += SynergyManager.HasZeroCommissionSynergy(Me) ? "<color=#00CF53>•Sýfýr Komisyon•</color>\n" : "";
        txtSynergy.text += SynergyManager.HasGoldStandardSynergy(Me) ? "<color=#FFD600>•Sarý Borsa•</color>\n" : "";
    }
    public void UpdateGameModeInfo()
    {
        Me = Utilities.Me();
        if (Me == null) return;
        var mode = AccessUtility.GameMode;
        if (mode == GameMode.Fun) return;
        if (mode == GameMode.Survivor)
        {
            var color = BankruptCounter == 0 ? "#30E630" : "#BD1C12";
            txtGameModeInfo.text = $"<color={color}>Ýflas Eþiði: {BankruptCounter}/{BankruptBrink}</color>";
        }
        else if (mode == GameMode.Richest) txtGameModeInfo.text = $"<color=white>Bitime Kalan Tur: {(int)(RichesCalculationTour - GlobalEraManager.CurrentGlobalTurn)}</color>";
        else if (mode == GameMode.FirstRich) txtGameModeInfo.text = $"<color=white>Zenginlik Eþiði:\n{CalculatePlayerNetWorth(Utilities.Me()).ToString("N0", new CultureInfo("tr-TR"))}/{RichesBrink.ToString("N0", new CultureInfo("tr-TR"))}</color>";
    }

    public void UpdateCurrencyValues()
    {
        pv.RPC(nameof(UpdateCurrencyValuesRPC), RpcTarget.All);
    }

    [PunRPC]
    public void UpdateCurrencyValuesRPC()
    {
        txtCurrency.text = CurrencyManager.TlToCurrency.ToString("N2", new CultureInfo("tr-TR")) + " TL";
        txtGold.text = CurrencyManager.TlToGold.ToString("N2", new CultureInfo("tr-TR")) + " TL";
    }

    public void UpdateAllPlanesOwnership()
    {
        Lands.ForEach(UpdateLandOwnership);
        Seaports.ForEach(UpdateSeaportOwnership);
    }
    public void UpdateLandOwnership(Land land)
    {
        var landIndex = land.Index;
        var ownTrn = land.GameObject.transform.GetChild(0).transform.GetChild(4).transform;

        switch (landIndex)
        {
            case < 12:
                SetImage(3);
                SetImage(4);
                SetEstateActivityImg(5);
                break;
            case > 12 and < 20:
                SetImage(9);
                SetImage(10);
                SetEstateActivityImg(11);
                break;
            case > 20 and < 32:
                SetImage(0);
                SetImage(1);
                SetEstateActivityImg(2);
                break;
            case > 32:
                SetImage(6);
                SetImage(7);
                SetEstateActivityImg(8);
                break;
        }
        void SetImage(int childIndex)
        {
            var img = ownTrn.GetChild(childIndex).GetComponent<Image>();
            if (land == null) return;
            if (childIndex % 3 == 0)
            {
                img.sprite = land.Owner == null ? emptyImg : landImg;
                if (land.Owner != null) img.color = land.Owner.Color;
            }
            else if (childIndex % 3 == 1)
            {
                img.sprite = land.Estate == null || land.Estate.Owner == null ? emptyImg : estateImg;
                if (land.Estate != null && land.Estate.Owner != null) img.color = land.Estate.Owner.Color;
            }
        }
        void SetEstateActivityImg(int childIndex)
        {
            var img = ownTrn.GetChild(childIndex).GetComponent<Image>();
            if (land.Estate == null || land.Estate.Owner == null) img.sprite = emptyImg;
            else img.sprite = land.Estate.IsActive ? estateActiveImg : estateDeactiveImg;
        }
    }

    public void UpdateSeaportOwnership(Seaport seaport)
    {
        var ownershipImg = seaport.GameObject.transform.GetChild(1).transform.GetChild(0).GetComponent<Image>();
        ownershipImg.sprite = seaport == null || seaport.Owner == null ? emptyImg : landImg;
        if (seaport != null && seaport.Owner != null) ownershipImg.color = seaport.Owner.Color;

    }

    public void ShowLandCard(int index)
    {
        LoadLandInfo(index, LANDOBJ.transform.GetChild(0).gameObject);
        LANDOBJ.SetActive(true);
        LANDOBJ.GetComponent<Button>().onClick.RemoveAllListeners();
        LANDOBJ.GetComponent<Button>().onClick.AddListener(HideLandCard);

        StopCoroutine(nameof(EnableBgNextFrame));
        StartCoroutine(EnableBgNextFrame(LANDOBJ));
    }
    private IEnumerator EnableBgNextFrame(GameObject cardObj)
    {
        var bgImage = cardObj.GetComponent<Image>();
        if (bgImage != null) bgImage.raycastTarget = false;
        yield return new WaitForSeconds(0.3f);
        if (bgImage != null) bgImage.raycastTarget = true;
    }

    public void ShowSeaportCard(int index)
    {
        LoadSeaportInfo(index, SEAPORTOBJ.transform.GetChild(0).gameObject);
        SEAPORTOBJ.SetActive(true);
        SEAPORTOBJ.GetComponent<Button>().onClick.RemoveAllListeners();
        SEAPORTOBJ.GetComponent<Button>().onClick.AddListener(HideSeaportCard);

        StopCoroutine(nameof(EnableBgNextFrame));
        StartCoroutine(EnableBgNextFrame(SEAPORTOBJ));
    }

    public void HideLandCard() => LANDOBJ.SetActive(false);
    public void HideLandDetailsCard() => LANDDETAILSDOBJ.SetActive(false);
    public void HideSeaportCard() => SEAPORTOBJ.SetActive(false);

    // ========================================================================
    // KART VE DETAY BÝLGÝLERÝNÝ YÜKLEME
    // ========================================================================
    public void LoadLandInfo(int index, GameObject landObj)
    {
        Debug.Log(Lands.Count);
        Debug.Log(index);
        Debug.Log(Lands[index].Name);
        Debug.Log(Lands[index].LandIndex);
        var land = Lands[index];
        var landTrn = landObj.transform;
        landObj.GetComponent<Image>().color = land.Color;

        landTrn.GetChild(0).GetComponent<TextMeshProUGUI>().text = land.Name;
        landTrn.GetChild(1).GetComponent<TextMeshProUGUI>().text = land.Owner == null ? "Yok" : land.Owner.Name;
        landTrn.GetChild(2).GetComponent<TextMeshProUGUI>().text = land.Value + " TL";
        landTrn.GetChild(3).GetComponent<TextMeshProUGUI>().text = land.Estate == null ? "Yok" : EstateNamesByEnum[land.Estate.Type];

        UpdateResourceUI(land, landTrn);

        if (landObj == LANDOBJ.transform.GetChild(0).gameObject)
        {
            var btnDetail = landTrn.GetChild(12).GetComponent<Button>();
            btnDetail.onClick.RemoveAllListeners();
            btnDetail.onClick.AddListener(() => ShowLandCardDetails(index));
        }
    }

    public void LoadSeaportInfo(int index, GameObject seaportObj)
    {
        var seaport = Seaports[index];
        var seaportTrn = seaportObj.transform;
        seaportObj.GetComponent<Image>().color = ColorList[5];

        seaportTrn.GetChild(0).GetComponent<TextMeshProUGUI>().text = seaport.Name;
        seaportTrn.GetChild(1).GetComponent<TextMeshProUGUI>().text = seaport.Owner == null ? "Yok" : seaport.Owner.Name;

        var btnBuy = seaportTrn.GetChild(2).GetComponent<Button>();
        var btnSell = seaportTrn.GetChild(3).GetComponent<Button>();
        var btnOffer = seaportTrn.GetChild(4).GetComponent<Button>();
        var btnAuction = seaportTrn.GetChild(5).GetComponent<Button>();

        btnBuy.interactable = seaport.Owner == null && seaport.HoveredPlayer != null && Utilities.PlayerIsMe(seaport.HoveredPlayer);
        btnSell.interactable = Utilities.IsMy(seaport);
        btnOffer.interactable = seaport.Owner != null && !Utilities.IsMy(seaport);
        btnAuction.interactable = seaport.Owner != null && Utilities.IsMy(seaport);

        btnBuy.onClick.RemoveAllListeners();
        btnSell.onClick.RemoveAllListeners();
        btnOffer.onClick.RemoveAllListeners();
        btnAuction.onClick.RemoveAllListeners();

        if (seaportObj == SEAPORT_SMALLOBJ) return;

        btnBuy.onClick.AddListener(() => BuySeaport(index));
        btnSell.onClick.AddListener(() => SellSeaport(index));
        btnOffer.onClick.AddListener(() => OpenOfferPanelForSeaport(seaport));
        btnAuction.onClick.AddListener(() => ShowSetAuctionPanel(seaport));
    }

    public void ShowLandCardDetails(int index)
    {
        LANDOBJ.SetActive(false);

        _selectedLandIndex = index;

        var land = Lands[index];
        var landTrn = LANDDETAILSDOBJ.transform.GetChild(0).transform;
        LANDDETAILSDOBJ.transform.GetChild(0).GetComponent<Image>().color = land.Color;

        // Ýsim Deðiþtirme
        var inputName = landTrn.GetChild(0).GetComponent<TextMeshProUGUI>().text = land.Name;

        landTrn.GetChild(1).GetComponent<TextMeshProUGUI>().text = land.Owner == null ? "Yok" : land.Owner.Name;
        landTrn.GetChild(2).GetComponent<TextMeshProUGUI>().text = land.Value + " TL";
        landTrn.GetChild(3).GetComponent<TextMeshProUGUI>().text = land.Estate == null ? "Yok" : EstateNamesByEnum[land.Estate.Type];
        var urAccessibility = land.UndergroundResources.WaterAccessibility == Accessibility.Public
                              && land.UndergroundResources.HydrocarbonResourcesAccessibility == Accessibility.Public
                              && land.UndergroundResources.MinesAccessibility == Accessibility.Public;
        UpdateResourceUI(land, landTrn);

        // Buton Dinleyicilerini Temizle ve Güvenle Baðla
        SetupButton(landTrn.GetChild(12), land.UndergroundResources.WaterAccessibility == Accessibility.Locked && Utilities.IsMy(land), () => Drilling(index));
        SetupButton(landTrn.GetChild(13), land.UndergroundResources.HydrocarbonResourcesAccessibility == Accessibility.Locked && Utilities.IsMy(land), () => HydrocarbonRezervExploration(index));
        SetupButton(landTrn.GetChild(14), land.UndergroundResources.MinesAccessibility == Accessibility.Locked && Utilities.IsMy(land), () => MineExplorationActivity(index));

        // Mülk Ýnþa (Arazi benimse ve bina yoksa aktif olmalý!)
        SetupButton(landTrn.GetChild(15), Utilities.IsMy(land) && land.Estate == null && Collected3Color(land), () => ShowBuyEstatePanel());
        SetupButton(landTrn.GetChild(16), Utilities.IsMy(land.Estate), () => SellEstate(index));
        SetupButton(landTrn.GetChild(17), land.Estate != null && !Utilities.IsMy(land.Estate), () => OpenOfferPanelForEstate(land));
        SetupButton(landTrn.GetChild(18), land.Estate != null && Utilities.IsMy(land.Estate) && urAccessibility, () => ShowSetAuctionPanel(land, false));

        Debug.Log(land.Owner == null && land.HoveredPlayer != null && Utilities.PlayerIsMe(land.HoveredPlayer));
        Debug.Log(Utilities.PlayerIsMe(land.HoveredPlayer));
        Debug.Log(land.HoveredPlayer != null);
        Debug.Log(land.Owner == null);
        Debug.Log(land.Name);
        Debug.Log(land.Value);
        // Arazi Satýn Al / Sat / Teklif Et
        SetupButton(landTrn.GetChild(19), land.Owner == null && land.HoveredPlayer != null && Utilities.PlayerIsMe(land.HoveredPlayer), () => BuyLand(index));
        SetupButton(landTrn.GetChild(20), Utilities.IsMy(land) && land.Estate == null, () => SellLand(index));
        SetupButton(landTrn.GetChild(21), land.Owner != null && !Utilities.IsMy(land), () => OpenOfferPanelForLand(land));
        SetupButton(landTrn.GetChild(22), land.Owner != null && Utilities.IsMy(land) && land.Estate == null && urAccessibility, () => ShowSetAuctionPanel(land, true));

        SetupButton(landTrn.GetChild(29), land.Estate != null, () => RotateEstate(land));

        var waterImg = landTrn.GetChild(30).transform.GetChild(0).GetComponent<Image>();
        var hydroImg = landTrn.GetChild(31).transform.GetChild(0).GetComponent<Image>();
        var minesImg = landTrn.GetChild(32).transform.GetChild(0).GetComponent<Image>();

        if (land.UndergroundResources.WaterAccessibility == Accessibility.Private) waterImg.sprite = eyeOff;
        else if (land.UndergroundResources.WaterAccessibility == Accessibility.Public) waterImg.sprite = eyeOn;

        if (land.UndergroundResources.HydrocarbonResourcesAccessibility == Accessibility.Private) hydroImg.sprite = eyeOff;
        else if (land.UndergroundResources.HydrocarbonResourcesAccessibility == Accessibility.Public) hydroImg.sprite = eyeOn;

        if (land.UndergroundResources.MinesAccessibility == Accessibility.Private) minesImg.sprite = eyeOff;
        else if (land.UndergroundResources.MinesAccessibility == Accessibility.Public) minesImg.sprite = eyeOn;

        SetupButton(landTrn.GetChild(30), Utilities.IsMy(land) && land.UndergroundResources.WaterAccessibility != Accessibility.Locked, () => WaterAccessibility(land, waterImg));
        SetupButton(landTrn.GetChild(31), Utilities.IsMy(land) && land.UndergroundResources.HydrocarbonResourcesAccessibility != Accessibility.Locked, () => HydrocarbonAccessibility(land, hydroImg));
        SetupButton(landTrn.GetChild(32), Utilities.IsMy(land) && land.UndergroundResources.MinesAccessibility != Accessibility.Locked, () => MinesAccessibility(land, minesImg));

        SetupButton(landTrn.GetChild(33), true, HideLandDetailsCard);

        LANDDETAILSDOBJ.SetActive(true);

        bool Collected3Color(Land land)
        {
            if (!Collect3Colors) return true;
            return Lands.Where(l => l.Color == land.Color).All(l => l.Owner != null && Utilities.PlayerIsMe(l.Owner));
        }
    }

    private void SetupButton(Transform btnTrn, bool interactable, Action onClick)
    {
        var btn = btnTrn.GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        if (onClick != null) btn.onClick.AddListener(() => onClick.Invoke());
        btn.interactable = interactable;
    }

    #region AccessibilityMethods

    public void WaterAccessibility(Land land, Image buttonImg)
    {
        Debug.Log($"[TIKLANDI] Mevcut Durum: {land.UndergroundResources.WaterAccessibility} | IsMy: {Utilities.IsMy(land)}");
        if (land.UndergroundResources.WaterAccessibility == Accessibility.Locked) return;
        var newAccess = Accessibility.Locked;
        switch (land.UndergroundResources.WaterAccessibility)
        {
            case Accessibility.Public: buttonImg.sprite = eyeOff; newAccess = Accessibility.Private; break;
            case Accessibility.Private: buttonImg.sprite = eyeOn; newAccess = Accessibility.Public; break;
        }
        land.UndergroundResources.WaterAccessibility = newAccess;
        ShowLandCardDetails(Lands.IndexOf(land));
        pv.RPC(nameof(SyncWaterAccessibilityRPC), RpcTarget.All, Lands.IndexOf(land), (int)newAccess);
    }
    [PunRPC]
    public void SyncWaterAccessibilityRPC(int landIndex, int accessIndex)
    {
        var land = Lands[landIndex];
        land.UndergroundResources.WaterAccessibility = (Accessibility)accessIndex;
    }
    public void HydrocarbonAccessibility(Land land, Image buttonImg)
    {
        Debug.Log($"[TIKLANDI] Mevcut Durum: {land.UndergroundResources.HydrocarbonResourcesAccessibility} | IsMy: {Utilities.IsMy(land)}");
        // Kilitliyse iþlem yapma (güvenlik kontrolü)
        if (land.UndergroundResources.HydrocarbonResourcesAccessibility == Accessibility.Locked) return;

        var newAccess = Accessibility.Private;

        switch (land.UndergroundResources.HydrocarbonResourcesAccessibility)
        {
            case Accessibility.Public:
                buttonImg.sprite = eyeOff;
                newAccess = Accessibility.Private;
                break;

            case Accessibility.Private:
                buttonImg.sprite = eyeOn;
                newAccess = Accessibility.Public;
                break;
        }
        land.UndergroundResources.HydrocarbonResourcesAccessibility = newAccess;
        ShowLandCardDetails(Lands.IndexOf(land));
        pv.RPC(nameof(SyncHydrocarbonAccessibilityRPC), RpcTarget.All, Lands.IndexOf(land), (int)newAccess);
    }

    [PunRPC]
    public void SyncHydrocarbonAccessibilityRPC(int landIndex, int accessIndex)
    {
        var land = Lands[landIndex];
        land.UndergroundResources.HydrocarbonResourcesAccessibility = (Accessibility)accessIndex;
    }
    public void MinesAccessibility(Land land, Image buttonImg)
    {
        Debug.Log($"[TIKLANDI] Mevcut Durum: {land.UndergroundResources.MinesAccessibility} | IsMy: {Utilities.IsMy(land)}");
        // Kilitliyse iþlem yapma (güvenlik kontrolü)
        if (land.UndergroundResources.MinesAccessibility == Accessibility.Locked) return;

        var newAccess = Accessibility.Private;

        switch (land.UndergroundResources.MinesAccessibility)
        {
            case Accessibility.Public:
                buttonImg.sprite = eyeOff;
                newAccess = Accessibility.Private;
                break;

            case Accessibility.Private:
                buttonImg.sprite = eyeOn;
                newAccess = Accessibility.Public;
                break;
        }
        land.UndergroundResources.MinesAccessibility = newAccess;
        ShowLandCardDetails(Lands.IndexOf(land));
        pv.RPC(nameof(SyncMinesAccessibilityRPC), RpcTarget.All, Lands.IndexOf(land), (int)newAccess);
    }

    [PunRPC]
    public void SyncMinesAccessibilityRPC(int landIndex, int accessIndex)
    {
        var land = Lands[landIndex];
        land.UndergroundResources.MinesAccessibility = (Accessibility)accessIndex;
    }


    #endregion

    private void UpdateResourceUI(Land land, Transform trn)
    {
        var ur = land.UndergroundResources;
        bool canSeeWater = (ur.WaterAccessibility == Accessibility.Public) || (ur.WaterAccessibility == Accessibility.Private && Utilities.IsMy(land));
        trn.GetChild(4).GetComponent<TextMeshProUGUI>().text = canSeeWater ? (ur.Water ? "Var" : "Yok") : "Bilinmiyor";

        bool canSeeHydro = (ur.HydrocarbonResourcesAccessibility == Accessibility.Public) || (ur.HydrocarbonResourcesAccessibility == Accessibility.Private && Utilities.IsMy(land));
        trn.GetChild(5).GetComponent<TextMeshProUGUI>().text = canSeeHydro ? ur.HydrocarbonResources.Oil + "%" : "Bilinmiyor";
        trn.GetChild(6).GetComponent<TextMeshProUGUI>().text = canSeeHydro ? ur.HydrocarbonResources.NaturalGas + "%" : "Bilinmiyor";

        bool canSeeMines = (ur.MinesAccessibility == Accessibility.Public) || (ur.MinesAccessibility == Accessibility.Private && Utilities.IsMy(land));
        trn.GetChild(7).GetComponent<TextMeshProUGUI>().text = canSeeMines ? ur.Mines.Coal + "%" : "Bilinmiyor";
        trn.GetChild(8).GetComponent<TextMeshProUGUI>().text = canSeeMines ? ur.Mines.Gold + "%" : "Bilinmiyor";
        trn.GetChild(9).GetComponent<TextMeshProUGUI>().text = canSeeMines ? ur.Mines.Iron + "%" : "Bilinmiyor";
        trn.GetChild(10).GetComponent<TextMeshProUGUI>().text = canSeeMines ? ur.Mines.Phosphate + "%" : "Bilinmiyor";
        trn.GetChild(11).GetComponent<TextMeshProUGUI>().text = canSeeMines ? ur.Mines.Uranium + "%" : "Bilinmiyor";
    }

    // ========================================================================
    // TEKLÝF (OFFER) SÝSTEMÝ - ÝKÝ TARAFLI ONAY MEKANÝZMASI
    // ========================================================================
    public void OpenOfferPanelForLand(Land land)
    {
        currentOfferLand = land;
        currentOfferSeaport = null;
        SetupOfferWindow(land.Name, land.Owner.Name);
    }

    public void OpenOfferPanelForSeaport(Seaport seaport)
    {
        currentOfferLand = null;
        currentOfferSeaport = seaport;
        SetupOfferWindow(seaport.Name, seaport.Owner.Name);
    }
    public void OpenOfferPanelForEstate(Land land)
    {
        if (land.Estate.Type is EstateType.Complex && Utilities.Me().Lands.Any(l => l.Estate?.Type is EstateType.Complex))
        {
            Utilities.SpecialNotification("Sadece 1 Site inþa edebilirsin.", 2.5f);
            return;
        }
        currentOfferLand = null;
        currentOfferSeaport = null;
        currentOfferEstateLand = land;

        string estateName = EstateNamesByEnum[land.Estate.Type];
        string ownerName = land.Estate.Owner != null ? land.Estate.Owner.Name : land.Owner.Name;

        SetupOfferWindow($"{estateName} ({land.Name})", ownerName);
    }

    private void SetupOfferWindow(string itemName, string ownerName)
    {
        offerPanel.SetActive(true);
        var panelTrn = offerPanel.transform.GetChild(0);

        panelTrn.GetChild(0).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"{ownerName} oyuncusuna ait '{itemName}' için teklif yap";
        var inputPrice = panelTrn.GetChild(1).GetComponent<TMP_InputField>();
        inputPrice.text = "10000";

        var btnSend = panelTrn.GetChild(2).GetComponent<Button>();
        btnSend.onClick.RemoveAllListeners();
        btnSend.onClick.AddListener(() =>
        {
            if (int.TryParse(inputPrice.text, out int price) && price > 0)
            {
                if (!TransactionManager.PlayerCanPay(Utilities.Me(), price))
                {
                    Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
                    return;
                }

                int landIndex = currentOfferLand != null ? Lands.IndexOf(currentOfferLand) : -1;
                int seaportIndex = currentOfferSeaport != null ? Seaports.IndexOf(currentOfferSeaport) : -1;
                int estateLandIndex = currentOfferEstateLand != null ? Lands.IndexOf(currentOfferEstateLand) : -1;

                int targetPlayerIndex = -1;
                if (currentOfferLand != null) targetPlayerIndex = currentOfferLand.Owner.Index;
                else if (currentOfferSeaport != null) targetPlayerIndex = currentOfferSeaport.Owner.Index;
                else if (currentOfferEstateLand != null) targetPlayerIndex = currentOfferEstateLand.Estate.Owner.Index;

                pv.RPC(nameof(ReceiveOfferRPC), RpcTarget.All, Utilities.Me().Index, targetPlayerIndex, landIndex, seaportIndex, estateLandIndex, price);
                offerPanel.SetActive(false);
            }
        });
        panelTrn.GetChild(3).GetComponent<Button>().onClick.RemoveAllListeners();
        panelTrn.GetChild(3).GetComponent<Button>().onClick.AddListener(() =>
        {
            offerPanel.SetActive(false);
        });


    }

    [PunRPC]
    public void ReceiveOfferRPC(int senderIndex, int targetIndex, int landIndex, int seaportIndex, int estateLandIndex, int price)
    {
        // Teklif bana gelmediyse arayüz açma
        if (NetworkManagement.MyPlayerIndex != targetIndex) return;

        var sender = PlayerList.FirstOrDefault(p => p.Index == senderIndex);

        // Hangi mülk/arazi için teklif geldiðini bul
        string itemName = "";
        if (landIndex != -1) itemName = Lands[landIndex].Name;
        else if (seaportIndex != -1) itemName = Seaports[seaportIndex].Name;
        else if (estateLandIndex != -1) itemName = $"{EstateNamesByEnum[Lands[estateLandIndex].Estate.Type]} ({Lands[estateLandIndex].Name})";

        Utilities.ShowDoubleCheck(doubleCheck,
            () =>
            {
                // REDDEDÝLDÝ
                pv.RPC(nameof(OfferRejectedRPC), RpcTarget.All, senderIndex);
            },
            () =>
            {
                // KABUL EDÝLDÝ
                if (landIndex != -1)
                    TransactionManager.HandoverLand(Lands[landIndex], sender, price);
                else if (seaportIndex != -1)
                    TransactionManager.HandoverSeaport(Seaports[seaportIndex], sender, price);
                else if (estateLandIndex != -1)
                    TransactionManager.HandoverEstate(Lands[estateLandIndex], sender, price); // MÜLK DEVÝR TESLÝM!
            },
            $"{sender.Name} oyuncusu '{itemName}' mülkün için sana {price} TL teklif etti. Kabul ediyor musun?"
        );
    }
    [PunRPC]
    public void OfferRejectedRPC(int senderIndex)
    {
        if (NetworkManagement.MyPlayerIndex == senderIndex)
        {
            Utilities.Notification(NotificationType.OfferRejected);
        }
    }

    public void HideOfferPanel() => offerPanel.SetActive(false);

    // ========================================================================
    // SATIN ALMA & SONDAJ MODALLARI (DOUBLE CHECK)
    // ========================================================================
    public void Drilling(int index) => Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
    {
        TransactionManager.Drilling(Lands[index]);
        ShowLandCardDetails(index);
    }, "Sondaj çalýþmasý baþlatýlsýn mý?");

    public void HydrocarbonRezervExploration(int index) => Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
    {
        TransactionManager.HydrocarbonReserveExploration(Lands[index]);
        ShowLandCardDetails(index);
    }, "Hidrokarbon rezerv keþfi baþlatýlsýn mý?");

    public void MineExplorationActivity(int index) => Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
    {
        TransactionManager.MineExplorationActivity(Lands[index]);
        ShowLandCardDetails(index);
    }, "Maden arama çalýþmasý baþlatýlsýn mý?");

    public void BuyLand(int index) => Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
    {
        TransactionManager.BuyLand(Utilities.Me(), Lands[index]);
        HideLandDetailsCard();
        ShowLandCardDetails(index);
    }, "Araziyi almak istediðine emin misin?");

    public void SellLand(int index) => Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
    {
        TransactionManager.SellLand(Lands[index]);
        HideLandDetailsCard();
    }, "Araziyi satmak istediðine emin misin?");

    public void BuySeaport(int index) => Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
    {
        TransactionManager.BuySeaport(Utilities.Me(), Seaports[index]);
        HideSeaportCard();
    }, "Limaný almak istediðine emin misin?");

    public void SellSeaport(int index) => Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
    {
        TransactionManager.SellSeaport(Seaports[index]);
        HideSeaportCard();
    }, "Limaný satmak istediðine emin misin?");

    public void SellEstate(int index) => Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
    {
        TransactionManager.SellEstate(Lands[index]);
        ShowLandCardDetails(index);
    }, "Mülkü satmak istediðine emin misin?");

    private void ShowBuyEstatePanel()
    {
        buyEstatePanel.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = GlobalEraManager.CurrentEra == GlobalEra.ConstructionBoom ? "% 20 Çað Ýndirimi" : string.Empty;
        buyEstatePanel.transform.GetChild(0).transform.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
        buyEstatePanel.transform.GetChild(0).transform.GetChild(2).GetComponent<Button>().onClick.AddListener(() =>
        {
            buyEstatePanel.SetActive(false);
        });
        buyEstatePanel.SetActive(true);
    }

    public void HideBuyEstatePanel() => buyEstatePanel.SetActive(false);

    public void BuildEstate(int estateIndex)
    {
        Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
        {
            TransactionManager.BuildEstate(Lands[_selectedLandIndex], (EstateType)estateIndex);
            HideBuyEstatePanel();
            HideLandDetailsCard();
        }, $"{EstateNamesByEnum[(EstateType)estateIndex]} inþa etmek istediðine emin misin?");
    }

    public void BuildEstatePhysical(int landIndex, int estateIndex)
    {
        var location = Lands[landIndex].GameObject.transform.GetChild(1).gameObject;
        var estate = Instantiate(EstatePrefabList[estateIndex], location.transform);
        estate.transform.localPosition = new Vector3(0, 0.6f, 0);
    }

    public void SellEstatePhysical(int landIndex)
    {
        if (Lands[landIndex].GameObject.transform.GetChild(1).transform.GetChild(0).gameObject)
            Destroy(Lands[landIndex].GameObject.transform.GetChild(1).transform.GetChild(0).gameObject);
    }


    public void ShowNotificationEntity(string message, float lifeTime, EntityType entityType)
    {
        GameObject notObj = notificationTLObj;
        switch (entityType)
        {
            case EntityType.Currency:
                notObj = notificationCurrencyObj;
                message += " $";
                break;
            case EntityType.Gold:
                notObj = notificationGoldObj;
                message += " gr";
                break;
            default:
                notObj = notificationTLObj;
                message += " TL";
                break;
        }

        if (!message.StartsWith("-") && !message.StartsWith("0")) message = message.Insert(0, "+");
        notObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = message;
        notObj.SetActive(true);
        StartCoroutine(WaitAndProceed(() => { notObj.SetActive(false); }, lifeTime));
    }

    private void RotateEstate(Land land)
    {
        var estateTrn = land.GameObject.transform.GetChild(1).transform.GetChild(0).gameObject
            ? land.GameObject.transform.GetChild(1).transform.GetChild(0).gameObject.transform
            : new RectTransform();
        if (estateTrn.rotation.eulerAngles.y >= 270)
        {
            estateTrn.rotation = Quaternion.Euler(Vector3.zero);
        }
        else
        {
            estateTrn.Rotate(0, 90, 0);
        }
    }
    public void QuitGame()
    {
        Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.LoadLevel("StartGame");
        }, "Oyundan çýkmak istediðine emin misin?");
    }

    public void ShowYourTurn()
    {
        if (VibrationEnabled) Handheld.Vibrate();
        pnlYourTurn.SetActive(true);
        StartCoroutine(WaitAndProceed(() =>
        {
            pnlYourTurn.SetActive(false);
        }, 0.8f));
    }
    public void RefreshTurnUI()
    {
        if (TurnedOnPlayer == null) return;

        bool isMyTurn = Utilities.PlayerIsMe(TurnedOnPlayer);

        if (txtTurnInfo != null)
        {
            txtTurnInfo.text = isMyTurn
                ? "<color=#2ECC71><b>SIRA SENDE!</b></color>"
                : $"Sýradaki: <b>{TurnedOnPlayer.Name}</b>";
        }
    }

    public void UpdateEraAndTour()
    {
        // Sadece MasterClient hesaplasýn ve paketleyip herkese göndersin:
        if (!PhotonNetwork.IsMasterClient) return;

        // Turu ve Çaðý parametre olarak herkese yolluyoruz:
        pv.RPC(nameof(UpdateEraAndTourRPC), RpcTarget.All,
            (int)GlobalEraManager.CurrentEra,
            GlobalEraManager.CurrentGlobalTurn);
    }

    [PunRPC]
    public void UpdateEraAndTourRPC(int currentEraIndex, int currentTurn)
    {
        // 1. DÝÐER OYUNCULARIN DEÐÝÞKENLERÝNÝ BURADA EÞÝTLÝYORUZ (ÇOK KRÝTÝK!):
        GlobalEraManager.CurrentEra = (GlobalEra)currentEraIndex;
        GlobalEraManager.CurrentGlobalTurn = currentTurn;

        // 2. ARTIK HERKES AYNI SAYIYI VE ÇAÐI EKRANA BASAR:

        // 1. Tur Sayýsýný Yazdýr
        if (txtTour != null)
        {
            txtTour.text = $"Tur: <b>{GlobalEraManager.CurrentGlobalTurn}</b>";
        }

        // 2. O Anki Çaðý Renkli ve Türkçe Olarak Yazdýr
        if (txtEra != null)
        {
            txtEra.text = GetEraFormattedText(GlobalEraManager.CurrentEra);
        }

        Debug.Log($"[SENKRON BAÞARILI] Tur: {currentTurn} | Çað: {GlobalEraManager.CurrentEra}");
    }
    // Çaðlarý ekranda renkli ve havalý göstermek için yardýmcý fonksiyon:
    private string GetEraFormattedText(GlobalEra era)
    {
        switch (era)
        {
            case GlobalEra.DiscoveryWorld:
                return "Çað: <b><color=#AAC920>Dünyayý Keþfet</color></b>";

            case GlobalEra.ConstructionBoom:
                return "Çað: <b><color=#47B0D5>Ýnþaat ve Büyüme</color></b>";

            case GlobalEra.Famine:
                return "Çað: <b><color=#C4A910>Kýtlýk</color></b>";

            case GlobalEra.EnergyCrisis:
                return "Çað: <b><color=#D61C38>Küresel Enerji Krizi</color></b>";

            case GlobalEra.Industry:
                return "Çað: <b><color=#69748A>Sanayi Devrimi</color></b>";

            case GlobalEra.FinancialFrenzy:
                return "Çað: <b><color=#5ADD00>Finans ve Borsa Rallisi</color></b>";

            case GlobalEra.WorldWar:
                return "Çað: <b><color=#B31E2D>Dünya Savaþý</color></b>";

            case GlobalEra.GreatDepression:
                return "Çað: <b><color=#000000>Büyük Buhran</color></b>";

            default:
                return era.ToString();
        }
    }

    // ===================================================
    // BORSA ÝÞLEMLERÝ
    // ===================================================
    public void ShowJeweleryPanel()
    {
        var jewTrn = pnlJewelery.transform.GetChild(0).transform;

        var infTL = jewTrn.GetChild(0).GetComponent<TMP_InputField>();
        var infCur = jewTrn.GetChild(5).GetComponent<TMP_InputField>();
        var infGold = jewTrn.GetChild(10).GetComponent<TMP_InputField>();
        var btnTLAll = jewTrn.GetChild(1).GetComponent<Button>();
        btnTLAll.onClick.RemoveAllListeners();
        btnTLAll.onClick.AddListener(() =>
        {
            infTL.text = Utilities.Me().Entities.Tl.ToString();
        });
        var txtTL = jewTrn.GetChild(2).transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        var txtCur = jewTrn.GetChild(7).transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        var txtGold = jewTrn.GetChild(12).transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        var tl = 0;

        infTL.onValueChanged.RemoveAllListeners();
        infTL.onValueChanged.AddListener((val) =>
        {
            if (string.IsNullOrEmpty(val)) { txtTL.text = ""; return; }

            if (int.TryParse(val, out tl))
            {
                if (tl <= 0) txtTL.text = "Lütfen 0'dan büyük bir deðer girin.";
                else if (tl > Utilities.Me().Entities.Tl) txtTL.text = "Mevcut TL bakiyenden fazla bir deðer girdin.";
                else
                {
                    txtTL.text = $"Döviz: {CurrencyManager.ConvertTlToCurrency(tl)} $\n" +
                                 $"Altýn: {CurrencyManager.ConvertTlToGold(tl)} gr\n" +
                                 $"<size=75%><color=#FF4000>(%{CurrencyManager.CommissionRate * 100} Komisyon Dahil)</color></size>";
                }
            }
            else txtTL.text = "Geçersiz bir sayý girdiniz.";
        });

        var btnTLtoCur = jewTrn.GetChild(3).GetComponent<Button>();
        btnTLtoCur.onClick.RemoveAllListeners();
        btnTLtoCur.onClick.AddListener(() =>
        {
            if (tl < 0 || !TransactionManager.PlayerCanPay(Utilities.Me(), tl))
            {
                Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
                Clear();
            }
            else
            {
                TransactionManager.ConvertEntity(Utilities.Me(), EntityType.TL, EntityType.Currency, tl);
                Clear();
            }
        });

        var btnTLtoGold = jewTrn.GetChild(4).GetComponent<Button>();
        btnTLtoGold.onClick.RemoveAllListeners();
        btnTLtoGold.onClick.AddListener(() =>
        {
            if (tl < 0 || !TransactionManager.PlayerCanPay(Utilities.Me(), tl))
            {
                Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
                Clear();
            }
            else
            {
                TransactionManager.ConvertEntity(Utilities.Me(), EntityType.TL, EntityType.Gold, tl);
                Clear();
            }
        });

        var btnCurAll = jewTrn.GetChild(6).GetComponent<Button>();
        btnCurAll.onClick.RemoveAllListeners();
        btnCurAll.onClick.AddListener(() =>
        {
            infCur.text = Utilities.Me().Entities.Currency.ToString();
        });
        var cur = 0;

        infCur.onValueChanged.RemoveAllListeners();
        infCur.onValueChanged.AddListener((val) =>
        {
            if (string.IsNullOrEmpty(val)) { txtCur.text = ""; return; }

            if (int.TryParse(val, out cur))
            {
                if (cur <= 0) txtCur.text = "Lütfen 0'dan büyük bir deðer girin.";
                else if (cur > Utilities.Me().Entities.Currency) txtCur.text = "Mevcut döviz bakiyenden fazla bir deðer girdin.";
                else
                {
                    txtCur.text = $"TL: {CurrencyManager.ConvertCurrencyToTl(cur)} TL\n" +
                                  $"Altýn: {CurrencyManager.ConvertCurrencyToGold(cur)} gr\n" +
                                  $"<size=75%><color=#FF4000>(%{CurrencyManager.CommissionRate * 100} Komisyon Dahil)</color></size>";
                }
            }
            else txtCur.text = "Geçersiz bir sayý girdiniz.";
        });

        var btnCurtoTL = jewTrn.GetChild(8).GetComponent<Button>();
        btnCurtoTL.onClick.RemoveAllListeners();
        btnCurtoTL.onClick.AddListener(() =>
        {
            if (cur < 0 || !TransactionManager.PlayerCanPay(Utilities.Me(), cur))
            {
                Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
                Clear();
            }
            else
            {
                TransactionManager.ConvertEntity(Utilities.Me(), EntityType.Currency, EntityType.TL, cur);
                Clear();
            }
        });

        var btnCurtoGold = jewTrn.GetChild(9).GetComponent<Button>();
        btnCurtoGold.onClick.RemoveAllListeners();
        btnCurtoGold.onClick.AddListener(() =>
        {
            if (cur < 0 || !TransactionManager.PlayerCanPay(Utilities.Me(), cur))
            {
                Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
                Clear();
            }
            else
            {
                TransactionManager.ConvertEntity(Utilities.Me(), EntityType.Currency, EntityType.Gold, cur);
                Clear();
            }
        });

        var btnGoldAll = jewTrn.GetChild(11).GetComponent<Button>();
        btnGoldAll.onClick.RemoveAllListeners();
        btnGoldAll.onClick.AddListener(() =>
        {
            infGold.text = Utilities.Me().Entities.Gold.ToString();
        });
        var gold = 0;

        infGold.onValueChanged.RemoveAllListeners();
        infGold.onValueChanged.AddListener((val) =>
        {
            if (string.IsNullOrEmpty(val)) { txtGold.text = ""; return; }

            if (int.TryParse(val, out gold))
            {
                if (gold <= 0) txtGold.text = "Lütfen 0'dan büyük bir deðer girin.";
                else if (gold > Utilities.Me().Entities.Gold) txtGold.text = "Mevcut altýn bakiyenden fazla bir deðer girdin.";
                else
                {
                    txtGold.text = $"TL: {CurrencyManager.ConvertGoldToTl(gold)} TL\n" +
                                   $"Döviz: {CurrencyManager.ConvertGoldToCurrency(gold)} $\n" +
                                   $"<size=75%><color=#FF4000>(%{CurrencyManager.CommissionRate * 100} Komisyon Dahil)</color></size>";
                }
            }
            else txtGold.text = "Geçersiz bir sayý girdiniz.";
        });

        var btnGoldtoTL = jewTrn.GetChild(13).GetComponent<Button>();
        btnGoldtoTL.onClick.RemoveAllListeners();
        btnGoldtoTL.onClick.AddListener(() =>
        {
            if (gold < 0 || !TransactionManager.PlayerCanPay(Utilities.Me(), gold))
            {
                Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
                Clear();
            }
            else
            {
                TransactionManager.ConvertEntity(Utilities.Me(), EntityType.Gold, EntityType.TL, gold);
                Clear();
            }
        });

        var btnGoldtoCur = jewTrn.GetChild(14).GetComponent<Button>();
        btnGoldtoCur.onClick.RemoveAllListeners();
        btnGoldtoCur.onClick.AddListener(() =>
        {
            if (gold < 0 || !TransactionManager.PlayerCanPay(Utilities.Me(), gold))
            {
                Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
                Clear();
            }
            else
            {
                TransactionManager.ConvertEntity(Utilities.Me(), EntityType.Gold, EntityType.Currency, gold);
                Clear();
            }
        });

        jewTrn.GetChild(15).GetComponent<Button>().onClick.RemoveAllListeners();
        jewTrn.GetChild(15).GetComponent<Button>().onClick.AddListener(() =>
        {
            Clear();
            pnlJewelery.SetActive(false);
        });

        pnlJewelery.SetActive(true);

        void Clear()
        {
            txtTL.text = "";
            txtCur.text = "";
            txtGold.text = "";
            infTL.text = "";
            infCur.text = "";
            infGold.text = "";
        }
    }
    void OnEnable()
    {
        MarketManager.OnMarketUpdated += RefreshUI;
    }

    void OnDisable()
    {
        MarketManager.OnMarketUpdated -= RefreshUI;
    }

    public void ShowAnnouncementPanel(string title, string desc, Color color)
    {
        pnlAnnouncement.GetComponent<Image>().color = color;
        pnlAnnouncement.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = title;
        pnlAnnouncement.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = desc;
        pnlAnnouncement.SetActive(true);

        pnlAnnouncement.GetComponent<Button>().onClick.RemoveAllListeners();
        pnlAnnouncement.GetComponent<Button>().onClick.AddListener(() =>
        {
            pnlAnnouncement.SetActive(false);
        });
    }
    public static long CalculatePlayerNetWorth(Player player)
    {
        if (player == null) return 0;

        long totalNetWorth = 0;

        totalNetWorth += player.Entities.Tl;

        totalNetWorth += (long)(player.Entities.Currency * CurrencyManager.TlToCurrency);

        totalNetWorth += (long)(player.Entities.Gold * CurrencyManager.TlToGold);

        if (player.Lands != null)
        {
            foreach (var land in player.Lands)
            {
                totalNetWorth += land.Value;

                if (land.Estate != null)
                {
                    totalNetWorth += EstateCostsByEnum[land.Estate.Type].BuildingCost;
                }
            }
        }
        if (Seaports != null)
        {
            foreach (var port in Seaports.Where(p => p.Owner == player))
            {
                totalNetWorth += port.Value;
            }
        }

        return totalNetWorth;
    }
    // UIManager.cs içine eklenecek fonksiyon:

    public void UpdateNetWorthLeaderboard()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        // 1. Oyuncularý servetlerine göre büyükten küçüðe sýrala
        var sortedPlayers = PlayerList
            .Select(p => new { Player = p, NetWorth = CalculatePlayerNetWorth(p) })
            .OrderByDescending(x => x.NetWorth)
            .ToList();

        if (AccessUtility.GameMode == GameMode.FirstRich) CheckFirstRich();

        // 2. Ekrana yazdýr (Örnek: Tek bir TextMeshProUGUI içine liste basmak)
        string leaderboardText = "<b>NET SERVET LÝSTESÝ</b>\n";

        for (int i = 0; i < sortedPlayers.Count; i++)
        {
            var entry = sortedPlayers[i];
            string crown = $"{i + 1}. ";
            string formattedMoney = entry.NetWorth.ToString("N0", new CultureInfo("tr-TR")) + " TL";

            leaderboardText += $"{crown}{entry.Player.Name}: {formattedMoney}\n";
        }

        pv.RPC(nameof(UpdateNetWorthLeaderboardRPC), RpcTarget.All, leaderboardText);
    }
    [PunRPC]
    public void UpdateNetWorthLeaderboardRPC(string leaderboardText)
    {
        if (txtLeaderboard != null)
        {
            txtLeaderboard.text = leaderboardText;
        }
    }

    public void TgPnlLoan() => pnlLoan.SetActive(!pnlLoan.activeSelf);

    public void ShowBorrowRequestPanel()
    {
        var pnlBorrowTrn = pnlBorrowRequest.transform.GetChild(0).transform;
        var dropPlayers = pnlBorrowTrn.GetChild(1).GetComponent<TMP_Dropdown>();
        dropPlayers.ClearOptions();
        var options = (from player in PlayerList where !Utilities.PlayerIsMe(player) select player.Name).ToList();

        dropPlayers.AddOptions(options);
        pnlBorrowTrn.GetChild(0).GetComponent<TMP_InputField>().text = "";

        pnlBorrowTrn.GetChild(2).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Borç Ýste";
        pnlBorrowTrn.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
        pnlBorrowTrn.GetChild(2).GetComponent<Button>().onClick.AddListener(OnClick_SendBorrowRequest);

        pnlBorrowTrn.GetChild(3).GetComponent<Button>().onClick.RemoveAllListeners();
        pnlBorrowTrn.GetChild(3).GetComponent<Button>().onClick.AddListener(() =>
        {
            pnlBorrowRequest.SetActive(false);
        });

        pnlBorrowTrn.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Borç Ýsteme Paneli";

        pnlBorrowRequest.SetActive(true);
        pnlLoan.SetActive(false);
    }
    public void ShowGiveBorrowPanel()
    {
        var pnlBorrowTrn = pnlBorrowRequest.transform.GetChild(0).transform;
        var dropPlayers = pnlBorrowTrn.GetChild(1).GetComponent<TMP_Dropdown>();
        dropPlayers.ClearOptions();
        var options = (from player in PlayerList where !Utilities.PlayerIsMe(player) select player.Name).ToList();

        dropPlayers.AddOptions(options);
        pnlBorrowTrn.GetChild(0).GetComponent<TMP_InputField>().text = "";

        pnlBorrowTrn.GetChild(2).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Borç Ver";
        pnlBorrowTrn.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
        pnlBorrowTrn.GetChild(2).GetComponent<Button>().onClick.AddListener(OnClick_SendGiveBorrow);

        pnlBorrowTrn.GetChild(3).GetComponent<Button>().onClick.RemoveAllListeners();
        pnlBorrowTrn.GetChild(3).GetComponent<Button>().onClick.AddListener(() =>
        {
            pnlBorrowRequest.SetActive(false);
        });

        pnlBorrowTrn.GetChild(4).GetComponent<TextMeshProUGUI>().text = "Borç Verme Paneli";

        pnlBorrowRequest.SetActive(true);
        pnlLoan.SetActive(false);
    }

    public void OnClick_SendGiveBorrow()
    {
        var pnlBorrowTrn = pnlBorrowRequest.transform.GetChild(0).transform;
        var dropPlayers = pnlBorrowTrn.GetChild(1).GetComponent<TMP_Dropdown>();
        if (!int.TryParse(pnlBorrowTrn.GetChild(0).GetComponent<TMP_InputField>().text, out int amount) || amount <= 0) return;
        if (!TransactionManager.PlayerCanPay(Utilities.Me(), amount))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return;
        }
        var selectedTargetName = dropPlayers.options[dropPlayers.value].text;
        var targetPlayer = PlayerList.FirstOrDefault(p => p.Name == selectedTargetName);

        if (targetPlayer == null) return;
        Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
            {

                // Sadece hedef oyuncunun ekranýna istek gönder:
                pv.RPC(nameof(GiveBorrowOfferRPC), RpcTarget.All, targetPlayer.Name.Trim(),
                    Utilities.Me().Name.Trim(), amount);

                pnlBorrowRequest.SetActive(false);
            }, $"{targetPlayer.Name} oyuncusuna {amount} TL borç vermek istediðine emin misin");
    }

    [PunRPC]
    public void GiveBorrowOfferRPC(string targetPlayerName, string requesterName, int amount)
    {
        if (Utilities.Me().Name.Trim() != targetPlayerName.Trim()) return;

        var question = $"<b>{requesterName.Trim()}</b> sana borç vermek istiyor!\nMiktar: <color=yellow>{amount:N0} TL</color>";

        Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
        {
            TransactionManager.ExecuteBorrowTransfer(requesterName.Trim(), Utilities.Me().Name.Trim(), amount);
        }, question);
    }

    public void OnClick_SendBorrowRequest()
    {
        var pnlBorrowTrn = pnlBorrowRequest.transform.GetChild(0).transform;
        var dropPlayers = pnlBorrowTrn.GetChild(1).GetComponent<TMP_Dropdown>();
        if (!int.TryParse(pnlBorrowTrn.GetChild(0).GetComponent<TMP_InputField>().text, out int amount) || amount <= 0) return;

        var selectedTargetName = dropPlayers.options[dropPlayers.value].text;
        var targetPlayer = PlayerList.FirstOrDefault(p => p.Name == selectedTargetName);

        if (targetPlayer == null) return;


        // Sadece hedef oyuncunun ekranýna istek gönder:
        pv.RPC(nameof(ReceiveBorrowOfferRPC), RpcTarget.All, targetPlayer.Name.Trim(), Utilities.Me().Name.Trim(), amount);

        pnlBorrowRequest.SetActive(false);
    }

    [PunRPC]
    public void ReceiveBorrowOfferRPC(string targetPlayerName, string requesterName, int amount)
    {
        // EÐER BU TEKLÝF BANA GELMEDÝYSE HÝÇBÝR ÞEY YAPMA, ÇIK!
        if (Utilities.Me().Name.Trim() != targetPlayerName.Trim()) return;

        // OfferPanel içindeki metin:
        var question = $"<b>{requesterName.Trim()}</b> senden borç istiyor!\nMiktar: <color=yellow>{amount:N0} TL</color>";

        Utilities.ShowDoubleCheck(doubleCheck, () => { }, () =>
        {
            if (!TransactionManager.PlayerCanPay(Utilities.Me(), amount))
            {
                Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            }
            else
            {
                TransactionManager.ExecuteBorrowTransfer(Utilities.Me().Name.Trim(), requesterName.Trim(), amount);
            }
        }, question);
    }

    public void ShowLoanBookPanel()
    {
        pnlLoan.SetActive(false);
        var lbTrn = pnlLoanBook.transform.GetChild(0).transform;

        lbTrn.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
        lbTrn.GetChild(2).GetComponent<Button>().onClick.AddListener(() =>
        {
            pnlLoanBook.SetActive(false);
        });

        pnlLoanBook.SetActive(true);
    }

    public void AddToLoanBook(Player lender, Player borrower, int amount)
    {
        var infClaim = pnlLoanBook.transform.GetChild(0).transform.GetChild(0).GetComponent<TMP_InputField>();
        var infLoan = pnlLoanBook.transform.GetChild(0).transform.GetChild(1).GetComponent<TMP_InputField>();

        if (Utilities.PlayerIsMe(lender))
        {
            infClaim.text = infClaim.text.Insert(0, $"{borrower.Name}'e {amount:N0} TL borç verildi.(Tur:{GlobalEraManager.CurrentGlobalTurn})\n");
        }
        else if (Utilities.PlayerIsMe(borrower))
        {
            infLoan.text = infLoan.text.Insert(0, $"{lender.Name}'den {amount:N0} TL borç alýndý.(Tur:{GlobalEraManager.CurrentGlobalTurn})\n");
        }
    }


    // ========================================================
    // 1. ÝHALE KURULUM PANELÝ
    // ========================================================
    // 1. ARAZÝ VE MÜLK ÝÇÝN MEVCUT FONKSÝYONUN (ItemType'a uyarlandý):
    public void ShowSetAuctionPanel(Land land, bool isLand)
    {
        var pt = pnlSetAuction.transform.GetChild(0);
        var closeButton = pt.GetChild(0).GetComponent<Button>();
        var confirmButton = pt.GetChild(1).GetComponent<Button>();
        var input = pt.GetChild(2).GetComponent<TMP_InputField>();

        input.text = "";
        pnlSetAuction.SetActive(true);

        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => pnlSetAuction.SetActive(false));

        confirmButton.onClick.RemoveAllListeners();
        confirmButton.onClick.AddListener(() =>
        {
            int.TryParse(input.text, out int value);
            var minValue = isLand ? land.Value / 10 : EstateCostsByEnum[land.Estate.Type].BuildingCost / 10;
            var max = value >= minValue ? value : 0;

            pnlSetAuction.SetActive(false);
            var itemType = isLand ? AuctionItemType.Land : AuctionItemType.Estate;
            pv.RPC(nameof(ShowAuctionPanelRPC), RpcTarget.All, Lands.IndexOf(land), (int)itemType, max);
        });
    }

    // 2. YENÝ EKLENEN: LÝMAN ÝHALESÝ KURULUM METODU:
    public void ShowSetAuctionPanel(Seaport seaport)
    {
        var pt = pnlSetAuction.transform.GetChild(0);
        var closeButton = pt.GetChild(0).GetComponent<Button>();
        var confirmButton = pt.GetChild(1).GetComponent<Button>();
        var input = pt.GetChild(2).GetComponent<TMP_InputField>();

        input.text = "";
        pnlSetAuction.SetActive(true);

        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(() => pnlSetAuction.SetActive(false));

        confirmButton.onClick.RemoveAllListeners();
        confirmButton.onClick.AddListener(() =>
        {
            int.TryParse(input.text, out int value);
            var minValue = seaport.Value / 10; // (Deðer deðiþkenin 'Value' veya 'Price' ise onu yaz)
            var max = value >= minValue ? value : 0;

            pnlSetAuction.SetActive(false);
            pv.RPC(nameof(ShowAuctionPanelRPC), RpcTarget.All, Seaports.IndexOf(seaport), (int)AuctionItemType.Seaport, max);
        });
    }
    // ========================================================
    // 2. AÇIK ARTIRMA PANELÝNÝ HERKESTE BAÞLATAN RPC
    // ========================================================
    [PunRPC]
    public void ShowAuctionPanelRPC(int itemIndex, int itemTypeIndex, int maxOfferAmount)
    {
        var itemType = (AuctionItemType)itemTypeIndex;
        Land targetLand = null;
        Seaport targetSeaport = null;
        int startPrice = 0;
        string sellerName = "Kasa";

        if (itemType == AuctionItemType.Seaport)
        {
            targetSeaport = Seaports[itemIndex];
            startPrice = targetSeaport.Value / 10;
            sellerName = targetSeaport.Owner != null ? targetSeaport.Owner.Name : "Kasa";
        }
        else
        {
            targetLand = Lands[itemIndex];
            startPrice = itemType == AuctionItemType.Land ? targetLand.Value / 10 : EstateCostsByEnum[targetLand.Estate.Type].BuildingCost / 10;
            sellerName = itemType == AuctionItemType.Land
                ? (targetLand.Owner != null ? targetLand.Owner.Name : "Kasa")
                : targetLand.Estate.Owner.Name;
        }

        CurrentAuction = new Auction
        {
            ItemType = itemType,
            Land = targetLand,
            Seaport = targetSeaport,
            LeftTime = 20,
            MaxOfferAmount = maxOfferAmount,
            StartAmount = startPrice,
            Offers = new List<AuctionOffer>
        {
            new () { Player = "Baþlangýç", Amount = startPrice }
        }
        };

        var pt = pnlAuction.transform.GetChild(0).transform;

        // UI Doldurma
        if (itemType == AuctionItemType.Seaport)
        {
            pt.GetChild(0).GetComponent<TextMeshProUGUI>().text = targetSeaport.Owner == null ? "Yok" : targetSeaport.Owner.Name;
            pt.GetChild(1).GetComponent<TextMeshProUGUI>().text = targetSeaport.Value.ToString("N0");
            pt.GetChild(2).GetComponent<TextMeshProUGUI>().text = string.Empty;
            for (int i = 3; i <= 10; i++) pt.GetChild(i).GetComponent<TextMeshProUGUI>().text = string.Empty; // Limanda maden/su yok

            pt.GetChild(11).GetComponent<TextMeshProUGUI>().text = $"'{targetSeaport.Name}' Ýçin Açýk Artýrma";
            pt.GetChild(23).GetComponent<TextMeshProUGUI>().text = "Sahibi :\nLiman Deðeri :";
        }
        else
        {
            pt.GetChild(0).GetComponent<TextMeshProUGUI>().text = targetLand.Owner == null ? "Yok" : targetLand.Owner.Name;
            pt.GetChild(1).GetComponent<TextMeshProUGUI>().text = targetLand.Value.ToString("N0");
            pt.GetChild(2).GetComponent<TextMeshProUGUI>().text = targetLand.Estate == null ? "Yok" : EstateNamesByEnum[targetLand.Estate.Type];
            pt.GetChild(3).GetComponent<TextMeshProUGUI>().text = targetLand.UndergroundResources.Water ? "Var" : "Yok";
            pt.GetChild(4).GetComponent<TextMeshProUGUI>().text = targetLand.UndergroundResources.HydrocarbonResources.Oil + "%";
            pt.GetChild(5).GetComponent<TextMeshProUGUI>().text = targetLand.UndergroundResources.HydrocarbonResources.NaturalGas + "%";
            pt.GetChild(6).GetComponent<TextMeshProUGUI>().text = targetLand.UndergroundResources.Mines.Coal + "%";
            pt.GetChild(7).GetComponent<TextMeshProUGUI>().text = targetLand.UndergroundResources.Mines.Gold + "%";
            pt.GetChild(8).GetComponent<TextMeshProUGUI>().text = targetLand.UndergroundResources.Mines.Iron + "%";
            pt.GetChild(9).GetComponent<TextMeshProUGUI>().text = targetLand.UndergroundResources.Mines.Phosphate + "%";
            pt.GetChild(10).GetComponent<TextMeshProUGUI>().text = targetLand.UndergroundResources.Mines.Uranium + "%";

            pt.GetChild(11).GetComponent<TextMeshProUGUI>().text = itemType == AuctionItemType.Land
                ? $"'{targetLand.Name}' Arazisi Ýçin Açýk Artýrma"
                : $"'{targetLand.Name} Arazisindeki {EstateNamesByEnum[targetLand.Estate.Type]}' Ýçin Açýk Artýrma";

            pt.GetChild(23).GetComponent<TextMeshProUGUI>().text =
                "Sahibi :\nArazi Deðeri :\nMülk :\n\t   Yeraltý Kaynaklarý\nSu :\n\t      Hidrokarbonlar\nPetrol :\nDoðalgaz :\n\t\t  Madenler\nKömür :\nAltýn :\nDemir :\nFosfat :\nUranyum :";
        }

        pt.GetChild(12).GetComponent<TextMeshProUGUI>().text = $"Kalan süre: {CurrentAuction.LeftTime} sn";
        pt.GetChild(13).GetComponent<TextMeshProUGUI>().text = CurrentAuction.MaxOfferAmount == 0 ? "Max: Belirlenmedi." : $"Max: {CurrentAuction.MaxOfferAmount:N0} TL";
        pt.GetChild(14).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"<color=#12C624>Baþlangýç -> {CurrentAuction.StartAmount:N0} TL</color>";
        pt.GetChild(15).GetComponent<TextMeshProUGUI>().text = $"{sellerName} => ??";
        pt.GetChild(16).GetComponent<TMP_InputField>().text = "";

        // Buton Dinleyicileri (Aynen korunuyor)
        pt.GetChild(17).GetComponent<Button>().onClick.RemoveAllListeners();
        pt.GetChild(17).GetComponent<Button>().onClick.AddListener(() => { pnlAuction.SetActive(false); });

        pt.GetChild(18).GetComponent<Button>().onClick.RemoveAllListeners();
        pt.GetChild(18).GetComponent<Button>().onClick.AddListener(() =>
        {
            if (int.TryParse(pt.GetChild(16).GetComponent<TMP_InputField>().text, out var customAmount))
                if (customAmount > CurrentAuction.Offers.Last().Amount)
                {
                    SaveAuctionOffer(customAmount);
                    pt.GetChild(16).GetComponent<TMP_InputField>().text = "";
                }
        });

        pt.GetChild(19).GetComponent<Button>().onClick.RemoveAllListeners();
        pt.GetChild(19).GetComponent<Button>().onClick.AddListener(() => SaveAuctionOffer(CurrentAuction.Offers.Last().Amount + 1000));

        pt.GetChild(20).GetComponent<Button>().onClick.RemoveAllListeners();
        pt.GetChild(20).GetComponent<Button>().onClick.AddListener(() => SaveAuctionOffer(CurrentAuction.Offers.Last().Amount + 5000));

        pt.GetChild(21).GetComponent<Button>().onClick.RemoveAllListeners();
        pt.GetChild(21).GetComponent<Button>().onClick.AddListener(() => SaveAuctionOffer(CurrentAuction.Offers.Last().Amount + 10000));

        pt.GetChild(22).GetComponent<Button>().interactable = CurrentAuction.MaxOfferAmount > 0;
        pt.GetChild(22).GetComponent<Button>().onClick.RemoveAllListeners();
        pt.GetChild(22).GetComponent<Button>().onClick.AddListener(() => SaveAuctionOffer(CurrentAuction.MaxOfferAmount));

        pnlAuction.SetActive(true);

        if (PhotonNetwork.IsMasterClient)
        {
            StopCoroutine(nameof(AuctionTimerCoroutine));
            StartCoroutine(nameof(AuctionTimerCoroutine));
        }
    }

    // ========================================================
    // 3. TEKLÝF GÖNDERME VE KAYDETME (DEVAMI)
    // ========================================================
    public void SaveAuctionOffer(int amount)
    {
        var me = Utilities.Me();

        // Satýcýyý bul
        Player seller = null;
        if (CurrentAuction.ItemType == AuctionItemType.Seaport) seller = CurrentAuction.Seaport.Owner;
        else seller = CurrentAuction.ItemType == AuctionItemType.Land ? CurrentAuction.Land.Owner : CurrentAuction.Land.Estate.Owner;

        if (me == seller) return;
        if (CurrentAuction.Offers.Last().Player == me.Name) return;

        if (CurrentAuction.MaxOfferAmount > 0 && amount > CurrentAuction.MaxOfferAmount)
            amount = CurrentAuction.MaxOfferAmount;

        if (!TransactionManager.PlayerCanPay(me, amount))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return;
        }

        pv.RPC(nameof(SaveAuctionOfferRPC), RpcTarget.All, me.Name, amount);
    }

    [PunRPC]
    public void SaveAuctionOfferRPC(string bidderName, int amount)
    {
        CurrentAuction.Offers.Add(new AuctionOffer { Player = bidderName, Amount = amount });

        var pt = pnlAuction.transform.GetChild(0).transform;
        string sellerName = "Kasa";

        if (CurrentAuction.ItemType == AuctionItemType.Seaport)
            sellerName = CurrentAuction.Seaport.Owner != null ? CurrentAuction.Seaport.Owner.Name : "Kasa";
        else
            sellerName = CurrentAuction.ItemType == AuctionItemType.Land
                ? (CurrentAuction.Land.Owner != null ? CurrentAuction.Land.Owner.Name : "Kasa")
                : CurrentAuction.Land.Estate.Owner.Name;

        var historyTxt = pt.GetChild(14).transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        historyTxt.text = historyTxt.text.Remove(historyTxt.text.IndexOf("<color=#12C624>"), 15);
        historyTxt.text = historyTxt.text.Remove(historyTxt.text.IndexOf("</color>"), 8);
        historyTxt.text = historyTxt.text.Insert(0, $"<color=#12C624>{bidderName} -> {amount:N0} TL</color>\n");

        pt.GetChild(15).GetComponent<TextMeshProUGUI>().text = $"{sellerName} => {bidderName}\n({amount:N0} TL)";

        if (CurrentAuction.MaxOfferAmount > 0 && amount >= CurrentAuction.MaxOfferAmount)
        {
            if (PhotonNetwork.IsMasterClient)
            {
                StopCoroutine(nameof(AuctionTimerCoroutine));
                pv.RPC(nameof(FinishAuctionRPC), RpcTarget.All);
            }
            return;
        }

        if (CurrentAuction.LeftTime < 7)
        {
            CurrentAuction.LeftTime = 7;
            pt.GetChild(12).GetComponent<TextMeshProUGUI>().text = $"Kalan süre: {CurrentAuction.LeftTime} sn";
        }
    }

    // ========================================================
    // 4. SAYAÇ VE ÝHALEYÝ SONLANDIRMA (DEVÝR-TESLÝM)
    // ========================================================
    private IEnumerator AuctionTimerCoroutine()
    {
        while (CurrentAuction.LeftTime > 0)
        {
            yield return new WaitForSeconds(1f);
            pv.RPC(nameof(TickAuctionTimerRPC), RpcTarget.All);
        }

        pv.RPC(nameof(FinishAuctionRPC), RpcTarget.All);
    }

    [PunRPC]
    public void TickAuctionTimerRPC()
    {
        CurrentAuction.LeftTime--;
        var pt = pnlAuction.transform.GetChild(0).transform;
        pt.GetChild(12).GetComponent<TextMeshProUGUI>().text = $"Kalan süre: {CurrentAuction.LeftTime} sn";
    }
    [PunRPC]
    public void FinishAuctionRPC()
    {
        pnlAuction.SetActive(false);

        Player seller = null;
        string itemName = "";

        if (CurrentAuction.ItemType == AuctionItemType.Seaport)
        {
            seller = CurrentAuction.Seaport.Owner;
            itemName = $"{CurrentAuction.Seaport.Name.ToUpper()} limaný";
        }
        else if (CurrentAuction.ItemType == AuctionItemType.Land)
        {
            seller = CurrentAuction.Land.Owner;
            itemName = $"{CurrentAuction.Land.Name.ToUpper()} arazisi";
        }
        else
        {
            seller = CurrentAuction.Land.Estate.Owner;
            itemName = $"{CurrentAuction.Land.Name.ToUpper()} arazisindeki {EstateNamesByEnum[CurrentAuction.Land.Estate.Type]}";
        }

        if (CurrentAuction.Offers.Count > 1)
        {
            var winningOffer = CurrentAuction.Offers.Last();
            var winner = PlayerList.First(p => p.Name == winningOffer.Player);

            // 1. Parayý alýcýdan düþ, satýcýya ver
            winner.Entities.Tl -= winningOffer.Amount;
            if (seller != null) seller.Entities.Tl += winningOffer.Amount;

            // 2. Devir-Teslim Ýþlemleri
            if (CurrentAuction.ItemType == AuctionItemType.Land)
            {
                if (seller != null && seller.Lands.Contains(CurrentAuction.Land)) seller.Lands.Remove(CurrentAuction.Land);
                CurrentAuction.Land.Owner = winner;
                if (!winner.Lands.Contains(CurrentAuction.Land)) winner.Lands.Add(CurrentAuction.Land);
            }
            else if (CurrentAuction.ItemType == AuctionItemType.Estate)
            {
                CurrentAuction.Land.Estate.Owner = winner;
            }
            else if (CurrentAuction.ItemType == AuctionItemType.Seaport) // YENÝ: LÝMAN DEVRÝ
            {
                CurrentAuction.Seaport.Owner = winner;
            }

            string sellerStr = seller != null ? seller.Name : "Kasa";
            Utilities.SpecialNotification($"{itemName}, {sellerStr} oyuncusundan {winner.Name} oyuncusuna {winningOffer.Amount:N0} TL karþýlýðýnda satýldý.", 6f);
        }
        else
        {
            string sellerStr = seller != null ? seller.Name : "Kasa";
            Utilities.SpecialNotification($"{itemName}, {sellerStr} üzerinde kaldý.", 4f);
        }

        HideLandDetailsCard();
        HideLandCard();
        HideSeaportCard();
        RefreshUI();
    }

    public void ShowControlPanel()
    {
        if (!PhotonNetwork.IsMasterClient) return;
        ControlPanelManager.Instance.RefreshWindow();
        pnlControlPanel.SetActive(true);
    }

    public void CheckSurvivor(Player player)
    {
        if (BankruptBrink == 0) return;
        if (player.Entities.Tl < 0 || player.Entities.Currency < 0 || player.Entities.Gold < 0)
        {
            BankruptCounter++;
            Utilities.SpecialNotification($"<color=red>[ÝFLAS UYARISI]!</color> Ýflas etmene {(int)(BankruptBrink - BankruptCounter)} Tur kaldý.", 5f);
        }
        else
        {
            BankruptCounter = 0;
        }
        if (BankruptCounter >= BankruptBrink) //BATTIN
        {
            if (PhotonNetwork.CurrentRoom.PlayerCount == 2) pv.RPC(nameof(ShowWinPanelRPC), RpcTarget.Others, "KAZANDIN!", "Vay be, sen neymiþsin yav!");
            ShowLostPanel("KAYBETTÝN!", "Battýn. Ekonomini hiç iyi yönetemedin!");
        }
    }

    public void ShowLostPanel(string title, string description)
    {
        pnlLost.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = title;
        pnlLost.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = description;
        pnlLost.GetComponent<Button>().onClick.RemoveAllListeners();
        pnlLost.GetComponent<Button>().onClick.AddListener(() =>
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.LoadLevel("StartGame");
            pnlLost.SetActive(false);
        });
        pnlLost.SetActive(true);
    }
    public void ShowWinPanel(string title, string description)
    {
        pnlWin.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = title;
        pnlWin.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = description;
        pnlWin.GetComponent<Button>().onClick.RemoveAllListeners();
        pnlWin.GetComponent<Button>().onClick.AddListener(() =>
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.LoadLevel("StartGame");
            pnlWin.SetActive(false);
        });
        pnlWin.SetActive(true);
    }

    [PunRPC]
    public void ShowWinPanelRPC(string title, string description)
    {
        ShowWinPanel(title, description);
    }
    [PunRPC]
    public void ShowLostPanelRPC(string title, string description)
    {
        ShowLostPanel(title, description);
    }

    public void CheckFirstRich()
    {
        Debug.Log(RichesBrink);
        if (PlayerList.Any(p => CalculatePlayerNetWorth(p) >= RichesBrink))
        {
            pv.RPC(nameof(CheckFirstRichRPC), RpcTarget.All);
        }
    }
    [PunRPC]
    public void CheckFirstRichRPC()
    {
        var richest = PlayerList.OrderByDescending(p => UIManager.CalculatePlayerNetWorth(p)).FirstOrDefault();
        if (richest != null)
        {
            if (Utilities.PlayerIsMe(richest)) ShowWinPanel("KAZANDIN!", "Servetin epey arttý, oyunu bitirmek zorunda kaldýk!");
            else ShowLostPanel("KAYBETTÝN!", "Fakirlik senin ruhuna iþlemiþ.");
        }
    }
    public void CheckRichest()
    {
        if (GlobalEraManager.CurrentGlobalTurn >= RichesCalculationTour)
        {
            pv.RPC(nameof(CheckRichestRPC), RpcTarget.All);
        }
    }
    [PunRPC]
    public void CheckRichestRPC()
    {
        var richest = PlayerList.OrderByDescending(p => UIManager.CalculatePlayerNetWorth(p)).FirstOrDefault();
        if (richest != null)
        {
            if (Utilities.PlayerIsMe(richest)) ShowWinPanel("KAZANDIN!", "Piyasayý kasýp kavurdun, en zengin sensin artýk!");
            else ShowLostPanel("KAYBETTÝN!", "Önümüzdeki maçlara bakacaðýz artýk :(");
        }
    }

    public void ShowHelpPanel()
    {
        var helpTrn = pnlHelp.transform.GetChild(0).transform;
        var txtContent = helpTrn.GetChild(1).transform.GetChild(0).transform.GetChild(0).transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        txtContent.text = Helper.GeneralHelper();
        helpTrn.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
        helpTrn.GetChild(2).GetComponent<Button>().onClick.AddListener(() =>
        {
            txtContent.text = "";
            pnlHelp.SetActive(false);
        });
        var scrTopic = helpTrn.GetChild(3).transform.GetChild(0).transform.GetChild(0).transform;

        scrTopic.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(0).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.GeneralHelper(); });

        scrTopic.GetChild(1).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(1).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.PlanesHelper(); });

        scrTopic.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(2).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.LandHelper(); });

        scrTopic.GetChild(3).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(3).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.EstateHelper(); });

        scrTopic.GetChild(4).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(4).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.EntityHelper(); });

        scrTopic.GetChild(5).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(5).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.SynergyHelper(); });

        scrTopic.GetChild(6).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(6).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.GlobalEconomyHelper(); });

        scrTopic.GetChild(7).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(7).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.EraHelper(); });

        scrTopic.GetChild(8).GetComponent<Button>().onClick.RemoveAllListeners();
        scrTopic.GetChild(8).GetComponent<Button>().onClick.AddListener(() => { txtContent.transform.parent.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero; txtContent.text = Helper.AuctionHelper(); });

        pnlHelp.SetActive(true);
    }

    public bool IsAnyPanelActive() =>
        pnlJewelery.activeSelf || pnlAnnouncement.activeSelf || pnlAuction.activeSelf || pnlBorrowRequest.activeSelf || pnlControlPanel.activeSelf
        || pnlSetAuction.activeSelf || LANDDETAILSDOBJ.activeSelf || LANDOBJ.activeSelf || pnlHelp.activeSelf || pnlLoan.activeSelf || pnlLost.activeSelf ||
        SEAPORTOBJ.activeSelf || CARDOBJ.activeSelf || buyEstatePanel.activeSelf || offerPanel.activeSelf || pnlLoanBook.activeSelf;

    public void ShowNotification(string message, float lifeTime)
    {
        var ntTrn = pnlNotification.transform;

        // 1. ADIM: Mevcut bildirimleri aþaðý kaydýr (2 <- 1 <- 0)

        // Slot 1 açýksa, onu Slot 2'ye aktar
        if (ntTrn.GetChild(1).gameObject.activeSelf)
        {
            PushSlot(1, 2);
        }

        // Slot 0 açýksa, onu Slot 1'e aktar
        if (ntTrn.GetChild(0).gameObject.activeSelf)
        {
            PushSlot(0, 1);
        }

        // 2. ADIM: Yeni bildirimi Slot 0'a yerleþtir
        SetNotificationSlot(0, message, lifeTime);


        // --- YARDIMCI ÝÇ METOTLAR ---

        // Bir slotu diðer slota kopyalayýp aktarýr:
        void PushSlot(int fromIndex, int toIndex)
        {
            var fromObj = ntTrn.GetChild(fromIndex).gameObject;
            var toObj = ntTrn.GetChild(toIndex).gameObject;

            string currentText = fromObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text;

            // Önceki sayacý durdur ve yeni slota aktar
            if (notifCoroutines[toIndex] != null) StopCoroutine(notifCoroutines[toIndex]);

            toObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = currentText;
            toObj.transform.position = GetTargetPosition(toIndex);
            toObj.SetActive(true);

            // Kalan süre için basit bir kapanma süresi (örn: 2.5 sn)
            notifCoroutines[toIndex] = StartCoroutine(CloseSlotAfter(toIndex, 2.5f));
        }

        // Belirli bir slota bildirim yazar:
        void SetNotificationSlot(int slotIndex, string msg, float duration)
        {
            var obj = ntTrn.GetChild(slotIndex).gameObject;
            obj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = msg;
            obj.transform.position = GetTargetPosition(slotIndex);
            obj.SetActive(true);

            if (notifCoroutines[slotIndex] != null) StopCoroutine(notifCoroutines[slotIndex]);
            notifCoroutines[slotIndex] = StartCoroutine(CloseSlotAfter(slotIndex, duration));
        }

        // Süre bitince slotu kapatýr:
        IEnumerator CloseSlotAfter(int slotIndex, float delay)
        {
            yield return new WaitForSeconds(delay);
            ntTrn.GetChild(slotIndex).gameObject.SetActive(false);
        }

        // Pozisyon karþýlýðý:
        Vector3 GetTargetPosition(int index)
        {
            if (index == 0) return not0Trn.position;
            if (index == 1) return not1Trn.position;
            return not2Trn.position;
        }
    }
    IEnumerator WaitAndProceed(Action action, float lifeTime)
    {
        yield return new WaitForSecondsRealtime(lifeTime);
        action.Invoke();
    }
}
public enum AuctionItemType
{
    Land = 0,    // Arazi
    Estate = 1,  // Mülk / Fabrika
    Seaport = 2  // Liman
}

public class AuctionOffer
{
    public string Player { get; set; }
    public int Amount { get; set; }
}

public class Auction
{
    public AuctionItemType ItemType { get; set; }
    public Land Land { get; set; }
    public Seaport Seaport { get; set; } // YENÝ: Liman referansý
    public List<AuctionOffer> Offers { get; set; }
    public int LeftTime { get; set; }
    public int MaxOfferAmount { get; set; }
    public int StartAmount { get; set; }
}