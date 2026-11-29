using Assets.ScriptsEmlakOyunu;
using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AccessUtility;
using Random = UnityEngine.Random;

public class CardManager : MonoBehaviour
{
    [SerializeField] private GameObject CARDOBJ;
    public static CardManager Instance;
    private PhotonView pv;

    // 50'lik listeden sýrayla çekmek için sayaçlar (Her iki tarafta da senkron ilerler)
    private int landRandomPointer = 0;
    private int seaportRandomPointer = 0;

    private List<int> remainingChanceCards = new();
    private List<int> remainingLotteryCards = new();

    private Action currentCardAction;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        pv = GetComponent<PhotonView>();
    }

    IEnumerator Start()
    {
        // 1. DÜZELTME: Sadece boot'u deðil, RASTGELE LÝSTELERÝN DOLMASINI DA BEKLE!
        yield return new WaitUntil(() => Bootstrap.BootIsOver &&
                                         LandRandomList != null && LandRandomList.Count > 0 &&
                                         SeaportRandomList != null && SeaportRandomList.Count > 0 &&
                                         Lands != null && Lands.Count > 0);

        InitializeChanceCards();
        InitializeLotteryCards();

        // ========================================================
        // YENÝ EKLENEN KISIM: Sadece MasterClient tohumu belirler ve herkese daðýtýr
        // ========================================================
        if (PhotonNetwork.IsMasterClient)
        {
            int chanceSeed = Random.Range(1, 999999);
            int lotterySeed = Random.Range(1, 999999);

            // RpcTarget.All sayesinde hem kendisinde hem diðer oyuncuda desteyi karýþtýrýr
            //pv.RPC(nameof(SyncDecksRPC), RpcTarget.All, chanceSeed, lotterySeed);
        }

    }
    private void InitializeLotteryCards()
    {
        var dieManager = DieManager.Instance;
        var movementManager = MovementManager.Instance;

        // 1. Büyük Ýkramiye (Sermayenin 1/4'ü)
        AddLotteryCard("<b>BÜYÜK ÝKRAMÝYE VURDU!</b>\nTalih kuþu kondu! Kasadan tek seferde 50.000 TL al!", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 50000);
            Utilities.EndTurn();
        });

        // 1. Büyük Ýkramiye (Sermayenin 1/4'ü)
        AddLotteryCard("<b>KAZA!</b>\nArabanla bariyerlere hýzla çarptýn! Tamir masrafý için 34.500 TL öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 34500);
            Utilities.EndTurn();
        });

        // 1. Büyük Ýkramiye (Sermayenin 1/4'ü)
        AddLotteryCard("<b>HASTANE MASRAFI!</b>\nNadir görülen bir hastalýða yakalandýn. Özel hastane masrafý için 40.000 TL öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 40000);
            Utilities.EndTurn();
        });

        // 1. Büyük Ýkramiye (Sermayenin 1/4'ü)
        AddLotteryCard("<b>PATRONDAN AVANS!</b>\nPatrondan avans istedin ve nasýl olduysa sana 13.500 TL verdi.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 13500);
            Utilities.EndTurn();
        });

        // 1. Büyük Ýkramiye (Sermayenin 1/4'ü)
        AddLotteryCard("<b>OKULLAR AÇILDI!</b>\nÇocuklara kýrtasiye ve kýyafet masrafý için 12.000 TL harçlýk ver.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 12000);
            Utilities.EndTurn();
        });

        // 1. Büyük Ýkramiye (Sermayenin 1/4'ü)
        AddLotteryCard("<b>EVLÝLÝK YILDÖNÜMÜ!</b>\nEvlilik yýldönümünüzü ununttun. Eve dönerken bir hediye aldýn, 8.000 TL öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 8000);
            Utilities.EndTurn();
        });

        // 2. Liman Navlun Primi (Liman maliyeti 30k, ödül çok tatlý)
        AddLotteryCard("<b>LÝMAN NAVLUN GELÝRÝ!</b>\nDeniz ticareti canlandý! Sahip olduðun her Liman için kasadan 8.000 TL navlun al.", () =>
        {
            int portCount = Seaports.Count(s => s.Owner == TurnedOnPlayer);
            int reward = portCount * 8000;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, reward);
            Utilities.EndTurn();
        });

        // 3. Açýk Maden/Kaynak Teþviki (Keþif maliyetlerini amorti eder)
        AddLotteryCard("<b>STRATEJÝK HAMMADDE PRÝMÝ!</b>\nArazilerinde yapýlmýþ her keþif baþýna kasadan 2.500 TL teþvik topla.", () =>
        {
            int unlockedCount = 0;
            foreach (var land in TurnedOnPlayer.Lands)
            {
                if (land.UndergroundResources.WaterAccessibility != Accessibility.Locked) unlockedCount++;
                if (land.UndergroundResources.MinesAccessibility != Accessibility.Locked) unlockedCount++;
                if (land.UndergroundResources.HydrocarbonResourcesAccessibility != Accessibility.Locked) unlockedCount++;
            }
            int reward = unlockedCount * 2500;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, reward);
            Utilities.EndTurn();
        });

        // 4. Doðrudan Döviz Ýkramiyesi (250 $ = 7.500 TL)
        AddLotteryCard("<b>BANKACILIK TEMETTÜSÜ!</b>\nYabancý fonlardan döviz kâr payý yattý! Kasadan doðrudan 600 $ al.", () =>
        {
            TransactionManager.TakeCurrencyFromSafe(TurnedOnPlayer, 600);
            Utilities.EndTurn();
        });

        // 4. Doðrudan Döviz Ýkramiyesi (250 $ = 7.500 TL)
        AddLotteryCard("<b>BANKACILIK TEMETTÜSÜ!</b>\nYabancý fonlardan döviz kâr payý yattý! Kasadan doðrudan 700 $ al.", () =>
        {
            TransactionManager.TakeCurrencyFromSafe(TurnedOnPlayer, 700);
            Utilities.EndTurn();
        });

        // 4. Doðrudan Döviz Ýkramiyesi (250 $ = 7.500 TL)
        AddLotteryCard("<b>BAHÞÝÞ!</b>\nYabancý turist masaya 10$ bahþiþ býraktý.", () =>
        {
            TransactionManager.TakeCurrencyFromSafe(TurnedOnPlayer, 10);
            Utilities.EndTurn();
        });

        // 5. Doðrudan Altýn Ýkramiyesi (10 gr = 25.000 TL)
        AddLotteryCard("<b>DARPHANE ALTIN ÖDÜLÜ!</b>\nÖzel basým cumhuriyet altýný kazandýn! Kasadan doðrudan 12 Gram Altýn al.", () =>
        {
            TransactionManager.TakeGoldFromSafe(TurnedOnPlayer, 12);
            Utilities.EndTurn();
        });

        // 5. Doðrudan Altýn Ýkramiyesi (10 gr = 25.000 TL)
        AddLotteryCard("<b>TAKI TÖRENÝ!</b>\nTaký töreninde sývýþamadýn. Damada 1 tam altýn tak.", () =>
        {
            TransactionManager.TakeGoldFromSafe(TurnedOnPlayer, 7);
            Utilities.EndTurn();
        });

        // 6. Doðum Günü (Masadan para toplama)
        AddLotteryCard("<b>DOÐUM GÜNÜN KUTLU OLSUN!</b>\nKutlama zamaný! Masadaki diðer tüm oyuncular sana 4.000'er TL hediye verir.", () =>
        {
            foreach (var p in PlayerList.Where(x => x != TurnedOnPlayer))
            {
                TransactionManager.Pay(p, TurnedOnPlayer, 4000);
            }
            Utilities.EndTurn();
        });

        // 7. Sanayi ve Fabrika Hiybesi (Her tesis için 20k)
        AddLotteryCard("<b>YERLÝ ÜRETÝM HÝBESÝ!</b>\nSanayi hamlesi! Sahip olduðun her fabrika/reaktör baþýna kasadan 10.000 TL al.", () =>
        {
            int factoryCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type is EstateType.FertilizerFactory or EstateType.IronSteelFactory or EstateType.NuclearReactor or EstateType.ThermalReactor);
            int reward = factoryCount * 10000;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, reward);
            Utilities.EndTurn();
        });

        // 8. Tapu Deðerleme Primi
        AddLotteryCard("<b>ARSA VE ÝMAR DEÐERLEMESÝ!</b>\nSahip olduðun her tapulu arazi için Hazine'den 5.000 TL deðerleme desteði al.", () =>
        {
            int landCount = TurnedOnPlayer.Lands.Count;
            int reward = landCount * 5000;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, reward);
            Utilities.EndTurn();
        });

        // 9. Enflasyon Farký (Herkese eþit para)
        AddLotteryCard("<b>ENFLASYON FARKI ÖDEMESÝ!</b>\nRefah payý zammý! Masadaki TÜM oyuncular kasadan eþit olarak 11.000'er TL alýr.", () =>
        {
            foreach (var p in PlayerList)
            {
                TransactionManager.TakeMoneyFromSafe(p, 11000);
            }
            Utilities.EndTurn();
        });

        // 10. Þirket Halka Arzý (IPO)
        AddLotteryCard("<b>HALKA ARZ (IPO) PATLAMASI!</b>\nBorsada tavan serisi yakaladýn! Kasadan 28.000 TL nakit kâr topla.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 28000);
            Utilities.EndTurn();
        });

        // 11. Zar Çarpaný Þansý
        AddLotteryCard("<b>ÞANS ZARI: KATLAMALI KAZANÇ!</b>\nZarlarý at: (Zarlarýn Toplamý x 3.000 TL) kasadan hibe al!", () =>
        {
            dieManager.DieAndAction(() =>
            {
                int total = dieManager.DIE1 + dieManager.DIE2;
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, total * 3000);
                Utilities.EndTurn();
            });
        });

        // 12. Servet Vergisi (Lideri törpüler)
        AddLotteryCard("<b>SERVET VERGÝSÝ DÝLÝMÝ!</b>\nMaliye denetimi! Masanýn en zengin (1.) oyuncusu Hazineye 30.000 TL vergi öder.", () =>
        {
            var richest = PlayerList.OrderByDescending(p => UIManager.CalculatePlayerNetWorth(p)).FirstOrDefault();
            if (richest != null) TransactionManager.GiveMoneyToSafe(richest, 30000);
            Utilities.EndTurn();
        });

        // 13. KOBÝ Can Suyu (Düþeni kaldýrýr)
        AddLotteryCard("<b>KOBÝ CAN SUYU DESTEÐÝ!</b>\nEkonomik kalkan! Masanýn en fakir oyuncusuna kasadan 50.000 TL can suyu!", () =>
        {
            var poorest = PlayerList.OrderBy(p => UIManager.CalculatePlayerNetWorth(p)).FirstOrDefault();
            if (poorest != null) TransactionManager.TakeMoneyFromSafe(poorest, 50000);
            Utilities.EndTurn();
        });

        // 14. Borsa Boða Piyasasý
        AddLotteryCard("<b>BORSADA BOÐA SEZONU!</b>\nPiyasalar coþtu! Hem Dolar hem Altýn anýnda %10 deðer kazandý!", () =>
        {
            MarketManager.Instance.MultiplyRates(1.10f, 1.10f);
            Utilities.EndTurn();
        });

        // 15. Çay-Simit (Hafif nefes alma)
        AddLotteryCard("<b>OFÝSE ÇAY-SÝMÝT ISMARLADIN!</b>\nPatronluðun þanýndandýr, çalýþanlara çay ýsmarladýn. Kasaya 200 TL öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 200);
            Utilities.EndTurn();
        });
        AddLotteryCard("<b>ROBIN HOOD ADALETÝ!</b>\nZenginden alýp fakire! Masanýn en zengin oyuncusu, en fakir oyuncuya 30.000 TL nakit öder!", () =>
        {
            var richest = PlayerList.OrderByDescending(p => UIManager.CalculatePlayerNetWorth(p)).FirstOrDefault();
            var poorest = PlayerList.OrderBy(p => UIManager.CalculatePlayerNetWorth(p)).FirstOrDefault();
            if (richest != null && poorest != null && richest != poorest)
            {
                TransactionManager.Pay(richest, poorest, 30000);
            }
            Utilities.EndTurn();
        });

        // 2. Uluslararasý Tahkim Zaferi
        AddLotteryCard("<b>TAHKÝM MAHKEMESÝ ZAFERÝ!</b>\nYabancý ortakla davayý kazandýn! Kasadan 33.000 TL tazminat tahsil et.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 33000);
            Utilities.EndTurn();
        });

        // 3. Çatý Tipi Güneþ Enerjisi (GES) Tasarrufu
        AddLotteryCard("<b>ÇATI GES DÖNÜÞÜMÜ!</b>\nSahip olduðun her mülk baþýna kasadan 5.000 TL tasarruf primi al.", () =>
        {
            int estateCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null);
            int reward = estateCount * 5000;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, reward);
            Utilities.EndTurn();
        });

        // 4. Kýþlýk Montun Cebi (Tatlý para)
        AddLotteryCard("<b>KIÞLIK MONTUN CEBÝ!</b>\nDolaptaki eski kabanýný giydin ve cebinde unuttuðun 5.000 TL nakit parayý buldun! Kasadan al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 5000);
            Utilities.EndTurn();
        });

        // 5. Liman Ýttifaký ve Navlun
        AddLotteryCard("<b>DENÝZ TAÞIMACILIÐI ÝTTÝFAKI!</b>\nLiman sahipleri kasadan 9.000'er TL navlun bedeli toplar.", () =>
        {
            bool hasPort = Seaports.Any(s => s.Owner == TurnedOnPlayer);
            if (hasPort)
            {
                foreach (var p in PlayerList.Where(x => x != TurnedOnPlayer))
                {
                    TransactionManager.Pay(p, TurnedOnPlayer, 9000);
                }
            }
            Utilities.EndTurn();
        });

        // 6. Aþiret Düðünü / Taký Merasimi
        AddLotteryCard("<b>DÜÐÜN DERNEK KURULDU!</b>\nKutlama zamaný! Masadaki diðer tüm oyuncular sana 2 gr altýn takar.", () =>
        {
            foreach (var p in PlayerList.Where(x => x != TurnedOnPlayer))
            {
                TransactionManager.TakeGoldFromSafe(TurnedOnPlayer, 2);
            }
            Utilities.EndTurn();
        });

        // 6. Aþiret Düðünü / Taký Merasimi
        AddLotteryCard("<b>KURBAN PARASI!</b>\nKurban bayramýna son 2 gün! Tacieden 18.000 TL'ye bir düve aldýn, parasýný öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 18000);
            Utilities.EndTurn();
        });

        // 7. Hazine Kur Korumasý (Döviz tutana prim)
        AddLotteryCard("<b>HAZÝNE KUR DESTEÐÝ!</b>\nHesabýndaki her 500 $ döviz için Hazine'den 2.000 TL kur farký desteði al.", () =>
        {
            int doviz = TurnedOnPlayer.Entities.Currency;
            int bonus = (doviz / 500) * 2000;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, bonus);
            Utilities.EndTurn();
        });

        // 7. Hazine Kur Korumasý (Döviz tutana prim)
        AddLotteryCard("<b>HAZÝNE KUR DESTEÐÝ!</b>\nHesabýndaki her 5 gr altýn için Hazine'den 1.500 TL kur farký desteði al.", () =>
        {
            int altin = TurnedOnPlayer.Entities.Gold;
            int bonus = (altin / 5) * 1500;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, bonus);
            Utilities.EndTurn();
        });

        // 8. Doðrudan Altýn Hediyesi
        AddLotteryCard("<b>DARPHANE KÜLÇE ALTIN PRÝMÝ!</b>\nYatýrým fonun deðer kazandý! Kasadan doðrudan 10 Gram Altýn al.", () =>
        {
            TransactionManager.TakeGoldFromSafe(TurnedOnPlayer, 10);
            Utilities.EndTurn();
        });

        // 9. Karma Finans Kazancý (TL + Döviz)
        AddLotteryCard("<b>ARBÝTRAJ VE TÝCARET VURGUNU!</b>\nPiyasa farkýndan kâr ettin! Kasadan 15.000 TL nakit ve 200 $ döviz al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 15000);
            TransactionManager.TakeCurrencyFromSafe(TurnedOnPlayer, 200);
            Utilities.EndTurn();
        });

        // 10. Sanayi Odasý Ýhracat Teþviki
        AddLotteryCard("<b>SANAYÝ ODASI ÝHRACAT ÖDÜLÜ!</b>\nYýlýn sanayicisi seçildin! Kasadan doðrudan 26.000 TL hibe al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 26000);
            Utilities.EndTurn();
        });

        // 10. Sanayi Odasý Ýhracat Teþviki
        AddLotteryCard("<b>ZÝRAAT ODASI ÝHRACAT ÖDÜLÜ!</b>\nYýlýn rençberi seçildin! Kasadan doðrudan 32.000 TL hibe al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 32000);
            Utilities.EndTurn();
        });
    }

    private void InitializeChanceCards()
    {
        var dieManager = DieManager.Instance;
        var movementManager = MovementManager.Instance;
        var prisonPlane = Planes[32];

        // 1. Elektrik Zammý (Ýkili Etki - Reaktörü olan kazanýr, olmayan faturayý öder)
        AddChanceCard("<b>ELEKTRÝK ZAMMI!</b>\nReaktörü olanlar kasadan 22.000 TL elektrik geliri alýr; reaktörü olmayanlar 13.000 TL fatura öder!", () =>
        {
            bool hasEnergy = TurnedOnPlayer.Lands.Any(l => l.Estate != null &&
                (l.Estate.Type == EstateType.ThermalReactor || l.Estate.Type == EstateType.NuclearReactor));

            if (hasEnergy) TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 22000);
            else TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 13000);

            Utilities.EndTurn();
        });

        // 2. Su Krizi (Su kaynaðýný devasa deðerli kýlar)
        AddChanceCard("<b>SU KRÝZÝ & ÞÝÞELEME!</b>\nKuraklýk baþladý! Arazisinde SU kaynaðý olanlar kasadan 7.500 TL su satýþ geliri toplar!", () =>
        {
            bool hasWater = TurnedOnPlayer.Lands.Any(l => l.UndergroundResources.Water && l.UndergroundResources.WaterAccessibility != Accessibility.Locked);
            int reward = hasWater ? 7500 : 0;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, reward);
            Utilities.EndTurn();
        });

        // 2. Su Krizi (Su kaynaðýný devasa deðerli kýlar)
        AddChanceCard("<b>SEL BASKINI!</b>\nÜlke geneli þiddetli yaðýþ! Tarým arazisi olanlar masraflarý için kasaya 24.000 TL ödesin.", () =>
        {
            foreach (var p in PlayerList)
            {
                if (p.Lands.Any(l => l.Estate != null && l.Estate.Type is EstateType.ArgiculturalLand))
                    TransactionManager.GiveMoneyToSafe(p, 24000);
            }
            Utilities.EndTurn();
        });

        // 3. Bedava Arama / Sondaj (16k tasarruf saðlar!)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>DEVLET KEÞÝF MÜJDESÝ!</b>\n{targetLand.Name} arazisindeki kilitli maden, hidrokarbon ve su devletçe BEDAVA açýldý!";
            return (desc, () =>
            {
                targetLand.UndergroundResources.WaterAccessibility = Accessibility.Public;
                targetLand.UndergroundResources.MinesAccessibility = Accessibility.Public;
                targetLand.UndergroundResources.HydrocarbonResourcesAccessibility = Accessibility.Public;
                Utilities.EndTurn();
            }
            );
        });

        // 4. Zengin Petrol Damarý (+30 Petrol)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>SU ÇIKTI!</b>\n{targetLand.Name} arazisinde su çýktý!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Water", +1);
                Utilities.EndTurn();
            }
            );
        });

        // 4. Zengin Petrol Damarý (+30 Petrol)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>SÝYAH ÝNCÝ FIÞKIRIYOR!</b>\n{targetLand.Name} arazisinde petrol fýþkýrdý! %30 Petrol eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Oil", +30);
                Utilities.EndTurn();
            }
            );
        });

        // 4. Zengin Petrol Damarý (+30 Petrol)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>HUSÝLERDEN ÝHA SALDIRISI!</b>\n{targetLand.Name} arazisinde rafineri alarmý! %20 Petrol kaybedildi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Oil", -20);
                Utilities.EndTurn();
            }
            );
        });

        // 5. Zengin Doðalgaz Damarý (+30 Doðalgaz)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>DOÐALGAZ BORULARI BAÐLANDI!</b>\n{targetLand.Name} arazisinde dev gaz rezervi bulundu! %25 Doðalgaz eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "NaturalGas", +25);
                Utilities.EndTurn();
            }
            );
        });
        

        // 5. Zengin Doðalgaz Damarý (+30 Doðalgaz)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>BORU HATTI KAZASI!</b>\n{targetLand.Name} arazisinde doðal gaz borusu hasar aldý! %20 Doðalgaz kaybedildi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "NaturalGas", -25);
                Utilities.EndTurn();
            }
            );
        });

        // 5. Zengin Kömür Damarý (+30 Kömür)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>KÖMÜR MADENÝ KURULDU!</b>\n{targetLand.Name} arazisinde kömür madeni bulundu! %35 Kömür eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Coal", +35);
                Utilities.EndTurn();
            }
            );
        });

        // 5. Zengin Kömür Damarý (+30 Kömür)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>MADEN FACÝASI!</b>\n{targetLand.Name} arazisinde kömür madeni çöktü! %20 Kömür kaybedildi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Coal", -20);
                Utilities.EndTurn();
            }
            );
        });

        // 5. Zengin Altýn Damarý (+30 Altýn)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>ALTIN ARAMA ÇALIÞMASI!</b>\n{targetLand.Name} arazisinde altýn bulundu! %25 Altýn eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Gold", +25);
                Utilities.EndTurn();
            }
            );
        });

        // 5. Zengin Demir Damarý (+30 Demir)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>DEMÝR DÖKÜM ZAMANI!</b>\n{targetLand.Name} arazisinde demir madeni bulundu! %40 Demir eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Iron", +40);
                Utilities.EndTurn();
            }
            );
        });

        // 5. Zengin Fosfat Damarý (+30 Fosfat)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>GÜBRE ATILIMI!</b>\n{targetLand.Name} arazisinde fosfat yataðý bulundu! %55 Fosfat eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Phosphate", +55);
                Utilities.EndTurn();
            }
            );
        });

        // 5. Zengin Uranyum Damarý (+30 Uranyum)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>NÜKLEER ÞANS!</b>\n{targetLand.Name} arazisinde uranyum rezervi bulundu! %20 Uranyum eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Uranium", +20);
                Utilities.EndTurn();
            }
            );
        });

        // 6. En Deðerli Mülke %20 Teþvik
        AddChanceCard("<b>STRATEJÝK YATIRIM TEÞVÝKÝ!</b>\nSanayi Bakanlýðý en pahalý tesisin için harcadýðýn paranýn %20'si kadar doðrudan hibe verdi!", () =>
        {
            int maxCost = 0;
            foreach (var l in TurnedOnPlayer.Lands)
            {
                if (l.Estate != null)
                {
                    int cost = AccessUtility.EstateCostsByEnum[l.Estate.Type].BuildingCost;
                    if (cost > maxCost) maxCost = cost;
                }
            }
            int reward = maxCost / 5;
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, reward);
            Utilities.EndTurn();
        });

        // 7. FED Faiz Ýndirimi (Dolar Zýplar)
        AddChanceCard("<b>MERKEZ BANKASI FAÝZ ÞOKU!</b>\nPiyasalar sarsýldý! Dolar kuru anýnda %15 yükseldi!", () =>
        {
            MarketManager.Instance.MultiplyRates(1.15f, 1.00f);
            Utilities.EndTurn();
        });

        // 8. Ons Altýn Rallisi (Altýn Zýplar)
        AddChanceCard("<b>GÜVENLÝ LÝMAN ALTIN RALLÝSÝ!</b>\nOns altýn rekor kýrdý! Altýn kuru anýnda %15 fýrladý!", () =>
        {
            MarketManager.Instance.MultiplyRates(1.00f, 1.15f);
            Utilities.EndTurn();
        });

        // 9. Dip Fýrsatý (Dolar Çakýlýr, Alým Fýrsatý)
        AddChanceCard("<b>DÝP ALIM FIRSATI!</b>\nPiyasada panik satýþý! Dolar kuru anýnda %12 çakýldý, ucuza döviz kapatma fýrsatý!", () =>
        {
            MarketManager.Instance.MultiplyRates(0.88f, 1.00f);
            Utilities.EndTurn();
        });

        // 10. Yeþil Dalga (Hýzlý ilerleme)
        AddChanceCard("<b>YEÞÝL DALGA TRAFÝK!</b>\nYollar bomboþ, tam gaz ilerle! 4 kare ileri git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 4, DefaultStepDelay);
        });

        // 10. Yeþil Dalga (Hýzlý ilerleme)
        AddChanceCard("<b>YEÞÝL DALGA TRAFÝK!</b>\nYollar bomboþ, tam gaz ilerle! 5 kare ileri git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 5, DefaultStepDelay);
        });

        // 10. Yeþil Dalga (Hýzlý ilerleme)
        AddChanceCard("<b>YEÞÝL DALGA TRAFÝK!</b>\nYollar bomboþ, tam gaz ilerle! 2 kare ileri git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 2, DefaultStepDelay);
        });

        // 11. U Dönüþü (Geriye gitme)
        AddChanceCard("<b>YOL ÇALIÞMASI VAR!</b>\nTünel tadilatta, geri dönmek zorundasýn. 3 kare geriye git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, -3, DefaultStepDelay);
        });

        // 11. U Dönüþü (Geriye gitme)
        AddChanceCard("<b>YOL ÇALIÞMASI VAR!</b>\nTünel tadilatta, geri dönmek zorundasýn. 2 kare geriye git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, -2, DefaultStepDelay);
        });

        // 11. U Dönüþü (Geriye gitme)
        AddChanceCard("<b>YOL ÇALIÞMASI VAR!</b>\nTünel tadilatta, geri dönmek zorundasýn. 4 kare geriye git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, -4, DefaultStepDelay);
        });

        // 12. Liman Ekspresi (Limanlara hareket)
        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            string desc = $"<b>EKSPRES TÝCARET SEFERÝ!</b>\nTransit ihracat için hemen {targetSeaport.Name}'na hareket et!";
            return (desc, () => movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay));
        });

        // 12. Liman Ekspresi (Limanlara hareket)
        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            string desc = $"<b>EKSPRES KARGO SEFERÝ!</b>\nKargo ihracat için hemen {targetSeaport.Name}'na hareket et!";
            return (desc, () => movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay));
        });

        // 13. Baþlangýç Maaþý
        AddChanceCard("<b>YÖNETÝM KURULU ÇAÐRISI!</b>\nDoðrudan Baþlangýç karesine dön ve 20.000 TL al!", () =>
        {
            movementManager.Move(TurnedOnPlayer, Planes[0], FastStepDelay);
        });

        // 14. Kumar Zarý (Cezaevi riski)
        AddChanceCard("<b>BÜYÜK ÝHALE RÝSKÝ!</b>\nZarlarý at: Toplam 7 ve üzeri gelirse 17.000 TL kazan, altý gelirse Cezaevine git!", () =>
        {
            dieManager.DieAndAction(() =>
            {
                int total = dieManager.DIE1 + dieManager.DIE2;
                if (total >= 7)
                {
                    TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 17000);
                    Utilities.EndTurn();
                }
                else
                {
                    movementManager.Move(TurnedOnPlayer, prisonPlane, FastStepDelay);
                }
            });
        });

        // 15. Sakin Gün (Nefes alma)
        AddChanceCard("<b>PÝYASALAR HUZURLU!</b>\nBugün hiçbir olay yaþanmadý. Çayýný yudumla ve rahat bir nefes al.", () =>
        {
            Utilities.EndTurn();
        });

        // 15. Sakin Gün (Nefes alma)
        AddChanceCard("<b>HIRSIZ PANÝÐÝ!</b>\nGece evine hýrsýz girmiþ ve Çekmecendeki 14.000 TL'yi çalmýþ.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 14000);
            Utilities.EndTurn();
        });

        // 1. VIP Özel Jet Uçuþu (Arazisine doðrudan uçma)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>ÖZEL JETLE TEFTÝÞ!</b>\nTrafiðe takýlmadan doðrudan {targetLand.Name} arazisine uç!";
            return (desc, () => movementManager.Move(TurnedOnPlayer, targetLand, FastStepDelay));
        });

        // 1. VIP Özel Jet Uçuþu (Arazisine doðrudan uçma)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>ÖZEL JETLE TEFTÝÞ!</b>\nTrafiðe takýlmadan doðrudan {targetLand.Name} arazisine uç!";
            return (desc, () => movementManager.Move(TurnedOnPlayer, targetLand, FastStepDelay));
        });

        // 1. VIP Özel Jet Uçuþu (Arazisine doðrudan uçma)
        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"<b>ÖZEL JETLE TEFTÝÞ!</b>\nTrafiðe takýlmadan doðrudan {targetLand.Name} arazisine uç!";
            return (desc, () => movementManager.Move(TurnedOnPlayer, targetLand, FastStepDelay));
        });

        // 3. Hýzlý Tren Hattý (Göz açýp kapayýncaya kadar ilerleme)
        AddChanceCard("<b>HIZLI TRENLE ÝLERLE!</b>\nYüksek hýzlý trene bindin! 5 kare birden ileri fýrla.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 5, FastStepDelay);
        });

        // 4. Çifte Devalüasyon Þoku (Hem Dolar hem Altýn uçar)
        AddChanceCard("<b>KÜRESEL KUR ÞOKU!</b>\nPiyasalar alev aldý! Hem Dolar hem Altýn anýnda %13 fýrladý!", () =>
        {
            MarketManager.Instance.MultiplyRates(1.13f, 1.13f);
            Utilities.EndTurn();
        });

        // 4. Çifte Devalüasyon Þoku (Hem Dolar hem Altýn uçar)
        AddChanceCard("<b>KÜRESEL KUR ÞOKU!</b>\nPiyasalarda ciddi dalgalanma! Hem Dolar %5 deðer kazanýrken Altýn %15 deðer kaybetti!", () =>
        {
            MarketManager.Instance.MultiplyRates(1.05f, 0.85f);
            Utilities.EndTurn();
        });

        // 4. Çifte Devalüasyon Þoku (Hem Dolar hem Altýn uçar)
        AddChanceCard("<b>KÜRESEL KUR ÞOKU!</b>\nPiyasalarda ciddi dalgalanma! Hem Dolar %20 deðer kaybederken Altýn %10 deðer kazandý!", () =>
        {
            MarketManager.Instance.MultiplyRates(0.80f, 1.10f);
            Utilities.EndTurn();
        });

        // 5. Limanda Kargo Yoðunluðu
        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            string desc = $"<b>GÜMRÜK DENETÝM ÇAÐRISI!</b>\nKargon hazýr! Hemen {targetSeaport.Name}'na hareket et!";
            return (desc, () => movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay));
        });

        // 5. Limanda Kargo Yoðunluðu
        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            string desc = $"<b>GÜMRÜK DENETÝM ÇAÐRISI!</b>\nKargon hazýr! Hemen {targetSeaport.Name}'na hareket et!";
            return (desc, () => movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay));
        });
    }

    // Sýradaki rastgele araziyi güvenle çeker
    private Land GetNextRandomLand()
    {
        int index = LandRandomList[landRandomPointer % LandRandomList.Count];
        landRandomPointer++;
        return Lands[index];
    }

    // Sýradaki rastgele limaný güvenle çeker
    private Seaport GetNextRandomSeaport()
    {
        int index = SeaportRandomList[seaportRandomPointer % SeaportRandomList.Count];
        seaportRandomPointer++;
        return Seaports[index];
    }
    // ========================================================
    // 1. OYUNCULAR KART ÇEKMEK ÝSTEDÝÐÝNDE (Tetikleyici)
    // ========================================================
    public void ShowChanceCard()
    {
        // Kart çekme isteðini masadaki tek yetkiliye (MasterClient'a) bildir:
        pv.RPC(nameof(RequestCardDrawRPC), RpcTarget.MasterClient, true);
    }

    public void ShowLotteryCard()
    {
        pv.RPC(nameof(RequestCardDrawRPC), RpcTarget.MasterClient, false);
    }


    // ========================================================
    // 2. SADECE MASTERCLIENT'IN YÖNETTÝÐÝ TEK DESTE!
    // ========================================================
    // ========================================================
    // 2. SADECE MASTERCLIENT'IN YÖNETTÝÐÝ DESTE
    // ========================================================
    [PunRPC]
    public void RequestCardDrawRPC(bool isChance)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        var deck = isChance ? remainingChanceCards : remainingLotteryCards;
        var cards = isChance ? ChanceCards : LotteryCards;

        if (deck.Count == 0)
        {
            if (isChance) RefillChanceDeck();
            else RefillLotteryDeck();
        }

        int randomDeckIndex = UnityEngine.Random.Range(0, deck.Count);
        int chosenCardIndex = deck[randomDeckIndex];
        deck.RemoveAt(randomDeckIndex); // Desteden çýkar

        // Kart numarasýný ve türünü herkese bildir:
        pv.RPC(nameof(ShowCardPopupRPC), RpcTarget.All, isChance ? "ÞANS" : "PÝYANGO", isChance, chosenCardIndex);
    }


    // ========================================================
    // 3. HERKESÝN EKRANINDA KARTI AÇAN VE KÝLÝTLEYEN RPC
    // ========================================================
    [PunRPC]
    public void ShowCardPopupRPC(string title, bool isChance, int cardIndex)
    {
        Color bgColor = isChance ? CardBGColors.ChanceCardBG : CardBGColors.LotterCardBG;
        NotificationType notif = isChance ? NotificationType.Chance : NotificationType.Lottery;

        var cards = isChance ? ChanceCards : LotteryCards;
        var card = cards[cardIndex];

        string finalDesc = card.Description;
        Action finalAction = card.Action;

        // ========================================================
        // KRÝTÝK DÜZELTME: SADECE TEK BÝR KEZ ÇÖZÜLÜYOR!
        // Metin ile Aksiyon ayný nesneye kilitleniyor:
        // ========================================================
        if (card.DynamicResolver != null)
        {
            var resolved = card.DynamicResolver.Invoke(); // SADECE 1 KERE ÇALIÞIR
            finalDesc = resolved.desc;                   // Kadýköy
            finalAction = resolved.action;               // Kadýköy'e gitme aksiyonu
        }

        SetupCardUI(title, finalDesc, bgColor, finalAction);
        Utilities.Notification(notif);
    }
    private void SetupCardUI(string title, string desc, Color bgColor, Action action)
    {
        CARDOBJ.GetComponent<Button>().onClick.RemoveAllListeners();
        if (Utilities.PlayerIsMe(TurnedOnPlayer)) CARDOBJ.GetComponent<Button>().onClick.AddListener(() => HideCardObj(action));

        CARDOBJ.transform.GetChild(0).GetComponent<Image>().color = bgColor;
        CARDOBJ.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = title;
        CARDOBJ.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = desc;
        CARDOBJ.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>().text = "Kart sahibi: " + TurnedOnPlayer.Name;

        CARDOBJ.SetActive(true);
    }

    public void HideCardObj(Action action)
    {
        pv.RPC(nameof(HideCardObjRPC), RpcTarget.All);
        action?.Invoke();
    }

    [PunRPC]
    public void HideCardObjRPC()
    {
        CARDOBJ.SetActive(false);
    }

    // Sabit kart ekleme metodu
    private void AddChanceCard(string description, Action action)
    {
        ChanceCards.Add(new Card { Description = description, Action = action });
    }

    // DÝNAMÝK kart ekleme metodu (Arazileri anlýk seçen sistem)
    private void AddChanceCard(Func<(string desc, Action action)> dynamicResolver)
    {
        ChanceCards.Add(new Card { DynamicResolver = dynamicResolver });
    }

    private void AddLotteryCard(string description, Action action)
    {
        LotteryCards.Add(new Card { Description = description, Action = action });
    }

    // DÝNAMÝK kart ekleme metodu (Arazileri anlýk seçen sistem)
    private void AddLotteryCard(Func<(string desc, Action action)> dynamicResolver)
    {
        LotteryCards.Add(new Card { DynamicResolver = dynamicResolver });
    }
    // Þans Kartlarýný Karýþtýr
    public void MixChanceCards(int seed)
    {
        System.Random prng = new System.Random(seed); // Ýki bilgisayarda da ayný sonucu üreten rastgelelik motoru

        for (int i = 0; i < ChanceCards.Count; i++)
        {
            var temp = ChanceCards[i];
            int randomIndex = prng.Next(i, ChanceCards.Count);
            ChanceCards[i] = ChanceCards[randomIndex];
            ChanceCards[randomIndex] = temp;
        }
    }

    // Piyango Kartlarýný Karýþtýr
    public void MixLotteryCards(int seed)
    {
        System.Random prng = new System.Random(seed);

        for (int i = 0; i < LotteryCards.Count; i++)
        {
            var temp = LotteryCards[i];
            int randomIndex = prng.Next(i, LotteryCards.Count);
            LotteryCards[i] = LotteryCards[randomIndex];
            LotteryCards[randomIndex] = temp;
        }
    }
    [PunRPC]
    public void SyncDecksRPC(int chanceSeed, int lotterySeed)
    {
        MixChanceCards(chanceSeed);
        MixLotteryCards(lotterySeed);
    }

    public void ModifyLandResource(Land land, string resourceType, int delta)
    {
        pv.RPC(nameof(SyncLandResourceRPC), RpcTarget.All, Lands.IndexOf(land), resourceType, delta);
    }

    [PunRPC]
    public void SyncLandResourceRPC(int landIndex, string resourceType, int delta)
    {
        var land = Lands[landIndex];

        switch (resourceType)
        {
            case "NaturalGas":
                land.UndergroundResources.HydrocarbonResources.NaturalGas =
                    Mathf.Clamp(land.UndergroundResources.HydrocarbonResources.NaturalGas + delta, 0, 100);
                break;
            case "Oil":
                land.UndergroundResources.HydrocarbonResources.Oil =
                    Mathf.Clamp(land.UndergroundResources.HydrocarbonResources.Oil + delta, 0, 100);
                break;
            case "Coal":
                land.UndergroundResources.Mines.Coal =
                    Mathf.Clamp(land.UndergroundResources.Mines.Coal + delta, 0, 100);
                break;
            case "Uranium":
                land.UndergroundResources.Mines.Uranium =
                    Mathf.Clamp(land.UndergroundResources.Mines.Uranium + delta, 0, 100);
                break;
            case "Phosphate":
                land.UndergroundResources.Mines.Phosphate =
                    Mathf.Clamp(land.UndergroundResources.Mines.Phosphate + delta, 0, 100); 
                break;
            case "Water":
                land.UndergroundResources.Water = delta > 0;
                break;
        }

        Debug.Log($"[KAYNAK SENKRON] {land.Name} - {resourceType}: {delta}");
    }

    private void RefillChanceDeck()
    {
        remainingChanceCards.Clear();
        for (int i = 0; i < ChanceCards.Count; i++) remainingChanceCards.Add(i);
    }

    private void RefillLotteryDeck()
    {
        remainingLotteryCards.Clear();
        for (int i = 0; i < LotteryCards.Count; i++) remainingLotteryCards.Add(i);
    }

    /*
    private void InitializeLotteryCards()
    {
        var dieManager = DieManager.Instance;
        var movementManager = MovementManager.Instance;

        AddLotteryCard("Yeni açýlan kestirme tüneli kullandýn. 2 kare ileri git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 2, DefaultStepDelay);
        });

        AddLotteryCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Helikopter kiraladýn! Kuþ uçuþu doðrudan {targetLand.Name} arazisine git.";
            return (desc, () =>
            {
                movementManager.Move(TurnedOnPlayer, targetLand, FastStepDelay);
            }
            );
        });

        AddLotteryCard("Lastik yarýldý! Çekici seni tamirciye götürdü, 1 kare geriye git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, -1, DefaultStepDelay);
        });

        AddLotteryCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            string desc = $"Gümrükten acil çaðrý geldi! Hemen {targetSeaport.Name}'na hareket et.";
            return (desc, () =>
            {
                movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay);
            }
            );
        });

        AddLotteryCard("Eski montunu dolaptan çýkardýn ve cebinde unuttuðun 2.000 TL'yi buldun! Kasadan al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 2000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Ofise çay ve simit ýsmarladýn. Patronluðun þanýndandýr, kasaya 500 TL öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 500);
            Utilities.EndTurn();
        });

        AddLotteryCard("Market kasiyeri dalgýnlýkla 1.000 TL fazla para üstü verdi. Kasadan al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 1000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Vergi kaçýrýrken yakalandýn. Kasaya 25.000 TL öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 25000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Piyango sonuçlarý açýklanýyor... Zarlarý at ve gelen sayý x 3.000 TL kasadan al.", () =>
        {
            dieManager.DieAndAction(() =>
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 3000 * (dieManager.DIE1 + dieManager.DIE2));
                Utilities.EndTurn();
            });
        });

        AddLotteryCard("Diðer oyuncular yolsuzluða karýþtý. Her biri kasaya 5.000 TL versin.", () =>
        {
            foreach (var player in PlayerList.Where(p => p != TurnedOnPlayer).ToList())
            {
                TransactionManager.GiveMoneyToSafe(player, 5000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Devletten yerli sanayi ve üretim teþviki aldýn! Kasadan 30.000 TL hibe al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 30000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Borsada hisse aldýn! Zarlarý at: Çift gelirse (Zarlar x 4.000 TL) kazan, Tek gelirse (Zarlar x 2.000 TL) kasaya kaybet!", () =>
        {
            dieManager.DieAndAction(() =>
            {
                int total = dieManager.DIE1 + dieManager.DIE2;
                if (total % 2 == 0)
                    TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, total * 4000);
                else
                    TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, total * 2000);

                Utilities.EndTurn();
            });
        });

        AddLotteryCard("Bugün senin doðum günün! Diðer tüm oyuncular sana 3.000'er TL hediye versin.", () =>
        {
            foreach (var player in PlayerList.Where(p => p != TurnedOnPlayer).ToList())
            {
                TransactionManager.Pay(player, TurnedOnPlayer, 3000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Deniz ticareti tavan yaptý! Sahip olduðun her Liman için kasadan 15.000 TL navlun geliri al.", () =>
        {
            int seaportCount = Seaports.Count(s => s.Owner == TurnedOnPlayer);
            if (seaportCount > 0)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, seaportCount * 15000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Yeni vergi paketi Resmi Gazete'de yayýmlandý! Kasaya 20.000 TL ÖTV öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 20000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Tarým ihracatý patladý! Sahip olduðun her Tarým Arazisi ve Gübre Fabrikasý baþýna kasadan 10.000 TL al.", () =>
        {
            int reward = 0;
            foreach (var land in TurnedOnPlayer.Lands)
            {
                if (land.Estate is { Type: EstateType.ArgiculturalLand or EstateType.FertilizerFactory })
                    reward += 10000;
            }
            if (reward > 0) TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, reward);
            Utilities.EndTurn();
        });

        AddLotteryCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"{targetLand.Name} arazisinin sahibine, yoksa kasaya 15.000 TL öde.";
            return (desc, () =>
            {
                if (targetLand.Owner == null) TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 15000);
                else TransactionManager.Pay(TurnedOnPlayer, targetLand.Owner, 15000);
                Utilities.EndTurn();
            }
            );
        });

        AddLotteryCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"{targetLand.Name} arazinin sahibinden, yoksa kasadan 20.000 TL al.";
            return (desc, () =>
            {
                if (targetLand.Owner == null) TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 20000);
                else TransactionManager.Pay(targetLand.Owner, TurnedOnPlayer, 20000);
                Utilities.EndTurn();
            }
            );
        });

        AddLotteryCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Devlet Alýmý: {targetLand.Name} arazisindeki fosfat yataklarý için %5 fosfat rezervi karþýlýðýnda kasadan 25.000 TL kamulaþtýrma bedeli aldýn!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Phosphate", -5);
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 25000);
                Utilities.EndTurn();
            }
            );
        });

        AddLotteryCard("Enerji krizi patlak verdi! Sahip olduðun her Termik ve Nükleer Reaktör baþýna kasadan 20.000 TL enerji geliri al.", () =>
        {
            int energyIncome = 0;
            foreach (var land in TurnedOnPlayer.Lands)
            {
                if (land.Estate != null && (land.Estate.Type == EstateType.ThermalReactor || land.Estate.Type == EstateType.NuclearReactor))
                {
                    energyIncome += 20000;
                }
            }

            if (energyIncome > 0) TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, energyIncome);
            Utilities.EndTurn();
        });

        AddLotteryCard("Tebrikler! Milli Piyango çekiliþinde çeyrek biletine ikramiye vurdu. Kasadan 50.000 TL al!", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 50000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Akaryakýt zammý! Petrol karteli oldun. Diðer her oyuncu sana 4.000'er TL yakýt parasý ödesin.", () =>
        {
            foreach (var player in PlayerList.Where(p => p != TurnedOnPlayer).ToList())
            {
                TransactionManager.Pay(player, TurnedOnPlayer, 4000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Varlýk Barýþý çýktý! Yurt dýþý fonlarýný bildirdiðin için kasadan 20.000 TL vergi iadesi al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 20000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Gübre krizi patladý! Gübre Fabrikan varsa diðer tüm oyunculardan fabrika baþýna 5.000'er TL tahsil et.", () =>
        {
            int factoryCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.FertilizerFactory);
            if (factoryCount > 0)
            {
                foreach (var player in PlayerList.Where(p => p != TurnedOnPlayer).ToList())
                {
                    TransactionManager.Pay(player, TurnedOnPlayer, factoryCount * 5000);
                }
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Ar-Ge ve Sanayi Hibesi kazandýn! Zarlarý at ve (Zarlarýn Toplamý x 2.500 TL) kasadan al.", () =>
        {
            dieManager.DieAndAction(() =>
            {
                int total = dieManager.DIE1 + dieManager.DIE2;
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, total * 2500);
                Utilities.EndTurn();
            });
        });

        AddLotteryCard("Vadeli hesaplarýn faiz getirisi yattý! Kasadan 18.000 TL kâr payý al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 18000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Trafo aþýrý yükleme cezasý! Kasaya 12.000 TL þebeke cezasý öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 12000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Yýlýn ihracatçýsý ödülü! Sahip olduðun her Liman baþýna kasadan 12.000 TL ihracat primi al.", () =>
        {
            int seaportCount = Seaports.Count(s => s.Owner == TurnedOnPlayer);
            if (seaportCount > 0)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, seaportCount * 12000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Þirket birleþmesi komisyonu! Diðer tüm oyunculardan 2.500'er TL yönetim bedeli alýrsýn.", () =>
        {
            foreach (var player in PlayerList.Where(p => p != TurnedOnPlayer).ToList())
            {
                TransactionManager.Pay(player, TurnedOnPlayer, 2500);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Deðerleme vergisi! Sahip olduðun her tapulu arazi baþýna kasaya 1.500 TL harç öde.", () =>
        {
            int totalLandsOwned = TurnedOnPlayer.Lands.Count;
            if (totalLandsOwned > 0)
            {
                TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, totalLandsOwned * 1500);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Saadet zincirine para kaptýrdýn! Kurucu paralarla kaçtý. Kasaya 20.000 TL zarar yaz.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 20000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Düðün dernek kuruldu! Masadaki her oyuncu sana 2'þer gr altýn/taký takmak zorunda.", () =>
        {
            foreach (var player in PlayerList.Where(p => p != TurnedOnPlayer).ToList())
            {
                TransactionManager.PayGold(player, TurnedOnPlayer,2);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Elektrik tüketim rekoru! Sahip olduðun her Termik Reaktör baþýna kasadan 15.000 TL ekstra kâr payý al.", () =>
        {
            int count = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.ThermalReactor);
            if (count > 0)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, count * 15000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Uluslararasý Tahkim davasýný kazandýn! Kasadan 40.000 TL tazminat al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 40000);
            Utilities.EndTurn();
        });

        AddLotteryCard(() =>
        {
            var targetLand = GetNextRandomLand();
            // DÜZELTÝLDÝ: %5 deðil 5 adet kömür
            string desc = $"Stratejik Kömür Satýþý: {targetLand.Name} arazisinde kömür varsa %5'ini satýp kasadan 20.000 TL alýrsýn.";
            return (desc, () =>
            {
                if (targetLand.UndergroundResources.Mines.Coal >= 5)
                {
                    ModifyLandResource(targetLand, "Coal", -5);
                    TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 20000);
                }
                Utilities.EndTurn();
            }
            );
        });

        AddLotteryCard("Yeþil Enerji Dönüþümü! Sahip olduðun fabrika/tesis baþýna kasadan 4.000 TL enerji tasarruf primi al.", () =>
        {
            int facilityCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type != EstateType.ArgiculturalLand);
            if (facilityCount > 0)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, facilityCount * 4000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Konteyner ve Liman Karteli! Deniz taþýmacýlýðý zamlandý. Kasaya 6.000 TL navlun farký öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 6000);
            Utilities.EndTurn();
        });

        AddLotteryCard("Maliye Teftiþi Tamamlandý! Tertemiz çýktýðýn için 'Yýlýn Örnek Mükellefi' seçildin. Kasadan 15.000 TL ödül al!", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 15000);
            Utilities.EndTurn();
        });

        AddLotteryCard("POS cihazý komisyon günü! Sahip olduðun her Banka Þubesi için diðer her oyuncu sana 3.000'er TL öder.", () =>
        {
            int bankCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.BankBranch);
            if (bankCount > 0)
            {
                foreach (var player in PlayerList.Where(p => p != TurnedOnPlayer).ToList())
                {
                    TransactionManager.Pay(player, TurnedOnPlayer, bankCount * 3000);
                }
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Ay baþý aidatlarý yattý! Eðer bir Siteye sahipsen kasadan 12.000 TL yönetim kârý al.", () =>
        {
            int siteCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.Complex);
            if (siteCount > 0)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, siteCount * 12000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Finans Merkezi'ne yabancý sýcak para giriþi oldu! Kasadan 45.000 TL arbitraj kârý al.", () =>
        {
            bool hasFC = TurnedOnPlayer.Lands.Any(l => l.Estate != null && l.Estate.Type == EstateType.FinancialCenter);
            if (hasFC)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 45000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Merkez Bankasý zorunlu karþýlýklarý artýrdý! Sahip olduðun her Banka Þubesi için kasaya 10.000 TL bloke koy.", () =>
        {
            int bankCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.BankBranch);
            if (bankCount > 0)
            {
                TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, bankCount * 10000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Yabancý yatýrýmcýlara lüks daire satýþý yapýldý! Sahip olduðun her Site için kasadan 20.000 TL al.", () =>
        {
            int siteCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.Complex);
            if (siteCount > 0)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, siteCount * 20000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("EFT ve havale iþlem ücretleri bilançona yansýdý! Sahip olduðun her Banka Þubesi için kasadan 5.000 TL al.", () =>
        {
            int bankCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.BankBranch);
            if (bankCount > 0)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, bankCount * 5000);
            }
            Utilities.EndTurn();
        });

        AddLotteryCard("Hazine kur farký ödemesi yaptý! Hesabýndaki her 100 Dolar için kasadan 500 TL destek al.", () =>
        {
            int doviz = TurnedOnPlayer.Entities.Currency;
            int bonus = (doviz / 100) * 500;
            if (bonus > 0) TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, bonus);
            Utilities.EndTurn();
        });

        AddLotteryCard("Altýn fonu kâr daðýttý! Hesabýndaki her 10 Gram Altýn baþýna kasadan 1.000 TL kâr payý al.", () =>
        {
            int gold = TurnedOnPlayer.Entities.Gold;
            int bonus = (gold / 10) * 1000;
            if (bonus > 0) TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, bonus);
            Utilities.EndTurn();
        });

        AddLotteryCard("Bölgesel barýþ saðlandý! Güvenli liman arayýþý bitti, Altýn kuru %8 deðer kaybetti.", () =>
        {
            MarketManager.Instance.MultiplyRates(1.00f, 0.92f);
            Utilities.EndTurn();
        });

        AddLotteryCard("Piyasalarda kur þoku! Hem Dolar hem Altýn ayný anda %6 deðer kazandý.", () =>
        {
            MarketManager.Instance.MultiplyRates(1.06f, 1.06f);
            Utilities.EndTurn();
        });
    }

    private void InitializeChanceCards()
    {
        var dieManager = DieManager.Instance;
        var movementManager = MovementManager.Instance;

        var nightProfitteringPlane = Planes[20];
        var prisonPlane = Planes[32];

        AddChanceCard("Yeþil dalgaya denk geldin, trafik akýyor! 4 kare ileri git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 4, DefaultStepDelay);
        });

        AddChanceCard("Navigasyon þaþýrdý, çýkmaz sokaða girdin! U dönüþü yap ve 3 kare geriye git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, -3, DefaultStepDelay);
        });

        AddChanceCard("Ekstra hareket hakký! Zarlarý at ve gelen sayý kadar hemen ileri git.", () =>
        {
            dieManager.DieAndAction(() =>
            {
                int total = dieManager.DIE1 + dieManager.DIE2;
                movementManager.Move(TurnedOnPlayer, total, DefaultStepDelay);
            });
        });

        AddChanceCard("Piyasalar sakin! Bugün hiçbir olay yaþanmadý. Derin bir nefes al ve kahveni yudumla.", () =>
        {
            Utilities.EndTurn();
        });

        AddChanceCard("Þanslý günün! Yürürken kaldýrým kenarýnda 1.000 TL buldun. Kasadan al.", () =>
        {
            TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 1000);
            Utilities.EndTurn();
        });

        AddChanceCard("Yanlýþ alarm! Maliye baskýný sandýn ama klima tamircisiymiþ. Korktuðunla kaldýn, hiçbir þey olmadý.", () =>
        {
            Utilities.EndTurn();
        });

        AddChanceCard("Arabaný ikinci sýraya park etmiþsin, çekmiþler! Otopark ücreti için kasaya 1.000 TL öde.", () =>
        {
            TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 1000);
            Utilities.EndTurn();
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Memleketten akraban vefat etti. Hemen {targetLand.Name} arazisine dön.";
            return (desc, () => movementManager.Move(TurnedOnPlayer, targetLand, FastStepDelay));
        });

        AddChanceCard("Soyguna karýþtýn polisler peþinde! Zarlarý at: Çift gelirse Gece Vurgununa, Tek gelirse Cezaevine!", () =>
        {
            dieManager.DieAndAction(() =>
            {
                var targetPlane = (dieManager.DIE1 + dieManager.DIE2) % 2 == 0 ? nightProfitteringPlane : prisonPlane;
                movementManager.Move(TurnedOnPlayer, targetPlane, FastStepDelay);
            });
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Bürokrasi Engeli! {targetLand.Name} arazisindeki maden ruhsatý askýya alýndý. %5 Kömür ve %5 Fosfat kaybedildi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Coal", -5);
                ModifyLandResource(targetLand, "Phosphate", -5);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard("Toptancýlardan gizli ihbar aldýn! Doðrudan Gece Vurgununa git!", () =>
        {
            movementManager.Move(TurnedOnPlayer, nightProfitteringPlane, FastStepDelay);
        });

        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            string desc = $"Korsanlar limaný bastý! {targetSeaport.Name} sendeyse kasaya satmak zorundasýn.";
            return (desc, () =>
            {
                if (targetSeaport.Owner == TurnedOnPlayer)
                {
                    TransactionManager.SellSeaport(targetSeaport);
                }
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard("6.7 büyüklüðünde bir deprem oldu! Tarým arazisi dýþýndaki her mülkün onarým maliyeti: mülkün deðeri / 20.", () =>
        {
            var cost = 0;
            foreach (var land in TurnedOnPlayer.Lands)
            {
                if (land.Estate != null && land.Estate.Type != EstateType.ArgiculturalLand)
                {
                    cost += EstateCostsByEnum[land.Estate.Type].BuildingCost / 20;
                }
            }

            if (cost > 0) TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, cost);
            Utilities.EndTurn();
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            // DÜZELTÝLDÝ: %5 deðil 5 adet uranyum
            string desc = $"Savunma Ýhalesi! {targetLand.Name} arazisinde uranyum varsa devlet %5'ini satýn alýp sana 35.000 TL öder.";
            return (desc, () =>
            {
                if (targetLand.UndergroundResources.Mines.Uranium >= 5)
                {
                    ModifyLandResource(targetLand, "Uranium", -5);
                    TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 35000);
                }
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Müjde! {targetLand.Name} arazisinde yeni rezerv bulundu. Yeraltý kaynaklarýna %10 Doðalgaz eklendi.";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "NaturalGas", +10);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            // DÜZELTÝLDÝ: Dilbilgisi düzeltildi ({targetSeaport.Name} limanýnda)
            string desc = $"{targetSeaport.Name}'nda grev çýktý! Arabuluculuk için liman sahibine (yoksa kasaya) 10.000 TL öde.";
            return (desc, () =>
            {
                if (targetSeaport.Owner == null || targetSeaport.Owner == TurnedOnPlayer)
                    TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 10000);
                else
                    TransactionManager.Pay(TurnedOnPlayer, targetSeaport.Owner, 10000);

                movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay);
            }
            );
        });

        AddChanceCard("Mali Þube hesaplarýný denetliyor! Zar at: Çift gelirse 15.000 TL tazminat al, Tek gelirse Cezaevine git!", () =>
        {
            dieManager.DieAndAction(() =>
            {
                int total = dieManager.DIE1 + dieManager.DIE2;
                if (total % 2 == 0)
                {
                    TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 15000);
                    Utilities.EndTurn();
                }
                else
                {
                    movementManager.Move(TurnedOnPlayer, Planes[32], FastStepDelay); // Cezaevi
                }
            });
        });

        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            // DÜZELTÝLDÝ: Dilbilgisi düzeltildi ({targetSeaport.Name} limanýna)
            string desc = $"Özelleþtirme Ýhalesi! Hemen {targetSeaport.Name}'na git.";
            return (desc, () =>
            {
                movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay);
            }
            );
        });

        AddChanceCard("OSB baðlantý yolu açýldý! 5 kare ileri git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 5, DefaultStepDelay);
        });

        AddChanceCard("Hýzlý tren hattý açýldý! 3 kare ileri git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 3, DefaultStepDelay);
        });

        AddChanceCard("Çevre denetiminden geçemedin! Sahip olduðun her Termik Reaktör ve Petrol Rafinerisi için kasaya 10.000 TL öde.", () =>
        {
            int penalty = 0;
            foreach (var land in TurnedOnPlayer.Lands)
            {
                if (land.Estate != null && (land.Estate.Type == EstateType.ThermalReactor || land.Estate.Type == EstateType.OilRefinery))
                    penalty += 10000;
            }
            if (penalty > 0) TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, penalty);
            Utilities.EndTurn();
        });

        AddChanceCard("Tarihi eser kaçakçýlýðý þüphesi! Zarlarý at: Toplam 7 ve üzeri gelirse kurtulursun, altý gelirse Cezaevine!", () =>
        {
            dieManager.DieAndAction(() =>
            {
                int total = dieManager.DIE1 + dieManager.DIE2;
                if (total < 7)
                    movementManager.Move(TurnedOnPlayer, Planes[32], FastStepDelay); // Cezaevi
                else
                    Utilities.EndTurn();
            });
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Petrol müjdesi! {targetLand.Name} arazisinde yeni petrol damarý keþfedildi. %15 Petrol eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Oil", +15);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Stratejik keþif! {targetLand.Name} arazisinde uranyum damarý bulundu. %10 Uranyum eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Uranium", +10);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Felaket! {targetLand.Name} maden ocaðýný su bastý. Kömür rezervi %15 azaldý!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Coal", -15);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard("Rafinerinde güvenlik alarmý! Boru hatlarýnýn bakýmý için kasaya 15.000 TL öde.", () =>
        {
            bool hasRefinery = TurnedOnPlayer.Lands.Any(l => l.Estate != null && l.Estate.Type == EstateType.OilRefinery);
            if (hasRefinery)
            {
                TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 15000);
            }
            Utilities.EndTurn();
        });

        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            // DÜZELTÝLDÝ: Dilbilgisi düzeltildi ({targetSeaport.Name} limanýna)
            string desc = $"Gümrük Muhafaza {targetSeaport.Name}'na baskýn yaptý! Oraya git!";
            return (desc, () =>
            {
                if (targetSeaport.Owner != null && targetSeaport.Owner != TurnedOnPlayer)
                {
                    TransactionManager.GiveMoneyToSafe(targetSeaport.Owner, 15000);
                }
                movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay);
            }
            );
        });

        AddChanceCard("Rant kavgasý! Açýlan dava sonucu bölgenin imarý durduruldu. 4 kare geriye git!", () =>
        {
            movementManager.Move(TurnedOnPlayer, -4, DefaultStepDelay);
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Enerji Devrimi! {targetLand.Name} açýklarýnda bulunan dev gaz sahasý baðlandý. Yeraltýna %20 Doðalgaz eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "NaturalGas", +20);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            // DÜZELTÝLDÝ: Dilbilgisi ve liman sahibine ödeme (TransactionManager.Pay) düzeltildi
            string desc = $"Deniz Kazasý! {targetSeaport.Name}'nda tanker sýzýntýsý oldu! Hemen oraya git ve liman sahibine (yoksa kasaya) 10.000 TL temizlik bedeli öde.";
            return (desc, () =>
            {
                if (targetSeaport.Owner != null && targetSeaport.Owner != TurnedOnPlayer)
                {
                    TransactionManager.Pay(TurnedOnPlayer, targetSeaport.Owner, 10000);
                }
                else
                {
                    TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 10000);
                }
                movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay);
            }
            );
        });

        AddChanceCard("Yönetim kurulu acil toplantýya çaðýrdý! Doðrudan Baþlangýç karesine dön (Maaþýný alýrsýn).", () =>
        {
            movementManager.Move(TurnedOnPlayer, Planes[0], FastStepDelay); // 0 = Baþlangýç
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Stratejik Keþif! {targetLand.Name} arazisinde toryum ve nadir element damarý bulundu. %15 Uranyum eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand, "Uranium", +15);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Teknolojik Atýlým! {targetLand.Name} arazisinde zengin kaya gazý rezervi bulundu. %15 Doðalgaz eklendi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand,"NaturalGas",+15);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard("Heyelan oldu yol çöktü! U dönüþü yapýp 3 kare geriye git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, -3, DefaultStepDelay);
        });

        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            // DÜZELTÝLDÝ: Dilbilgisi düzeltildi ({targetSeaport.Name} limanýna)
            string desc = $"Ýhbar Var! {targetSeaport.Name}'na kaçak tanker yanaþtý. Zarlarý at ve oraya git! Çift gelirse 15.000 TL al, tek gelirse 10.000 TL öde.";
            return (desc, () =>
            {
                dieManager.DieAndAction(() =>
                {
                    int total = dieManager.DIE1 + dieManager.DIE2;
                    if (total % 2 == 0) TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 15000);
                    else TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 10000);

                    movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay);
                });
            }
            );
        });

        AddChanceCard("Nükleer Reaktörde teknik arýza! Sahip olduðun her Nükleer Reaktör için kasaya 25.000 TL acil onarým bedeli öde.", () =>
        {
            int nuclearCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.NuclearReactor);
            if (nuclearCount > 0)
            {
                TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, nuclearCount * 25000);
            }
            Utilities.EndTurn();
        });

        AddChanceCard(() =>
        {
            var targetSeaport = GetNextRandomSeaport();
            // DÜZELTÝLDÝ: Dilbilgisi düzeltildi ({targetSeaport.Name} limanýna)
            string desc = $"Ekspres Kargo Seferi! Hemen {targetSeaport.Name}'na hareket et.";
            return (desc, () =>
            {
                movementManager.Move(TurnedOnPlayer, targetSeaport, FastStepDelay);
            }
            );
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Yangýn Felaketi! {targetLand.Name} arazisinde yangýn çýktý; varsa %10 Kömür ve %10 Petrol kaybedildi!";
            return (desc, () =>
            {
                ModifyLandResource(targetLand,"Coal",-10);
                ModifyLandResource(targetLand,"Oil",-10);
                Utilities.EndTurn();
            }
            );
        });

        AddChanceCard("Borsada Halka Arz (IPO) patlamasý! Sahip olduðun her Finans Merkezi için kasadan 35.000 TL sýcak para al.", () =>
        {
            int fcCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.FinancialCenter);
            if (fcCount > 0)
            {
                TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, fcCount * 35000);
            }
            Utilities.EndTurn();
        });

        AddChanceCard("Site Yönetimi olaðanüstü toplandý! Sahip olduðun her Site baþýna kasaya 8.000 TL büyük tadilat masrafý öde.", () =>
        {
            int siteCount = TurnedOnPlayer.Lands.Count(l => l.Estate != null && l.Estate.Type == EstateType.Complex);
            if (siteCount > 0)
            {
                TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, siteCount * 8000);
            }
            Utilities.EndTurn();
        });

        AddChanceCard("Zýrhlý banka aracýna soygun giriþimi! Zar at: Çift gelirse sigortadan 20.000 TL al, Tek gelirse 15.000 TL zarar öde!", () =>
        {
            dieManager.DieAndAction(() =>
            {
                int total = dieManager.DIE1 + dieManager.DIE2;
                if (total % 2 == 0) TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 20000);
                else TransactionManager.GiveMoneyToSafe(TurnedOnPlayer, 15000);

                Utilities.EndTurn();
            });
        });

        AddChanceCard("MASAK kara para denetimi baþlattý! Finans Merkezin varsa zarlarý at: Toplam 6'dan küçük gelirse doðrudan Cezaevine!", () =>
        {
            bool hasFC = TurnedOnPlayer.Lands.Any(l => l.Estate != null && l.Estate.Type == EstateType.FinancialCenter);
            if (hasFC)
            {
                dieManager.DieAndAction(() =>
                {
                    int total = dieManager.DIE1 + dieManager.DIE2;
                    if (total < 6) movementManager.Move(TurnedOnPlayer, Planes[32], FastStepDelay); // Cezaevi
                    else Utilities.EndTurn();
                });
            }
            else Utilities.EndTurn();
        });

        AddChanceCard(() =>
        {
            var targetLand = GetNextRandomLand();
            string desc = $"Kentsel Dönüþüm Baþladý! Hemen {targetLand.Name} arazisine git. (Üzerinde Site varsa 25.000 TL hibe alýrsýn).";
            return (desc, () =>
            {
                if (targetLand.Estate != null && targetLand.Estate.Type == EstateType.Complex && targetLand.Owner == TurnedOnPlayer)
                {
                    TransactionManager.TakeMoneyFromSafe(TurnedOnPlayer, 25000);
                }
                movementManager.Move(TurnedOnPlayer, targetLand, FastStepDelay);
            }
            );
        });

        AddChanceCard("Büyük þirketler kredi için kapýnda kuyruk oldu! Prestij kazandýn, 4 kare ileri git.", () =>
        {
            movementManager.Move(TurnedOnPlayer, 4, DefaultStepDelay);
        });

        AddChanceCard("Merkez Bankasý faiz indirdi! Dolar anýnda %7 deðer kazandý.", () =>
        {
            MarketManager.Instance.MultiplyRates(1.07f, 1.00f);
            Utilities.EndTurn();
        });

        AddChanceCard("Merkez Bankasý döviz sattý! Piyasaya dolar girdi, Dolar kuru %7 düþtü.", () =>
        {
            MarketManager.Instance.MultiplyRates(0.93f, 1.00f);
            Utilities.EndTurn();
        });

        AddChanceCard("Küresel piyasalarda altýn rekor kýrdý! Altýn kuru anýnda %8 yükseldi.", () =>
        {
            MarketManager.Instance.MultiplyRates(1.00f, 1.08f);
            Utilities.EndTurn();
        });

        AddChanceCard("Borsada panik satýþý! Hem Dolar hem Altýn %5 deðer kaybetti. Tam bir alým fýrsatý!", () =>
        {
            MarketManager.Instance.MultiplyRates(0.95f, 0.95f);
            Utilities.EndTurn();
        });
    }*/
}