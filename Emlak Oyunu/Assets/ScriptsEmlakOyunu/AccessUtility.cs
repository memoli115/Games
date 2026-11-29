using System;
using System.Collections.Generic;
using UnityEngine;

public static class AccessUtility
{
    public static GameMode GameMode { get; set; }
    public static bool Collect3Colors { get; set; }
    public static bool SurprizeStarting { get; set; }
    public static bool VibrationEnabled { get; set; }
    public static int BankruptBrink { get; set; }
    public static int RichesCalculationTour { get; set; }
    public static int RichesBrink { get; set; }
    public static int PassToStartMoney { get; set; }
    public static int TaxToCentralBankMoney { get; set; }
    public static int TaxDieToCentralBankMoney { get; set; }
    public static int DisputedTerritoryMultiplier { get; set; }
    public static int BankBranchMaxCurrency { get; set; }
    public static int FinancialCenterMaxCurrency { get; set; }
    public static int GoldRefineryMaxGold { get; set; }
    public static string CentralBankName = "Merkez Bankasý";
    public static string SafeName = "Kasa";
    public static List<IPlane> Planes;
    public static List<Land> Lands;
    public static List<Seaport> Seaports;
    public static List<Player> PlayerList;
    public static List<Transaction> TransactionList;

    public static List<GameObject> EstatePrefabList;

    public static List<Color> ColorList;
    public static Color EmptyColor;

    public static List<Color> LandColorList;

    public static int EstateResourcesConsumption = 1;

    public static List<GameObject> PiecePrefabList;

    public static GameObject AgriculturalLandPrefab;
    public static GameObject BankBranchPrefab;
    public static GameObject ComplexPrefab;
    public static GameObject FertilizerFactoryPrefab;
    public static GameObject FinancialCenterPrefab;
    public static GameObject GoldRefineryPrefab;
    public static GameObject IronSteelFactoryPrefab;
    public static GameObject NuclearReactorPrefab;
    public static GameObject OilRefineryPrefab;
    public static GameObject ThermalReactorPrefab;


    public static List<string> LandNames = new();

    public static Material EmptyLandMaterial;
    public static Material BordoMaterial;
    public static Material GoldMaterial;
    public static Material BlueMaterial;
    public static Material RedMaterial;
    public static Material GreenMaterial;
    public static Material TurkuazMaterial;
    public static Material SilverMaterial;

    public static Entities StartingEntities;
    public static List<Land> EmptyLandList;
    public static List<Land> ConstLandList;

    public static float DefaultStepDelay;
    public static float FastStepDelay;

    public static Dictionary<Type, (int BuildingCost, int SellingCost)> EstateCosts = new()
    {
        { typeof(ArgiculturalLand), (50000, 25000) },
        { typeof(BankBranch), (60000, 30000) },
        { typeof(Complex), (40000, 20000) },
        { typeof(FertilizerFactory), (80000, 40000) },
        { typeof(FinancialCenter), (800000, 400000) },
        { typeof(GoldRefinery), (140000, 70000) },
        { typeof(IronSteelFactory), (100000, 50000) },
        { typeof(NuclearReactor), (300000, 150000) },
        { typeof(OilRefinery), (160000, 80000) },
        { typeof(ThermalReactor), (200000, 100000) }
    };

    public static Dictionary<EstateType, (int BuildingCost, int SellingCost)> EstateCostsByEnum = new()
    {
        { EstateType.ArgiculturalLand, (50000, 25000) },
        { EstateType.BankBranch, (60000, 30000) },
        { EstateType.Complex, (40000, 20000) },
        { EstateType.FertilizerFactory, (80000, 40000) },
        { EstateType.FinancialCenter, (800000, 400000) },
        { EstateType.GoldRefinery, (140000, 70000) },
        { EstateType.IronSteelFactory, (100000, 50000) },
        { EstateType.NuclearReactor, (300000, 150000) },
        { EstateType.OilRefinery, (160000, 80000) },
        { EstateType.ThermalReactor, (200000, 100000) }
    };

    public static Dictionary<EstateType, string> EstateNamesByEnum = new()
    {
        { EstateType.ArgiculturalLand, "Tarým Arazisi" },
        { EstateType.BankBranch, "Banka Þubesi" },
        { EstateType.Complex, "Site" },
        { EstateType.FertilizerFactory, "Gübre Fabrikasý" },
        { EstateType.FinancialCenter, "Finans Merkezi" },
        { EstateType.GoldRefinery, "Altýn Rafinerisi" },
        { EstateType.IronSteelFactory, "Demir-Çelik Fabrikasý" },
        { EstateType.NuclearReactor, "Nükleer Santral" },
        { EstateType.OilRefinery, "Petrol Rafinerisi" },
        { EstateType.ThermalReactor, "Termik Santral" }
    };

    public static Dictionary<EstateType, Type> EstateTypesByEnum = new()
    {
        { EstateType.ArgiculturalLand, typeof(ArgiculturalLand) },
        { EstateType.BankBranch, typeof(BankBranch) },
        { EstateType.Complex, typeof(Complex) },
        { EstateType.FertilizerFactory, typeof(FertilizerFactory) },
        { EstateType.FinancialCenter, typeof(FinancialCenter) },
        { EstateType.GoldRefinery, typeof(GoldRefinery) },
        { EstateType.IronSteelFactory, typeof(IronSteelFactory) },
        { EstateType.NuclearReactor, typeof(NuclearReactor) },
        { EstateType.OilRefinery, typeof(OilRefinery) },
        { EstateType.ThermalReactor, typeof(ThermalReactor) }
    };

    public static List<Card> ChanceCards;
    public static List<Card> LotteryCards;
    public static List<int> LandRandomList;
    public static List<int> SeaportRandomList;

    public static (Color ChanceCardBG, Color LotterCardBG) CardBGColors { get; set; }
    public static (int BuyingCost, int SellingCost, int RentCost) SeaportCost { get; set; }

    public static (int DrillingCost, int HydrocarbonReserveExplorationCost, int MineExplorationActivityCost)
        DiscoveryCosts
    { get; set; }

    public static (int water, int oil, int ngas, int coal, int gold, int iron, int pspt, int uran) UndergroundResourcesRarities { get; set; }
    public static (int water, int oil, int ngas, int coal, int gold, int iron, int pspt, int uran) UndergroundResourcesRaritiesDefault = (3, 11, 7, 6, 13, 8, 7, 22);

    public static Player TurnedOnPlayer { get; set; }
    public static int CentralBank { get; set; }

    #region PossibleValues

    public static int[] OilPossibleValues =
    {
        0,
        5,
        10,
        15, 15,
        20, 20,
        25, 25, 25,
        30, 30, 30,
        40, 40, 40,
        45, 45, 45, 45,
        50, 50, 50, 50,
        55, 55, 55, 55,
        60, 60, 60, 60,60,
        65, 65, 65, 65, 65,
        70, 70, 70,
        75, 75,
        80, 80,
        85,
        90,
        95,
        100
    };

