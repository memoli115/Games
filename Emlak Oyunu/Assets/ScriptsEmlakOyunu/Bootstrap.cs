using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AccessUtility;
namespace Assets.ScriptsEmlakOyunu
{
    public class Bootstrap : MonoBehaviourPunCallbacks
    {
        public GameObject StartPlane;
        public GameObject ChancePlane;
        public GameObject LotteryPlane;
        public GameObject NightProfitteringPlane;
        public GameObject PrisonPlane;
        public GameObject SamsunSeaportPlane;
        public GameObject MagusaSeaportPlane;
        public GameObject IskenderunSeaportPlane;
        public GameObject TaxPlane;
        public GameObject TaxDiePlane;
        public GameObject GoStartPlane;
        public GameObject EmptyLandPlane;
        public GameObject LandPlane;
        public GameObject DisputedTherritoryPlane;
        public GameObject SaharaDesertPlane;
        public GameObject PacificOceanPlane;
        public GameObject MidGamePlane;
        public Button btnControlPanel;
        public Button btnLoanToggle;

        PhotonView pv;

        public GameObject PieceRedPrefab;
        public GameObject PieceBluePrefab;
        public GameObject PieceGreenPrefab;
        public GameObject PieceYellowPrefab;
        public GameObject PiecePinkPrefab;
        public GameObject PiecePurplePrefab;
        public GameObject PieceCyanPrefab;
        public GameObject PieceBrownPrefab;
        public GameObject PieceAirplanePrefab;

        public GameObject PieceRed { get; set; }
        public GameObject PieceBlue { get; set; }
        public GameObject PieceGreen { get; set; }
        public GameObject PieceYellow { get; set; }
        public GameObject PiecePink { get; set; }
        public GameObject PiecePurple { get; set; }
        public GameObject PieceCyan { get; set; }
        public GameObject PieceBrown { get; set; }
        public GameObject PieceAirplane { get; set; }

        public static bool BootIsOver { get; set; }

        private static float LandPriceMultiplyer;
        private static bool isProvinceNames;
        
        void Awake()
        {
            pv = GetComponent<PhotonView>();
        }
        IEnumerator Start()
        {
            ApplyRoomSettings();
            InitializeStaticLists();
            AssignStaticVariables();
            AssignColors();

            AssignPlanes();
            AssignPieces();
            AssignEstates();

            yield return null;
            yield return null;
            yield return null;

            InstantiatePlanes();
            InstantiatePlayers();
            
            if (PhotonNetwork.IsMasterClient) SeparateLands();
            yield return null;

            if (PhotonNetwork.IsMasterClient) SetupRandomLists();
            yield return new WaitUntil(() => LandRandomList.Count >= 50);


            if (PhotonNetwork.IsMasterClient && SurprizeStarting)
            {
                var listeCount = Lands.Count - (Lands.Count % PlayerList.Count);

                for (int i = 0; i < listeCount; i++)
                {
                    Land l = Lands[i];
                    TransactionManager.BuyLand(PlayerList[i % PlayerList.Count], l, true);
                    l.UndergroundResources.WaterAccessibility = Accessibility.Public;
                    l.UndergroundResources.HydrocarbonResourcesAccessibility = Accessibility.Public;
                    l.UndergroundResources.MinesAccessibility = Accessibility.Public;
                }
                listeCount = Seaports.Count - (Seaports.Count % PlayerList.Count);

                for (int i = 0; i < listeCount; i++)
                {
                    Seaport s = Seaports[i];
                    TransactionManager.BuySeaport(PlayerList[i % PlayerList.Count], s, true);
                }
            }

            for (int i = 0; i < Planes.Count; i++)
            {
                Debug.Log(Planes[i].Name);
                Debug.Log(Planes[i].Index);
            }

            BootIsOver = true;
        }

        private void AssignStaticVariables()
        {
            GlobalEraManager.CurrentGlobalTurn = 1;
            GlobalEraManager.CurrentEra = GlobalEra.DiscoveryWorld;
            CentralBank = 0;
            PassToStartMoney = 20000;
            TaxToCentralBankMoney = 20000;
            TaxDieToCentralBankMoney = 2000;
            DisputedTerritoryMultiplier = 3000;
            BankBranchMaxCurrency = 201;
            FinancialCenterMaxCurrency = 1001;
            GoldRefineryMaxGold = 6;
            CurrencyManager.CommissionRate = 0.04f;
            CurrencyManager.TlToCurrency = 30.0f;
            CurrencyManager.TlToGold = 2500f;
            ChanceCards = new();
            LotteryCards = new();
            CardBGColors = (new Color(1f, 0.82f, 0.14f), new Color(0.14f, 0.6f, 1f));
            SeaportCost = new(40000, 20000, 2000);
            DiscoveryCosts = (1000, 5000, 10000);
            DefaultStepDelay = 0.25f;
            FastStepDelay = 0.04f;
        }

