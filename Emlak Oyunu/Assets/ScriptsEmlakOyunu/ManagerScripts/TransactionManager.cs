using Photon.Pun;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static AccessUtility;

public class TransactionManager : MonoBehaviour
{
    public static TransactionManager Instance;
    private PhotonView pv;
    public static Transaction LastTransaction { get; set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        pv = GetComponent<PhotonView>();
    }

    private static Player GetPlayer(int index) => PlayerList.FirstOrDefault(p => p.Index == index);
    public static bool PlayerCanPay(Player player, int amount) => AccessUtility.GameMode == GameMode.Survivor || (player != null && player.Entities.Tl >= amount);
    public static bool PlayerCanPayGold(Player player, int amount) => AccessUtility.GameMode == GameMode.Survivor || (player != null && player.Entities.Gold >= amount);

    // ========================================================================
    // 1. OYUNCULAR ARASI PARA TRANSFERÝ
    // ========================================================================
    public static bool Pay(Player from, Player to, int amount)
    {
        if (from == to) return false;
        Instance.pv.RPC(nameof(PayRPC), RpcTarget.All, from.Index, to.Index, amount);
        return true;
    }

    [PunRPC]
    public void PayRPC(int fromIndex, int toIndex, int amount)
    {
        var from = GetPlayer(fromIndex);
        var to = GetPlayer(toIndex);
        if (from == null || to == null) return;

        from.Entities.Tl -= amount;
        to.Entities.Tl += amount;

        if (Utilities.PlayerIsMe(from)) Utilities.EntityNotification(EntityType.TL, -amount);
        else if (Utilities.PlayerIsMe(to)) Utilities.EntityNotification(EntityType.TL, amount);

        Utilities.SpecialNotification($"{from.Name}'dan {to.Name}'a {amount} TL ödeme yapýldý", 2.5f);
        SaveLastTransaction(from.Name, to.Name, amount, TransactionType.Pay);
        UIManager.Instance.RefreshUI();

    }
    public static bool PayGold(Player from, Player to, int amount)
    {
        if (from == to) return false;
        if (!PlayerCanPayGold(from, amount))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return false;
        }
        Instance.pv.RPC(nameof(PayGoldRPC), RpcTarget.All, from.Index, to.Index, amount);
        return true;
    }

    [PunRPC]
    public void PayGoldRPC(int fromIndex, int toIndex, int amount)
    {
        var from = GetPlayer(fromIndex);
        var to = GetPlayer(toIndex);
        if (from == null || to == null) return;

        from.Entities.Gold -= amount;
        to.Entities.Gold += amount;

        if (Utilities.PlayerIsMe(from)) Utilities.EntityNotification(EntityType.Gold, -amount);
        else if (Utilities.PlayerIsMe(to)) Utilities.EntityNotification(EntityType.Gold, amount);

        Utilities.SpecialNotification($"{from.Name}'dan {to.Name}'a {amount} gr altýn ödeme yapýldý", 2.5f);
        SaveLastTransaction(from.Name, to.Name, amount, TransactionType.Pay);
        UIManager.Instance.RefreshUI();

    }

    // ========================================================================
    // 2. KASA ÝÞLEMLERÝ (AL / VER)
    // ========================================================================
    public static bool TakeMoneyFromSafe(Player current, int amount)
    {
        Instance.pv.RPC(nameof(TakeMoneyFromSafeRPC), RpcTarget.All, current.Index, amount);
        return true;
    }

    [PunRPC]
    public void TakeMoneyFromSafeRPC(int currentIndex, int amount)
    {
        var current = GetPlayer(currentIndex);
        if (current == null) return;

        current.Entities.Tl += amount;

        if (Utilities.PlayerIsMe(current)) Utilities.EntityNotification(EntityType.TL, amount);

        Utilities.Notification(NotificationType.PaymentCommit);
        SaveLastTransaction(SafeName, current.Name, amount, TransactionType.TakeMoneyFromSafe);
        UIManager.Instance.RefreshUI();

    }

    public static bool GiveMoneyToSafe(Player current, int amount)
    {
        Instance.pv.RPC(nameof(GiveMoneyToSafeRPC), RpcTarget.All, current.Index, amount);
        return true;
    }

    [PunRPC]
    public void GiveMoneyToSafeRPC(int currentIndex, int amount)
    {
        var current = GetPlayer(currentIndex);
        if (current == null) return;

        current.Entities.Tl -= amount;

        if (Utilities.PlayerIsMe(current)) Utilities.EntityNotification(EntityType.TL, -amount);

        Utilities.SpecialNotification($"{current.Name} kasaya {amount} TL ödeme yaptý", 2.5f);
        SaveLastTransaction(current.Name, SafeName, amount, TransactionType.GiveMoneyToSafe);
        UIManager.Instance.RefreshUI();

    }

    public static bool TakeCurrencyFromSafe(Player current, int amount)
    {
        Instance.pv.RPC(nameof(TakeCurrencyFromSafeRPC), RpcTarget.All, current.Index, amount);
        return true;
    }

    [PunRPC]
    public void TakeCurrencyFromSafeRPC(int currentIndex, int amount)
    {
        var current = GetPlayer(currentIndex);
        if (current == null) return;

        current.Entities.Currency += amount;

        if (Utilities.PlayerIsMe(current)) Utilities.EntityNotification(EntityType.Currency, amount);

        SaveLastTransaction(SafeName, current.Name, amount, TransactionType.TakeCurrency);
        UIManager.Instance.RefreshUI();

    }
    public static bool TakeGoldFromSafe(Player current, int amount)
    {
        Instance.pv.RPC(nameof(TakeGoldFromSafeRPC), RpcTarget.All, current.Index, amount);
        return true;
    }

    [PunRPC]
    public void TakeGoldFromSafeRPC(int currentIndex, int amount)
    {
        var current = GetPlayer(currentIndex);
        if (current == null) return;

        current.Entities.Gold += amount;

        if (Utilities.PlayerIsMe(current)) Utilities.EntityNotification(EntityType.Gold, amount);

        SaveLastTransaction(SafeName, current.Name, amount, TransactionType.TakeGold);
        UIManager.Instance.RefreshUI();

    }
    // ========================================================================
    // 3. MERKEZ BANKASI ÝÞLEMLERÝ
    // ========================================================================
    public static bool TakeMoneyFromCentralBank(Player current, NotificationType notificationType)
    {
        Instance.pv.RPC(nameof(TakeMoneyFromCentralBankRPC), RpcTarget.All, current.Index, CentralBank, (int)notificationType);
        return true;
    }

    [PunRPC]
    public void TakeMoneyFromCentralBankRPC(int currentIndex, int amount, int notificationType)
    {
        var current = GetPlayer(currentIndex);
        if (current == null) return;

        current.Entities.Tl += amount;
        CentralBank = 0;

        if (Utilities.PlayerIsMe(current)) Utilities.EntityNotification(EntityType.TL, amount);

        Utilities.Notification((NotificationType)notificationType);
        SaveLastTransaction(CentralBankName, current.Name, amount, TransactionType.TakeMoneyFromCentralBank);
        UIManager.Instance.RefreshUI();

    }

    public static bool GiveMoneyToCentralBank(Player current, int amount)
    {
        Instance.pv.RPC(nameof(GiveMoneyToCentralBankRPC), RpcTarget.All, current.Index, amount);
        return true;
    }

    [PunRPC]
    public void GiveMoneyToCentralBankRPC(int currentIndex, int amount)
    {
        var current = GetPlayer(currentIndex);
        if (current == null) return;

        current.Entities.Tl -= amount;
        CentralBank += amount;

        if (Utilities.PlayerIsMe(current)) Utilities.EntityNotification(EntityType.TL, -amount);

        Utilities.SpecialNotification($"{current.Name} Merkez Bankasýna {amount} TL ödeme yaptý", 2.5f);
        SaveLastTransaction(current.Name, CentralBankName, amount, TransactionType.GiveMoneyToCentralBank);
        UIManager.Instance.RefreshUI();

    }

    // ========================================================================
    // 4. MÜLK / BÝNA ÝNÞA VE SATIÞ (KASAYA)
    // ========================================================================
    public static bool BuildEstate(Land land, EstateType type)
    {
        if (type == EstateType.Complex && land.Owner.Lands.Any(l => l.Estate != null && l.Estate.Type == EstateType.Complex))
        {
            Utilities.SpecialNotification("Sadece 1 Site inþa edebilirsin.", 2.5f);
            return false;
        }
        var buildingCost = EstateCostsByEnum[type].BuildingCost;
        if (GlobalEraManager.CurrentEra == GlobalEra.ConstructionBoom) buildingCost -= buildingCost / 5;
        if (!PlayerCanPay(land.Owner, buildingCost))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return false;
        }
        Instance.pv.RPC(nameof(BuildEstateRPC), RpcTarget.All, Lands.IndexOf(land), (int)type, buildingCost);
        return true;
    }

    [PunRPC]
    public void BuildEstateRPC(int landIndex, int estateType, int buildingCost)
    {
        var type = (EstateType)estateType;
        var land = Lands[landIndex];
        land.Owner.Entities.Tl -= buildingCost;

        if (Utilities.PlayerIsMe(land.Owner)) Utilities.EntityNotification(EntityType.TL, -buildingCost);

        switch (type)
        {
            case EstateType.ArgiculturalLand: land.Estate = new ArgiculturalLand { Owner = land.Owner, IsActive = true, Type = EstateType.ArgiculturalLand }; break;
            case EstateType.NuclearReactor: land.Estate = new NuclearReactor { Owner = land.Owner, IsActive = land.UndergroundResources.Mines.Uranium > 0, Type = EstateType.NuclearReactor }; break;
            case EstateType.GoldRefinery: land.Estate = new GoldRefinery { Owner = land.Owner, IsActive = land.UndergroundResources.Mines.Gold > 0, Type = EstateType.GoldRefinery }; break;
            case EstateType.OilRefinery: land.Estate = new OilRefinery { Owner = land.Owner, IsActive = land.UndergroundResources.HydrocarbonResources.Oil > 0, Type = EstateType.OilRefinery }; break;
            case EstateType.ThermalReactor: land.Estate = new ThermalReactor { Owner = land.Owner, IsActive = land.UndergroundResources.Mines.Coal > 0 || land.UndergroundResources.HydrocarbonResources.NaturalGas > 0, Type = EstateType.ThermalReactor }; break;
            case EstateType.IronSteelFactory: land.Estate = new IronSteelFactory { Owner = land.Owner, IsActive = land.UndergroundResources.Mines.Iron > 0, Type = EstateType.IronSteelFactory }; break;
            case EstateType.FertilizerFactory: land.Estate = new FertilizerFactory { Owner = land.Owner, IsActive = land.UndergroundResources.Mines.Phosphate > 0, Type = EstateType.FertilizerFactory }; break;
            case EstateType.FinancialCenter: land.Estate = new FinancialCenter { Owner = land.Owner, IsActive = true, Type = EstateType.FinancialCenter }; break;
            case EstateType.BankBranch: land.Estate = new BankBranch { Owner = land.Owner, IsActive = true, Type = EstateType.BankBranch }; break;
            case EstateType.Complex: land.Estate = new Complex { Owner = land.Owner, IsActive = true, Type = EstateType.Complex }; break;
        }
        land.Estate.Land = land;
        UIManager.Instance.BuildEstatePhysical(landIndex, estateType);

        Utilities.SpecialNotification($"{land.Owner.Name} {land.Name}'a {EstateNamesByEnum[type]} inþa etti", 3.5f);
        SaveLastTransaction(land.Owner.Name, SafeName, buildingCost, TransactionType.BuildingEstate);
        UIManager.Instance.RefreshUI();

    }

    public static bool SellEstate(Land land)
    {
        if (land.Estate == null) return false;
        Instance.pv.RPC(nameof(SellEstateRPC), RpcTarget.All, Lands.IndexOf(land));
        return true;
    }

    [PunRPC]
    public void SellEstateRPC(int landIndex)
    {
        var land = Lands[landIndex];
        var type = (EstateType)land.Estate.Type;
        var sellingCost = EstateCostsByEnum[type].SellingCost;

        if (Utilities.PlayerIsMe(land.Estate.Owner)) Utilities.EntityNotification(EntityType.TL, sellingCost);

        land.Estate.Owner.Entities.Tl += sellingCost;
        land.Estate = null;


        UIManager.Instance.SellEstatePhysical(landIndex);

        Utilities.SpecialNotification($"{land.Owner.Name} {land.Name}'daki {EstateNamesByEnum[type]} mülkünü kasaya sattý", 3.5f);
        SaveLastTransaction(SafeName, land.Owner.Name, sellingCost, TransactionType.SellingEstate);
        UIManager.Instance.RefreshUI();

    }

    // ========================================================================
    // 5. ARAZÝ ALIM / SATIM (KASADAN VEYA KASAYA)
    // ========================================================================
    public static bool BuyLand(Player buyerPlayer, Land land, bool quietBuy = false)
    {
        var price = land.GetBaseLandValue();
        if (GlobalEraManager.CurrentEra == GlobalEra.DiscoveryWorld) price -= price / 4;
        if (!PlayerCanPay(buyerPlayer, price))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return false;
        }
        Instance.pv.RPC(nameof(BuyLandRPC), RpcTarget.All, buyerPlayer.Index, Lands.IndexOf(land), price, quietBuy);
        return true;
    }

    [PunRPC]
    public void BuyLandRPC(int buyerPlayerIndex, int landIndex, int price, bool quietBuy)
    {
        var land = Lands[landIndex];
        var buyerPlayer = GetPlayer(buyerPlayerIndex);
        if (buyerPlayer == null) return;

        if (!quietBuy) buyerPlayer.Entities.Tl -= price;
        land.Owner = buyerPlayer;
        buyerPlayer.Lands.Add(land);

        var ur = land.UndergroundResources;
        ur.WaterAccessibility = ur.WaterAccessibility != Accessibility.Locked ? Accessibility.Private : Accessibility.Locked;
        ur.HydrocarbonResourcesAccessibility = ur.HydrocarbonResourcesAccessibility != Accessibility.Locked ? Accessibility.Private : Accessibility.Locked;
        ur.MinesAccessibility = ur.MinesAccessibility != Accessibility.Locked ? Accessibility.Private : Accessibility.Locked;

        if (Utilities.PlayerIsMe(buyerPlayer) && !quietBuy) Utilities.EntityNotification(EntityType.TL, -price);

        if (!quietBuy) Utilities.SpecialNotification($"{buyerPlayer.Name} {land.Name} arazisini satýn aldý.", 2.5f);
        SaveLastTransaction(buyerPlayer.Name, SafeName, price, TransactionType.BuyLand);
        UIManager.Instance.RefreshUI();

    }

    public static bool SellLand(Land land)
    {
        if (land.Owner == null) return false;
        Instance.pv.RPC(nameof(SellLandRPC), RpcTarget.All, Lands.IndexOf(land));
        return true;
    }

    [PunRPC]
    public void SellLandRPC(int landIndex)
    {
        var land = Lands[landIndex];
        var player = land.Owner;
        var amount = land.GetBaseLandValue() / 2;

        player.Entities.Tl += amount;
        player.Lands.Remove(land);
        land.Owner = null;

        if (Utilities.PlayerIsMe(player)) Utilities.EntityNotification(EntityType.TL, amount);

        Utilities.SpecialNotification($"{player.Name} {land.Name} arazisini kasaya sattý", 2.5f);
        SaveLastTransaction(SafeName, player.Name, amount, TransactionType.SellLand);
        UIManager.Instance.RefreshUI();

    }

    // ========================================================================
    // 6. LÝMAN ALIM / SATIM (KASADAN VEYA KASAYA)
    // ========================================================================
    public static bool BuySeaport(Player buyerPlayer, Seaport seaport, bool quietBuy = false)
    {
        var price = SeaportCost.BuyingCost;
        if (!PlayerCanPay(buyerPlayer, price))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return false;
        }
        Instance.pv.RPC(nameof(BuySeaportRPC), RpcTarget.All, buyerPlayer.Index, Seaports.IndexOf(seaport), price, quietBuy);
        return true;
    }

    [PunRPC]
    public void BuySeaportRPC(int buyerPlayerIndex, int seaportIndex, int price, bool quietBuy)
    {
        var buyerPlayer = GetPlayer(buyerPlayerIndex);
        var seaport = Seaports[seaportIndex];
        if (buyerPlayer == null) return;

        if (!quietBuy) buyerPlayer.Entities.Tl -= price;
        seaport.Owner = buyerPlayer;
        buyerPlayer.Seaports.Add(seaport);

        if (Utilities.PlayerIsMe(buyerPlayer) && !quietBuy) Utilities.EntityNotification(EntityType.TL, -price);

        Utilities.SpecialNotification($"{buyerPlayer.Name} {seaport.Name}'ný satýn aldý.", 2.5f);
        SaveLastTransaction(buyerPlayer.Name, SafeName, price, TransactionType.BuySeaport);
        UIManager.Instance.RefreshUI();

    }

    public static bool SellSeaport(Seaport seaport)
    {
        if (seaport.Owner == null) return false;
        Instance.pv.RPC(nameof(SellSeaportRPC), RpcTarget.All, Seaports.IndexOf(seaport));
        return true;
    }

    [PunRPC]
    public void SellSeaportRPC(int seaportIndex)
    {
        var seaport = Seaports[seaportIndex];
        var player = seaport.Owner;
        var amount = SeaportCost.SellingCost;

        player.Entities.Tl += amount;
        player.Seaports.Remove(seaport);
        seaport.Owner = null;

        if (Utilities.PlayerIsMe(player)) Utilities.EntityNotification(EntityType.TL, amount);

        Utilities.SpecialNotification($"{player.Name} {seaport.Name}'ný kasaya sattý", 2.5f);
        SaveLastTransaction(SafeName, player.Name, amount, TransactionType.SellSeaport);
        UIManager.Instance.RefreshUI();

    }

    // ========================================================================
    // 7. HANDOVER (OYUNCULAR ARASI SATIÞ VE DEVÝR TESLÝM)
    // ========================================================================
    public static bool HandoverLand(Land land, Player buyerPlayer, int price)
    {
        if (land == null || land.Owner == null || buyerPlayer == null) return false;

        if (!PlayerCanPay(buyerPlayer, price))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return false;
        }

        Instance.pv.RPC(nameof(HandoverLandRPC), RpcTarget.All, Lands.IndexOf(land), buyerPlayer.Index, price);
        return true;
    }

    [PunRPC]
    public void HandoverLandRPC(int landIndex, int buyerPlayerIndex, int price)
    {
        var land = Lands[landIndex];
        var buyerPlayer = GetPlayer(buyerPlayerIndex);
        var oldOwner = land.Owner;

        if (oldOwner == null || buyerPlayer == null) return;


        if (land.Estate != null)
        {
            Utilities.Notification(NotificationType.LandHasEstate);
            return;
        }

        buyerPlayer.Entities.Tl -= price;
        if (Utilities.PlayerIsMe(buyerPlayer)) Utilities.EntityNotification(EntityType.TL, -price);
        oldOwner.Entities.Tl += price;
        if (Utilities.PlayerIsMe(oldOwner)) Utilities.EntityNotification(EntityType.TL, price);


        oldOwner.Lands.Remove(land);
        land.Owner = buyerPlayer;
        buyerPlayer.Lands.Add(land);


        var ur = land.UndergroundResources;
        ur.WaterAccessibility = ur.WaterAccessibility != Accessibility.Locked ? Accessibility.Private : Accessibility.Locked;
        ur.HydrocarbonResourcesAccessibility = ur.HydrocarbonResourcesAccessibility != Accessibility.Locked ? Accessibility.Private : Accessibility.Locked;
        ur.MinesAccessibility = ur.MinesAccessibility != Accessibility.Locked ? Accessibility.Private : Accessibility.Locked;

        Utilities.SpecialNotification($"{buyerPlayer.Name} {oldOwner.Name}'dan {land.Name} arazisini satýn aldý.", 3.5f);
        SaveLastTransaction(oldOwner.Name, buyerPlayer.Name, price, TransactionType.HandoverLand);
        UIManager.Instance.RefreshUI();

    }

    public static bool HandoverEstate(Land land, Player buyerPlayer, int price)
    {
        if (land == null || land.Estate == null || buyerPlayer == null) return false;

        if (!PlayerCanPay(buyerPlayer, price))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return false;
        }
        Instance.pv.RPC(nameof(HandoverEstateRPC), RpcTarget.All, Lands.IndexOf(land), buyerPlayer.Index, price);
        return true;
    }

    [PunRPC]
    public void HandoverEstateRPC(int landIndex, int buyerPlayerIndex, int price)
    {
        var land = Lands[landIndex];
        var buyerPlayer = GetPlayer(buyerPlayerIndex);
        var oldOwner = land.Owner;

        if (oldOwner == null || buyerPlayer == null || land.Estate == null) return;

        buyerPlayer.Entities.Tl -= price;
        if (Utilities.PlayerIsMe(buyerPlayer)) Utilities.EntityNotification(EntityType.TL, -price);
        oldOwner.Entities.Tl += price;
        if (Utilities.PlayerIsMe(oldOwner)) Utilities.EntityNotification(EntityType.TL, price);
        land.Estate.Owner = buyerPlayer;

        Utilities.SpecialNotification($"{buyerPlayer.Name} {oldOwner.Name}'dan {land.Name}'daki {EstateNamesByEnum[land.Estate.Type]} mülkünü satýn aldý.", 4f);
        SaveLastTransaction(oldOwner.Name, buyerPlayer.Name, price, TransactionType.HandoverEstate);
        UIManager.Instance.RefreshUI();

    }

    public static bool HandoverSeaport(Seaport seaport, Player buyerPlayer, int amount)
    {
        if (seaport == null || seaport.Owner == null || buyerPlayer == null) return false;

        if (!PlayerCanPay(buyerPlayer, amount))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return false;
        }

        Instance.pv.RPC(nameof(HandoverSeaportRPC), RpcTarget.All, Seaports.IndexOf(seaport), buyerPlayer.Index, amount);
        return true;
    }

    [PunRPC]
    public void HandoverSeaportRPC(int seaportIndex, int buyerPlayerIndex, int amount)
    {
        var seaport = Seaports[seaportIndex];
        var buyerPlayer = GetPlayer(buyerPlayerIndex);
        var oldOwner = seaport.Owner;

        if (oldOwner == null || buyerPlayer == null) return;

        buyerPlayer.Entities.Tl -= amount;
        if (Utilities.PlayerIsMe(buyerPlayer)) Utilities.EntityNotification(EntityType.TL, -amount);
        oldOwner.Entities.Tl += amount;
        if (Utilities.PlayerIsMe(oldOwner)) Utilities.EntityNotification(EntityType.TL, amount);

        oldOwner.Seaports.Remove(seaport);
        seaport.Owner = buyerPlayer;
        buyerPlayer.Seaports.Add(seaport);

        Utilities.SpecialNotification($"{buyerPlayer.Name} {oldOwner.Name}'dan {seaport.Name}'ni satýn aldý.", 3.5f);
        SaveLastTransaction(oldOwner.Name, buyerPlayer.Name, amount, TransactionType.HandoverSeaport);
        UIManager.Instance.RefreshUI();

    }

    // ========================================================================
    // 8. KEÞÝF VE SONDAJ (KÝÞÝYE ÖZEL AMA PARASI SENKRONÝZE)
    // ========================================================================
    public static bool Drilling(Land land) => Exploration(land, 0);
    public static bool HydrocarbonReserveExploration(Land land) => Exploration(land, 1);
    public static bool MineExplorationActivity(Land land) => Exploration(land, 2);

    private static bool Exploration(Land land, int type) // 0: Su, 1: Petrol/Gaz, 2: Maden
    {
        if (land == null || land.Owner == null) return false;

        int cost = type switch
        {
            0 => DiscoveryCosts.DrillingCost,
            1 => DiscoveryCosts.HydrocarbonReserveExplorationCost,
            2 => DiscoveryCosts.MineExplorationActivityCost,
            _ => 0
        };

        if (GlobalEraManager.CurrentEra == GlobalEra.DiscoveryWorld) cost = 0;

        if (!PlayerCanPay(land.Owner, cost))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return false;
        }

        Instance.pv.RPC(nameof(ExplorationRPC), RpcTarget.All, Lands.IndexOf(land), type, cost);
        Utilities.Notification(NotificationType.ExplorationSuccess);
        return true;
    }

    [PunRPC]
    public void ExplorationRPC(int landIndex, int type, int cost)
    {
        var land = Lands[landIndex];
        if (land.Owner == null) return;

        // Parasýný düþ
        land.Owner.Entities.Tl -= cost;
        if (Utilities.PlayerIsMe(land.Owner)) Utilities.EntityNotification(EntityType.TL, -cost);

        // Keþfi o anki sahibi için özel yap
        if (type == 0) land.UndergroundResources.WaterAccessibility = Accessibility.Private;
        else if (type == 1) land.UndergroundResources.HydrocarbonResourcesAccessibility = Accessibility.Private;
        else if (type == 2) land.UndergroundResources.MinesAccessibility = Accessibility.Private;

        SaveLastTransaction(land.Owner.Name, SafeName, cost, TransactionType.Exploration);
        UIManager.Instance.RefreshUI();

    }
    // =====================================================
    // 9. ESTATE ACTIONS
    // =====================================================
    public static void FertilizerFactoryAction(FertilizerFactory fertilizerFactory)
    {
        if (!fertilizerFactory.IsActive) return;
        if (fertilizerFactory.Owner == null || !Utilities.PlayerIsMe(fertilizerFactory.Owner)) return;
        if (fertilizerFactory.Land.UndergroundResources.MinesAccessibility == Accessibility.Locked) return;

        if (fertilizerFactory.Land.UndergroundResources.Mines.Phosphate < EstateResourcesConsumption)
        {
            Instance.pv.RPC(nameof(FertilizerFactoryActionRPC), RpcTarget.All, Lands.IndexOf(fertilizerFactory.Land), false);
            return;
        }
        Instance.pv.RPC(nameof(FertilizerFactoryActionRPC), RpcTarget.All, Lands.IndexOf(fertilizerFactory.Land), true);
    }

    [PunRPC]
    public void FertilizerFactoryActionRPC(int landIndex, bool activity)
    {
        var land = Lands[landIndex];
        if (land.Estate != null && land.Estate.Type == EstateType.FertilizerFactory)
        {
            if (!activity) land.Estate.IsActive = false;
            else
            {
                land.UndergroundResources.Mines.Phosphate = Mathf.Max(0, land.UndergroundResources.Mines.Phosphate - EstateResourcesConsumption);
                land.Estate.IsActive = true;
            }
        }
    }
    public static void GoldRefineryAction(GoldRefinery goldRefinery)
    {
        if (!goldRefinery.IsActive) return;
        if (goldRefinery.Owner == null || !Utilities.PlayerIsMe(goldRefinery.Owner)) return;
        if (goldRefinery.Land.UndergroundResources.MinesAccessibility == Accessibility.Locked) return;

        if (goldRefinery.Land.UndergroundResources.Mines.Gold < EstateResourcesConsumption)
        {
            Instance.pv.RPC(nameof(GoldRefineryActionRPC), RpcTarget.All, Lands.IndexOf(goldRefinery.Land), false);
            return;
        }
        Instance.pv.RPC(nameof(GoldRefineryActionRPC), RpcTarget.All, Lands.IndexOf(goldRefinery.Land), true);
    }

    [PunRPC]
    public void GoldRefineryActionRPC(int landIndex, bool activity)
    {
        var land = Lands[landIndex];
        if (land.Estate != null && land.Estate.Type == EstateType.GoldRefinery)
        {
            if (!activity) land.Estate.IsActive = false;
            else
            {
                land.UndergroundResources.Mines.Gold = Mathf.Max(0, land.UndergroundResources.Mines.Gold - EstateResourcesConsumption);
                land.Estate.IsActive = true;
            }
        }
    }

    public static void IronSteelFactoryAction(IronSteelFactory ironSteelFactory)
    {
        if (!ironSteelFactory.IsActive) return;
        if (ironSteelFactory.Owner == null || !Utilities.PlayerIsMe(ironSteelFactory.Owner)) return;
        if (ironSteelFactory.Land.UndergroundResources.MinesAccessibility == Accessibility.Locked) return;

        if (ironSteelFactory.Land.UndergroundResources.Mines.Iron < EstateResourcesConsumption)
        {
            Instance.pv.RPC(nameof(IronSteelFactoryActionRPC), RpcTarget.All, Lands.IndexOf(ironSteelFactory.Land), false);
            return;
        }
        Instance.pv.RPC(nameof(IronSteelFactoryActionRPC), RpcTarget.All, Lands.IndexOf(ironSteelFactory.Land), true);
    }

    [PunRPC]
    public void IronSteelFactoryActionRPC(int landIndex, bool activity)
    {
        var land = Lands[landIndex];
        if (land.Estate != null && land.Estate.Type == EstateType.IronSteelFactory)
        {
            if (!activity) land.Estate.IsActive = false;
            else
            {
                land.UndergroundResources.Mines.Iron = Mathf.Max(0, land.UndergroundResources.Mines.Iron - EstateResourcesConsumption);
                land.Estate.IsActive = true;
            }
        }
    }

    public static void NuclearReactorAction(NuclearReactor nuclearReactor)
    {
        if (!nuclearReactor.IsActive) return;
        if (nuclearReactor.Owner == null || !Utilities.PlayerIsMe(nuclearReactor.Owner)) return;
        if (nuclearReactor.Land.UndergroundResources.MinesAccessibility == Accessibility.Locked) return;

        if (nuclearReactor.Land.UndergroundResources.Mines.Uranium < EstateResourcesConsumption)
        {
            Instance.pv.RPC(nameof(NuclearReactorActionRPC), RpcTarget.All, Lands.IndexOf(nuclearReactor.Land), false);
            return;
        }
        Instance.pv.RPC(nameof(NuclearReactorActionRPC), RpcTarget.All, Lands.IndexOf(nuclearReactor.Land), true);
    }

    [PunRPC]
    public void NuclearReactorActionRPC(int landIndex, bool activity)
    {
        var land = Lands[landIndex];
        if (land.Estate != null && land.Estate.Type == EstateType.NuclearReactor)
        {
            if (!activity) land.Estate.IsActive = false;
            else
            {
                land.UndergroundResources.Mines.Uranium = Mathf.Max(0, land.UndergroundResources.Mines.Uranium - EstateResourcesConsumption);
                land.Estate.IsActive = true;
            }
        }
    }
    public static void OilRefineryAction(OilRefinery oilRefinery)
    {
        if (!oilRefinery.IsActive) return;
        if (oilRefinery.Owner == null || !Utilities.PlayerIsMe(oilRefinery.Owner)) return;
        if (oilRefinery.Land.UndergroundResources.HydrocarbonResourcesAccessibility == Accessibility.Locked) return;

        if (oilRefinery.Land.UndergroundResources.HydrocarbonResources.Oil < EstateResourcesConsumption)
        {
            Instance.pv.RPC(nameof(OilRefineryActionRPC), RpcTarget.All, Lands.IndexOf(oilRefinery.Land), false);
            return;
        }
        Instance.pv.RPC(nameof(OilRefineryActionRPC), RpcTarget.All, Lands.IndexOf(oilRefinery.Land), true);
    }

    [PunRPC]
    public void OilRefineryActionRPC(int landIndex, bool activity)
    {
        var land = Lands[landIndex];
        if (land.Estate != null && land.Estate.Type == EstateType.OilRefinery)
        {
            if (!activity) land.Estate.IsActive = false;
            else
            {
                land.UndergroundResources.HydrocarbonResources.Oil = Mathf.Max(0, land.UndergroundResources.HydrocarbonResources.Oil - EstateResourcesConsumption);
                land.Estate.IsActive = true;
            }
        }
    }

    public static void ThermalReactorAction(ThermalReactor thermalReactor)
    {
        if (!thermalReactor.IsActive) return;
        if (thermalReactor.Owner == null || !Utilities.PlayerIsMe(thermalReactor.Owner)) return;
        if (thermalReactor.Land.UndergroundResources.MinesAccessibility != Accessibility.Locked)
        {
            if (thermalReactor.Land.UndergroundResources.Mines.Coal < EstateResourcesConsumption)
            {
                Instance.pv.RPC(nameof(ThermalReactorActionRPC), RpcTarget.All, Lands.IndexOf(thermalReactor.Land), false, true);
            }
            else
            {
                Instance.pv.RPC(nameof(ThermalReactorActionRPC), RpcTarget.All, Lands.IndexOf(thermalReactor.Land), true, true);
            }
        }
        if (thermalReactor.Land.UndergroundResources.HydrocarbonResourcesAccessibility != Accessibility.Locked)
        {
            if (thermalReactor.Land.UndergroundResources.HydrocarbonResources.NaturalGas < EstateResourcesConsumption)
            {
                Instance.pv.RPC(nameof(ThermalReactorActionRPC), RpcTarget.All, Lands.IndexOf(thermalReactor.Land), false, false);
            }
            else
            {
                Instance.pv.RPC(nameof(ThermalReactorActionRPC), RpcTarget.All, Lands.IndexOf(thermalReactor.Land), true, false);
            }
        }

    }

    [PunRPC]
    public void ThermalReactorActionRPC(int landIndex, bool activity, bool isCoal)
    {
        var land = Lands[landIndex];
        if (land.Estate != null && land.Estate.Type == EstateType.ThermalReactor)
        {
            var thermalReactor = land.Estate.ConvertTo<ThermalReactor>();
            if (isCoal)
            {
                thermalReactor.IsActiveCoal = activity;
                if (activity) land.UndergroundResources.Mines.Coal = Mathf.Max(0, land.UndergroundResources.Mines.Coal - EstateResourcesConsumption);
            }
            else
            {
                thermalReactor.IsActiveNaturalGas = activity;
                if (activity) land.UndergroundResources.HydrocarbonResources.NaturalGas = Mathf.Max(0, land.UndergroundResources.HydrocarbonResources.NaturalGas - EstateResourcesConsumption);
            }
            thermalReactor.IsActive = thermalReactor.IsActiveCoal || thermalReactor.IsActiveNaturalGas;
        }
    }

    // ========================================================================
    // 10. BORSA ÝÞLEMLERÝ
    // ========================================================================
    public static void ConvertEntity(Player player, EntityType from, EntityType to, int amount)
    {
        if (player == null || amount <= 0) return;

        // 1. ADIM: Ekranda ne yazýyorsa TAM O TUTARI hesapla
        int targetAmount = 0;

        if (from == EntityType.TL && to == EntityType.Currency)
            targetAmount = CurrencyManager.ConvertTlToCurrency(amount);

        else if (from == EntityType.TL && to == EntityType.Gold)
            targetAmount = CurrencyManager.ConvertTlToGold(amount);

        else if (from == EntityType.Currency && to == EntityType.TL)
            targetAmount = CurrencyManager.ConvertCurrencyToTl(amount);

        else if (from == EntityType.Currency && to == EntityType.Gold)
            targetAmount = CurrencyManager.ConvertCurrencyToGold(amount);

        else if (from == EntityType.Gold && to == EntityType.TL)
            targetAmount = CurrencyManager.ConvertGoldToTl(amount);

        else if (from == EntityType.Gold && to == EntityType.Currency)
            targetAmount = CurrencyManager.ConvertGoldToCurrency(amount);

        if (targetAmount <= 0) return;

        // 2. ADIM: Kaynak bakiyeyi düþ (Eksiye düþmeyi önleyerek)
        if (from == EntityType.TL) player.Entities.Tl -= amount;
        else if (from == EntityType.Currency) player.Entities.Currency -= amount;
        else if (from == EntityType.Gold) player.Entities.Gold -= amount;

        // 3. ADIM: Hedef bakiyeyi ekle (Ekranda ne yazdýysa tam o geçer)
        if (to == EntityType.TL) player.Entities.Tl += targetAmount;
        else if (to == EntityType.Currency) player.Entities.Currency += targetAmount;
        else if (to == EntityType.Gold) player.Entities.Gold += targetAmount;

        // 4. ADIM: Ýþlem bitti, piyasa kurunu þimdi güncelle
        var fromTL = amount;
        if (from == EntityType.Currency) fromTL = CurrencyManager.ConvertCurrencyToTl(amount, false);
        else if (from == EntityType.Gold) fromTL = CurrencyManager.ConvertGoldToTl(amount, false);

        MarketManager.Instance.ApplyTransactionImpact(from, to, fromTL);
        Utilities.Notification(NotificationType.ConvertEntity);
        SaveLastTransaction(player.Name, player.Name, fromTL, TransactionType.ConvertEntity);
        UIManager.Instance.RefreshUI();

    }

    public static void ExecuteBorrowTransfer(string lenderName, string borrowerName, int amount)
    {
        Player lender = PlayerList.First(p => p.Name == lenderName);
        if (!PlayerCanPay(lender, amount))
        {
            Utilities.Notification(NotificationType.PaymentFailedInsufficientFunds);
            return;
        }
        Instance.pv.RPC(nameof(ExecuteBorrowTransferRPC), RpcTarget.All, lenderName, borrowerName, amount);
    }

    [PunRPC]
    public void ExecuteBorrowTransferRPC(string lenderName, string borrowerName, int amount)
    {
        Player lender = PlayerList.First(p => p.Name == lenderName);
        Player borrower = PlayerList.First(p => p.Name == borrowerName);

        lender.Entities.Tl -= amount;
        borrower.Entities.Tl += amount;

        if (Utilities.PlayerIsMe(lender)) Utilities.EntityNotification(EntityType.TL, -amount);
        else if (Utilities.PlayerIsMe(borrower)) Utilities.EntityNotification(EntityType.TL, amount);

        UIManager.Instance.AddToLoanBook(lender, borrower, amount);

        Utilities.SpecialNotification($"[BORÇ VERÝLDÝ] {lenderName}, {borrowerName}'a {amount:N0} TL borç verdi.", 3f);
        SaveLastTransaction(lenderName, borrowerName, amount, TransactionType.Borrow);
        UIManager.Instance.RefreshUI();

    }



    // ========================================================================
    // 11. GEÇMÝÞ ÝÞLEM KAYDI
    // ========================================================================
    private static void SaveLastTransaction(string fromName, string toName, int amount, TransactionType transactionType)
    {
        var text = "";
        foreach (var land in Lands)
        {
            text += $"[{land.GameObject.name}] LandValue = {BotManager.LandValue(land, Utilities.Me())}\n";
            if (land.Estate != null)
            {
                text += $"[{land.Estate.Type.ToSafeString()}] EstateValue = {BotManager.EstateValue(land.Estate, Utilities.Me())}\n";
            }
        }
        foreach (var seaport in Seaports)
        {
            text += $"[{seaport.GameObject.name}] SeaportValue = {BotManager.SeaportValue(seaport, Utilities.Me())} \n";
        }
        FileManager.SaveCustom(text);
        return;
        LastTransaction = new Transaction
        {
            FromName = fromName,
            ToName = toName,
            Amount = amount,
            TransactionType = transactionType
        };
        TransactionList.Add(LastTransaction);
        FileManager.SaveTransaction(LastTransaction);
    }
}

public enum TransactionType
{
    Pay,
    TakeMoneyFromSafe,
    TakeMoneyFromCentralBank,
    GiveMoneyToCentralBank,
    GiveMoneyToSafe,
    HandoverLand,
    HandoverEstate,
    BuildingEstate,
    SellingEstate,
    BuyLand,
    SellLand,
    BuySeaport,
    SellSeaport,
    HandoverSeaport,
    Exploration,
    TakeCurrency,
    TakeGold,
    ConvertEntity,
    Borrow,

}

public class Transaction
{
    public string FromName { get; set; }
    public string ToName { get; set; }
    public TransactionType TransactionType { get; set; }
    public int Amount { get; set; }
}