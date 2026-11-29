using UnityEngine;

public class Helper
{
    public static string SynergyHelper() =>
        "<b><Sinerji Sistemi></b>" +
        "\nBelirtilen minimum iþletme koþullarýný saðlayarak güçlü sinerjiler elde et ve ekonomini büyüt!" +
        "\n\n<color=#FF9F00>• Toprak Karteli</color>" +
        "\nMinimum: 1 Aktif Gübre Fabrikasý + 3 Tarým Arazisi" +
        "\nEtki: Tarým arazilerinin kira fiyatlarý %50 artar." +
        "\n\n<color=#858585>• Aðýr Sanayi Aðý</color>" +
        "\nMinimum: 1 Aktif Demir Çelik Fabrikasý + 1 Aktif Gübre Fabrikasý + 1 Aktif Petrol Rafinerisi" +
        "\nEtki: Fabrikalarýn kira fiyatlarý 2 katýna çýkar." +
        "\n\n<color=#2878C7>• Petrol Ýhracatý</color>" +
        "\nMinimum: 1 Aktif Petrol Rafinerisi + 2 Liman" +
        "\nEtki: Petrol rafinerilerinin kira fiyatlarý 2 katýna çýkar." +
        "\n\n<color=#C62828>• Enerji Tekeli</color>" +
        "\nMinimum: 1 Aktif Termik Reaktör + 1 Aktif Nükleer Reaktör" +
        "\nEtki: Santrallerin kira fiyatlarý %50 artar." +
        "\n\n<color=#009688>• Sýfýr Komisyon</color>" +
        "\nMinimum: 2 Banka Þubesi + 1 Finans Merkezi" +
        "\nEtki: Banka þubelerinin kira fiyatlarý 3 katýna çýkar." +
        "\n\n<color=#D6A900>• Sarý Borsa</color>" +
        "\nMinimum: 1 Aktif Altýn Rafinerisi + 2 Banka Þubesi" +
        "\nEtki: Altýn rafinerilerinin kira fiyatlarý 2 katýna çýkar." +
        "\n\n<i>Ýpucu: Birden fazla sinerjiyi ayný anda etkinleþtirebilirsin!</i>";