    public static int[] NaturalGasPossibleValues =
    {
        0,
        5,
        10,
        15,
        20, 20,
        25, 25, 25,
        30, 30, 30,
        35, 35, 35, 35,
        40, 40, 40, 40,
        50, 50, 50, 50, 50,
        55, 55, 55, 55,
        60, 60, 60, 60, 60,
        65, 65, 65, 65, 65,
        70, 70, 70, 70,
        75, 75,
        80, 80,
        85,
        90,
        95,
        100
    };

    public static int[] CoalPossibleValues =
    {
        0,
        5,
        10,
        15, 15,
        20, 20, 20,
        25, 25, 25, 25,
        30, 30, 30, 30,
        35, 35, 35, 35,
        40, 40, 40, 40, 40,
        45, 45, 45, 45, 45,
        50, 50, 50, 50, 50,
        55, 55, 55, 55, 55,
        60, 60, 60, 60,
        65, 65, 65,
        70, 70, 70,
        75, 75,
        80, 80,
        85,
        90,
        95,
        100
    };

    public static int[] GoldPossibleValues =
    {
        0,
        5,
        10, 10,
        15, 15,
        20, 20, 20,
        25, 25, 25, 25,
        30, 30, 30, 30,
        35, 35, 35, 35, 35,
        40, 40, 40, 40, 40,
        45, 45, 45, 45, 45,
        50, 50, 50, 50, 50,
        55, 55, 55, 55,
        60, 60, 60,
        65, 65, 65,
        70, 70,
        75, 75,
        80,
        85,
        90,
        95,
        100
    };

    public static int[] IronPossibleValues =
    {
        0,
        5,
        10,
        15, 15,
        20, 20, 20,
        25, 25, 25, 25,
        30, 30, 30, 30,
        35, 35, 35, 35,
        40, 40, 40, 40, 40,
        45, 45, 45, 45, 45,
        50, 50, 50, 50, 50,
        55, 55, 55, 55, 55,
        60, 60, 60, 60, 60,
        65, 65, 65, 65,
        70, 70, 70,
        75, 75, 75,
        80, 80,
        85,
        90,
        95,
        100
    };

    public static int[] PhosphatePossibleValues =
    {
        0,
        5,
        10, 10,
        15, 15,
        20, 20,
        25, 25, 25,
        30, 30, 30,
        35, 35, 35,
        40, 40, 40, 40,
        45, 45, 45, 45,
        50, 50, 50, 50, 50,
        55, 55, 55, 55, 55,
        60, 60, 60, 60, 60,
        65, 65, 65, 65,
        70, 70, 70, 70,
        75, 75, 75,
        80, 80, 80,
        85, 85,
        90,
        95,
        100
    };

    public static int[] UraniumPossibleValues =
    {
        0,
        5,
        10,
        15,
        20, 20,
        25, 25,
        30, 30,
        35, 35, 35,
        40, 40, 40,
        45, 45, 45,
        50, 50, 50, 50,
        55, 55, 55, 55, 55,
        60, 60, 60, 60,
        65, 65, 65,
        70, 70,
        75,
        80,
        90,
        100
    };

    #endregion

//    public static Dictionary<int, (int water, int oil, int ngas, int coal, int gold, int iron, int pspt, int uran)> UndergroundResourcesRaritiesByRegion = new()
//{
//    { 0, (3, 12, 14, 10, 15, 12, 8, 22) }, // Avrupa
//    { 1, (3, 7, 8, 7, 9, 6, 5, 12) },       // Asya
//    { 2, (4, 5, 6, 9, 7, 8, 6, 20) },       // Afrika
//    { 3, (5, 3, 4, 12, 10, 12, 8, 22) },    // Orta Doðu
//    { 4, (3, 10, 12, 8, 13, 9, 7, 20) },    // Balkanlar
//    { 5, (4, 12, 13, 5, 12, 4, 8, 18) },    // Ýskandinavya
//    { 6, (4, 7, 8, 6, 8, 6, 5, 15) },       // Kuzey Amerika
//    { 7, (4, 6, 8, 8, 9, 7, 6, 18) },       // Güney Amerika
//    { 8, (5, 7, 9, 12, 8, 10, 7, 22) },     // Okyanusya
//    { 9, (3, 8, 9, 6, 7, 5, 6, 14) },       // Orta Asya
//    { 10, (3, 7, 8, 5, 9, 5, 6, 13) },      // Doðu Asya
//    { 11, (4, 8, 9, 8, 10, 7, 6, 18) },     // Güney Asya
//    { 12, (4, 5, 6, 10, 9, 9, 7, 22) },     // Güneydoðu Asya
//    { 13, (2, 9, 10, 8, 11, 8, 6, 17) },     // Tüm ülkeler (varsayýlan)
//    { 14, (3, 8, 12, 5, 7, 6, 8, 15) }       // Türkiye Ýlleri
//};

    public static List<string> Europe = new() { "*TÜRKÝYE*", "ALMANYA", "FRANSA", "ÝTALYA", "ÝSPANYA", "PORTEKÝZ", "ÝNGÝLTERE", "ÝRLANDA", "ÝZLANDA", "NORVEÇ", "ÝSVEÇ", "FÝNLANDÝYA", "DANÝMARKA", "HOLLANDA", "BELÇÝKA", "ÝSVÝÇRE", "AVUSTURYA", "POLONYA", "ÇEKYA", "SLOVAKYA", "MACARÝSTAN", "ROMANYA", "BULGARÝSTAN", "YUNANÝSTAN", "ARNAVUTLUK", "SIRBÝSTAN", "HIRVATÝSTAN", "SLOVENYA", "BOSNA-HERSEK", "KARADAÐ", "KUZEY MAKEDONYA", "KOSOVA", "UKRAYNA", "MOLDOVA", "BELARUS", "LÝTVANYA", "LETONYA", "ESTONYA", "RUSYA", "LÜKSEMBURG", "LÝHTENÞTAYN", "MONAKO", "ANDORRA", "SAN MARÝNO", "VATÝKAN", "MALTA", "KIBRIS" };

    public static List<string> Asia = new() { "*TÜRKÝYE*", "RUSYA", "GÜRCÝSTAN", "ERMENÝSTAN", "AZERBAYCAN", "KAZAKÝSTAN", "ÖZBEKÝSTAN", "TÜRKMENÝSTAN", "KIRGIZÝSTAN", "TACÝKÝSTAN", "ÇÝN", "JAPONYA", "GÜNEY KORE", "KUZEY KORE", "HÝNDÝSTAN", "PAKÝSTAN", "AFGANÝSTAN", "ÝRAN", "IRAK", "SURÝYE", "ÜRDÜN", "LÜBNAN", "FÝLÝSTÝN", "SUUDÝ ARABÝSTAN", "BÝRLEÞÝK ARAP EMÝRLÝKLERÝ", "KATAR", "KUVEYT", "BAHREYN", "UMMAN", "YEMEN", "ENDONEZYA", "MALEZYA", "TAYLAND", "VÝETNAM", "FÝLÝPÝNLER", "SÝNGAPUR", "MYANMAR", "KAMBOÇYA", "LAOS", "NEPAL", "BUTAN", "BANGLADEÞ", "SRI LANKA", "MALDÝVLER", "MONGOLÝSTAN", "DOÐU TÝMOR", "BRUNEÝ", "DOÐU TÜRKÝSTAN" };

