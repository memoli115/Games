using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class Utilities
{
    public static Dictionary<NotificationType, (string message, float time)> NotificationDictionary = new()
    {
        { NotificationType.PaymentCommit, ("Ödeme gerçekleþti.", 1.5f) },
        { NotificationType.TakeMoneyFromSafe, ("Kasadan para alýndý.", 1.5f) },
        { NotificationType.GiveMoneyToCentralBank, ("Merkez Bankasýna ödeme yapýldý.", 2f) },
        { NotificationType.PaymentFailedInsufficientFunds, ("Yetersiz bakiye nedeniyle ödeme baþarýsýz oldu.", 2.5f) },
        { NotificationType.CollectingCommit, ("Tahsilat yapýldý.", 1.5f) },
        { NotificationType.NightProfittering, ("Gece Vurgunu!", 1.5f) },
        { NotificationType.Chance, ("Þans!", 1f) },
        { NotificationType.Lottery, ("Piyango!", 1f) },
        { NotificationType.BuildingSuccess, ("Ýnþa iþlemi tamamlandý.", 2f) },
        { NotificationType.BuildingFailed, ("Ýnþa iþlemi baþarýsýz.", 2f) },
        { NotificationType.SellingSuccess, ("Mülk kasaya satýldý.", 2f) },
        { NotificationType.HandoverSuccess, ("Devir teslim iþlemi tamamlandý.", 2f) },
        { NotificationType.HandoverFailed, ("Devir teslim iþlemi baþarýsýz.", 2f) },
        { NotificationType.LandHasEstate, ("Üzerinde mülk olan araziler satýlamaz.", 2f) },
        { NotificationType.ExplorationSuccess, ("Keþif çalýþmalarý tamamlandý.", 2f) },
        { NotificationType.ExplorationFailed, ("Keþif çalýþmalarý baþarýsýz.", 2f) },
        { NotificationType.OfferSent, ("Bir teklif var!", 2f) },
        { NotificationType.OfferRejected, ("Teklif reddedildi.", 2f) },
        { NotificationType.ConvertEntity, ("Borsa iþlemi tamamlandý.", 2f) },
        { NotificationType.SynergyArgo, ("[SÝNERJÝ] Toprak Karteli!", 2f) },
        { NotificationType.SynergyHeavyIndustry, ("[SÝNERJÝ] Aðýr Sanayi Aðý!", 2f) },
        { NotificationType.SynergyOilExport, ("[SÝNERJÝ] Petrol Ýhracatý!", 2f) },
        { NotificationType.SynergyEnergyMonopoly, ("[SÝNERJÝ] Enerji Tekeli!", 2f) },
        { NotificationType.SynergyZeroCommission, ("[SÝNERJÝ] Sýfýr Komisyon!", 2f) },
        { NotificationType.SynergyGoldStandard, ("[SÝNERJÝ] Sarý Borsa!", 2f) },
    };

    public static void SpecialNotification(string message, float lifeTime)
    {
        UIManager.Instance.ShowNotification(message, lifeTime);
    }
    public static void Notification(NotificationType notificationType)
    {
        ShowNotification(NotificationDictionary[notificationType]);
    }

    private static void ShowNotification((string message, float time) notification)
    {
        UIManager.Instance.ShowNotification(notification.message, notification.time);
    }

    public static void EntityNotification(EntityType entityType, int amount)
    {
        var lifeTime = 5.0f;
        switch (entityType)
        {
            case EntityType.TL: UIManager.Instance.ShowNotificationEntity(amount.ToString("N0", new CultureInfo("tr-TR")), lifeTime, EntityType.TL); break;
            case EntityType.Currency: UIManager.Instance.ShowNotificationEntity(amount.ToString("N0", new CultureInfo("tr-TR")), lifeTime, EntityType.Currency); break;
            case EntityType.Gold: UIManager.Instance.ShowNotificationEntity(amount.ToString("N0", new CultureInfo("tr-TR")), lifeTime, EntityType.Gold); break;
        }
    }

    public static void DieAndMove()
    {
        var dieManager = DieManager.Instance;
        dieManager.DieAndAction(() =>
        {
            MovementManager.Instance.Move(AccessUtility.TurnedOnPlayer, dieManager.DIE1 + dieManager.DIE2, AccessUtility.DefaultStepDelay);
        });
    }
    // 1. "Ben Kimim?" (Sadece kendi ActorNumber'ýna sahip olaný bulur):
    public static Player Me()
    {
        return AccessUtility.PlayerList.FirstOrDefault(p => p.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber);
    }

    // 2. "Bu Oyuncu Ben Miyim?":
    public static bool PlayerIsMe(Player player)
    {
        if (player == null || PhotonNetwork.LocalPlayer == null) return false;
        return player.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber;
    }
    public static bool IsMy(Land land) => land.Owner != null && PlayerIsMe(land.Owner);
    public static bool IsMy(Seaport seaport) => seaport.Owner != null && PlayerIsMe(seaport.Owner);
    public static bool IsMy(IEstate estate) => estate != null && estate.Owner != null && PlayerIsMe(estate.Owner);

    public static void ShowDoubleCheck(GameObject doubleCheck, Action actionNo, Action actionYes, string question = "Are you sure ?")
    {
        doubleCheck.SetActive(true);
        var dct = doubleCheck.transform;

        dct.GetChild(0).GetComponent<TextMeshProUGUI>().text = question;

        dct.GetChild(1).GetComponent<Button>().onClick.RemoveAllListeners();
        dct.GetChild(1).GetComponent<Button>().onClick.AddListener(() =>
        {
            doubleCheck.SetActive(false);
            actionNo.Invoke();
            dct.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Are you sure ?";
        });

        dct.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
        dct.GetChild(2).GetComponent<Button>().onClick.AddListener(() =>
        {
            doubleCheck.SetActive(false);
            actionYes.Invoke();
            dct.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Are you sure ?";
        });
    }
    public static void EndTurn()
    {
        // Sadece sýrasý olan oyuncu sýrayý sonlandýrabilir
        if (!PlayerIsMe(AccessUtility.TurnedOnPlayer)) return;

        // KONTROL: Oyuncunun hareket zarý ÇÝFT miydi? (CoupleDieCount > 0 ise çift atmýþtýr)
        if (DieManager.Instance.CoupleDieCount > 0 && DieManager.Instance.CoupleDieCount < 3)
        {
            // ÇÝFT ATMIÞ! Þans veya piyangoya bassa bile sýra onda kalýr.
            // Zar atma butonunu tekrar aktif et:
            if (UIManager.Instance != null && UIManager.Instance.btnPlayDie != null)
            {
                UIManager.Instance.btnPlayDie.interactable = true;
            }
        }
        else
        {
            // Tek attýysa veya 3 kez çift atýp cezaevine gittiyse sýrayý diðer oyuncuya devret:
            DieManager.Instance.CoupleDieCount = 0;
            TurnManager.Instance.SwitchTurn();
        }
    }
    public static Color GetPieceColor(int pieceIndex)
    {
        return pieceIndex switch
        {
            0 => Color.red,
            1 => Color.blue,
            2 => Color.green,
            3 => Color.yellow,
            4 => Color.pink,
            5 => Color.purple,
            6 => Color.cyan,
            7 => Color.brown,
            8 => Color.white,
            _ => Color.black
        };
    }

}

public enum NotificationType
{
    PaymentCommit,
    TakeMoneyFromSafe,
    GiveMoneyToCentralBank,
    PaymentFailedInsufficientFunds,
    CollectingCommit,
    NightProfittering,
    Chance,
    Lottery,
    BuildingSuccess,
    BuildingFailed,
    SellingSuccess,
    HandoverSuccess,
    HandoverFailed,
    LandHasEstate,
    ExplorationSuccess,
    ExplorationFailed,
    OfferSent,
    OfferRejected,
    ConvertEntity,
    SynergyArgo,
    SynergyHeavyIndustry,
    SynergyOilExport,
    SynergyEnergyMonopoly,
    SynergyZeroCommission,
    SynergyGoldStandard,

}

public enum EntityType
{
    TL,
    Currency,
    Gold
}