    public static string GeneralHelper() =>
        "<color=#47B0D5>• Oynanýþ</color>" +
        "\n• Oyuncu zarlarý atar ve gelen zarlarýn toplamý kadar ileri hareket eder." +
        "\n• Üzerine geldiði karenin gerektirdiklerini yapar." +
        "\n• Sýra diðer oyuncuya geçer." +
        "\n\n<color=#D6A900>• Kurallar</color>" +
        "\n• Sýra sizde deðilken hareket edemezsiniz." +
        "\n• Attýðýnýz zarlar çift ise (5-5, 2-2...) sýra sizde kalýr. Ancak 3 kez üst üste çift atarsanýz cezaevine girersiniz ve sýra diðer oyuncuya geçer." +
        "\n• Baþlangýç karesinden her geçiþinizde 20.000 TL geçiþ parasý alýrsýnýz." +
        "\n\n<color=#F62900>• Arazi ve Liman Bilgileri</color>" +
        "\n• Dilediðiniz arazi veya limanýn üzerine týklayýp bilgilerine bakabilirsiniz." +
        "\n• Bir arazinin detaylý bilgileri için týkladýðýnýz arazinin kartýndaki [i] butonuna basarak arazinin detaylý bilgilerine ulaþabilirsiniz." +
        "\n\n<color=#55A800>• Bildirimler</color>" +
        "\n• Bildirimler, oyunda neler olup bittiðini anlamanýzý saðlayan bilgilerdir." +
        "\n\n<color=#2878C7>• Kamera</color>" +
        "\n• Tek parmaðýnýzla yukarý/aþaðý hareket ederek kamera eðimini deðiþtirebilirsiniz." +
        "\n• Ýki parmaðýnýzla kamerayý çevirebilir, yakýnlaþtýrýp uzaklaþtýrabilirsiniz." +
        "\n\n<color=#999999>• Butonlar</color>" +
        "\n• Çýkýþ: Oyundan çýkmanýzý saðlar." +
        "\n• Kontrol Paneli: Oyunda herhangi bir senkronizasyon sorunu olduðunda tek bir elden müdahale etmenizi saðlar. Kontrol paneline sadece ana oyuncu (Kurucu/Master) eriþebilir. Bu yüzden odayý kuracak kiþi güvenilir olmalýdýr." +
        "\n• Yardým: Oyun ile ilgili tüm bilgilere eriþebildiðiniz yardým penceresini açar." +
        "\n• Kamera: Kamera açýnýzý varsayýlan kamera açýsýna ayarlar." +
        "\n• Mikrofon: Mikrofonunuzu açýp/kapatýr." +
        "\n• Hoparlör: Diðer oyunculardan gelen sesleri açýp/kapatýr." +
        "\n• Zar: Sýra sizdeyken zar atar." +
        "\n• Borç Ýþlemleri: Borç iþlemleri butonlarýný açar:" +
        "\n    • Borç Ýsteme: Ýstediðiniz bir oyuncudan borç ister." +
        "\n    • Borç Verme: Ýstediðiniz bir oyuncuya borç verir." +
        "\n    • Borç Defteri: Borçlarýnýzý ve alacaklarýnýzý görüp isterseniz düzenleyebileceðiniz defteri açar." +
        "\n• Kuyumcu: TL/döviz/altýn bozdurma iþlemleri için kuyumcuyu açar.";
    public static string PlanesHelper() =>
        "<color=#12BB12>• Baþlangýç</color>" +
        "\n• Baþlangýç karesinden geçen her oyuncu 20.000 TL geçiþ parasý alýr." +
        "\n\n<color=#B8860B>• Araziler</color>" +
        "\n• Üzerine geldiðiniz arazi sahipsiz ise fiyatýný ödeyip satýn alabilirsiniz." +
        "\n• Sahibi olduðunuz araziye istediðiniz zaman mülk inþa edebilirsiniz." +
        "\n• Baþka bir oyuncunun arazisine geldiðinizde kira ödersiniz:" +
        "\n    • Arazide mülk varsa mülkün kira bedelini mülk sahibine," +
        "\n    • Arazinin kira bedelini arazi sahibine ödersiniz." +
        "\n• Araziler ve mülkler kasaya veya oyunculara satýlabilir, açýk artýrmaya çýkarýlabilir ve bunlar için teklif yapýlabilir." +
        "\n\n<color=#1199FF>• Limanlar</color>" +
        "\n• Üzerine geldiðiniz liman sahipsiz ise fiyatýný ödeyip satýn alabilirsiniz." +
        "\n• Baþka bir oyuncunun limanýna geldiðinizde kira ödersiniz." +
        "\n• Limanlar kasaya veya oyunculara satýlabilir, açýk artýrmaya çýkarýlabilir ve bunlar için teklif yapýlabilir." +
        "\n\n<color=#CC9900>• Þans</color> ve <color=#1144AA>Piyango</color>" +
        "\n• Bir kart çekersiniz ve kartta yazanlarý uygularsýnýz." +
        "\n\n<color=#888888>• Cezaevi</color>" +
        "\n• Cezaevinden çift zar (5-5, 2-2...) atmadan çýkamazsýnýz." +
        "\n• 3 tur boyunca çýkamazsanýz kasaya 5.000 TL ödeyerek çýkarsýnýz. Ardýndan zar atýp ilerlersiniz." +
        "\n\n<color=#DD9900>• Ýhtilaflý Bölge</color>" +
        "\n• Zar atarsýnýz. Zarlarýn toplamý çift gelirse attýðýnýz toplam kadar para alýr, tek gelirse ayný miktarda para ödersiniz." +
        "\n\n<color=#8B1E2D>• Gece Vurgunu</color>" +
        "\n• Merkez Bankasý'ndaki paranýn tamamý sizin olur." +
        "\n\n<color=#FF0000>• Vergi</color>" +
        "\n• Merkez Bankasý'na 20.000 TL ödersiniz." +
        "\n\n<color=#FF0000>• Vergi (Zar)</color>" +
        "\n• Bir zar atarsýnýz ve gelen sayý kadar Merkez Bankasý'na para ödersiniz." +
        "\n\n<color=#12BB12>• Baþlangýca Git</color>" +
        "\n• Sizi doðrudan Baþlangýç karesine gönderir." +
        "\n\n<color=#69748A>• Pasifik Okyanusu ve Sahra Çölü</color>" +
        "\n• Bu karelerde herhangi bir iþlem yapmanýz gerekmez.";