    public static List<string> Africa = new() { "MISIR", "LÝBYA", "TUNUS", "CEZAYÝR", "FAS", "ETÝYOPYA", "KENYA", "NÝJERYA", "GANA", "GÜNEY AFRÝKA", "TANZANYA", "ANGOLA", "SUDAN", "GÜNEY SUDAN", "SOMALÝ", "CÝBUTÝ", "ERÝTRE", "UGANDA", "RUANDA", "BURUNDÝ", "DEMOKRATÝK KONGO CUMHURÝYETÝ", "KONGO CUMHURÝYETÝ", "GABON", "KAMERUN", "ÇAD", "NÝJER", "MALÝ", "MORÝTANYA", "SENEGAL", "GAMBÝYA", "GÝNE", "GÝNE-BÝSSAU", "SIERRA LEONE", "LÝBERYA", "FÝLDÝÞÝ SAHÝLÝ", "TOGO", "BENÝN", "BURKÝNA FASO", "EKVATOR GÝNESÝ", "ORTA AFRÝKA CUMHURÝYETÝ", "ZAMBÝYA", "ZÝMBABVE", "MALAVÝ", "MOZAMBÝK", "NAMÝBYA", "BOTSVANA", "LESOTO", "ESVATÝNÝ", "MADAGASKAR", "MAURÝTÝUS", "SEYÞELLER", "KOMORLAR", "YEÞÝL BURUN", "SAO TOME VE PRÝNSÝPE" };

    public static List<string> MiddleEast = new() { "*TÜRKÝYE*", "ÝRAN", "IRAK", "SURÝYE", "ÜRDÜN", "LÜBNAN", "FÝLÝSTÝN", "SUUDÝ ARABÝSTAN", "BÝRLEÞÝK ARAP EMÝRLÝKLERÝ", "KATAR", "KUVEYT", "BAHREYN", "UMMAN", "YEMEN", "MISIR", "KIBRIS", "GÜRCÝSTAN", "ERMENÝSTAN", "AZERBAYCAN", "AFGANÝSTAN", "PAKÝSTAN", "LÝBYA", "TUNUS", "SUDAN", "YUNANÝSTAN" };

    public static List<string> Balkans = new() { "ARNAVUTLUK", "BOSNA-HERSEK", "BULGARÝSTAN", "HIRVATÝSTAN", "YUNANÝSTAN", "KOSOVA", "KARADAÐ", "KUZEY MAKEDONYA", "ROMANYA", "SIRBÝSTAN", "SLOVENYA", "*TÜRKÝYE*", "MACARÝSTAN", "SLOVAKYA", "ÇEKYA", "MOLDOVA", "AVUSTURYA", "ÝTALYA", "UKRAYNA", "POLONYA", "ALMANYA", "ÝSVÝÇRE" };

    public static List<string> Scandinavia = new() { "NORVEÇ", "ÝSVEÇ", "DANÝMARKA", "FÝNLANDÝYA", "ÝZLANDA", "ESTONYA", "LETONYA", "LÝTVANYA", "ALMANYA", "HOLLANDA", "BELÇÝKA", "POLONYA", "ÇEKYA", "SLOVAKYA", "ÝNGÝLTERE", "ÝRLANDA", "LÜKSEMBURG", "FRANSA", "AVUSTURYA", "ÝSVÝÇRE", "LÝHTENÞTAYN", "RUSYA" };

    public static List<string> NorthAmerica = new() { "KANADA", "AMERÝKA BÝRLEÞÝK DEVLETLERÝ", "MEKSÝKA", "GUATEMALA", "BELÝZE", "HONDURAS", "EL SALVADOR", "NÝKARAGUA", "KOSTA RÝKA", "PANAMA", "KÜBA", "JAMAÝKA", "HAÝTÝ", "DOMÝNÝK CUMHURÝYETÝ", "BAHAMALAR", "BARBADOS", "TRÝNÝDAD VE TOBAGO", "ANTÝGUA VE BARBUDA", "DOMÝNÝKA", "GRENADA", "SAÝNT KÝTTS VE NEVÝS", "SAÝNT LUCÝA", "SAÝNT VÝNCENT VE GRENADÝNLER", "GUYANA", "SURÝNAM", "VENEZUELA", "KOLOMBÝYA", "BREZÝLYA" };

    public static List<string> SouthAmerica = new() { "BREZÝLYA", "ARJANTÝN", "ÞÝLÝ", "PERU", "KOLOMBÝYA", "VENEZUELA", "EKVADOR", "BOLÝVYA", "PARAGUAY", "URUGUAY", "GUYANA", "SURÝNAM", "FRANSIZ GUYANASI", "PANAMA", "KOSTA RÝKA", "NÝKARAGUA", "HONDURAS", "EL SALVADOR", "GUATEMALA", "MEKSÝKA", "KÜBA", "JAMAÝKA" };

    public static List<string> Oceania = new() { "AVUSTRALYA", "YENÝ ZELANDA", "PAPUA YENÝ GÝNE", "FÝJÝ", "SAMOA", "TONGA", "VANUATU", "SOLOMON ADALARI", "KÝRÝBATÝ", "TUVALU", "NAURU", "PALAU", "MÝKRONEZYA", "MARSHALL ADALARI", "ENDONEZYA", "DOÐU TÝMOR", "FÝLÝPÝNLER", "BRUNEÝ", "MALEZYA", "SÝNGAPUR", "JAPONYA", "TAYLAND" };

    public static List<string> CentralAsia = new() { "KAZAKÝSTAN", "ÖZBEKÝSTAN", "TÜRKMENÝSTAN", "KIRGIZÝSTAN", "TACÝKÝSTAN", "AFGANÝSTAN", "ÝRAN", "PAKÝSTAN", "RUSYA", "ÇÝN", "MONGOLÝSTAN", "AZERBAYCAN", "ERMENÝSTAN", "GÜRCÝSTAN", "*TÜRKÝYE*", "HÝNDÝSTAN", "NEPAL", "BUTAN", "BANGLADEÞ", "SRI LANKA", "UKRAYNA", "BELARUS", "DOÐU TÜRKÝSTAN" };

    public static List<string> EastAsia = new() { "ÇÝN", "JAPONYA", "GÜNEY KORE", "KUZEY KORE", "MONGOLÝSTAN", "TAYVAN", "RUSYA", "VÝETNAM", "TAYLAND", "MYANMAR", "LAOS", "KAMBOÇYA", "MALEZYA", "SÝNGAPUR", "ENDONEZYA", "FÝLÝPÝNLER", "BRUNEÝ", "DOÐU TÝMOR", "HÝNDÝSTAN", "NEPAL", "BUTAN", "BANGLADEÞ" };