        void ApplyRoomSettings()
        {
            var cp = PhotonNetwork.CurrentRoom.CustomProperties;
            StartingEntities = (int)cp["StartingEntities"] switch
            {
                0 => new() { Currency = 1500, Gold = 15, Tl = 150000 },
                1 => new() { Currency = 3000, Gold = 30, Tl = 300000 },
                2 => new() { Currency = 5000, Gold = 100, Tl = 500000 },
                _ => new() { Currency = 3000, Gold = 30, Tl = 300000 }
            };

            GlobalEraManager.EraDelta = (int)cp["EraDeltaTime"] switch
            {
                0 => 10,
                1 => 15,
                2 => 20,
                3 => 25,
                4 => 30,
                _ => 20
            };

            btnControlPanel.gameObject.SetActive((int)cp["ControlPanel"] == 0 && PhotonNetwork.IsMasterClient);

            btnLoanToggle.gameObject.SetActive((int)cp["Lend"] == 0);

            AccessUtility.VibrationEnabled = (int)cp["Vibration"] == 0;

            LandPriceMultiplyer = (int)cp["LandPrices"] switch
            {
                0 => 0.6f,
                1 => 1f,
                2 => 1.6f,
                _ => 1f
            };

            Collect3Colors = (int)cp["Collect3Colors"] == 0;

            SurprizeStarting = (int)cp["SurprizeStarting"] == 0;

            BankruptBrink = (int)cp["BankruptBrink"] switch
            {
                0 => 1,
                1 => 3,
                2 => 5,
                3 => 10,
                _ => 3,
            };

            RichesCalculationTour = (int)cp["RichesCalculationTour"] switch
            {
                0 => 25,
                1 => 50,
                2 => 75,
                3 => 100,
                4 => 125,
                5 => 150,
                _ => 75
            };

            RichesBrink = (int)cp["RichesBrink"] switch
            {
                0 => 1000000,
                1 => 1500000,
                2 => 2000000,
                3 => 3000000,
                4 => 5000000,
                5 => 10000000,
                6 => 20000000,
                _ => 2000000
            };

            LandNames = (int)cp["LandNames"] switch
            {
                0 => Europe,
                1 => Asia,
                2 => Africa,
                3 => MiddleEast,
                4 => Balkans,
                5 => Scandinavia,
                6 => NorthAmerica,
                7 => SouthAmerica,
                8 => Oceania,
                9 => CentralAsia,
                10 => EastAsia,
                11 => SouthAsia,
                12 => SoutheastAsia,
                13 => AllCountries,
                14 => TurkiyeIlleri,
                _ => AllCountries
            };
            isProvinceNames = (int)cp["LandNames"] == 14;
            //UndergroundResourcesRarities = UndergroundResourcesRaritiesByRegion[(int)cp["LandNames"]];

            AccessUtility.GameMode = (int)cp["GameMods"] switch
            {
                0 => GameMode.Survivor,
                1 => GameMode.Richest,
                2 => GameMode.FirstRich,
                3 => GameMode.Fun,
                _ => GameMode.Fun
            };
        }
        public override void OnMasterClientSwitched(Photon.Realtime.Player newMasterClient)
        {
            pv.RPC(nameof(ControlPanelSwitchRPC), RpcTarget.MasterClient);
        }

        [PunRPC]
        public void ControlPanelSwitchRPC()
        {
            btnControlPanel.gameObject.SetActive((int)PhotonNetwork.CurrentRoom.CustomProperties["ControlPanel"] == 0 && PhotonNetwork.IsMasterClient);
        }

        private void InitializeStaticLists()
        {
            Planes = new List<IPlane>();
            Seaports = new List<Seaport>();
            PlayerList = new List<Player>();
            EmptyLandList = new List<Land>();
            ConstLandList = new List<Land>();
            ChanceCards = new();
            LotteryCards = new();
            TransactionList = new();
            PiecePrefabList = new();
            ColorList = new();
            LandColorList = new();
            EstatePrefabList = new();
            LandRandomList = new();
            SeaportRandomList = new();
            Lands = new();
        }
        private void SetupRandomLists()
        {
            LandRandomList.Clear();
            SeaportRandomList.Clear();
            for (int i = 0; i < 50; i++)
            {
                LandRandomList.Add(Random.Range(0, Lands.Count));
                SeaportRandomList.Add(Random.Range(0, Seaports.Count));
            }
            pv.RPC(nameof(SetupRandomListsRPC), RpcTarget.Others, LandRandomList.ToArray(), SeaportRandomList.ToArray());
        }