    public static string EntityHelper() =>
        "<color=#E118E3>• Türk Lirasý (TL)</color>" +
        "\n• Oyundaki ana paradýr. Alýþveriþler TL üzerinden yapýlýr." +
        "\n• Kuyumcuda dövize veya altýna çevrilebilir." +
        "\n\n<color=#12C624>• Döviz ($)</color>" +
        "\n• Kuyumcuda Türk lirasýna veya altýna çevrilebilir." +
        "\n\n<color=#D5BA17>• Altýn (gr)</color>" +
        "\n• Kuyumcuda Türk lirasýna veya dövize çevrilebilir." +
        "\n\n<b>Borç Sistemi</b>" +
        "\n• Paraya sýkýþýrsanýz baþka bir oyuncudan borç isteyebilirsiniz." +
        "\n• Paraya sýkýþan bir oyuncuya kendi isteðinizle borç verebilirsiniz." +
        "\n• Borçlar ve alacaklar borç defterine kaydedilir." +
        "\n• Borç defterini istediðiniz gibi düzenleyebilirsiniz.";

    public static string EraHelper() =>
        "<color=#AAC920>• Dünyayý Keþfet</color>" +
        "\nYeni araziler edin ve dünyayý keþfet!" +
        "\n• Tüm arazi satýn alým fiyatlarý %25 azalýr." +
        "\n• Tüm keþifler bedava olur." +
        "<color=#47B0D5>• Ýnþaat ve Büyüme</color>" +
        "\nHer köþe baþýnda bir þantiye var!" +
        "\n• Tüm mülklerin inþa maliyetleri %20 azalýr." +
        "\n\n<color=#B8860B>• Kýtlýk</color>" +
        "\nDünya genelinde kuraklýk ve kýtlýk!" +
        "\n• Tarým arazilerinin kiralarý %30 artar." +
        "\n\n<color=#D61C38>• Küresel Enerji Krizi</color>" +
        "\nElektrik ve akaryakýt fiyatlarý tavan yaptý!" +
        "\n• Termik Santral, Nükleer Santral ve Petrol Rafinerisi kiralarý %35 artar." +
        "\n\n<color=#69748A>• Sanayi Devrimi</color>" +
        "\nFabrikalar seri üretime geçti!" +
        "\n• Demir-Çelik Fabrikasý ve Gübre Fabrikasý kiralarý %40 artar." +
        "\n\n<color=#5ADD00>• Finans ve Borsa Rallisi</color>" +
        "\nPiyasalar alev aldý!" +
        "\n• Finans Merkezi ve Banka Þubesi kiralarý %45 artar." +
        "\n\n<color=#B31E2D>• Dünya Savaþý</color>" +
        "\nSavaþ sýrasýnda gýda ihtiyacý ve güvenli liman altýn ciddi önem kazandý!" +
        "\n• Tarým Arazisi ve Altýn Rafinerisi kiralarý %50 artar." +
        "\n\n<color=#000000>• Büyük Buhran</color>" +
        "\nAcýmasýz rekabet. Zayýflar elenecek!" +
        "\n• Tüm kiralar %50 artar.";