    public static List<string> SouthAsia = new() { "HÝNDÝSTAN", "PAKÝSTAN", "AFGANÝSTAN", "BANGLADEÞ", "NEPAL", "BUTAN", "SRI LANKA", "MALDÝVLER", "ÝRAN", "ÇÝN", "MYANMAR", "TAYLAND", "KAZAKÝSTAN", "ÖZBEKÝSTAN", "TACÝKÝSTAN", "KIRGIZÝSTAN", "TÜRKMENÝSTAN", "MALEZYA", "SÝNGAPUR", "ENDONEZYA", "DOÐU TÝMOR", "UMMAN" };

    public static List<string> SoutheastAsia = new() { "ENDONEZYA", "MALEZYA", "TAYLAND", "VÝETNAM", "FÝLÝPÝNLER", "SÝNGAPUR", "MYANMAR", "KAMBOÇYA", "LAOS", "BRUNEÝ", "DOÐU TÝMOR", "ÇÝN", "HÝNDÝSTAN", "JAPONYA", "GÜNEY KORE", "KUZEY KORE", "BANGLADEÞ", "NEPAL", "BUTAN", "SRI LANKA", "MALDÝVLER", "PAKÝSTAN" };

    public static List<string> AllCountries = new() { "AFGANÝSTAN", "ALMANYA", "AMERÝKA BÝRLEÞÝK DEVLETLERÝ", "ANDORRA", "ANGOLA", "ANTÝGUA VE BARBUDA", "ARJANTÝN", "ARNAVUTLUK", "AVUSTRALYA", "AVUSTURYA", "AZERBAYCAN", "BAHAMALAR", "BAHREYN", "BANGLADEÞ", "BARBADOS", "BELARUS", "BELÇÝKA", "BELÝZE", "BENÝN", "BÝRLEÞÝK ARAP EMÝRLÝKLERÝ", "ÝNGÝLTERE", "BOLÝVYA", "BOSNA-HERSEK", "BOTSVANA", "BREZÝLYA", "BRUNEÝ", "BULGARÝSTAN", "BURKÝNA FASO", "BURUNDÝ", "BUTAN", "ÇAD", "ÇEKYA", "ÇÝN", "DANÝMARKA", "DEMOKRATÝK KONGO CUMHURÝYETÝ", "DOMÝNÝKA", "DOMÝNÝK CUMHURÝYETÝ", "DOÐU TÝMOR", "EKVADOR", "EKVATOR GÝNESÝ", "EL SALVADOR", "ENDONEZYA", "ERÝTRE", "ERMENÝSTAN", "ESVATÝNÝ", "ESTONYA", "ETÝYOPYA", "FAS", "FÝJÝ", "FÝLDÝÞÝ SAHÝLÝ", "FÝLÝPÝNLER", "FÝLÝSTÝN", "FÝNLANDÝYA", "FRANSA", "GABON", "GAMBÝYA", "GANA", "GÝNE", "GÝNE-BÝSSAU", "GRENADA", "GÜNEY AFRÝKA", "GÜNEY KORE", "GÜNEY SUDAN", "GÜRCÝSTAN", "GUATEMALA", "GUYANA", "HAÝTÝ", "HIRVATÝSTAN", "HÝNDÝSTAN", "HOLLANDA", "HONDURAS", "IRAK", "ÝRAN", "ÝRLANDA", "ÝSPANYA", "ÝSVEÇ", "ÝSVÝÇRE", "ÝTALYA", "ÝZLANDA", "JAMAÝKA", "JAPONYA", "KAMBOÇYA", "KAMERUN", "KANADA", "KARADAÐ", "KATAR", "KAZAKÝSTAN", "KENYA", "KIRGIZÝSTAN", "KÝRÝBATÝ", "KOLOMBÝYA", "KOMORLAR", "KONGO CUMHURÝYETÝ", "KOSOVA", "KOSTA RÝKA", "KUZEY KORE", "KUZEY MAKEDONYA", "KUVEYT", "KÜBA", "LAOS", "LESOTO", "LETONYA", "LÝBERYA", "LÝBYA", "LÝHTENÞTAYN", "LÝTVANYA", "LÜBNAN", "LÜKSEMBURG", "MACARÝSTAN", "MADAGASKAR", "MALAVÝ", "MALDÝVLER", "MALEZYA", "MALÝ", "MALTA", "MARSHALL ADALARI", "MEKSÝKA", "MISIR", "MÝKRONEZYA", "MOZAMBÝK", "MOLDOVA", "MONAKO", "MONGOLÝSTAN", "MORÝTANYA", "MORÝTYUS", "MYANMAR", "NAMÝBYA", "NAURU", "NEPAL", "NÝJER", "NÝJERYA", "NÝKARAGUA", "NORVEÇ", "ORTA AFRÝKA CUMHURÝYETÝ", "ÖZBEKÝSTAN", "PAKÝSTAN", "PALAU", "PANAMA", "PAPUA YENÝ GÝNE", "PARAGUAY", "PERU", "POLONYA", "PORTEKÝZ", "ROMANYA", "RUANDA", "RUSYA", "SAMOA", "SAN MARÝNO", "SAO TOME VE PRÝNSÝPE", "SENEGAL", "SEYÞELLER", "SIRBÝSTAN", "SIERRA LEONE", "SÝNGAPUR", "SLOVAKYA", "SLOVENYA", "SOLOMON ADALARI", "SOMALÝ", "SUDAN", "SURÝNAM", "SURÝYE", "SUUDÝ ARABÝSTAN", "ÞÝLÝ", "TACÝKÝSTAN", "TANZANYA", "TAYLAND", "*TÜRKÝYE*", "TUNUS", "TOGO", "TONGA", "TRÝNÝDAD VE TOBAGO", "TUVALU", "TÜRKMENÝSTAN", "UGANDA", "UKRAYNA", "UMMAN", "URUGUAY", "ÜRDÜN", "VANUATU", "VATÝKAN", "VENEZUELA", "VÝETNAM", "YENÝ ZELANDA", "YEMEN", "YUNANÝSTAN", "ZAMBÝYA", "ZÝMBABVE", "DOÐU TÜRKÝSTAN" };

    public static List<string> TurkiyeIlleri = new() { "ADANA", "ADIYAMAN", "AFYON", "AÐRI", "AKSARAY", "AMASYA", "ANKARA", "ANTALYA", "ARDAHAN", "ARTVÝN", "AYDIN", "BALIKESÝR", "BARTIN", "BATMAN", "BAYBURT", "BÝLECÝK", "BÝNGÖL", "BÝTLÝS", "BOLU", "*BURDUR*", "BURSA", "ÇANAKKALE", "ÇANKIRI", "ÇORUM", "DENÝZLÝ", "DÝYARBAKIR", "DÜZCE", "EDÝRNE", "ELAZIÐ", "ERZÝNCAN", "ERZURUM", "ESKÝÞEHÝR", "GAZÝANTEP", "GÝRESUN", "GÜMÜÞHANE", "HAKKARÝ", "HATAY", "IÐDIR", "ISPARTA", "ÝSTANBUL", "ÝZMÝR", "MARAÞ", "KARABÜK", "KARAMAN", "KARS", "KASTAMONU", "KAYSERÝ", "KIRIKKALE", "KIRKLARELÝ", "KIRÞEHÝR", "KÝLÝS", "KOCAELÝ", "KONYA", "KÜTAHYA", "MALATYA", "MANÝSA", "MARDÝN", "MERSÝN", "MUÐLA", "MUÞ", "NEVÞEHÝR", "NÝÐDE", "ORDU", "OSMANÝYE", "RÝZE", "SAKARYA", "SAMSUN", "SÝÝRT", "SÝNOP", "SÝVAS", "ÞANLIURFA", "ÞIRNAK", "TEKÝRDAÐ", "TOKAT", "TRABZON", "TUNCELÝ", "UÞAK", "VAN", "YALOVA", "YOZGAT", "ZONGULDAK" };

