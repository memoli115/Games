using Photon.Pun;
using System;
using UnityEngine;

public enum GlobalEra
{
    DiscoveryWorld,//20
    ConstructionBoom,//20
    Famine,//20
    EnergyCrisis,//20
    Industry,//20
    FinancialFrenzy,//20
    WorldWar,//20
    GreatDepression//>>
}

public class GlobalEraManager : MonoBehaviourPunCallbacks
{
    public static GlobalEraManager Instance;
    private PhotonView pv;
    public static int EraDelta;
    public static GlobalEra CurrentEra { get; set; } = GlobalEra.ConstructionBoom;
    public static int CurrentGlobalTurn { get; set; } = 1;

    public static event Action<GlobalEra> OnEraChanged;

    void Awake()
    {
        if (Instance == null) Instance = this;
        pv = GetComponent<PhotonView>();
    }


    public void CheckEraChange()
    {
        // Sadece MasterClient çaðýn deðiþip deðiþmediðini kontrol eder
        if (!PhotonNetwork.IsMasterClient) return;

        GlobalEra newEra = CurrentEra;

        if (CurrentGlobalTurn <= 10) newEra = GlobalEra.DiscoveryWorld;
        else if (CurrentGlobalTurn <= EraDelta + 10) newEra = GlobalEra.ConstructionBoom;
        else if (CurrentGlobalTurn <= EraDelta * 2 + 10) newEra = GlobalEra.Famine;
        else if (CurrentGlobalTurn <= EraDelta * 3 + 10) newEra = GlobalEra.EnergyCrisis;
        else if (CurrentGlobalTurn <= EraDelta * 4 + 10) newEra = GlobalEra.Industry;
        else if (CurrentGlobalTurn <= EraDelta * 5 + 10) newEra = GlobalEra.FinancialFrenzy;
        else if (CurrentGlobalTurn <= EraDelta * 6 + 10) newEra = GlobalEra.WorldWar;
        else newEra = GlobalEra.GreatDepression;

        // Eðer gerçekten yeni bir çaða girdiysek herkese duyur:
        if (newEra != CurrentEra)
        {
            pv.RPC(nameof(SyncEraChangeRPC), RpcTarget.All, (int)newEra);
        }
    }

    [PunRPC]
    public void SyncEraChangeRPC(int eraIndex)
    {
        CurrentEra = (GlobalEra)eraIndex;
        Debug.Log($"<color=green>[YENÝ ÇAÐ BAÞLADI]</color> {CurrentEra}!");
        ShowEraAnnouncementUI(CurrentEra);
    }

    private void ShowEraAnnouncementUI(GlobalEra era)
    {
        string title = "";
        string desc = "";
        Color color = new Color(0.28f, 0.69f, 0.84f);

        switch (era)
        {
            case GlobalEra.ConstructionBoom:
                title = "ÝNÞAAT VE BÜYÜME!";
                desc = "Her köþe baþýnda bir þantiye var! Mülk inþa bedelleri %20 azaldý!";
                break;
            case GlobalEra.Famine:
                title = "KITLIK!";
                desc = "Dünya genelinde kuraklýk ve kýtlýk! Tarým Arazisi kiralarý %30 arttý!";
                color = new Color(0.72f, 0.53f, 0.04f);
                break;
            case GlobalEra.EnergyCrisis:
                title = "KÜRESEL ENERJÝ KRÝZÝ!";
                desc = "Elektrik ve akaryakýt fiyatlarý tavan yaptý! Termik Santral, Nükleer Santral ve Petrol Rafinerisi kiralarý %35 arttý!";
                color = new Color(0.84f, 0.11f, 0.22f);
                break;
            case GlobalEra.Industry:
                title = "SANAYÝ DEVRÝMÝ!";
                desc = "Fabrikalar seri üretime geçti! Demir-Çelik Fabrikasý ve Gübre Fabrikasý kiralarý %40 arttý!";
                color = new Color(0.41f, 0.45f, 0.53f);
                break;
            case GlobalEra.FinancialFrenzy:
                title = "FÝNANS VE BORSA ÇILGINLIÐI!";
                desc = "Piyasalar alev aldý! Finans Merkezi ve Banka Þubesi kiralarý %45 arttý!";
                color = new Color(0.35f, 0.86f, 0f);
                break;
            case GlobalEra.WorldWar:
                title = "DÜNYA SAVAÞI!";
                desc = "Savaþ sýrasýnda gýda ihtiyacý ve güvenli liman altýn ciddi önem kazandý! Tarým Arazisi ve Altýn Rafinerisi kiralarý %50 arttý!";
                color = new Color(0.7f, 0.11f, 0.17f);
                break;
            case GlobalEra.GreatDepression:
                title = "BÜYÜK BUHRAN!";
                desc = "Acýmasýz rekabet! Tahtadaki TÜM KÝRALAR %50 arttý! Zayýflar elenecek!";
                color = new Color(0f, 0f, 0f);
                break;
        }

        // Eðer bir duyuru panelin varsa:
        UIManager.Instance.ShowAnnouncementPanel(title, desc, color);
    }

    // ========================================================
    // KÝRALARA ÇAÐ ETKÝSÝ UYGULAYAN YARDIMCI METOT
    // ========================================================
    public static int ApplyEraRentModifier(EstateType type, int rent)
    {
        switch (CurrentEra)
        {
            case GlobalEra.Famine:
                if (type is EstateType.ArgiculturalLand)
                    return (int)(rent * 1.30f);
                break;

            case GlobalEra.EnergyCrisis:
                if (type is EstateType.ThermalReactor or EstateType.NuclearReactor or EstateType.OilRefinery)
                    return (int)(rent * 1.35f);
                break;

            case GlobalEra.Industry:
                if (type is EstateType.IronSteelFactory or EstateType.FertilizerFactory)
                    return (int)(rent * 1.40f);
                break;

            case GlobalEra.FinancialFrenzy:
                if (type is EstateType.FinancialCenter or EstateType.BankBranch)
                    return (int)(rent * 1.40f);
                break;

            case GlobalEra.WorldWar:
                if (type is EstateType.ArgiculturalLand or EstateType.GoldRefinery)
                    return (int)(rent * 1.40f);
                break;

            case GlobalEra.GreatDepression:
                return (int)(rent * 1.50f);
        }

        return rent;
    }
}