        [PunRPC]
        public void SetupRandomListsRPC(int[] landRandomList, int[] seaportRandomList)
        {
            LandRandomList.Clear();
            SeaportRandomList.Clear();
            LandRandomList = landRandomList.ToList();
            SeaportRandomList = seaportRandomList.ToList();
        }
        private void AssignColors()
        {
            ColorList = new()
            {
                new (0.08f, 0.25f, 0.65f), // 1. Gece Mavisi
                new (0.48f, 0.25f, 0.12f), // 2. Kahverengi
                new (0.00f, 0.72f, 0.83f), // 3. Turkuaz
                new (0.55f, 0.85f, 0.10f), // 4. Açýk Yeþil
                new (0.05f, 0.55f, 0.20f), // 5. Koyu Yeþil
                new (0.45f, 0.75f, 0.98f), // 6. Açýk Mavi
                new (1.00f, 0.50f, 0.00f), // 7. Canlý Turuncu
                new (0.90f, 0.15f, 0.55f), // 8. Fuþya Pembe
                new (0.90f, 0.10f, 0.10f), // 9. Ateþ Kýrmýzýsý
                new (1.00f, 0.85f, 0.00f)  // 10. Canlý Sarý
            };
            EmptyColor = new(0.53f, 0.53f, 0.53f);
        }
        private void AssignPlanes()
        {
            StartPlane = Resources.Load<GameObject>("Prefabs/Planes/start");
            ChancePlane = Resources.Load<GameObject>("Prefabs/Planes/chance");
            LotteryPlane = Resources.Load<GameObject>("Prefabs/Planes/lottery");
            NightProfitteringPlane = Resources.Load<GameObject>("Prefabs/Planes/night profittering");
            PrisonPlane = Resources.Load<GameObject>("Prefabs/Planes/prison");
            SamsunSeaportPlane = Resources.Load<GameObject>("Prefabs/Planes/samsun seaport");
            MagusaSeaportPlane = Resources.Load<GameObject>("Prefabs/Planes/magusa seaport");
            IskenderunSeaportPlane = Resources.Load<GameObject>("Prefabs/Planes/iskenderun seaport");
            TaxPlane = Resources.Load<GameObject>("Prefabs/Planes/tax");
            TaxDiePlane = Resources.Load<GameObject>("Prefabs/Planes/tax die");
            GoStartPlane = Resources.Load<GameObject>("Prefabs/Planes/go start");
            EmptyLandPlane = Resources.Load<GameObject>("Prefabs/Planes/empty land");
            LandPlane = Resources.Load<GameObject>("Prefabs/Planes/land");
            DisputedTherritoryPlane = Resources.Load<GameObject>("Prefabs/Planes/disputed therritory");
            SaharaDesertPlane = Resources.Load<GameObject>("Prefabs/Planes/sahara desert");
            PacificOceanPlane = Resources.Load<GameObject>("Prefabs/Planes/pacific ocean");
            MidGamePlane = Resources.Load<GameObject>("Prefabs/mid game");
        }
        private void AssignPieces()
        {
            var list = new List<GameObject>();
            PieceRedPrefab = Resources.Load<GameObject>("Prefabs/Pieces/DefaultPieces/red");
            PieceBluePrefab = Resources.Load<GameObject>("Prefabs/Pieces/DefaultPieces/blue");
            PieceGreenPrefab = Resources.Load<GameObject>("Prefabs/Pieces/DefaultPieces/green");
            PieceYellowPrefab = Resources.Load<GameObject>("Prefabs/Pieces/DefaultPieces/yellow");
            PiecePinkPrefab = Resources.Load<GameObject>("Prefabs/Pieces/DefaultPieces/pink");
            PiecePurplePrefab = Resources.Load<GameObject>("Prefabs/Pieces/DefaultPieces/purple");
            PieceCyanPrefab = Resources.Load<GameObject>("Prefabs/Pieces/DefaultPieces/cyan");
            PieceBrownPrefab = Resources.Load<GameObject>("Prefabs/Pieces/DefaultPieces/brown");
            PieceAirplanePrefab = Resources.Load<GameObject>("Prefabs/Pieces/Airplane");

            PiecePrefabList.Add(PieceRedPrefab);
            PiecePrefabList.Add(PieceBluePrefab);
            PiecePrefabList.Add(PieceGreenPrefab);
            PiecePrefabList.Add(PieceYellowPrefab);
            PiecePrefabList.Add(PiecePinkPrefab);
            PiecePrefabList.Add(PiecePurplePrefab);
            PiecePrefabList.Add(PieceCyanPrefab);
            PiecePrefabList.Add(PieceBrownPrefab);
            PiecePrefabList.Add(PieceAirplanePrefab);

            //VE DÝGERLERÝ...
        }
        private void AssignEstates()
        {
            AgriculturalLandPrefab = Resources.Load<GameObject>("Prefabs/Estates/AgriculturalLand");
            BankBranchPrefab = Resources.Load<GameObject>("Prefabs/Estates/BankBranch");
            ComplexPrefab = Resources.Load<GameObject>("Prefabs/Estates/Complex");
            FertilizerFactoryPrefab = Resources.Load<GameObject>("Prefabs/Estates/FertilizerFactory");
            FinancialCenterPrefab = Resources.Load<GameObject>("Prefabs/Estates/FinancialCenter");
            GoldRefineryPrefab = Resources.Load<GameObject>("Prefabs/Estates/GoldRefinery");
            IronSteelFactoryPrefab = Resources.Load<GameObject>("Prefabs/Estates/IronSteelFactory");
            NuclearReactorPrefab = Resources.Load<GameObject>("Prefabs/Estates/NuclearReactor");
            OilRefineryPrefab = Resources.Load<GameObject>("Prefabs/Estates/OilRefinery");
            ThermalReactorPrefab = Resources.Load<GameObject>("Prefabs/Estates/ThermalReactor");


            EstatePrefabList.Add(AgriculturalLandPrefab);
            EstatePrefabList.Add(BankBranchPrefab);
            EstatePrefabList.Add(ComplexPrefab);
            EstatePrefabList.Add(FertilizerFactoryPrefab);
            EstatePrefabList.Add(FinancialCenterPrefab);
            EstatePrefabList.Add(GoldRefineryPrefab);
            EstatePrefabList.Add(IronSteelFactoryPrefab);
            EstatePrefabList.Add(NuclearReactorPrefab);
            EstatePrefabList.Add(OilRefineryPrefab);
            EstatePrefabList.Add(ThermalReactorPrefab);

            //VE DÝGERLERÝ...
        }
        private void InstantiatePlanes()
        {
            //Bottom Places
            PlacePlane<StartPlane>(StartPlane, 0, "BAÞLANGIÇ", 60, -40, 0);
            PlacePlane<Land>(LandPlane, 1, "ARAZÝ", 50, -40, 0,0);
            PlacePlane<Land>(LandPlane, 2, "ARAZÝ", 40, -40, 0,1);
            PlacePlane<ChancePlane>(ChancePlane, 3, "ÞANS", 30, -40, 0);
            PlacePlane<Land>(LandPlane, 4, "ARAZÝ", 20, -40, 0,2);
            PlacePlane<TaxPlane>(TaxPlane, 5, "VERGÝ", 10, -40, 0);
            PlacePlane<Land>(LandPlane, 6, "ARAZÝ", 0, -40, 0,3);
            PlacePlane<LotteryPlane>(LotteryPlane, 7, "PÝYANGO", -10, -40, 0);
            PlacePlane<Land>(LandPlane, 8, "ARAZÝ", -20, -40, 0,4);
            PlacePlane<Land>(LandPlane, 9, "ARAZÝ", -30, -40, 0,5);
            PlacePlane<Empty>(PacificOceanPlane, 10, "PASÝFÝK OKYANUSU", -40, -40, 0);
            PlacePlane<Land>(LandPlane, 11, "ARAZÝ", -50, -40, 0,6);
            //Bottom Places
            PlacePlane<DisputedTerritory>(DisputedTherritoryPlane, 12, "ÝHTÝLAFLI BÖLGE", -60, -40, 90);
            PlacePlane<Land>(LandPlane, 13, "ARAZÝ", -60, -30, 90,7);
            PlacePlane<Land>(LandPlane, 14, "ARAZÝ", -60, -20, 90,8);
            PlacePlane<Seaport>(MagusaSeaportPlane, 15, "MAÐUSA LÝMANI", -60, -10, 90);
            PlacePlane<Land>(LandPlane, 16, "ARAZÝ", -60, 0, 90,9);
            PlacePlane<Land>(LandPlane, 17, "ARAZÝ", -60, 10, 90,10);
            PlacePlane<ChancePlane>(ChancePlane, 18, "ÞANS", -60, 20, 90);
            PlacePlane<Land>(LandPlane, 19, "ARAZÝ", -60, 30, 90,11);
            //Top Places
            PlacePlane<NightProfittering>(NightProfitteringPlane, 20, "GECE VURGUNU", -60, 40, 180);
            PlacePlane<Land>(LandPlane, 21, "ARAZÝ", -50, 40, 180,12);
            PlacePlane<TaxDiePlane>(TaxDiePlane, 22, "VERGÝ\n(ZAR)", -40, 40, 180);
            PlacePlane<Land>(LandPlane, 23, "ARAZÝ", -30, 40, 180,13);
            PlacePlane<Empty>(SaharaDesertPlane, 24, "SAHRA ÇÖLÜ", -20, 40, 180);
            PlacePlane<Seaport>(SamsunSeaportPlane, 25, "SAMSUN LÝMANI", -10, 40, 180);
            PlacePlane<Land>(LandPlane, 26, "ARAZÝ", 0, 40, 180,14);
            PlacePlane<Land>(LandPlane, 27, "ARAZÝ", 10, 40, 180,15);
            PlacePlane<LotteryPlane>(LotteryPlane, 28, "PÝYANGO", 20, 40, 180);
            PlacePlane<Land>(LandPlane, 29, "ARAZÝ", 30, 40, 180,16);
            PlacePlane<GoStart>(GoStartPlane, 30, "BAÞLANGICA GÝT", 40, 40, 180);
            PlacePlane<Land>(LandPlane, 31, "ARAZÝ", 50, 40, 180,17);
            //Right Places
            PlacePlane<Prison>(PrisonPlane, 32, "CEZAEVÝ", 60, 40, 270);
            PlacePlane<ChancePlane>(ChancePlane, 33, "ÞANS", 60, 30, 270);
            PlacePlane<Land>(LandPlane, 34, "ARAZÝ", 60, 20, 270,18);
            PlacePlane<Land>(LandPlane, 35, "ARAZÝ", 60, 10, 270,19);
            PlacePlane<Seaport>(IskenderunSeaportPlane, 36, "ÝSKENDERUN LÝMANI", 60, 0, 270);
            PlacePlane<Land>(LandPlane, 37, "ARAZÝ", 60, -10, 270,20);
            PlacePlane<LotteryPlane>(LotteryPlane, 38, "PÝYANGO", 60, -20, 270);
            PlacePlane<Land>(LandPlane, 39, "ARAZÝ", 60, -30, 270,21);
            Instantiate(MidGamePlane, Vector3.zero, Quaternion.identity);


            void PlacePlane<T>(GameObject planePre, int planeIndex, string planeName, int posx, int posz, int roty,int landIndex = -1) where T : MonoBehaviour, IPlane
            {
                var plane = Instantiate(planePre, new Vector3(posx, 0, posz), Quaternion.Euler(0, 0, 0));
                if (plane.transform.GetChild(0).gameObject.GetComponent<TextMeshPro>()) plane.transform.GetChild(0).gameObject.GetComponent<TextMeshPro>().text = planeName;
                plane.name = planeName;
                var placements = new List<Transform>
                {
                    plane.transform.GetChild(2).gameObject.transform,
                    plane.transform.GetChild(3).gameObject.transform,
                    plane.transform.GetChild(4).gameObject.transform,
                    plane.transform.GetChild(5).gameObject.transform,
                    plane.transform.GetChild(6).gameObject.transform,
                    plane.transform.GetChild(7).gameObject.transform,
                    plane.transform.GetChild(8).gameObject.transform,
                    plane.transform.GetChild(9).gameObject.transform,
                };
                plane.AddComponent(typeof(T));
                var comp = plane.GetComponent<T>();
                comp.Index = planeIndex;
                comp.Name = planeName;
                comp.Placements = placements;
                comp.GameObject = plane;
                comp.TurnedOnPlayers = new();
                if(typeof(T) == typeof(Land))
                {
                    Lands.Add(plane.GetComponent<Land>());
                }
                if (typeof(T) == typeof(Seaport))
                {
                    plane.GetComponent<Seaport>().Value = SeaportCost.BuyingCost;
                    Seaports.Add(plane.GetComponent<Seaport>());
                }

                Planes.Add(plane.GetComponent<T>());
            }
        }