    public static string LandHelper() =>
        "<b>Araziler</b>" +
        "\n• Bir arazinin üzerine gelmiþseniz:" +
        "\n    • Arazi sahipsizse satýn alabilirsiniz." +
        "\n    • Arazi baþka bir oyuncuya aitse:" +
        "\n        • Arazide mülk varsa mülkün kira bedelini," +
        "\n        • Mülk yoksa arazinin kira bedelini ödersiniz." +
        "\n• Arazilerin kira bedeli, arazi deðerinin 1/5'idir." +
        "\n\n<b>Mülk Ýnþa Etme</b>" +
        "\n• Sadece 1 Site inþa edebilirsiniz." +
        "\n• Ýstediðiniz mülkü istediðiniz araziye inþa edebilirsiniz." +
        "\n\n<b>Arazi Ýþlemleri</b>" +
        "\n• <color=#00BB13>Arazi Satýn Al:</color> Araziyi deðeri karþýlýðýnda satýn alýr." +
        "\n• <color=#FF594B>Araziyi Kasaya Sat:</color> Araziyi deðerinin yarýsýna kasaya satar." +
        "\n• <color=#E3C700>Araziye Teklif Yap:</color> Baþka bir oyuncunun arazisi için satýn alma teklifi gönderir." +
        "\n• <color=#00B9BB>Araziyi Açýk Artýrmaya Ver:</color> Araziyi açýk artýrmaya çýkarýr." +
        "\n\n<b>Mülk Ýþlemleri</b>" +
        "\n• <color=#00BB13>Mülk Satýn Al:</color> Mülkü deðeri karþýlýðýnda satýn alýr." +
        "\n• <color=#FF594B>Mülkü Kasaya Sat:</color> Mülkü deðerinin yarýsýna kasaya satar." +
        "\n• <color=#E3C700>Mülke Teklif Yap:</color> Baþka bir oyuncunun mülkü için satýn alma teklifi gönderir." +
        "\n• <color=#00B9BB>Mülkü Açýk Artýrmaya Ver:</color> Mülkü açýk artýrmaya çýkarýr." +
        "\n\n<b>Keþif Ýþlemleri</b>" +
        "\n• Sondaj Salýmý: Arazideki suyun varlýðýný ortaya çýkarýr." +
        "\n• Hidrokarbon Rezerv Keþfi: Arazideki petrol ve doðalgaz rezervlerini ortaya çýkarýr." +
        "\n• Maden Arama Çalýþmasý: Arazideki kömür, altýn, demir, fosfat ve uranyum rezervlerini ortaya çýkarýr." +
        "\n\n<b>Görünürlük Ýþlemleri</b>" +
        "\n• Arazideki su, hidrokarbon ve maden rezervlerinin görünürlüðünü kontrol eder." +
        "\n• Açýk: Tüm oyuncular görebilir. Kapalý: Sadece arazi sahibi görebilir." +
        "\n\n<b>Mülkü Fiziksel Olarak Döndürme</b>" +
        "\n• Mülk iþlemlerinin yanýndaki butonla mülkünüzü 90° döndürebilirsiniz.";

    public static string GlobalEconomyHelper() =>
        "<b>Küresel Ekonomi</b>" +
        "\n• Kuyumcuda iþlem yaptýðýnýzda küresel ekonomik dengeler deðiþir. Altýn ve döviz kurlarý bundan etkilenir." +
        "\n• Borsada kur deðerleri çok düþerse Merkez Bankasý kurlarý yeniden düzenler." +
        "\n\n<b>Net Servet Listesi</b>" +
        "\n• Tüm oyuncularýn net servetlerini görebileceðiniz küresel listedir." +
        "\n\n<b>Kuyumcu</b>" +
        "\n• Türk lirasý, döviz ve altýn arasýnda dönüþüm yapmak için kullanýlýr." +
        "\n\n<color=#00B9CC>• Merkez Bankasý</color>" +
        "\n• Merkez Bankasý'ndaki TL rezervini gösterir." +
        "\n\n<color=#12C624>• Döviz</color>" +
        "\n• Mevcut döviz kurunu gösterir." +
        "\n\n<color=#D5BA17>• Altýn</color>" +
        "\n• Mevcut altýn kurunu gösterir." +
        "\n\n<i>Ýpucu: Eðer döviz kuru yüksekse döviz satýn, düþükse döviz alýn." +
        "\nEðer altýn kuru yüksekse altýn satýn, düþükse altýn alýn.</i>";