    public static Dictionary<string, (int water, int oil, int ngas, int coal, int gold, int iron, int pspt, int uran)> UndergroundResourcesRaritiesByCountry = new(StringComparer.OrdinalIgnoreCase)
    {
        // A
        ["AFGANÝSTAN"] = (5, 12, 14, 8, 5, 6, 9, 16),
        ["ALMANYA"] = (3, 12, 10, 3, 10, 6, 8, 15),
        ["AMERÝKA BÝRLEÞÝK DEVLETLERÝ"] = (3, 2, 2, 2, 3, 3, 3, 5),
        ["ANDORRA"] = (3, 20, 20, 20, 18, 18, 20, 22),
        ["ANGOLA"] = (6, 2, 3, 13, 7, 8, 9, 22),
        ["ANTÝGUA VE BARBUDA"] = (5, 22, 22, 22, 22, 22, 22, 22),
        ["ARJANTÝN"] = (4, 4, 5, 6, 5, 5, 7, 8),
        ["ARNAVUTLUK"] = (3, 12, 14, 6, 7, 7, 10, 18),
        ["AVUSTRALYA"] = (6, 5, 5, 2, 2, 2, 5, 2),
        ["AVUSTURYA"] = (3, 12, 13, 8, 8, 7, 10, 17),
        ["AZERBAYCAN"] = (4, 2, 2, 13, 10, 9, 10, 20),

        // B
        ["BAHAMALAR"] = (5, 22, 22, 22, 22, 22, 22, 22),
        ["BAHREYN"] = (7, 2, 3, 20, 18, 18, 18, 22),
        ["BANGLADEÞ"] = (5, 5, 4, 17, 15, 12, 14, 22),
        ["BARBADOS"] = (5, 8, 10, 20, 18, 18, 18, 22),
        ["BELARUS"] = (3, 12, 15, 8, 18, 10, 15, 20),
        ["BELÇÝKA"] = (3, 15, 15, 10, 15, 10, 10, 18),
        ["BELÝZE"] = (4, 12, 14, 18, 8, 10, 12, 22),
        ["BENÝN"] = (5, 12, 14, 15, 10, 9, 10, 22),
        ["BÝRLEÞÝK ARAP EMÝRLÝKLERÝ"] = (7, 1, 2, 20, 18, 18, 12, 22),
        ["ÝNGÝLTERE"] = (3, 5, 4, 5, 8, 7, 10, 15),
        ["BOLÝVYA"] = (5, 5, 4, 8, 4, 7, 10, 18),
        ["BOSNA-HERSEK"] = (3, 15, 16, 3, 9, 6, 10, 20),
        ["BOTSVANA"] = (7, 18, 20, 5, 7, 7, 10, 5),
        ["BREZÝLYA"] = (3, 4, 5, 7, 2, 2, 4, 5),
        ["BRUNEY"] = (6, 1, 1, 18, 18, 18, 18, 22),
        ["BULGARÝSTAN"] = (3, 10, 12, 4, 8, 7, 9, 16),
        ["BURKÝNA FASO"] = (5, 18, 20, 15, 2, 10, 12, 22),
        ["BURUNDÝ"] = (3, 18, 20, 15, 8, 10, 12, 22),
        ["BUTAN"] = (2, 20, 20, 12, 12, 10, 18, 22),

        // C - Ç
        ["CEZAYÝR"] = (7, 2, 2, 12, 8, 8, 7, 22),
        ["CÝBUTÝ"] = (10, 20, 20, 20, 18, 18, 18, 22),
        ["ÇAD"] = (8, 3, 8, 15, 10, 10, 12, 22),
        ["ÇEKYA"] = (3, 12, 14, 3, 9, 7, 10, 10),
        ["ÇÝN"] = (4, 3, 3, 1, 2, 2, 2, 3),

        // D
        ["DANÝMARKA"] = (3, 5, 4, 18, 18, 18, 18, 22),
        ["DOMÝNÝKA"] = (3, 22, 22, 22, 20, 22, 22, 22),
        ["DOMÝNÝK CUMHURÝYETÝ"] = (3, 15, 16, 15, 2, 8, 10, 22),
        ["DOÐU TÜRKÝSTAN"] = (5, 3, 3, 2, 5, 4, 8, 6),

        // E
        ["EKVADOR"] = (4, 2, 4, 10, 4, 7, 8, 20),
        ["EKVATOR GÝNESÝ"] = (7, 2, 2, 18, 18, 18, 18, 22),
        ["EL SALVADOR"] = (4, 18, 20, 18, 5, 10, 14, 22),
        ["ENDONEZYA"] = (4, 3, 3, 2, 3, 4, 6, 15),
        ["ERÝTRE"] = (7, 18, 20, 15, 4, 6, 10, 22),
        ["ERMENÝSTAN"] = (3, 14, 16, 8, 5, 8, 10, 18),
        ["ESTONYA"] = (3, 18, 18, 5, 15, 12, 18, 22),
        ["ESVATÝNÝ"] = (4, 18, 20, 5, 8, 8, 12, 22),
        ["ETÝYOPYA"] = (4, 16, 18, 12, 4, 8, 10, 18),

        // F
        ["FAS"] = (6, 12, 15, 12, 6, 7, 1, 15),
        ["FÝJÝ"] = (3, 18, 20, 18, 3, 10, 18, 22),
        ["FÝLDÝÞÝ SAHÝLÝ"] = (5, 12, 14, 15, 2, 8, 10, 22),
        ["FÝLÝPÝNLER"] = (4, 7, 8, 5, 3, 4, 7, 18),
        ["FÝLÝSTÝN"] = (8, 18, 12, 20, 18, 18, 8, 22),
        ["FÝNLANDÝYA"] = (2, 18, 20, 10, 3, 3, 10, 5),
        ["FRANSA"] = (3, 12, 14, 8, 8, 6, 7, 10),

        // G
        ["GABON"] = (6, 2, 4, 15, 8, 4, 10, 22),
        ["GAMBÝYA"] = (5, 18, 20, 18, 12, 12, 12, 22),
        ["GANA"] = (4, 12, 14, 15, 2, 7, 8, 22),
        ["GÝNE"] = (4, 18, 20, 15, 3, 2, 8, 22),
        ["GÝNE-BÝSSAU"] = (5, 18, 20, 18, 10, 12, 12, 22),
        ["GRENADA"] = (4, 22, 22, 22, 20, 22, 22, 22),
        ["GUATEMALA"] = (4, 15, 17, 12, 4, 8, 10, 22),
        ["GUYANA"] = (5, 3, 5, 15, 2, 7, 10, 20),
        ["GÜNEY AFRÝKA"] = (6, 8, 10, 1, 2, 3, 3, 5),
        ["GÜNEY KORE"] = (3, 12, 14, 8, 10, 8, 12, 12),
        ["GÜNEY SUDAN"] = (8, 3, 8, 18, 10, 10, 12, 22),
        ["GÜRCÝSTAN"] = (3, 12, 14, 8, 6, 7, 10, 18),
        ["GRENADA"] = (4, 22, 22, 22, 20, 22, 22, 22),

        // H
        ["HAÝTÝ"] = (5, 18, 20, 18, 6, 12, 15, 22),
        ["HIRVATÝSTAN"] = (3, 7, 8, 10, 10, 8, 10, 18),
        ["HÝNDÝSTAN"] = (4, 4, 4, 1, 3, 2, 3, 5),
        ["HOLLANDA"] = (3, 6, 2, 18, 18, 15, 18, 22),
        ["HONDURAS"] = (4, 18, 20, 12, 3, 7, 10, 22),

        // I - Ý
        ["IRAK"] = (7, 1, 2, 12, 12, 8, 10, 22),
        ["ÝRAN"] = (5, 2, 2, 7, 6, 5, 8, 12),
        ["ÝRLANDA"] = (3, 15, 15, 6, 8, 8, 12, 18),
        ["ÝSPANYA"] = (3, 12, 14, 6, 4, 4, 4, 8),
        ["ÝSVEÇ"] = (2, 16, 18, 12, 3, 1, 9, 4),
        ["ÝSVÝÇRE"] = (2, 18, 20, 18, 12, 10, 18, 22),
        ["ÝTALYA"] = (3, 8, 7, 10, 8, 8, 8, 15),
        ["ÝZLANDA"] = (2, 20, 20, 20, 18, 18, 18, 22),

        // J
        ["JAMAÝKA"] = (4, 18, 20, 18, 10, 18, 18, 22),
        ["JAPONYA"] = (3, 14, 12, 10, 8, 7, 12, 18),

        // K
        ["KAMBOÇYA"] = (4, 8, 10, 8, 8, 8, 12, 22),
        ["KAMERUN"] = (4, 5, 7, 12, 8, 7, 10, 22),
        ["KANADA"] = (2, 3, 3, 3, 2, 2, 3, 1),
        ["KARADAÐ"] = (3, 16, 18, 4, 8, 7, 12, 20),
        ["KATAR"] = (8, 1, 1, 20, 20, 20, 15, 22),
        ["KAZAKÝSTAN"] = (5, 3, 3, 2, 3, 3, 6, 1),
        ["KENYA"] = (4, 14, 16, 12, 5, 7, 10, 18),
        ["KIRGIZÝSTAN"] = (3, 12, 14, 8, 2, 5, 10, 8),
        ["KÝRÝBATÝ"] = (7, 22, 22, 22, 22, 22, 22, 22),
        ["KOLOMBÝYA"] = (4, 2, 3, 3, 3, 5, 8, 20),
        ["KOMORLAR"] = (5, 22, 22, 22, 20, 22, 22, 22),
        ["KONGO CUMHURÝYETÝ"] = (6, 2, 4, 15, 10, 8, 12, 22),
        ["KONGO DEMOKRATÝK CUMHURÝYETÝ"] = (5, 7, 10, 8, 3, 6, 10, 15),
        ["KOSTA RÝKA"] = (3, 18, 20, 18, 6, 10, 12, 22),
        ["KÜBA"] = (4, 8, 10, 10, 8, 4, 10, 22),
        ["KUVEYT"] = (8, 1, 2, 20, 20, 20, 15, 22),
        ["KUZEY KORE"] = (3, 10, 12, 2, 4, 3, 10, 15),
        ["KUZEY MAKEDONYA"] = (3, 12, 14, 3, 7, 6, 10, 20),
        ["KUZEY KIBRIS"] = (7, 18, 18, 18, 18, 18, 18, 22),

        // L
        ["LAOS"] = (4, 12, 14, 7, 3, 5, 10, 22),
        ["LESOTO"] = (3, 18, 20, 8, 12, 10, 15, 22),
        ["LETONYA"] = (3, 18, 20, 12, 18, 14, 18, 22),
        ["LÝBERYA"] = (5, 18, 20, 15, 6, 2, 12, 22),
        ["LÝBYA"] = (9, 1, 2, 14, 10, 9, 8, 22),
        ["LÝHTENÞTAYN"] = (2, 22, 22, 22, 22, 22, 22, 22),
        ["LÝTVANYA"] = (3, 18, 20, 14, 18, 15, 18, 22),
        ["LÜBNAN"] = (4, 18, 18, 18, 15, 15, 12, 22),
        ["LÜKSEMBURG"] = (3, 18, 20, 12, 18, 8, 18, 22),

        // M
        ["MADAGASKAR"] = (4, 18, 20, 12, 5, 6, 10, 18),
        ["MACARÝSTAN"] = (3, 7, 5, 5, 8, 7, 10, 14),
        ["MALAVÝ"] = (4, 18, 20, 10, 6, 8, 10, 8),
        ["MALEZYA"] = (4, 2, 2, 4, 4, 5, 7, 18),
        ["MALDÝVLER"] = (8, 22, 22, 22, 22, 22, 22, 22),
        ["MALÝ"] = (8, 18, 20, 15, 2, 10, 10, 22),
        ["MALTA"] = (5, 22, 22, 22, 20, 22, 22, 22),
        ["MARSHALL ADALARI"] = (7, 22, 22, 22, 22, 22, 22, 22),
        ["MEKSÝKA"] = (4, 2, 3, 5, 2, 3, 3, 8),
        ["MISIR"] = (8, 2, 2, 12, 5, 7, 3, 18),
        ["MÝKRONEZYA"] = (6, 22, 22, 22, 20, 22, 22, 22),
        ["MOLDOVA"] = (3, 18, 18, 14, 18, 15, 18, 22),
        ["MONAKO"] = (3, 22, 22, 22, 22, 22, 22, 22),
        ["MOÐOLÝSTAN"] = (6, 10, 12, 1, 2, 3, 8, 3),
        ["MORÝTANYA"] = (9, 12, 15, 12, 5, 1, 6, 10),
        ["MORÝS"] = (4, 22, 22, 22, 20, 22, 22, 22),
        ["MOZAMBÝK"] = (5, 5, 3, 2, 5, 5, 8, 18),
        ["MYANMAR"] = (4, 4, 5, 6, 2, 5, 8, 20),

        // N
        ["NAMÝBYA"] = (9, 10, 12, 8, 4, 3, 8, 1),
        ["NAURU"] = (7, 22, 22, 22, 22, 22, 2, 22),
        ["NEPAL"] = (2, 18, 20, 12, 10, 10, 12, 22),
        ["NÝJER"] = (8, 10, 12, 14, 7, 10, 10, 2),
        ["NÝJERYA"] = (5, 2, 2, 10, 6, 8, 10, 22),
        ["NÝKARAGUA"] = (4, 15, 18, 15, 4, 10, 12, 22),
        ["NORVEÇ"] = (2, 2, 2, 14, 7, 3, 10, 12),
        ["ORTA AFRÝKA CUMHURÝYETÝ"] = (4, 18, 20, 15, 5, 8, 12, 22),

        // O - Ö
        ["ÖZBEKÝSTAN"] = (5, 4, 2, 5, 2, 5, 8, 2),

        // P
        ["PAKÝSTAN"] = (6, 4, 4, 3, 6, 4, 5, 8),
        ["PALAU"] = (4, 22, 22, 22, 20, 22, 22, 22),
        ["PANAMA"] = (4, 10, 12, 15, 5, 8, 10, 22),
        ["PAPUA YENÝ GÝNE"] = (4, 5, 5, 12, 2, 5, 10, 20),
        ["PARAGUAY"] = (3, 18, 20, 12, 8, 8, 12, 22),
        ["PERU"] = (4, 5, 6, 6, 2, 3, 4, 12),
        ["POLONYA"] = (3, 12, 12, 1, 7, 6, 8, 12),
        ["PORTEKÝZ"] = (3, 14, 15, 10, 4, 5, 7, 10),

        // R
        ["ROMANYA"] = (3, 4, 4, 4, 4, 6, 10, 8),
        ["RUANDA"] = (3, 18, 20, 12, 5, 8, 10, 22),
        ["RUSYA"] = (3, 2, 2, 1, 2, 2, 3, 2),

        // S - Þ
        ["SAINT KITTS VE NEVIS"] = (4, 22, 22, 22, 20, 22, 22, 22),
        ["SAINT LUCIA"] = (4, 22, 22, 22, 20, 22, 22, 22),
        ["SAINT VINCENT VE GRENADÝNLER"] = (4, 22, 22, 22, 20, 22, 22, 22),
        ["SAMOA"] = (4, 22, 22, 22, 20, 22, 22, 22),
        ["SAN MARÝNO"] = (3, 22, 22, 22, 20, 22, 22, 22),
        ["SAO TOME VE PRINSIPE"] = (5, 12, 15, 22, 18, 18, 18, 22),
        ["SENEGAL"] = (5, 8, 8, 10, 5, 8, 3, 22),
        ["SEYÞELLER"] = (5, 22, 22, 22, 18, 22, 22, 22),
        ["SIRBÝSTAN"] = (3, 10, 12, 2, 5, 5, 8, 18),
        ["SÝERRA LEONE"] = (4, 18, 20, 12, 4, 2, 10, 22),
        ["SÝNGAPUR"] = (4, 22, 22, 22, 22, 22, 22, 22),
        ["SLOVAKYA"] = (3, 12, 14, 4, 8, 6, 10, 12),
        ["SLOVENYA"] = (3, 14, 16, 5, 10, 8, 10, 15),
        ["SOLOMON ADALARI"] = (4, 12, 15, 18, 4, 8, 18, 22),
        ["SOMALÝ"] = (9, 10, 12, 14, 8, 8, 10, 20),
        ["SRÝ LANKA"] = (4, 18, 20, 12, 8, 10, 8, 22),
        ["SUDAN"] = (8, 5, 10, 12, 2, 8, 10, 22),
        ["SURÝNAM"] = (5, 5, 7, 15, 2, 8, 10, 18),
        ["SURÝYE"] = (7, 3, 5, 12, 10, 8, 3, 22),
        ["SUUDÝ ARABÝSTAN"] = (9, 1, 2, 15, 18, 14, 12, 22),

        // T
        ["TACÝKÝSTAN"] = (3, 12, 14, 8, 3, 5, 10, 12),
        ["TANZANYA"] = (4, 12, 14, 5, 2, 6, 8, 7),
        ["TAYLAND"] = (4, 5, 5, 4, 7, 7, 8, 20),
        ["TAYVAN"] = (3, 12, 12, 12, 8, 10, 12, 20),
        ["TÝMOR-LESTE"] = (5, 2, 2, 18, 18, 18, 18, 22),
        ["TOGO"] = (4, 15, 18, 15, 10, 10, 2, 22),
        ["TONGA"] = (5, 22, 22, 22, 22, 22, 22, 22),
        ["TRÝNÝDAD VE TOBAGO"] = (6, 1, 1, 18, 18, 18, 18, 22),
        ["TUNUS"] = (6, 4, 5, 10, 7, 8, 2, 22),
        ["TÜRKÝYE"] = (3, 8, 12, 5, 7, 6, 8, 15),
        ["TÜRKMENÝSTAN"] = (7, 3, 1, 10, 12, 10, 10, 15),
        ["TUVALU"] = (7, 22, 22, 22, 22, 22, 22, 22),

        // U - Ü
        ["UGANDA"] = (3, 8, 10, 8, 4, 7, 10, 12),
        ["UKRAYNA"] = (3, 5, 4, 1, 6, 1, 5, 3),
        ["UMMAN"] = (8, 2, 4, 15, 8, 8, 8, 22),
        ["URUGUAY"] = (3, 14, 16, 12, 5, 8, 10, 22),
        ["ÜRDÜN"] = (8, 14, 16, 18, 15, 15, 2, 22),

        // V
        ["VANUATU"] = (4, 22, 22, 22, 20, 22, 22, 22),
        ["VATÝKAN"] = (3, 22, 22, 22, 22, 22, 22, 22),
        ["VENEZUELA"] = (7, 1, 2, 8, 5, 4, 8, 22),
        ["VÝETNAM"] = (4, 3, 4, 1, 5, 4, 6, 12),

        // Y - Z
        ["YEMEN"] = (9, 3, 5, 15, 10, 10, 10, 22),
        ["YENÝ ZELANDA"] = (2, 8, 8, 4, 3, 3, 10, 22),
        ["YUNANÝSTAN"] = (3, 10, 12, 2, 7, 7, 8, 15),
        ["ZAMBÝYA"] = (4, 14, 16, 4, 6, 6, 10, 10),
        ["ZÝMBABVE"] = (5, 14, 16, 2, 2, 5, 8, 12),

        // Oyunda ayrýca kullanýlan özel bölgeler
        ["KOSOVA"] = (3, 15, 18, 1, 8, 8, 12, 20)
    };