        private static int CalculateBaseLandValue(Land landComp)
        {
            var wa = landComp.UndergroundResources.Water ? 1000 : 0;
            var oi = landComp.UndergroundResources.HydrocarbonResources.Oil * UndergroundResourcesRaritiesDefault.oil * 10;
            var ng = landComp.UndergroundResources.HydrocarbonResources.NaturalGas * UndergroundResourcesRaritiesDefault.ngas * 10;
            var co = landComp.UndergroundResources.Mines.Coal * UndergroundResourcesRaritiesDefault.coal * 10;
            var go = landComp.UndergroundResources.Mines.Gold * UndergroundResourcesRaritiesDefault.gold * 10;
            var ir = landComp.UndergroundResources.Mines.Iron * UndergroundResourcesRaritiesDefault.iron * 10;
            var ps = landComp.UndergroundResources.Mines.Phosphate * UndergroundResourcesRaritiesDefault.pspt * 10;
            var ur = landComp.UndergroundResources.Mines.Uranium * UndergroundResourcesRaritiesDefault.uran * 10;

            var basePrice = (wa + oi + ng + co + go + ir + ps + ur) * 3 + 20000 + Random.Range(-75, 25) * 100;
            basePrice -= basePrice % 1000;
            return (int)(basePrice * LandPriceMultiplyer);
        }
        private void SeparateLands()
        {
            string[] nameList = new string[22];
            bool[] waterList = new bool[22];
            int[] oilList = new int[22];
            int[] naturalGasList = new int[22];
            int[] coalList = new int[22];
            int[] goldList = new int[22];
            int[] ironList = new int[22];
            int[] phosphateList = new int[22];
            int[] uraniumList = new int[22];
            int[] waterAccessibilityList = new int[22];
            int[] hydroAccessibilityList = new int[22];
            int[] minesAccessibilityList = new int[22];
            int[] materialIndexList = new int[22];
            int[] baseLandValueList = new int[22];

            var inUseNameList = new List<string>();
            /////////////////////////////////////////////////////////////////////////////////////
            // 1. ADIM: Mevcut 10 rengin indekslerini hazýrla (0, 1, 2... 9)
            List<int> colorPool = new List<int>();
            //DetermineColorsOrdered(colorPool,3);
            if (Collect3Colors) DetermineColorsOrdered(colorPool, 3);
            else DetermineColorsRandom(colorPool);
            //////////////////////////////////////////////////////////////////////////////////////
            for (var i = 0; i < 22 /*Lands.Count*/; i++)
            {
                var land = Lands[i];
                land.LandIndex = i;
                while (true)
                {
                    var name = LandNames[Random.Range(0, LandNames.Count)];
                    if (!inUseNameList.Contains(name))
                    {
                        land.Name = name;
                        break;
                    }
                }
                inUseNameList.Add(land.Name);
                land.GameObject.transform.GetChild(0).transform.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = land.Name;
                land.GameObject.name = land.Name;

                if (isProvinceNames) UndergroundResourcesRarities = UndergroundResourcesRaritiesByProvince.TryGetValue(land.Name, out var rarity) ? rarity : (2, 9, 10, 8, 11, 8, 6, 17);
                else UndergroundResourcesRarities = UndergroundResourcesRaritiesByCountry.TryGetValue(land.Name, out var rarity) ? rarity : (2, 9, 10, 8, 11, 8, 6, 17);


                land.Color = ColorList[colorPool[i]];
                LandColorList.Add(ColorList[colorPool[i]]);
                land.GameObject.transform.GetChild(0).transform.GetChild(0).GetComponent<Image>().color = land.Color;

                //Debug.Log(
                //    $"<b>[ARAZÝ KAYNAK RARITY]</b> {land.Name}\n" +
                //    $"Water: {UndergroundResourcesRarities.water} | Oil: {UndergroundResourcesRarities.oil} | Natural Gas: {UndergroundResourcesRarities.ngas} | " +
                //    $"Coal: {UndergroundResourcesRarities.coal} | Gold: {UndergroundResourcesRarities.gold} | Iron: {UndergroundResourcesRarities.iron} | " +
                //    $"PSPT: {UndergroundResourcesRarities.pspt} | Uranium: {UndergroundResourcesRarities.uran}"
                //);


                var water = false;
                var oil = 0;
                var naturalGas = 0;
                var coal = 0;
                var gold = 0;
                var iron = 0;
                var phosphate = 0;
                var uranium = 0;

                water = Random.Range(0, UndergroundResourcesRarities.water) == 0;
                if (Random.Range(0, UndergroundResourcesRarities.oil) == 1) oil = OilPossibleValues[Random.Range(0, OilPossibleValues.Length)];
                if (Random.Range(0, UndergroundResourcesRarities.ngas) == 1) naturalGas = NaturalGasPossibleValues[Random.Range(0, NaturalGasPossibleValues.Length)];
                if (Random.Range(0, UndergroundResourcesRarities.coal) == 1) coal = CoalPossibleValues[Random.Range(0, CoalPossibleValues.Length)];
                if (Random.Range(0, UndergroundResourcesRarities.gold) == 1) gold = GoldPossibleValues[Random.Range(0, GoldPossibleValues.Length)];
                if (Random.Range(0, UndergroundResourcesRarities.iron) == 1) iron = IronPossibleValues[Random.Range(0, IronPossibleValues.Length)];
                if (Random.Range(0, UndergroundResourcesRarities.pspt) == 1) phosphate = PhosphatePossibleValues[Random.Range(0, PhosphatePossibleValues.Length)];
                if (Random.Range(0, UndergroundResourcesRarities.uran) == 1) uranium = UraniumPossibleValues[Random.Range(0, UraniumPossibleValues.Length)];

                land.UndergroundResources = new UndergroundResources
                {
                    Water = water,
                    HydrocarbonResources = new HydrocarbonResources
                    {
                        Oil = oil,
                        NaturalGas = naturalGas
                    },
                    Mines = new Mines
                    {
                        Coal = coal,
                        Gold = gold,
                        Iron = iron,
                        Phosphate = phosphate,
                        Uranium = uranium
                    },
                    WaterAccessibility = Random.Range(0, 2) == 1 ? Accessibility.Public : Accessibility.Locked,
                    HydrocarbonResourcesAccessibility = Random.Range(0, 3) == 1 ? Accessibility.Public : Accessibility.Locked,
                    MinesAccessibility = Random.Range(0, 3) == 1 ? Accessibility.Public : Accessibility.Locked
                };
                land.Value = CalculateBaseLandValue(land);
                land.GameObject.transform.GetChild(0).transform.GetChild(3).gameObject.GetComponent<TextMeshProUGUI>().text = land.Value.ToString("N0", new CultureInfo("tr-TR"));


                nameList[i] = land.Name;
                waterAccessibilityList[i] = (int)land.UndergroundResources.WaterAccessibility;
                hydroAccessibilityList[i] = (int)land.UndergroundResources.HydrocarbonResourcesAccessibility;
                minesAccessibilityList[i] = (int)land.UndergroundResources.MinesAccessibility;
                waterList[i] = land.UndergroundResources.Water;
                oilList[i] = land.UndergroundResources.HydrocarbonResources.Oil;
                naturalGasList[i] = land.UndergroundResources.HydrocarbonResources.NaturalGas;
                coalList[i] = land.UndergroundResources.Mines.Coal;
                goldList[i] = land.UndergroundResources.Mines.Gold;
                ironList[i] = land.UndergroundResources.Mines.Iron;
                phosphateList[i] = land.UndergroundResources.Mines.Phosphate;
                uraniumList[i] = land.UndergroundResources.Mines.Uranium;
                baseLandValueList[i] = land.Value;

            }

            //for (int i = 0; i < Lands.Count; i++)
            //{
            //    var i1 = i;
            //    Lands[i].gameObject.transform.GetChild(0).GetComponent<Canvas>().worldCamera = Camera.main;
            //    Lands[i].GameObject.transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
            //    Lands[i].GameObject.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() =>
            //    {
            //        UIManager.Instance.ShowLandCard(i1);
            //    });
            //}
            pv.RPC(nameof(SeperateLandsRPC), RpcTarget.OthersBuffered, nameList, waterList, oilList, naturalGasList, coalList,
                goldList, ironList, phosphateList, uraniumList, waterAccessibilityList, hydroAccessibilityList, minesAccessibilityList,
                materialIndexList, baseLandValueList);
        }