    public static string AuctionHelper() =>
        "<b><color=#47B0D5>• Açýk Artýrma</color></b>" +
        "\nMülk sahibi olmak için rakiplerinle yarýþ!" +
        "\n• Bir mülkün, arazinin veya limanýn açýk artýrmasý yapýlabilir." +
        "\n• Açýk artýrmayý baþlatan oyuncu baþlangýç fiyatýný belirler." +
        "\n• Açýk artýrma süresi 20 saniyedir. Son 7 saniyede teklif verilirse kalan süre 7 saniye olarak yenilenir. Böylece son saniye fýrsatçýlýðý önlenir." +
        "\n• Teklifinizi elle girebilir veya artýrma butonlarýný (+1.000 TL / +5.000 TL / +10.000 TL) kullanabilirsiniz." +
        "\n• Verilen teklifler açýk artýrma penceresinde listelenir." +
        "\n\n<color=#5ADD00><i>En yüksek teklifi veren kazanýr!</i></color>";
    public static string EstateHelper() =>
    "<b><Mülk Sistemi></b>" +
    "\nMülkler inþa ederek kira gelirlerini artýr ve ekonomini güçlendir!" +
    "\n\n<color=#5ADD00>• Mülk Ýnþa Etme</color>" +
    "\n• Sadece 1 Site inþa edebilirsin." +
    "\n• Ýstediðin mülkü istediðin araziye inþa edebilirsin. Ancak uygun kaynaklara sahip arazilerde ekstra kira geliri elde edersin:" +
    "\n    • Tarým Arazisi: Sondaj yapýlmýþ ve su bulunan arazi." +
    "\n    • Altýn Rafinerisi: Maden aramasý yapýlmýþ ve altýn rezervi bulunan arazi." +
    "\n    • Demir-Çelik Fabrikasý: Maden aramasý yapýlmýþ ve demir rezervi bulunan arazi." +
    "\n    • Gübre Fabrikasý: Maden aramasý yapýlmýþ ve fosfat rezervi bulunan arazi." +
    "\n    • Petrol Rafinerisi: Hidrokarbon keþfi yapýlmýþ ve petrol rezervi bulunan arazi." +
    "\n    • Nükleer Santral: Maden aramasý yapýlmýþ ve uranyum rezervi bulunan arazi." +
    "\n    • Termik Santral: Maden aramasý yapýlmýþ ve kömür veya hidrokarbon keþfi yapýlmýþ ve doðalgaz rezervi bulunan arazi." +
    "\n• Termik Santraller kömür ve doðalgazý ayný anda iþleyerek kira gelirini 2 katýna çýkarabilir." +
    "\n\n<color=#5ADD00>• Mülkü Kasaya Satma</color>" +
    "\n• Mülkünü inþa maliyetinin yarýsýna kasaya satabilirsin." +
    "\n\n<color=#5ADD00>• Mülke Teklif Yapma</color>" +
    "\n• Baþka bir oyuncunun mülkü için sahibine satýn alma teklifi gönderebilirsin." +
    "\n\n<color=#5ADD00>• Mülkü Açýk Artýrmaya Verme</color>" +
    "\n• Mülkünü açýk artýrmaya çýkarabilirsin." +
    "\n\n<color=#B8860B>• Tarým Arazisi</color>" +
    "\nKategori: Tarým" +
    "\nÝnþa maliyeti: 50.000 TL" +
    "\nKira geliri: 10.000 TL; sondaj yapýlmýþ ve su bulunan arazide 20.000 TL." +
    "\n\n<color=#009688>• Banka Þubesi</color>" +
    "\nKategori: Finans" +
    "\nÝnþa maliyeti: 60.000 TL" +
    "\nKira geliri: Kiracý oyuncunun net servetinin 1/100'ü." +
    "\nTur baþý getirisi: 1–200 $ döviz." +
    "\n\n<color=#47B0D5>• Site</color>" +
    "\nKategori: Konut" +
    "\nÝnþa maliyeti: 40.000 TL" +
    "\nKira geliri: Site sahibinin net servetinin 1/20'si." +
    "\n\n<color=#69748A>• Gübre Fabrikasý</color>" +
    "\nKategori: Sanayi" +
    "\nÝnþa maliyeti: 80.000 TL" +
    "\nKira geliri: 8.000 TL; maden aramasý yapýlmýþ ve fosfat bulunan arazide 24.000 TL." +
    "\nHer tur arazinin fosfat rezervinin %1'ini tüketir ve aktif olur." +
    "\n\n<color=#009688>• Finans Merkezi</color>" +
    "\nKategori: Finans" +
    "\nÝnþa maliyeti: 800.000 TL" +
    "\nKira geliri: Kiracý oyuncunun net servetinin 1/10'i." +
    "\nTur baþý getirisi: 1–1.000 $ döviz." +
    "\n\n<color=#D6A900>• Altýn Rafinerisi</color>" +
    "\nKategori: Sanayi" +
    "\nÝnþa maliyeti: 140.000 TL" +
    "\nKira geliri: 14.000 TL; maden aramasý yapýlmýþ ve altýn bulunan arazide 42.000 TL." +
    "\nTur baþý getirisi: 1–5 gram altýn (aktif olduðu sürece)." +
    "\nHer tur arazinin altýn rezervinin %1'ini tüketir ve aktif olur." +
    "\n\n<color=#69748A>• Demir-Çelik Fabrikasý</color>" +
    "\nKategori: Sanayi" +
    "\nÝnþa maliyeti: 100.000 TL" +
    "\nKira geliri: 10.000 TL; maden aramasý yapýlmýþ ve demir bulunan arazide 30.000 TL." +
    "\nHer tur arazinin demir rezervinin %1'ini tüketir ve aktif olur." +
    "\n\n<color=#C62828>• Nükleer Santral</color>" +
    "\nKategori: Enerji" +
    "\nÝnþa maliyeti: 300.000 TL" +
    "\nKira geliri: 30.000 TL; maden aramasý yapýlmýþ ve uranyum bulunan arazide 90.000 TL." +
    "\nHer tur arazinin uranyum rezervinin %1'ini tüketir ve aktif olur." +
    "\n\n<color=#2878C7>• Petrol Rafinerisi</color>" +
    "\nKategori: Sanayi" +
    "\nÝnþa maliyeti: 160.000 TL" +
    "\nKira geliri: 16.000 TL; hidrokarbon keþfi yapýlmýþ ve petrol bulunan arazide 48.000 TL." +
    "\nHer tur arazinin petrol rezervinin %1'ini tüketir ve aktif olur." +
    "\n\n<color=#C62828>• Termik Santral</color>" +
    "\nKategori: Enerji" +
    "\nÝnþa maliyeti: 200.000 TL" +
    "\nKira geliri: 20.000 TL; doðalgaz bulunan ve hidrokarbon keþfi yapýlmýþ arazide +60.000 TL, kömür bulunan ve maden aramasý yapýlmýþ arazide +60.000 TL." +
    "\nHer tur arazinin kömür ve doðalgaz rezervlerinin %1'ini tüketir ve aktif olur." +
    "\n\n<i>Ýpucu: Kaynak keþfi yapýlan arazilere uygun mülkler inþa ederek kira gelirini artýrabilirsin!</i>";
   
}
