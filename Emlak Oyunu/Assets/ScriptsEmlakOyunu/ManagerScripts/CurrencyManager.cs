using Photon.Realtime;
using System;
using UnityEngine;

public class CurrencyManager:MonoBehaviour
{
    // ========================================================
    // AYARLAR: KURLAR VE KOMÝSYON ORANI
    // ========================================================
    public static float TlToGold { get; set; }
    public static float TlToCurrency { get; set; }

    // TEK BÝR YERDEN KOMÝSYON: %3 (0.03f). Ýstediðin zaman buradan deðiþtir!
    public static float CommissionRate { get; set; }

    private void Update()
    {
        
    }

    // ========================================================
    // 6 ANA DÖNÜÞÜM FONKSÝYONU (Komisyon Otomatik Kesilir)
    // ========================================================

    // 1. TL -> Altýn
    public static int ConvertTlToGold(int amount, bool applyCommission = true)
    {
        if (amount <= 0 || TlToGold <= 0) return 0;
        float activeCommission = SynergyManager.HasZeroCommissionSynergy(Utilities.Me()) ? 0f : CommissionRate;
        double net = applyCommission ? amount * (1f - activeCommission) : amount;
        double raw = net / TlToGold;
        long floored = (long)Math.Floor(raw);
        return (int)Math.Clamp(floored, 0, int.MaxValue);
    }

    // 2. TL -> Döviz
    public static int ConvertTlToCurrency(int amount, bool applyCommission = true)
    {
        if (amount <= 0 || TlToCurrency <= 0) return 0;

        float activeCommission = SynergyManager.HasZeroCommissionSynergy(Utilities.Me()) ? 0f : CommissionRate;
        double net = applyCommission ? amount * (1f - activeCommission) : amount;
        double raw = net / TlToCurrency;
        long floored = (long)Math.Floor(raw);
        return (int)Math.Clamp(floored, 0, int.MaxValue);
    }

    // 3. Altýn -> TL
    public static int ConvertGoldToTl(int amount, bool applyCommission = true)
    {
        if (amount <= 0 || TlToGold <= 0) return 0;

        float activeCommission = SynergyManager.HasZeroCommissionSynergy(Utilities.Me()) ? 0f : CommissionRate;
        double net = applyCommission ? amount * (1f - activeCommission) : amount;
        double raw = net * TlToGold;
        long floored = (long)Math.Floor(raw);
        return (int)Math.Clamp(floored, 0, int.MaxValue);
    }

    // 4. Döviz -> TL
    public static int ConvertCurrencyToTl(int amount, bool applyCommission = true)
    {
        if (amount <= 0 || TlToCurrency <= 0) return 0;

        float activeCommission = SynergyManager.HasZeroCommissionSynergy(Utilities.Me()) ? 0f : CommissionRate;
        double net = applyCommission ? amount * (1f - activeCommission) : amount;
        double raw = net * TlToCurrency;
        long floored = (long)Math.Floor(raw);
        return (int)Math.Clamp(floored, 0, int.MaxValue);
    }

    // 5. Döviz -> Altýn
    public static int ConvertCurrencyToGold(int amount, bool applyCommission = true)
    {
        if (amount <= 0 || TlToCurrency <= 0 || TlToGold <= 0) return 0;

        float activeCommission = SynergyManager.HasZeroCommissionSynergy(Utilities.Me()) ? 0f : CommissionRate;
        double net = applyCommission ? amount * (1f - activeCommission) : amount;
        double tlKarsiligi = net * TlToCurrency;
        double raw = tlKarsiligi / TlToGold;
        long floored = (long)Math.Floor(raw);
        return (int)Math.Clamp(floored, 0, int.MaxValue);
    }

    // 6. Altýn -> Döviz
    public static int ConvertGoldToCurrency(int amount, bool applyCommission = true)
    {
        if (amount <= 0 || TlToGold <= 0 || TlToCurrency <= 0) return 0;

        float activeCommission = SynergyManager.HasZeroCommissionSynergy(Utilities.Me()) ? 0f : CommissionRate;
        double net = applyCommission ? amount * (1f - activeCommission) : amount;
        double tlKarsiligi = net * TlToGold;
        double raw = tlKarsiligi / TlToCurrency;
        long floored = (long)Math.Floor(raw);
        return (int)Math.Clamp(floored, 0, int.MaxValue);
    }


    // ========================================================
    // PLAYER DÖNÜÞÜMLERÝ
    // ========================================================
    //public static int ConvertTlToGold(Player player) => ConvertTlToGold(player.Entities.Tl);
    //public static int ConvertTlToCurrency(Player player) => ConvertTlToCurrency(player.Entities.Tl);
    //public static int ConvertGoldToTl(Player player) => ConvertGoldToTl(player.Entities.Gold);
    //public static int ConvertCurrencyToTl(Player player) => ConvertCurrencyToTl(player.Entities.Currency);
    //public static int ConvertCurrencyToGold(Player player) => ConvertCurrencyToGold(player.Entities.Currency);
    //public static int ConvertGoldToCurrency(Player player) => ConvertGoldToCurrency(player.Entities.Gold);
}