        [PunRPC]
        public void SeperateLandsRPC(string[] nameList, bool[] waterList, int[] oilList, int[] naturalGasList, int[] coalList,
            int[] goldList, int[] ironList, int[] phosphateList, int[] uraniumList, int[] waterAccessibilityList, int[] hydroAccessibilityList,
            int[] minesAccessibilityList, int[] materialIndexList, int[] baseLandValueList)
        {
            for (int i = 0; i < Lands.Count; i++)
            {
                var land = Lands[i];
                land.LandIndex = i;

                land.Name = nameList[i];
                LandColorList.Add(ColorList[materialIndexList[i]]);
                land.Color = ColorList[materialIndexList[i]];

                land.UndergroundResources = new UndergroundResources
                {
                    Water = waterList[i],
                    HydrocarbonResources = new HydrocarbonResources
                    {
                        Oil = oilList[i],
                        NaturalGas = naturalGasList[i]
                    },
                    Mines = new Mines
                    {
                        Coal = coalList[i],
                        Gold = goldList[i],
                        Iron = ironList[i],
                        Phosphate = phosphateList[i],
                        Uranium = uraniumList[i]
                    },
                    WaterAccessibility = (Accessibility)waterAccessibilityList[i],
                    HydrocarbonResourcesAccessibility = (Accessibility)hydroAccessibilityList[i],
                    MinesAccessibility = (Accessibility)minesAccessibilityList[i],
                };
                land.Value = baseLandValueList[i];
            }
        }

