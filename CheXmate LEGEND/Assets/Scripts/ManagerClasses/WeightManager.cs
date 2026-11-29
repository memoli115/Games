using Assets.Scripts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeightManager : MonoBehaviour
{
    [SerializeField] private List<TMP_InputField> startgameiflist;
    [SerializeField] private List<TMP_InputField> midgameiflist;
    [SerializeField] private List<TMP_InputField> endgameiflist;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private GameObject addrecordpanel;
    [SerializeField] private TextMeshProUGUI recordcontenttext;
    [SerializeField] private TMP_InputField ifrecordname;
    [SerializeField] private TextMeshProUGUI recordnametext;
    [SerializeField] private TMP_Dropdown ddrecords;
    [SerializeField] private Button btnupdaterecord;
    [SerializeField] private Button btndeleterecord;
    [SerializeField] private Button btnresetall;
    [SerializeField] private TextMeshProUGUI aidepthtext;
    [SerializeField] private GameObject recordwindow;
    [SerializeField] private GameObject movementwindow;
    [SerializeField] private GameObject settingswindow;
    [SerializeField] private Slider sfxslider;
    [SerializeField] private Slider soundtrackslider;
    [SerializeField] private Toggle checkanimationtoggle;
    [SerializeField] private GameObject oneicon;
    [SerializeField] private GameObject randomizeicon;
    [SerializeField] private TextMeshProUGUI songinfotext;
    List<(string recordname, (List<int> startgamerecords, List<int> midgamerecords, List<int> endgamerecords))> records = new();
    public static WeightManager Instance;
    private SoundtrackPlayer soundtrackPlayer;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        soundtrackPlayer = SoundtrackPlayer.Instance;
    }

    private void Start()
    {
        LoadRecords();
        if (records.Count <= 0)
        {
            records.Add(
                ("Default",
                (new List<int> { 100, 100, 120, 100, 100, 80, 100, 100, 100, 100, 150, 100, 50, 0, 100, 0 },
                new List<int> { 100, 120, 100, 110, 100, 120, 100, 120, 120, 120, 50, 150, 120, 150, 150, 120 },
                new List<int> { 100, 80, 80, 130, 100, 250, 150, 0, 0, 100, 0, 0, 150, 0, 100, 200 })));

            PlayerPrefs.SetInt("selectedrecordindex", 0);
            SaveRecords();
            LoadRecords();
        }
        SelectRecord(PlayerPrefs.GetInt("selectedrecordindex"));
        ddrecords.onValueChanged.RemoveAllListeners();
        ddrecords.onValueChanged.AddListener((index) => SelectRecord(index));
        var perslist = new List<string> { "THE BALANCED", "THE TERMINATOR", "THE IRON WALL", "THE ANACONDA", "THE ENDGAME MACHINE", "THE CHAOS MAKER", "THE COWARD", "THE PAWN PUSHER", "THE SNIPER", "THE SWARM" };
        aidepthtext.text = "AI Depth :  Depth-" + PlayerPrefs.GetInt("aiDepth") +
            "\nAI Personality :  " + perslist[PlayerPrefs.GetInt("aiPersonality")] +
            "\n Game Phase :  " + GetPhase(GameManager.Instance.VB).ToString();

        var settings = Utilities.GetSettings();
        sfxslider.value = settings.SoundSettings.SFXLevel;
        soundtrackslider.value = settings.SoundSettings.SoundtrackLevel;
        checkanimationtoggle.isOn = settings.AnimationSettings.CheckAnimation;
        oneicon.SetActive(soundtrackPlayer.IsLoop());
        randomizeicon.SetActive(settings.SoundSettings.Randomize);

        sfxslider.onValueChanged.AddListener((val) => {
            SaveSettings();
            AudioManager.Instance.SetSFXLevel((int)sfxslider.value);
        });
        soundtrackslider.onValueChanged.AddListener((val) => 
        { 
            SaveSettings();
            soundtrackPlayer.SetSoundtrackLevel((int)soundtrackslider.value);
        });
        checkanimationtoggle.onValueChanged.AddListener((val) =>
        {
            SaveSettings();
        });
        
        songinfotext.text = soundtrackPlayer.GetSongInfo();
    }

    public void ResetAll()
    {
        SelectRecord(PlayerPrefs.GetInt("selectedrecordindex"));
        ShowInfoNotification("Weights resetted!", 2f);
    }

    public void Close() => UIManager.Instance.HidePausePanel();


    public void ShowAddRecordPanel()
    {
        ifrecordname.text = string.Empty;
        recordcontenttext.text =
            $" Material weights : {startgameiflist[0].text} | {midgameiflist[0].text} | {endgameiflist[0].text}\n " +
            $"Threat weights : {startgameiflist[1].text} | {midgameiflist[1].text} | {endgameiflist[1].text}\n " +
            $"Protection weights : {startgameiflist[2].text} | {midgameiflist[2].text} | {endgameiflist[2].text}\n " +
            $"Mobility weights : {startgameiflist[3].text} | {midgameiflist[3].text} | {endgameiflist[3].text}\n " +
            $"PSQT weights : {startgameiflist[4].text} | {midgameiflist[4].text} | {endgameiflist[4].text}\n " +
            $"Passed pawn weights : {startgameiflist[5].text} | {midgameiflist[5].text} | {endgameiflist[5].text}\n " +
            $"King.Escape weights : {startgameiflist[6].text} | {midgameiflist[6].text} | {endgameiflist[6].text}\n " +
            $"King.Shelter weights : {startgameiflist[7].text} | {midgameiflist[7].text} | {endgameiflist[7].text}\n " +
            $"King.Exposure weights : {startgameiflist[8].text} | {midgameiflist[8].text} | {endgameiflist[8].text}\n " +
            $"King.Check pressure weights : {startgameiflist[9].text} | {midgameiflist[9].text} | {endgameiflist[9].text}\n " +
            $"Development weights : {startgameiflist[10].text} | {midgameiflist[10].text} | {endgameiflist[10].text}\n" +
            $"Tension weights : {startgameiflist[11].text} | {midgameiflist[11].text} | {endgameiflist[11].text}\n" +
            $"Agression weights : {startgameiflist[12].text} | {midgameiflist[12].text} | {endgameiflist[12].text}\n" +
            $"Pawn Storm weights : {startgameiflist[13].text} | {midgameiflist[13].text} | {endgameiflist[13].text}\n" +
            $"Open File weights : {startgameiflist[14].text} | {midgameiflist[14].text} | {endgameiflist[14].text}\n" +
            $"Simplification weights : {startgameiflist[15].text} | {midgameiflist[15].text} | {endgameiflist[15].text}\n";

        addrecordpanel.SetActive(true);
    }

    public void HideAddRecordPanel()
    {
        addrecordpanel.SetActive(false);
        SelectRecord(records.Count - 1);
    }
    public void AddRecord()
    {
        if (string.IsNullOrEmpty(ifrecordname.text))
        {
            ifrecordname.text = "Please enter the record name...";
            return;
        }
        if (records.Select(r => r.recordname).Any(r => r == ifrecordname.text))
        {
            ifrecordname.text = "Record name already exists...";
            return;
        }
        if (ifrecordname.text.Length > 20)
        {
            ifrecordname.text = "Record name length must be less than 20...";
            return;
        }
        var recordName = ifrecordname.text;
        var startgamerecords = new List<int>();
        var midgamerecords = new List<int>();
        var endgamerecords = new List<int>();
        for (int i = 0; i < 16; i++)
        {
            startgamerecords.Add(int.Parse(startgameiflist[i].text));
            midgamerecords.Add(int.Parse(midgameiflist[i].text));
            endgamerecords.Add(int.Parse(endgameiflist[i].text));
        }
        records.Add((recordName, (startgamerecords, midgamerecords, endgamerecords)));
        SaveRecords();
        LoadRecords();
        SelectRecord(records.Count - 1);
        HideAddRecordPanel();
        ShowInfoNotification("New record added!", 2f);
    }

    public void SwitchWindow()
    {
        if (recordwindow.activeSelf)
        {
            recordwindow.SetActive(false);
            movementwindow.SetActive(false);
            settingswindow.SetActive(true);
        }
        else if (movementwindow.activeSelf)
        {
            recordwindow.SetActive(true);
            movementwindow.SetActive(false);
            settingswindow.SetActive(false);
        }
        else if (settingswindow.activeSelf)
        {
            recordwindow.SetActive(false);
            movementwindow.SetActive(true);
            settingswindow.SetActive(false);
        }
    }

    public void DeleteRecord()
    {
        if (records.Count == 1)
        {
            ShowInfoNotification("You can not delete default record!", 2f);
            return;
        }
        records.RemoveAt(PlayerPrefs.GetInt("selectedrecordindex"));
        SaveRecords();
        LoadRecords();
        SelectRecord(0);
        ShowInfoNotification("Record removed!", 2f);
    }
    public void UpdateRecord()
    {
        var recordIndex = PlayerPrefs.GetInt("selectedrecordindex");
        var record = records[recordIndex];
        for (int i = 0; i < 16; i++)
        {
            record.Item2.startgamerecords[i] = int.Parse(startgameiflist[i].text);
            record.Item2.midgamerecords[i] = int.Parse(midgameiflist[i].text);
            record.Item2.endgamerecords[i] = int.Parse(endgameiflist[i].text);
        }
        SaveRecords();
        LoadRecords();
        ShowInfoNotification("Record updated!", 2f);
    }
    private void SelectRecord(int recordIndex)
    {
        PlayerPrefs.SetInt("selectedrecordindex", recordIndex);
        var record = records[recordIndex];
        for (int i = 0; i < 16; i++)
        {
            startgameiflist[i].text = record.Item2.startgamerecords[i].ToString();
            midgameiflist[i].text = record.Item2.midgamerecords[i].ToString();
            endgameiflist[i].text = record.Item2.endgamerecords[i].ToString();
        }
        ddrecords.ClearOptions();
        ddrecords.AddOptions(records.Select(r => r.recordname).ToList());
        ddrecords.SetValueWithoutNotify(recordIndex);
        btnupdaterecord.interactable = recordIndex != 0;
        btndeleterecord.interactable = recordIndex != 0;
        btnresetall.interactable = recordIndex != 0;
        recordnametext.text = "Record name : " + record.recordname;
    }

    void SaveRecords()
    {
        SaveData save = new();

        foreach (var r in records)
        {
            save.records.Add(new RecordData
            {
                recordname = r.recordname,
                startgamerecords = r.Item2.startgamerecords,
                midgamerecords = r.Item2.midgamerecords,
                endgamerecords = r.Item2.endgamerecords
            });
        }

        PlayerPrefs.SetString("Records", JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }
    void LoadRecords()
    {
        records.Clear();

        if (!PlayerPrefs.HasKey("Records"))
            return;

        SaveData save = JsonUtility.FromJson<SaveData>(
            PlayerPrefs.GetString("Records"));

        Debug.Log(PlayerPrefs.GetString("Records"));
        foreach (var r in save.records)
        {
            records.Add((
                r.recordname,
                (
                    r.startgamerecords,
                    r.midgamerecords,
                    r.endgamerecords
                )
            ));
        }
    }
    private void ShowInfoNotification(string message, float time = 1f)
    {
        infotext.gameObject.SetActive(true);
        infotext.text = message;
        StartCoroutine(WaitAndProceed(() =>
        {
            infotext.gameObject.SetActive(false);
        }, time));
    }
    IEnumerator WaitAndProceed(Action action, float time = 1f)
    {
        yield return new WaitForSeconds(time);
        action.Invoke();
    }
    //public Weights GetWeights()
    //{
    //    var record = records[PlayerPrefs.GetInt("selectedrecordindex")];
    //    var phase = GetPhase(GameManager.Instance.VB);
    //    var personality = GetPersonalityMultiplier();
    //    var list = new List<int>();
    //    switch (phase)
    //    {
    //        case GamePhase.Startgame: list = record.Item2.startgamerecords; break;
    //        case GamePhase.Midgame: list = record.Item2.midgamerecords; break;
    //        case GamePhase.Endgame: list = record.Item2.endgamerecords; break;
    //    }
    //    return new Weights
    //    {
    //        Material = list[0] * personality.Material / 100,
    //        Threat = list[1] * personality.Threat / 100,
    //        Protection = list[2] * personality.Protection / 100,
    //        Mobility = list[3] * personality.Mobility / 100,
    //        PSQT = list[4] * personality.PSQT / 100,
    //        PassedPawn = list[5] * personality.PassedPawn / 100,
    //        KingWeights =
    //        {
    //            Escape = list[6]*personality.KingWeights.Escape/100,
    //            Shelter = list[7]*personality.KingWeights.Shelter/100,
    //            Exposure = list[8]*personality.KingWeights.Exposure/100,
    //            CheckPressure = list[9]*personality.KingWeights.CheckPressure/100
    //        },
    //        Development = list[10] * personality.Development / 100,
    //        Tension = list[11] * personality.Tension / 100,
    //        Aggression = list[12] * personality.Aggression / 100,
    //        PawnStorm = list[13] * personality.PawnStorm / 100,
    //        OpenFile = list[14] * personality.OpenFile / 100,
    //        Simplification = list[15] * personality.Simplification / 100
    //    };

    //}

    public Weights GetWeights(int aiDepth, int personalityIndex)
    {
        var phase = GetPhase(GameManager.Instance.VB);
        Weights w = new();
        // =====================================================================
        // 1. AÞAMA: SENÝN LÝSTENDEKÝ DEÐERLERÝ OYUN EVRESÝNE GÖRE YÜKLE (MAX GÜÇ)
        // =====================================================================
        if (phase == GamePhase.Startgame)
        {
            // 1. Liste: Startgame
            w.Material = 100; w.Threat = 100; w.Protection = 120; w.Mobility = 100;
            w.PSQT = 100; w.PassedPawn = 80;
            w.KingWeights = (Escape: 100, Shelter: 100, Exposure: 100, CheckPressure: 100);
            w.Development = 150; w.Tension = 100; w.Aggression = 50; w.PawnStorm = 0;
            w.OpenFile = 100; w.Simplification = 0;
        }
        else if (phase == GamePhase.Midgame)
        {
            // 2. Liste: Midgame
            w.Material = 100; w.Threat = 120; w.Protection = 100; w.Mobility = 110;
            w.PSQT = 100; w.PassedPawn = 120;
            w.KingWeights = (Escape: 100, Shelter: 120, Exposure: 120, CheckPressure: 120);
            w.Development = 50; w.Tension = 150; w.Aggression = 120; w.PawnStorm = 150;
            w.OpenFile = 150; w.Simplification = 120;
        }
        else // Endgame
        {
            // 3. Liste: Endgame
            w.Material = 100; w.Threat = 80; w.Protection = 80; w.Mobility = 130;
            w.PSQT = 100; w.PassedPawn = 250;
            w.KingWeights = (Escape: 150, Shelter: 0, Exposure: 0, CheckPressure: 100);
            w.Development = 0; w.Tension = 0; w.Aggression = 150; w.PawnStorm = 0;
            w.OpenFile = 100; w.Simplification = 200;
        }

        // =========================================================================
        // 2. AÞAMA: KÝÞÝLÝK WEIGHTLERÝNÝ DAHÝL ET
        // =========================================================================
        var p = GetPersonalityMultiplier(personalityIndex);
        w.Material = (w.Material * p.Material) / 100;
        w.Threat = (w.Threat * p.Threat) / 100;
        w.Protection = (w.Protection * p.Protection) / 100;
        w.Mobility = (w.Mobility * p.Mobility) / 100;
        w.PSQT = (w.PSQT * p.PSQT) / 100;
        w.PassedPawn = (w.PassedPawn * p.PassedPawn) / 100;

        w.KingWeights.Escape = (w.KingWeights.Escape * p.KingWeights.Escape) / 100;
        w.KingWeights.Shelter = (w.KingWeights.Shelter * p.KingWeights.Shelter) / 100;
        w.KingWeights.Exposure = (w.KingWeights.Exposure * p.KingWeights.Exposure) / 100;
        w.KingWeights.CheckPressure = (w.KingWeights.CheckPressure * p.KingWeights.CheckPressure) / 100;

        w.Development = (w.Development * p.Development) / 100;
        w.Tension = (w.Tension * p.Tension) / 100;
        w.Aggression = (w.Aggression * p.Aggression) / 100;
        w.PawnStorm = (w.PawnStorm * p.PawnStorm) / 100;
        w.OpenFile = (w.OpenFile * p.OpenFile) / 100;
        w.Simplification = (w.Simplification * p.Simplification) / 100;

        // =====================================================================
        // 3. AÞAMA: ZORLUK SEVÝYESÝNE GÖRE BAZI YETENEKLERÝ SIFIRLA / YARIYA DÜÞÜR
        // =====================================================================
        // Not: Material (100) her seviyede ayný kalýr. Çünkü taþ yemenin iyi olduðunu bilmeli.
        switch (aiDepth)
        {
            case 1: // ÇOK KOLAY: Motor körleþtirilir. Karakter özellikleri sadece %10 çalýþýr.
                w.Threat /= 10; w.Protection /= 10; w.Mobility /= 10; w.PSQT /= 4; w.PassedPawn /= 10;
                w.KingWeights = (w.KingWeights.Escape / 10, w.KingWeights.Shelter / 10, w.KingWeights.Exposure / 10, w.KingWeights.CheckPressure / 10);
                w.Development /= 10; w.Tension /= 10; w.Aggression /= 10; w.PawnStorm /= 10; w.OpenFile /= 10; w.Simplification /= 10;
                break;

            case 2: // KOLAY: Modüller %25 gücünde çalýþýr.
                w.Threat /= 4; w.Protection /= 4; w.Mobility /= 4; w.PSQT /= 2; w.PassedPawn /= 4;
                w.KingWeights = (w.KingWeights.Escape / 4, w.KingWeights.Shelter / 4, w.KingWeights.Exposure / 4, w.KingWeights.CheckPressure / 4);
                w.Development /= 4; w.Tension /= 4; w.Aggression /= 4; w.PawnStorm /= 4; w.OpenFile /= 4; w.Simplification /= 4;
                break;

            case 3: // NORMAL: Karakter hatlarý belirmeye baþlar (%50 güç).
                w.Threat /= 2; w.Protection /= 2; w.Mobility /= 2; w.PassedPawn /= 2; // PSQT'ye dokunulmaz
                w.KingWeights = (w.KingWeights.Escape / 2, w.KingWeights.Shelter / 2, w.KingWeights.Exposure / 2, w.KingWeights.CheckPressure / 2);
                w.Development /= 2; w.Tension /= 2; w.Aggression /= 2; w.PawnStorm /= 2; w.OpenFile /= 2; w.Simplification /= 2;
                break;

            case 4: // ZOR: Motor neredeyse tam gücündedir (%75 güç).
                w.Threat = (int)(w.Threat * 0.75f); w.Protection = (int)(w.Protection * 0.75f); w.Mobility = (int)(w.Mobility * 0.75f); w.PassedPawn = (int)(w.PassedPawn * 0.75f);
                w.KingWeights = ((int)(w.KingWeights.Escape * 0.75f), (int)(w.KingWeights.Shelter * 0.75f), (int)(w.KingWeights.Exposure * 0.75f), (int)(w.KingWeights.CheckPressure * 0.75f));
                w.Tension = (int)(w.Tension * 0.75f); w.Aggression = (int)(w.Aggression * 0.75f); w.PawnStorm = (int)(w.PawnStorm * 0.75f); w.OpenFile = (int)(w.OpenFile * 0.75f); w.Simplification = (int)(w.Simplification * 0.75f);
                break;

            case 5: // UZMAN: %100 Saf Karakter Gücü. Hiçbir modül kýrpýlmaz.
                break;

            case 6: // ÝMKANSIZ (GRANDMASTER): %100 Karakter + Depth 6 Aramasý (Çok yavaþ ve çok ölümcül).
                break;
        }

        return w;
    }

    public static Weights GetPersonalityMultiplier(int personalityIndex)
    {
        switch (personalityIndex)
        {
            // 0: THE BALANCED (Carlsen) - Standart ve Güvenli
            case 0:
                return new Weights
                {
                    Material = 100,
                    Threat = 100,
                    Protection = 100,
                    Mobility = 100,
                    PSQT = 100,
                    PassedPawn = 100,
                    KingWeights = (100, 100, 100, 100),
                    Development = 100,
                    Tension = 100,
                    Aggression = 100,
                    PawnStorm = 100,
                    OpenFile = 100,
                    Simplification = 100
                };

            // 1: THE TERMINATOR (Tal) - Agresif ve Feda Yapan
            case 1:
                return new Weights
                {
                    // Materyali kýstýk (%90) ki saldýrý için piyon feda etmeye meyilli olsun! Geliþimi kýstýk ki açýlýþta hemen saldýrsýn.
                    Material = 90,
                    Threat = 110,
                    Protection = 50,
                    Mobility = 150,
                    PSQT = 80,
                    PassedPawn = 90,
                    KingWeights = (80, 50, 50, 200),
                    Development = 60,
                    Tension = 0,
                    Aggression = 800,
                    PawnStorm = 1000,
                    OpenFile = 300,
                    Simplification = 0
                };

            // 2: THE IRON WALL (Petrosian) - Katý Savunmacý (Maddeci)
            case 2:
                return new Weights
                {
                    // Materyale aþýktýr (%115), yarým piyon bile vermez. Geliþimini (%120) savunma odaklý yapar.
                    Material = 115,
                    Threat = 50,
                    Protection = 300,
                    Mobility = 80,
                    PSQT = 100,
                    PassedPawn = 100,
                    KingWeights = (150, 300, 200, 80),
                    Development = 120,
                    Tension = 800,
                    Aggression = 0,
                    PawnStorm = 0,
                    OpenFile = 50,
                    Simplification = 200
                };

            // 3: THE ANACONDA (Karpov) - Konumsal Boðucu
            case 3:
                return new Weights
                {
                    // Klasik açýlýþlara bayýlýr (Development %150). Önce taþlarýný mükemmel çýkar, sonra seni boðar.
                    Material = 100,
                    Threat = 150,
                    Protection = 150,
                    Mobility = 300,
                    PSQT = 200,
                    PassedPawn = 120,
                    KingWeights = (100, 100, 100, 100),
                    Development = 150,
                    Tension = 300,
                    Aggression = 100,
                    PawnStorm = 0,
                    OpenFile = 400,
                    Simplification = 150
                };

            // 4: THE ENDGAME MACHINE (Capablanca) - Oyun Sonu Canavarý
            case 4:
                return new Weights
                {
                    // Erken geliþimi takmaz (%50), tek derdi materyali eþitleyip (%105) seni oyun sonuna götürmektir.
                    Material = 105,
                    Threat = 90,
                    Protection = 100,
                    Mobility = 110,
                    PSQT = 100,
                    PassedPawn = 400,
                    KingWeights = (150, 50, 50, 80),
                    Development = 50,
                    Tension = 0,
                    Aggression = 100,
                    PawnStorm = 0,
                    OpenFile = 100,
                    Simplification = 800
                };

            // 5: THE CHAOS MAKER (Chigorin) - Karmaþa Aþýðý (Açýlýþ Kurallarýný Yýkar)
            case 5:
                return new Weights
                {
                    // Geliþim kurallarýný TAMAMEN çöpe atar (%0)! Açýlýþta at çýkmak yerine piyonlarý veya veziriyle saçmalar.
                    Material = 95,
                    Threat = 100,
                    Protection = 80,
                    Mobility = 200,
                    PSQT = 50,
                    PassedPawn = 100,
                    KingWeights = (150, 80, 80, 120),
                    Development = 0,
                    Tension = 800,
                    Aggression = 250,
                    PawnStorm = 200,
                    OpenFile = 150,
                    Simplification = 0
                };

            // 6: THE COWARD (Acemi Bot) - Korkak ve Pýsýrýk
            case 6:
                return new Weights
                {
                    // Sadece materyali tutmaya çalýþýr (%110), taþ çýkmaya (Development %40) bile korkar.
                    Material = 110,
                    Threat = 300,
                    Protection = 200,
                    Mobility = 60,
                    PSQT = 80,
                    PassedPawn = 40,
                    KingWeights = (200, 200, 200, 300),
                    Development = 40,
                    Tension = 200,
                    Aggression = 0,
                    PawnStorm = 0,
                    OpenFile = 50,
                    Simplification = 300
                };

            // 7: THE PAWN PUSHER (Piyon Ýticisi)
            case 7:
                return new Weights
                {
                    // Alet çýkmaz (Development %20), sadece piyon sürerek açýlýþ yapar!
                    Material = 100,
                    Threat = 100,
                    Protection = 100,
                    Mobility = 80,
                    PSQT = 150,
                    PassedPawn = 300,
                    KingWeights = (100, 50, 50, 100),
                    Development = 20,
                    Tension = 100,
                    Aggression = 150,
                    PawnStorm = 800,
                    OpenFile = 80,
                    Simplification = 100
                };

            // 8: THE SNIPER (Keskin Niþancý)
            case 8:
                return new Weights
                {
                    // Fillerini ve Kalelerini çok iyi yerlere çýkar (Development %130).
                    Material = 105,
                    Threat = 120,
                    Protection = 150,
                    Mobility = 100,
                    PSQT = 200,
                    PassedPawn = 100,
                    KingWeights = (100, 100, 100, 100),
                    Development = 130,
                    Tension = 50,
                    Aggression = 100,
                    PawnStorm = 50,
                    OpenFile = 600,
                    Simplification = 100
                };

            // 9: THE SWARM (Sürü Taktiði)
            case 9:
                return new Weights
                {
                    // Taþ feda etmeyi sever (%85 Material), tüm taþlarýný erkenden geliþtirip (%180) sürü halinde saldýrýr.
                    Material = 85,
                    Threat = 110,
                    Protection = 90,
                    Mobility = 400,
                    PSQT = 100,
                    PassedPawn = 100,
                    KingWeights = (150, 80, 80, 100),
                    Development = 180,
                    Tension = 200,
                    Aggression = 250,
                    PawnStorm = 150,
                    OpenFile = 150,
                    Simplification = 0
                };

            default:
                return new Weights
                {
                    Material = 100,
                    Threat = 100,
                    Protection = 100,
                    Mobility = 100,
                    PSQT = 100,
                    PassedPawn = 100,
                    KingWeights = (100, 100, 100, 100),
                    Development = 100,
                    Tension = 100,
                    Aggression = 100,
                    PawnStorm = 100,
                    OpenFile = 100,
                    Simplification = 100
                };
        }
    }

    static GamePhase GetPhase(List<int> vb)
    {
        var result = 0;
        foreach (var p in vb)
        {
            if (Math.Abs(p) >= 2 && Math.Abs(p) <= 5) result += GetPiecePhaseValue(p);
        }

        if (result >= 18) return GamePhase.Startgame;
        if (result >= 8) return GamePhase.Midgame;
        return GamePhase.Endgame;
    }
    static int GetPiecePhaseValue(int p)
    {
        if (Math.Abs(p) == 2) return 1;
        if (Math.Abs(p) == 3) return 1;
        if (Math.Abs(p) == 4) return 2;
        if (Math.Abs(p) == 5) return 4;
        return 0;
    }

    public void PreviousSong()
    {
        soundtrackPlayer.PreviousSong();
        songinfotext.text = soundtrackPlayer.GetSongInfo();
    }

    public void NextSong()
    {
        soundtrackPlayer.NextSong();
        songinfotext.text = soundtrackPlayer.GetSongInfo();
    }

    public void Pause_UnPause() => soundtrackPlayer.Pause_UnPause();
    public void ChangeLoopType()
    {
        soundtrackPlayer.ChangeLoopType(oneicon);
        SaveSettings();
    }
    public void ReMix()
    {
        soundtrackPlayer.ReMix(randomizeicon);
        songinfotext.text = soundtrackPlayer.GetSongInfo();
        SaveSettings();
    }

    public void SaveSettings()
    {
        var settings = Utilities.GetSettings();
        settings.SoundSettings.SoundtrackLevel = (int)soundtrackslider.value;
        settings.SoundSettings.SFXLevel = (int)sfxslider.value;
        settings.SoundSettings.Randomize = randomizeicon.activeSelf;
        settings.AnimationSettings.CheckAnimation = checkanimationtoggle.isOn;

        Utilities.SetSettings(settings);
    }

    public void SetDepth(int depth) => PlayerPrefs.SetInt("aiDepth", depth + 1);
}

[Serializable]
public class SaveData
{
    public List<RecordData> records = new();
}

[Serializable]
public class RecordData
{
    public string recordname;
    public List<int> startgamerecords = new();
    public List<int> midgamerecords = new();
    public List<int> endgamerecords = new();
}
