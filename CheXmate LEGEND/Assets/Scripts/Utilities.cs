using Assets.Scripts.ManagerClasses;
using Firebase.Firestore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public static class Utilities
    {
        private static string settingsFilePath;
        private static string soundtrackFilePath;
        public static List<Sprite> avatarlist;
        public static List<Sprite> ranklist;
        public static Sprite aiimage = Resources.Load<Sprite>($"Images/Icons/aiicon");
        public static Sprite emptyimage = Resources.Load<Sprite>($"Images/empty");
        static FirebaseFirestore db = FirebaseFirestore.DefaultInstance;
        public static int MaxGameInviteCount = 20;
        public static int MaxFriendCount = 50;
        public static int MaxMessageCount = 50;
        public static int[] aiRankIndexList = new int[] { 0, 1, 3, 6, 8, 9 };
        public static Dictionary<int, (string Name, string Description, int Max)> achievementinfolist = new Dictionary<int, (string Name, string Description, int Max)>
        {
            { 0, ("AchName1", "Achievement description 1",100) },
            { 1, ("AchName2", "Achievement description 2",50) },
            { 2, ("AchName3", "Achievement description 3",30) },
            { 3, ("AchName4", "Achievement description 4",250) },
            { 4, ("AchName5", "Achievement description 5",100) },
            { 5, ("AchName6", "Achievement description 6",10) },
            { 6, ("AchName7", "Achievement description 7",3) },
            { 7, ("AchName8", "Achievement description 8",1000) },
            { 8, ("AchName9", "Achievement description 9",50) },
            { 9, ("AchName10", "Achievement description 10",100) }
        };
        public static List<Achievement> defaultachievementlist = new List<Achievement>
        {
            new Achievement { AchievementId = 0, Progress = 0 },
            new Achievement { AchievementId = 1, Progress = 0 },
            new Achievement { AchievementId = 2, Progress = 0 },
            new Achievement { AchievementId = 3, Progress = 0 },
            new Achievement { AchievementId = 4, Progress = 0 },
            new Achievement { AchievementId = 5, Progress = 0 },
            new Achievement { AchievementId = 6, Progress = 0 },
            new Achievement { AchievementId = 7, Progress = 0 },
            new Achievement { AchievementId = 8, Progress = 0 },
            new Achievement { AchievementId = 9, Progress = 0 }
        };

        public static List<string> ranknamelist = new List<string> { "Pawn", "Knight", "Rook", "Tactician", "Queen’s Guard", "Strategist", "Candidate Master", "Master", "International Master", "Grandmaster" };
        public static Color[] rankTextColors = new Color[]
        {
            new Color(0.872f, 0.551f, 0.250f), // Bronze (#B87333) 0,722 0,451 0,200
            new Color(0.592f, 0.592f, 0.592f), // Silver (#D3D3D3) 0,872
            new Color(0.900f, 0.743f, 0.000f), // Gold (#FFD700) 1,000 0,843 0,000
            new Color(0.000f, 1.000f, 0.000f), // Green (#00FF00)
            new Color(0.701f, 0.205f, 0.947f), // Purple (#9932CC)
            new Color(0.275f, 0.510f, 0.706f), // Steel Blue (#4682B4)
            new Color(0.125f, 0.843f, 0.667f), // Aqua (#20D7AA)
            new Color(1.000f, 0.068f, 0.000f), // Crimson (#DC143C)
            new Color(0.541f, 0.169f, 0.886f), // Blue Violet (#8A2BE2)
            new Color(0.702f, 1.000f, 1.000f)  // Light Cyan (#B3FFFF)
        };

        public static void Initialize()
        {
            settingsFilePath = Path.Combine(Application.persistentDataPath, "settings.json");
            soundtrackFilePath = Path.Combine(Application.persistentDataPath, "soundtrack.json");

            if (!File.Exists(settingsFilePath))
            {
                TextAsset defaultSettings = Resources.Load<TextAsset>("settings");
                File.WriteAllText(settingsFilePath, defaultSettings.text);
            }

            if (!File.Exists(soundtrackFilePath))
            {
                TextAsset defaultSettings = Resources.Load<TextAsset>("soundtrack");
                File.WriteAllText(soundtrackFilePath, defaultSettings.text);
            }
        }

        public static async void RunWithLoadingAsync(GameObject loadingpanel, Func<Task> action)
        {
            loadingpanel.SetActive(true);
            await action.Invoke();
            if (loadingpanel != null && !loadingpanel.IsUnityNull() && !loadingpanel.IsDestroyed()) loadingpanel.SetActive(false);
        }
        //public static async Task RunWithLoadingAsync(GameObject loadingPanel, Func<Task> action)
        //{
        //    if (loadingPanel != null)
        //        loadingPanel.SetActive(true);

        //    try
        //    {
        //        await action();
        //    }
        //    finally
        //    {
        //        if (loadingPanel != null &&
        //            !loadingPanel.IsUnityNull() &&
        //            !loadingPanel.IsDestroyed())
        //        {
        //            loadingPanel.SetActive(false);
        //        }
        //    }
        //}
        public static IEnumerator StartWaitStop(Action action1, Action action2, float time = 1)
        {
            action1.Invoke();
            yield return new WaitForSeconds(time);
            action2.Invoke();
        }

        public static bool IsOnline(Timestamp lastseen, int interval = 120) => lastseen.ToDateTime().AddSeconds(interval) > DateTime.UtcNow;


        public static void ShowDoubleCheck(GameObject doublecheck, Action actionNo, Action actionYes, string question = "Are you sure ?")
        {
            doublecheck.SetActive(true);
            var dct = doublecheck.transform;

            dct.GetChild(0).GetComponent<TextMeshProUGUI>().text = question;

            dct.GetChild(1).GetComponent<Button>().onClick.RemoveAllListeners();
            dct.GetChild(1).GetComponent<Button>().onClick.AddListener(() =>
            {
                doublecheck.SetActive(false);
                actionNo.Invoke();
                dct.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Are you sure ?";
            });

            dct.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            dct.GetChild(2).GetComponent<Button>().onClick.AddListener(() =>
            {
                doublecheck.SetActive(false);
                actionYes.Invoke();
                dct.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Are you sure ?";
            });
        }

        public static int GetPieceVBValue(string pieceName)
        {
            if (string.IsNullOrEmpty(pieceName)) return 0;
            var pieceValue = 0;
            if (pieceName.ToLower().Contains("pawn")) pieceValue = 1;
            else if (pieceName.ToLower().Contains("knight")) pieceValue = 2;
            else if (pieceName.ToLower().Contains("bishop")) pieceValue = 3;
            else if (pieceName.ToLower().Contains("rook")) pieceValue = 4;
            else if (pieceName.ToLower().Contains("queen")) pieceValue = 5;
            else if (pieceName.ToLower().Contains("king")) pieceValue = 6;
            if (pieceName[0] == 'w') return pieceValue;
            else return -pieceValue;
        }
        public static int GetTileIndexVBValue(string tileName)
        {
            int col = tileName[0] - 'a';   // a-h → 0-7
            int row = 8 - (tileName[1] - '0'); // 8-1 → 0-7
            return row * 8 + col;
        }
        public static bool TileExists(int tileIndex) => tileIndex >= 0 && tileIndex < 64;
        public static Tile GetTile(int tileIndex) => GameManager.Instance.TilesDic[tileIndex].GetComponent<Tile>();
        public static bool IsInRow(int index, int rowIndex) // rowIndex: 1-8
        {
            if (rowIndex < 1 || rowIndex > 8)
                throw new ArgumentOutOfRangeException(nameof(rowIndex), "Row index must be in [1-8].");

            int start = (8 - rowIndex) * 8;
            int end = start + 7;

            return index >= start && index <= end;
        }
        public static bool TilesAreAdjacent(int tile1, int tile2)
        {
            int currRow = tile1 / 8;
            int currCol = tile1 % 8;
            int opRow = tile2 / 8;
            int opCol = tile2 % 8;

            return Math.Abs(currRow - opRow) <= 1 && Math.Abs(currCol - opCol) <= 1;

        }
        public static bool TilesAreLForm(int tile1, int tile2)
        {
            int rowDiff = Math.Abs(tile1 / 8 - tile2 / 8);
            int colDiff = Math.Abs(tile1 % 8 - tile2 % 8);

            return (rowDiff == 2 && colDiff == 1) || (rowDiff == 1 && colDiff == 2);
        }

        public static List<Option> GetWayOps(string name, string currTileName, int inc)//for IPiece.GetAllLegalOptions()
        {
            var result = new List<Option>();
            int currT = GetTileIndexVBValue(currTileName);
            var vbCopy = KingThreatMethods.NewVB();
            var isw = name.StartsWith("w");
            var frkt = isw ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
            var en = isw ? -1 : 1;
            var nt = currT;
            if (!TileExists(nt + inc) || !TilesAreAdjacent(nt, nt + inc))
            {
                return result;
            }
            nt = currT + inc;
            while (TileExists(nt))
            {

                if (vbCopy[nt] == 0)
                {
                    if (CheckTheGame.CanMove(currT, nt, frkt))
                    {
                        result.Add(new Option
                        {
                            Piece = GetPieceVBValue(name),
                            CapturedPiece = 0,
                            MoveType = MoveType.None,
                            Tile1 = currT,
                            Tile2 = nt
                        });
                    }
                    if (TileExists(nt + inc) && TilesAreAdjacent(nt, nt + inc))
                    {
                        nt = nt + inc;
                        continue;
                    }

                    break;
                }
                else if (vbCopy[nt] * en > 0)
                {
                    if (CheckTheGame.CanMove(currT, nt, frkt))
                    {
                        result.Add(new Option
                        {
                            Piece = GetPieceVBValue(name),
                            CapturedPiece = vbCopy[nt],
                            MoveType = MoveType.Capture,
                            Tile1 = currT,
                            Tile2 = nt
                        });
                    }
                    break;
                }
                break;


            }
            return result;
        }

        public static async Task<(string username, string avatarName, int rankNumber)> GetUserProfile(string userId)
        {
            if (userId == null) return ("", "av_def", 0);
            var username = "";
            var avatarname = "av_def";
            var ranknumber = 0;
            if (!PlayerPrefs.HasKey("username") || !PlayerPrefs.HasKey("avatarname") || !PlayerPrefs.HasKey("ranknumber"))
            {
                var docref = db.Collection("users").Document(userId);
                var ss = await docref.GetSnapshotAsync();
                if (ss.Exists)
                {
                    username = ss.GetValue<string>("Username");
                    PlayerPrefs.SetString("username", username);
                    avatarname = ss.GetValue<string>("AvatarName");
                    PlayerPrefs.SetString("avatarname", avatarname);
                    ranknumber = ss.GetValue<int>("RankNumber");
                    PlayerPrefs.SetInt("ranknumber", ranknumber);
                }
            }

            return (PlayerPrefs.GetString("username"), PlayerPrefs.GetString("avatarname"), PlayerPrefs.GetInt("ranknumber"));
        }
        public static async Task<List<int>> GetShownAchievements(string userId)
        {
            var result = new List<int> { -1, -1, -1 };
            if (userId == null) return result;

            if (!PlayerPrefs.HasKey("shownach1") || !PlayerPrefs.HasKey("shownach2") || !PlayerPrefs.HasKey("shownach3"))
            {
                var docref = db.Collection("users").Document(userId);
                var ss = await docref.GetSnapshotAsync();
                if (ss.Exists)
                {
                    var shownachlist = ss.GetValue<List<int>>("ShownAchievements");
                    result = shownachlist;
                    PlayerPrefs.SetInt("shownach1", result[0]);
                    PlayerPrefs.SetInt("shownach2", result[1]);
                    PlayerPrefs.SetInt("shownach3", result[2]);
                }
            }

            return new List<int>(3) { PlayerPrefs.GetInt("shownach1"), PlayerPrefs.GetInt("shownach2"), PlayerPrefs.GetInt("shownach3") };
        }

        public static Settings GetSettings()
        {
            string json = File.ReadAllText(settingsFilePath);
            Root root = JsonUtility.FromJson<Root>(json);

            int fps = root.Settings.GraphicSettings.FPS;
            int sfxLevel = root.Settings.SoundSettings.SFXLevel;
            int soundtrackLevel = root.Settings.SoundSettings.SoundtrackLevel;
            bool randomize = root.Settings.SoundSettings.Randomize;
            bool checkAnim = root.Settings.AnimationSettings.CheckAnimation;
            int graphicsQuality = root.Settings.GraphicSettings.GraphicsQuality;

            return new Settings
            {
                GraphicSettings = new GraphicSettings { FPS = fps, GraphicsQuality = graphicsQuality },
                SoundSettings = new SoundSettings { SFXLevel = sfxLevel, SoundtrackLevel = soundtrackLevel, Randomize = randomize },
                AnimationSettings = new AnimationSettings { CheckAnimation = checkAnim }
            };
        }

        public static void SetSettings(Settings settings)
        {
            Root root = new Root();
            root.Settings = settings;
            QualitySettings.SetQualityLevel(settings.GraphicSettings.GraphicsQuality);
            string json = JsonUtility.ToJson(root, true);
            File.WriteAllText(settingsFilePath, json);
        }
        public static List<Song> GetSongs()
        {
            string json = File.ReadAllText(soundtrackFilePath);
            SongsRoot root = JsonUtility.FromJson<SongsRoot>(json);
            return root.Songs;
        }
        public static void SetSongs(List<Song> songs)
        {
            SongsRoot root = new SongsRoot();
            root.Songs = songs;
            string json = JsonUtility.ToJson(root, true);
            //json = "{\r\n    \"Songs\": [\r\n        {\r\n            \"Index\": 0,\r\n            \"SongName\": \"Uzunlar (V2)\",\r\n            \"AuthorName\": \"Evdeki Saat\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 1,\r\n            \"SongName\": \"Seni Dert Etmeler\",\r\n            \"AuthorName\": \"Madrigal\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 2,\r\n            \"SongName\": \"We Don't Talk Anymore\",\r\n            \"AuthorName\": \"Charlie Puth (feat. Selena Gomez)\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 3,\r\n            \"SongName\": \"Hold Back The River\",\r\n            \"AuthorName\": \"James Bay\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 4,\r\n            \"SongName\": \"Bırakma Kendini\",\r\n            \"AuthorName\": \"Kaan Boşnak\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 5,\r\n            \"SongName\": \"So Far Away\",\r\n            \"AuthorName\": \"Martin Garrix & David Guetta feat. Jamie Scott\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 6,\r\n            \"SongName\": \"Blondie\",\r\n            \"AuthorName\": \"Sunset Sons\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 7,\r\n            \"SongName\": \"Medicine\",\r\n            \"AuthorName\": \"Sunset Sons\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 8,\r\n            \"SongName\": \"On The Road\",\r\n            \"AuthorName\": \"Sunset Sons\",\r\n            \"IsActive\": true\r\n        },\r\n        {\r\n            \"Index\": 9,\r\n            \"SongName\": \"Remember\",\r\n            \"AuthorName\": \"Sunset Sons\",\r\n            \"IsActive\": false\r\n        },\r\n        {\r\n            \"Index\": 10,\r\n            \"SongName\": \"Ride\",\r\n            \"AuthorName\": \"twenty one pilots\",\r\n            \"IsActive\": false\r\n        },\r\n        {\r\n            \"Index\": 11,\r\n            \"SongName\": \"Yadigar Ejder\",\r\n            \"AuthorName\": \"The Ringo Jets\",\r\n            \"IsActive\": false\r\n        }\r\n    ]\r\n}";
            File.WriteAllText(soundtrackFilePath, json);
        }
        public static List<AudioClip> GetSoundtrack()
        {
            List<Song> songs = GetSongs();

            var clips = AddressablesManager.GetSafeSoundtracks();

            Debug.Log(clips.Count);
            if (clips == null || clips.Count <= 0) return null;

            Dictionary<string, AudioClip> clipDict = new();

            foreach (AudioClip clip in clips)
                clipDict[clip.name] = clip;

            Debug.Log(clipDict.Count);
            List<Song> activeSongs = songs.FindAll(s => s.IsActive);

            Debug.Log(activeSongs.Count);
            var randomize = GetSettings().SoundSettings.Randomize;
            if (!randomize)
            {
                activeSongs.Sort((a, b) => a.Index.CompareTo(b.Index));
            }
            else
            {
                System.Random rnd = new();

                for (int i = activeSongs.Count - 1; i > 0; i--)
                {
                    int j = rnd.Next(i + 1);

                    (activeSongs[i], activeSongs[j]) =
                        (activeSongs[j], activeSongs[i]);
                }
            }

            List<AudioClip> result = new();

            foreach (Song song in activeSongs)
            {
                if (clipDict.TryGetValue($"{song.AuthorName} - {song.SongName}", out AudioClip clip))
                    result.Add(clip);
                else
                    Debug.LogWarning($"'{song.AuthorName} - {song.SongName}' bulunamadı.");
            }

            Debug.Log(result.Count);
            return result;
        }
        public static async Task<(int totalScore, List<float> vsaistats, List<float> pvpstats)> GetPlayerStats(string userId)
        {
            var resTotalScore = 0;
            var resVsAIStats = new List<float> { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            var resPVPStats = new List<float> { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            if (userId == null) return (resTotalScore, resVsAIStats, resPVPStats);


            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (ss.Exists)
            {
                var stats = ss.GetValue<Stats>("PlayerStats");
                if (stats != null)
                {
                    Debug.Log("stats nul değil");
                    resTotalScore = stats.TotalScore;
                    resVsAIStats[0] = stats.AIGames;
                    resVsAIStats[1] = stats.AITotalScore;
                    resVsAIStats[2] = stats.AIBestScore;
                    resVsAIStats[3] = stats.AIScorePerGame;
                    resVsAIStats[4] = stats.AIWins;
                    resVsAIStats[5] = stats.AIDraws;
                    resVsAIStats[6] = stats.AILosses;
                    resVsAIStats[7] = stats.AICaptureCount;
                    resVsAIStats[8] = stats.AICapturePerGame;
                    resPVPStats[0] = stats.PVPGames;
                    resPVPStats[1] = stats.PVPTotalScore;
                    resPVPStats[2] = stats.PVPBestScore;
                    resPVPStats[3] = stats.PVPScorePerGame;
                    resPVPStats[4] = stats.PVPWins;
                    resPVPStats[5] = stats.PVPDraws;
                    resPVPStats[6] = stats.PVPLosses;
                    resPVPStats[7] = stats.PVPCaptureCount;
                    resPVPStats[8] = stats.PVPCapturePerGame;
                }
            }

            return (resTotalScore, resVsAIStats, resPVPStats);
        }


        public static bool AreColorsSimilar(Color c1, Color c2, float tolerance = 0.1f)
        {
            float diffR = Mathf.Abs(c1.r - c2.r);
            float diffG = Mathf.Abs(c1.g - c2.g);
            float diffB = Mathf.Abs(c1.b - c2.b);
            float diffA = Mathf.Abs(c1.a - c2.a);
            return diffR <= tolerance && diffG <= tolerance && diffB <= tolerance && diffA <= tolerance;
        }

        ///conection check methods///
        /*public static bool ConnectionCheck(GameObject conpanel)
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                ShowConnectionPanel(conpanel);
                return false;
            }return true;
        }
        private static void ShowConnectionPanel(GameObject conpanel) 
        {
            conpanel.SetActive(true);
            var con = conpanel.transform.GetChild(0).gameObject;
            var retry = con.transform.GetChild(1).gameObject.GetComponent<Button>();
            retry.onClick.RemoveAllListeners();
            retry.onClick.AddListener(() => { RetryConnection(conpanel); });
            var close = con.transform.GetChild(2).gameObject.GetComponent<Button>();
            close.onClick.RemoveAllListeners();
            close.onClick.AddListener(() => { CloseConnection(); });
        }
        private static void RetryConnection(GameObject conpanel)
        {
            HideConnectionPanel(conpanel);
            if(Application.internetReachability == NetworkReachability.NotReachable) ShowConnectionPanel(conpanel);
        }
        private static void CloseConnection() => Application.Quit();
        private static void HideConnectionPanel(GameObject conpanel) => conpanel.SetActive(false);*/
    }
}