        private void InstantiatePlayers()
        {
            for (int i = 0; i < PhotonNetwork.PlayerList.Length; i++)
            {
                var photonPlayer = PhotonNetwork.PlayerList[i];

                // GÜVENLÝK SÝGORTASI: Eðer henüz CustomProperties gelmediyse varsayýlan deðerleri ver (ASLA ÇÖKMEZ)
                int playerIndex = photonPlayer.CustomProperties.TryGetValue("PlayerIndex", out object pIdx) ? (int)pIdx : i;
                string username = photonPlayer.CustomProperties.TryGetValue("Username", out object uName) ? (string)uName : (!string.IsNullOrEmpty(photonPlayer.NickName) ? photonPlayer.NickName : $"Oyuncu {i + 1}");
                int pieceIndex = photonPlayer.CustomProperties.TryGetValue("PieceIndex", out object pcIdx) ? (int)pcIdx : (i % PiecePrefabList.Count);

                var player = InstantiateOnePlayer(photonPlayer.ActorNumber, i, pieceIndex, username);
                PlayerList.Add(player);
            }

            if (PlayerList.Count > 0)
            {
                TurnedOnPlayer = PlayerList[0];
            }
        }
        private Player InstantiateOnePlayer(int actorNumber, int index, int pieceIndex, string name)
        {
            var piece = Instantiate(PiecePrefabList[pieceIndex]);
            var player = new Player
            {
                IsBot = false,
                ActorNumber = actorNumber, // <-- ASLA ÇAKIÞMAYAN TEK NUMARA
                Index = index,
                Name = name,
                Color = Utilities.GetPieceColor(pieceIndex),
                PieceObject = piece,
                Entities = new Entities
                {
                    Tl = StartingEntities.Tl,
                    Currency = StartingEntities.Currency,
                    Gold = StartingEntities.Gold,
                },
                Lands = new(),
                Seaports = new(),
                Position = new PlayerPosition { PlacedPlane = Planes[0], PositionOnPlane = index }
            };

            piece.transform.SetParent(player.Position.PlacedPlane.Placements[player.Position.PositionOnPlane].transform);
            piece.transform.localPosition = Vector3.up;
            Planes[0].TurnedOnPlayers.Add(player);
            return player;
        }

        public void DetermineColorsRandom(List<int> colorPool)
        {
            for (int k = 0; k < Lands.Count; k++)
            {
                colorPool.Add(k % ColorList.Count);
            }
            // MIX (Shuffle)
            for (int k = 0; k < colorPool.Count; k++)
            {
                int temp = colorPool[k];
                int randomIndex = Random.Range(k, colorPool.Count);
                colorPool[k] = colorPool[randomIndex];
                colorPool[randomIndex] = temp;
            }
        }

        public void DetermineColorsOrdered(List<int> colorPool, int oneColorCount)
        {
            // 1. ADIM: Mevcut 10 rengin indekslerini hazýrla (0, 1, 2... 9)
            List<int> availableColors = new List<int>();
            for (int c = 0; c < ColorList.Count; c++)
            {
                availableColors.Add(c);
            }

            // 2. ADIM: Renklerin geliþ sýrasýný karýþtýr (Böylece her oyunda farklý renkler denk gelir)
            for (int c = 0; c < availableColors.Count; c++)
            {
                int temp = availableColors[c];
                int randomIndex = Random.Range(c, availableColors.Count);
                availableColors[c] = availableColors[randomIndex];
                availableColors[randomIndex] = temp;
            }

            for (int k = 0; k < Lands.Count; k++)
            {
                // (k / 3) formülü sayesinde 0,0,0 - 1,1,1 - 2,2,2 þeklinde 3'erli gruplar üretir:
                int colorIndex = (k / oneColorCount) % availableColors.Count;
                colorPool.Add(availableColors[colorIndex]);
            }
        }

        // ===========================================================================================================
        // ====================== OYUNA YENÝ OYUNCU KATILDIÐINDA VEYA BÝR OYUNCU AYRILDIÐINDA ========================
        // ===========================================================================================================

