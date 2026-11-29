using Photon.Pun;
using UnityEngine;
using System;

public class MarketManager : MonoBehaviourPunCallbacks
{
    public static MarketManager Instance;
    private PhotonView pv;

    private float minCurrency = 15f;
    private float maxCurrency = 60f;
    private float minGold = 1500f;
    private float maxGold = 5000f;

    public static event Action OnMarketUpdated;
    // MarketManager.cs içine:

    // Kurlarýn normal denge tabaný (Bu seviyenin altýna indikçe piyasa yukarý teper):
    private const float BaseCurrencyFloor = 28f;
    private const float BaseGoldFloor = 2390f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        pv = GetComponent<PhotonView>();
    }

    // ========================================================
    // 1. DÖVÝZ/ALTIN ÝÞLEMÝ YAPILDIÐINDA (Artýk 2. Oyuncu da Çalýþtýrabilir!)
    // ========================================================
    public void ApplyTransactionImpact(EntityType from, EntityType to, int amountInTL)
    {
        // ARTIK MasterClient ÞARTI YOK! Kim iþlem yaparsa piyasa etkilensin:
        if (amountInTL <= 0) amountInTL = 10000;

        float impactPercent = Mathf.Sqrt(amountInTL) * 0.007f;
        impactPercent = Mathf.Clamp(impactPercent, 1.0f, 15.0f);

        float cur = CurrencyManager.TlToCurrency;
        float gold = CurrencyManager.TlToGold;

        if (from == EntityType.TL && to == EntityType.Currency)
            cur *= (1f + (impactPercent / 100f));
        else if (from == EntityType.Currency && to == EntityType.TL)
            cur *= (1f - (impactPercent / 100f));
        else if (from == EntityType.TL && to == EntityType.Gold)
            gold *= (1f + (impactPercent / 100f));
        else if (from == EntityType.Gold && to == EntityType.TL)
            gold *= (1f - (impactPercent / 100f));

        cur = Mathf.Clamp(cur, minCurrency, maxCurrency);
        gold = Mathf.Clamp(gold, minGold, maxGold);

        // Herkese kendi PhotonView'ýmýz üzerinden haber veriyoruz:
        pv.RPC(nameof(SyncMarketRatesRPC), RpcTarget.All, cur, gold);
    }

    // ========================================================
    // 2. ÞANS/PÝYANGO KARTLARI ÝÇÝN KOLAY KULLANIM FONKSÝYONU
    // ========================================================
    public void MultiplyRates(float curMultiplier, float goldMultiplier)
    {
        float newCur = CurrencyManager.TlToCurrency * curMultiplier;
        float newGold = CurrencyManager.TlToGold * goldMultiplier;

        newCur = Mathf.Clamp(newCur, minCurrency, maxCurrency);
        newGold = Mathf.Clamp(newGold, minGold, maxGold);

        // RPC doðrudan MarketManager üzerinden gidecek:
        pv.RPC(nameof(SyncMarketRatesRPC), RpcTarget.All, newCur, newGold);
    }

    // ========================================================
    // 3. HER OYUNCUDA KURLARI GÜNCELLEYEN TEK MERKEZ
    // ========================================================
    [PunRPC]
    public void SyncMarketRatesRPC(float newCurrency, float newGold)
    {
        CurrencyManager.TlToCurrency = newCurrency;
        CurrencyManager.TlToGold = newGold;

        Debug.Log($"[BORSA GÜNCELLENDÝ] Döviz: {newCurrency:N2} | Altýn: {newGold:N2}");
        OnMarketUpdated?.Invoke();
    }
    public void CheckMarketRebound()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        float cur = CurrencyManager.TlToCurrency;
        float gold = CurrencyManager.TlToGold;
        bool hasRebound = false;
        string newsMessage = "";

        // Varsayýlan tabanlar ve zýplama oranlarý
        float curFloor = 30f;
        float goldFloor = 2500f;
        float curJumpMin = 3f, curJumpMax = 6f;
        float goldJumpMin = 3f, goldJumpMax = 6f;

        // ========================================================
        // 7 ÇAÐIN ÖZEL EKONOMÝK ÞARTLARI:
        // ========================================================
        switch (GlobalEraManager.CurrentEra)
        {
            // 1. ÇAÐ (Tur 1-20): ÝNÞAAT VE KALKINMA - Sakin ve ucuz piyasa
            case GlobalEra.ConstructionBoom:
                curFloor = 28f;
                goldFloor = 2400f;
                break;

            // 2. ÇAÐ (Tur 21-40): KITLIK - Hammadde fiyatlarý ýsýnýr
            case GlobalEra.Famine:
                curFloor = 30f;
                goldFloor = 2500f;
                break;

            // 3. ÇAÐ (Tur 41-60): ENERJÝ KRÝZÝ - Akaryakýt/Gaz fýrlar, Dolar uçar!
            case GlobalEra.EnergyCrisis:
                curFloor = 33f; // Dolar 36 TL altýna kolay inemez!
                curJumpMin = 3f; curJumpMax = 6f;
                newsMessage = "Enerji Krizi! Akaryakýt ithalatý yüzünden Dolar fýrladý!";
                break;

            // 4. ÇAÐ (Tur 61-80): SANAYÝ DEVRÝMÝ - Üretim artar, döviz dengelenir
            case GlobalEra.Industry:
                curFloor = 36f;
                goldFloor = 2500f;
                break;

            // 5. ÇAÐ (Tur 81-100): FÝNANS VE BORSA ÇILGINLIÐI - Ralli dönemi!
            case GlobalEra.FinancialFrenzy:
                curFloor = 40f; // Dolar tabaný artýk 40 TL!
                curJumpMin = 7f; curJumpMax = 11f;
                newsMessage = "Borsa Rallisi! Spekülatörler piyasayý süpürdü, Dolar týrmanýyor!";
                break;

            // 6. ÇAÐ (Tur 101-120): DÜNYA SAVAÞI - Güvenli liman ALTIN PATLAMASI!
            case GlobalEra.WorldWar:
                goldFloor = 3300f; // Savaþta Altýn 3.500 TL altýna ASLA düþmez!
                goldJumpMin = 8f; goldJumpMax = 16f;
                newsMessage = "Savaþ Alarmý! Kaðýt paraya güven bitti, yatýrýmcýlar ALTINA hücum etti!";
                break;

            // 7. ÇAÐ (Tur 121+): BÜYÜK BUHRAN (SON SAVAÞ) - Hiperenflasyon!
            case GlobalEra.GreatDepression:
                curFloor = 45f;   // Dolar 48 TL altýna düþemez!
                goldFloor = 4200f; // Altýn 4.200 TL altýna düþemez!
                curJumpMin = 10f; curJumpMax = 20f;
                goldJumpMin = 10f; goldJumpMax = 20f;
                newsMessage = "Büyük Buhran! Para pul oldu, kurlar tavan seviyesine vurdu!";
                break;
        }

        // ========================================================
        // TABAN KONTROLLERÝ VE OTOMATÝK ZIPLAMA:
        // ========================================================
        if (cur < curFloor)
        {
            float jump = UnityEngine.Random.Range(curJumpMin, curJumpMax);
            cur *= (1f + (jump / 100f));
            hasRebound = true;
            // Dolar zýpladýysa haber ekle:
            newsMessage += $"Dolar dipten tepti +%{jump:F1}! ";
        }

        if (gold < goldFloor)
        {
            float jump = UnityEngine.Random.Range(goldJumpMin, goldJumpMax);
            gold *= (1f + (jump / 100f));
            hasRebound = true;
            // Altýn zýpladýysa haber ekle:
            newsMessage += $"Altýna hücum baþladý +%{jump:F1}! ";
        }

        // ========================================================
        // HERKESE DUYUR (ARTIK ASLA BOÞ KALMAZ):
        // ========================================================
        if (hasRebound)
        {
            cur = Mathf.Clamp(cur, minCurrency, maxCurrency);
            gold = Mathf.Clamp(gold, minGold, maxGold);

            // Kurlarý eþitle
            pv.RPC(nameof(SyncMarketRatesRPC), RpcTarget.All, cur, gold);

            // Haberi tüm oyuncularýn ekranýna fýrlat:
            pv.RPC(nameof(BroadcastMarketNewsRPC), RpcTarget.All, newsMessage.Trim());

            Debug.Log("<color=green>[HABER GÖNDERÝLDÝ]</color> " + newsMessage);
        }
    }

    [PunRPC]
    public void BroadcastMarketNewsRPC(string msg)
    {
        Utilities.SpecialNotification("<color=green>[PÝYASA HABERÝ]: </color>" + msg, 4.5f);
    }
}