    public static Dictionary<string, (int water, int oil, int ngas, int coal, int gold, int iron, int pspt, int uran)> UndergroundResourcesRaritiesByProvince = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ADANA"] = (3, 7, 10, 8, 10, 4, 8, 20),
        ["ADIYAMAN"] = (4, 3, 9, 10, 9, 9, 6, 22),
        ["AFYON"] = (4, 14, 15, 7, 7, 8, 10, 22),
        ["AÐRI"] = (4, 14, 15, 12, 5, 10, 12, 18),
        ["AKSARAY"] = (5, 14, 15, 7, 12, 10, 10, 22),
        ["AMASYA"] = (3, 13, 14, 5, 9, 10, 11, 22),
        ["ANKARA"] = (4, 13, 14, 4, 8, 5, 9, 10),
        ["ANTALYA"] = (3, 12, 14, 10, 9, 8, 10, 22),
        ["ARDAHAN"] = (3, 14, 15, 12, 12, 10, 12, 22),
        ["ARTVÝN"] = (2, 14, 15, 12, 4, 9, 12, 22),
        ["AYDIN"] = (4, 10, 13, 11, 6, 10, 10, 9),
        ["BALIKESÝR"] = (3, 12, 14, 8, 4, 6, 7, 22),
        ["BARTIN"] = (3, 14, 15, 2, 12, 10, 12, 22),
        ["BATMAN"] = (4, 2, 8, 12, 10, 9, 8, 22),
        ["BAYBURT"] = (3, 14, 15, 12, 8, 9, 12, 22),
        ["BÝLECÝK"] = (3, 13, 14, 10, 8, 6, 10, 22),
        ["BÝNGÖL"] = (3, 13, 14, 11, 8, 3, 9, 22),
        ["BÝTLÝS"] = (3, 13, 14, 10, 8, 3, 9, 22),
        ["BOLU"] = (2, 14, 15, 11, 10, 9, 12, 22),
        ["BURDUR"] = (4, 14, 15, 9, 8, 8, 10, 22),
        ["BURSA"] = (3, 12, 14, 4, 8, 7, 8, 22),
        ["ÇANAKKALE"] = (3, 13, 14, 3, 5, 7, 10, 22),
        ["ÇANKIRI"] = (4, 13, 15, 8, 10, 9, 10, 22),
        ["ÇORUM"] = (3, 13, 14, 5, 5, 8, 10, 22),
        ["DENÝZLÝ"] = (3, 12, 14, 8, 7, 7, 10, 22),
        ["DÝYARBAKIR"] = (4, 4, 9, 10, 9, 8, 6, 22),
        ["DÜZCE"] = (2, 14, 15, 12, 12, 10, 12, 22),
        ["EDÝRNE"] = (4, 14, 15, 12, 14, 13, 14, 22),
        ["ELAZIÐ"] = (3, 12, 14, 9, 7, 4, 8, 22),
        ["ERZÝNCAN"] = (3, 13, 14, 10, 3, 5, 10, 22),
        ["ERZURUM"] = (3, 14, 15, 10, 8, 8, 10, 22),
        ["ESKÝÞEHÝR"] = (3, 13, 15, 3, 6, 7, 9, 18),
        ["GAZÝANTEP"] = (4, 12, 14, 9, 10, 9, 8, 22),
        ["GÝRESUN"] = (2, 14, 15, 12, 7, 8, 12, 22),
        ["GÜMÜÞHANE"] = (3, 13, 14, 10, 3, 7, 10, 22),
        ["HAKKARÝ"] = (4, 14, 15, 11, 10, 8, 10, 22),
        ["HATAY"] = (4, 10, 12, 10, 10, 9, 8, 22),
        ["IÐDIR"] = (5, 14, 15, 12, 10, 10, 11, 22),
        ["ISPARTA"] = (3, 13, 14, 8, 9, 8, 10, 22),
        ["ÝSTANBUL"] = (4, 9, 7, 15, 15, 14, 14, 22),
        ["ÝZMÝR"] = (3, 11, 13, 7, 4, 8, 9, 22),
        ["MARAÞ"] = (4, 12, 14, 2, 9, 8, 9, 22),
        ["KARABÜK"] = (3, 13, 15, 4, 11, 7, 11, 22),
        ["KARAMAN"] = (5, 14, 15, 8, 11, 10, 10, 22),
        ["KARS"] = (3, 14, 15, 10, 8, 10, 10, 22),
        ["KASTAMONU"] = (3, 13, 14, 8, 9, 8, 10, 22),
        ["KAYSERÝ"] = (4, 12, 14, 7, 6, 3, 9, 22),
        ["KIRIKKALE"] = (4, 13, 14, 7, 10, 8, 10, 22),
        ["KIRKLARELÝ"] = (3, 10, 4, 12, 13, 11, 13, 22),
        ["KIRÞEHÝR"] = (4, 13, 14, 8, 8, 4, 10, 22),
        ["KÝLÝS"] = (4, 10, 13, 11, 11, 10, 3, 22),
        ["KOCAELÝ"] = (3, 12, 14, 10, 12, 9, 13, 22),
        ["KONYA"] = (5, 13, 15, 5, 12, 10, 10, 22),
        ["KÜTAHYA"] = (3, 13, 14, 2, 7, 6, 10, 22),
        ["MALATYA"] = (3, 12, 14, 8, 5, 2, 8, 10),
        ["MANÝSA"] = (4, 11, 14, 2, 3, 8, 10, 9),
        ["MARDÝN"] = (5, 7, 11, 11, 12, 10, 2, 22),
        ["MERSÝN"] = (3, 8, 11, 8, 10, 7, 8, 22),
        ["MUÐLA"] = (3, 12, 14, 3, 6, 7, 10, 22),
        ["MUÞ"] = (3, 14, 15, 9, 10, 8, 10, 22),
        ["NEVÞEHÝR"] = (4, 14, 15, 7, 10, 9, 10, 9),
        ["NÝÐDE"] = (4, 13, 15, 8, 7, 5, 10, 22),
        ["ORDU"] = (2, 13, 14, 12, 5, 9, 12, 22),
        ["OSMANÝYE"] = (3, 9, 12, 9, 10, 8, 8, 22),
        ["RÝZE"] = (2, 14, 15, 12, 9, 10, 13, 22),
        ["SAKARYA"] = (2, 8, 4, 12, 12, 10, 13, 22),
        ["SAMSUN"] = (2, 10, 12, 9, 12, 9, 13, 22),
        ["SÝÝRT"] = (4, 4, 10, 10, 8, 8, 7, 22),
        ["SÝNOP"] = (3, 14, 15, 12, 12, 10, 13, 22),
        ["SÝVAS"] = (3, 13, 14, 3, 6, 2, 10, 22),
        ["ÞANLIURFA"] = (5, 8, 12, 12, 12, 10, 4, 22),
        ["ÞIRNAK"] = (5, 3, 9, 12, 12, 9, 4, 22),
        ["TEKÝRDAÐ"] = (4, 8, 3, 12, 13, 11, 13, 22),
        ["TOKAT"] = (3, 13, 14, 8, 8, 8, 10, 22),
        ["TRABZON"] = (2, 14, 15, 12, 7, 9, 12, 22),
        ["TUNCELÝ"] = (3, 14, 15, 12, 5, 8, 10, 22),
        ["UÞAK"] = (4, 13, 15, 10, 4, 8, 10, 9),
        ["VAN"] = (4, 14, 15, 11, 8, 9, 10, 22),
        ["YALOVA"] = (3, 12, 14, 12, 14, 13, 14, 22),
        ["YOZGAT"] = (4, 13, 14, 8, 7, 7, 10, 9),
        ["ZONGULDAK"] = (3, 13, 14, 1, 12, 11, 13, 22)
    };

}

public enum EstateType
{
    ArgiculturalLand,
    BankBranch,
    Complex,
    FertilizerFactory,
    FinancialCenter,
    GoldRefinery,
    IronSteelFactory,
    NuclearReactor,
    OilRefinery,
    ThermalReactor
}