        // ========================================================
        // 1. OYUNCU AYRILDIÐINDA (HERKESÝN EKRANINDAN SÝLME)
        // ========================================================
        public override void OnPlayerLeftRoom(Photon.Realtime.Player otherPlayer)
        {
            int leavingIndex = otherPlayer.CustomProperties.TryGetValue("PlayerIndex", out object pIdx)
                ? (int)pIdx
                : PlayerList.Count;
            var leavingPlayer = PlayerList.FirstOrDefault(p => p.Index == leavingIndex);

            if (leavingPlayer != null)
            {
                Utilities.SpecialNotification($"<color=red>[OYUNCU AYRILDI]</color> {leavingPlayer.Name} oyundan ayrýldý, varlýklarý temizleniyor...", 6f);

                // 1. Piyonunu sahneden yok et:
                if (leavingPlayer.PieceObject != null)
                {
                    Destroy(leavingPlayer.PieceObject);
                }

                // 2. Sahip olduðu arazileri ve üzerindeki mülkleri sýfýrla (sahipsiz yap):
                foreach (var land in Lands.Where(s => s.Owner != null && s.Owner == leavingPlayer))
                {
                    if (land.Estate != null) TransactionManager.SellEstate(land);
                    TransactionManager.SellLand(land);
                }

                // 3. Varsa sahip olduðu limanlarý sýfýrla:
                foreach (var port in Seaports.Where(s => s.Owner != null && s.Owner == leavingPlayer))
                {
                    TransactionManager.SellSeaport(port);
                }

                // 4. Sýra çýkan oyuncuda mýydý kontrol et:
                bool wasHisTurn = (TurnedOnPlayer == leavingPlayer);

                // 5. Listeden tamamen sil:
                PlayerList.Remove(leavingPlayer);

                // 6. Eðer sýra ondaysa oyunu kilitleme, hemen sýradakine devret:
                if (wasHisTurn && PlayerList.Count > 0)
                {
                    TurnManager.Instance.SwitchTurn();
                }

                // 7. Arayüzü ve Servet tablosunu tazele:
                UIManager.Instance?.RefreshUI();
            }
        }
        //// ========================================================
        //// 2. OYUNA YENÝ BÝRÝ GÝRDÝÐÝNDE (ORTADAN KATILMA)
        //// ========================================================
        //public override void OnPlayerEnteredRoom(Photon.Realtime.Player newPhotonPlayer)
        //{
        //    // Oyun sahnesi henüz kurulmadýysa karýþma
        //    if (!BootIsOver) return;

        //    Utilities.SpecialNotification($"<color=green>[YENÝ OYUNCU GÝRDÝ]</color> {newPhotonPlayer.NickName} odaya katýldý, senkronize ediliyor...", 6f);

        //    // ========================================================
        //    // GÜVENLÝ OKUMA: CustomProperties henüz inmediyse varsayýlanlarý al (ÇÖKMEYÝ ÖNLER):
        //    // ========================================================
        //    int playerIndex = newPhotonPlayer.CustomProperties.TryGetValue("PlayerIndex", out object pIdx)
        //        ? (int)pIdx
        //        : PlayerList.Count;

        //    string username = newPhotonPlayer.CustomProperties.TryGetValue("Username", out object uName)
        //        ? (string)uName
        //        : (!string.IsNullOrEmpty(newPhotonPlayer.NickName) ? newPhotonPlayer.NickName : $"Oyuncu {PlayerList.Count + 1}");

        //    int pieceIndex = newPhotonPlayer.CustomProperties.TryGetValue("PieceIndex", out object pcIdx)
        //        ? (int)pcIdx
        //        : (PlayerList.Count % PiecePrefabList.Count);

        //    // 1. Yeni oyuncunun piyonunu oluþtur ve listeye ekle:
        //    var newPlayer = InstantiateOnePlayer(newPhotonPlayer.ActorNumber,playerIndex, pieceIndex, username);
        //    PlayerList.Add(newPlayer);

        //    // SADECE MasterClient verileri odanýn hafýzasýna (RoomProperties) yazsýn:
        //    if (PhotonNetwork.IsMasterClient)
        //    {
        //        var roomData = new ExitGames.Client.Photon.Hashtable();

        //        // 1. Araziler ve Mülkler
        //        int landCount = Lands.Count;
        //        int[] landOwners = new int[landCount];
        //        int[] estateOwners = new int[landCount];
        //        int[] estateTypes = new int[landCount];

        //        for (int i = 0; i < landCount; i++)
        //        {
        //            landOwners[i] = Lands[i].Owner != null ? PlayerList.IndexOf(Lands[i].Owner) : -1;
        //            estateOwners[i] = (Lands[i].Estate != null && Lands[i].Estate.Owner != null)
        //                ? PlayerList.IndexOf(Lands[i].Estate.Owner)
        //                : -1;
        //            estateTypes[i] = Lands[i].Estate != null ? (int)Lands[i].Estate.Type : -1;
        //        }

        //        // 2. Limanlar
        //        int[] seaportOwners = new int[Seaports.Count];
        //        for (int i = 0; i < Seaports.Count; i++)
        //        {
        //            seaportOwners[i] = Seaports[i].Owner != null ? PlayerList.IndexOf(Seaports[i].Owner) : -1;
        //        }

        //        // 3. Oyuncu Durumlarý
        //        int playerCount = PlayerList.Count;
        //        int[] playerPlanes = new int[playerCount];
        //        int[] playerTLs = new int[playerCount];
        //        int[] playerCurs = new int[playerCount];
        //        int[] playerGolds = new int[playerCount];

        //        for (int p = 0; p < playerCount; p++)
        //        {
        //            var pl = PlayerList[p];
        //            playerPlanes[p] = Planes.IndexOf(pl.Position.PlacedPlane);
        //            playerTLs[p] = pl.Entities.Tl;
        //            playerCurs[p] = pl.Entities.Currency;
        //            playerGolds[p] = pl.Entities.Gold;
        //        }

        //        // Tüm verileri etiketleriyle dolduruyoruz:
        //        roomData["LandOwners"] = landOwners;
        //        roomData["EstateOwners"] = estateOwners;
        //        roomData["EstateTypes"] = estateTypes;
        //        roomData["SeaportOwners"] = seaportOwners;
        //        roomData["PlayerPlanes"] = playerPlanes;
        //        roomData["PlayerTLs"] = playerTLs;
        //        roomData["PlayerCurs"] = playerCurs;
        //        roomData["PlayerGolds"] = playerGolds;
        //        roomData["ActivePlayerIdx"] = PlayerList.IndexOf(TurnedOnPlayer);
        //        roomData["CurRate"] = CurrencyManager.TlToCurrency;
        //        roomData["GoldRate"] = CurrencyManager.TlToGold;
        //        roomData["CurrentTurn"] = GlobalEraManager.CurrentGlobalTurn;
        //        roomData["CurrentEra"] = (int)GlobalEraManager.CurrentEra;
        //        roomData["SyncReady"] = true; // Yeni oyuncuya "Gel ve al" bayraðý

        //        // Odaya yazýyoruz:
        //        PhotonNetwork.CurrentRoom.SetCustomProperties(roomData);
        //    }

        //    UIManager.Instance?.RefreshUI();
        //}
        //public override void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable propertiesThatChanged)
        //{
        //    // Sadece oyuna yeni giren istemci (Master olmayan) ve veriler hazýrsa çalýþsýn:
        //    if (!PhotonNetwork.IsMasterClient && propertiesThatChanged.ContainsKey("SyncReady"))
        //    {
        //        StartCoroutine(WaitAndSyncFromRoom());
        //    }
        //}

        //private IEnumerator WaitAndSyncFromRoom()
        //{
        //    // Kendi tahtasý kurulana kadar bekle:
        //    yield return new WaitUntil(() => BootIsOver);

        //    var props = PhotonNetwork.CurrentRoom.CustomProperties;

        //    // 1. Kurlarý ve Çaðý çek
        //    CurrencyManager.TlToCurrency = (float)props["CurRate"];
        //    CurrencyManager.TlToGold = (float)props["GoldRate"];
        //    GlobalEraManager.CurrentGlobalTurn = (int)props["CurrentTurn"];
        //    GlobalEraManager.CurrentEra = (GlobalEra)(int)props["CurrentEra"];

        //    // 2. Oyuncularý çek
        //    int[] playerPlanes = (int[])props["PlayerPlanes"];
        //    int[] playerTLs = (int[])props["PlayerTLs"];
        //    int[] playerCurs = (int[])props["PlayerCurs"];
        //    int[] playerGolds = (int[])props["PlayerGolds"];

        //    for (int p = 0; p < PlayerList.Count; p++)
        //    {
        //        if (p < playerTLs.Length)
        //        {
        //            PlayerList[p].Entities.Tl = playerTLs[p];
        //            PlayerList[p].Entities.Currency = playerCurs[p];
        //            PlayerList[p].Entities.Gold = playerGolds[p];

        //            var targetPlane = Planes[playerPlanes[p]];
        //            PlayerList[p].Position.PlacedPlane = targetPlane;
        //            if (PlayerList[p].PieceObject != null)
        //            {
        //                PlayerList[p].PieceObject.transform.SetParent(targetPlane.Placements[PlayerList[p].Position.PositionOnPlane].transform);
        //                PlayerList[p].PieceObject.transform.localPosition = Vector3.up;
        //            }
        //        }
        //    }

        //    int activeIdx = (int)props["ActivePlayerIdx"];
        //    if (activeIdx != -1 && activeIdx < PlayerList.Count) TurnedOnPlayer = PlayerList[activeIdx];

        //    // 3. Arazileri ve Mülkleri çek
        //    int[] landOwners = (int[])props["LandOwners"];
        //    int[] estateOwners = (int[])props["EstateOwners"];
        //    int[] estateTypes = (int[])props["EstateTypes"];

        //    for (int i = 0; i < Lands.Count; i++)
        //    {
        //        int ownerIdx = landOwners[i];
        //        if (ownerIdx != -1 && ownerIdx < PlayerList.Count)
        //        {
        //            Lands[i].Owner = PlayerList[ownerIdx];
        //            if (!PlayerList[ownerIdx].Lands.Contains(Lands[i])) PlayerList[ownerIdx].Lands.Add(Lands[i]);

        //            int estateOwnerIdx = estateOwners[i];
        //            if (estateOwnerIdx != -1 && estateOwnerIdx < PlayerList.Count)
        //            {
        //                var land = Lands[i];
        //                var estateType = (EstateType)estateTypes[i];

        //                // Mülk sýnýfýný baðla:
        //                switch (estateType)
        //                {
        //                    case EstateType.ArgiculturalLand: land.Estate = new ArgiculturalLand { Owner = land.Owner, IsActive = true, Type = EstateType.ArgiculturalLand }; break;
        //                    case EstateType.NuclearReactor: land.Estate = new NuclearReactor { Owner = land.Owner, IsActive = true, Type = EstateType.NuclearReactor }; break;
        //                    case EstateType.GoldRefinery: land.Estate = new GoldRefinery { Owner = land.Owner, IsActive = true, Type = EstateType.GoldRefinery }; break;
        //                    case EstateType.OilRefinery: land.Estate = new OilRefinery { Owner = land.Owner, IsActive = true, Type = EstateType.OilRefinery }; break;
        //                    case EstateType.ThermalReactor: land.Estate = new ThermalReactor { Owner = land.Owner, IsActive = true, Type = EstateType.ThermalReactor }; break;
        //                    case EstateType.IronSteelFactory: land.Estate = new IronSteelFactory { Owner = land.Owner, IsActive = true, Type = EstateType.IronSteelFactory }; break;
        //                    case EstateType.FertilizerFactory: land.Estate = new FertilizerFactory { Owner = land.Owner, IsActive = true, Type = EstateType.FertilizerFactory }; break;
        //                    case EstateType.FinancialCenter: land.Estate = new FinancialCenter { Owner = land.Owner, IsActive = true, Type = EstateType.FinancialCenter }; break;
        //                    case EstateType.BankBranch: land.Estate = new BankBranch { Owner = land.Owner, IsActive = true, Type = EstateType.BankBranch }; break;
        //                    case EstateType.Complex: land.Estate = new Complex { Owner = land.Owner, IsActive = true, Type = EstateType.Complex }; break;
        //                }
        //                land.Estate.Land = land;
        //                UIManager.Instance?.BuildEstatePhysical(i, (int)estateType);
        //                land.Estate.Owner = PlayerList[estateOwnerIdx];
        //            }
        //        }
        //    }

        //    // 4. Limanlarý çek
        //    int[] seaportOwners = (int[])props["SeaportOwners"];
        //    for (int i = 0; i < Seaports.Count; i++)
        //    {
        //        int ownerIdx = seaportOwners[i];
        //        if (ownerIdx != -1 && ownerIdx < PlayerList.Count)
        //        {
        //            Seaports[i].Owner = PlayerList[ownerIdx];
        //            if (!PlayerList[ownerIdx].Seaports.Contains(Seaports[i])) PlayerList[ownerIdx].Seaports.Add(Seaports[i]);
        //        }
        //    }

        //    // Ekraný güncelle
        //    UIManager.Instance?.RefreshUI();
        //}
    }
}
