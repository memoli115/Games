using Assets.Scripts;
using Assets.Scripts.ManagerClasses;
using Firebase.Auth;
using Firebase.Firestore;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Achievements : MonoBehaviour
{

    [Header("UI Objects")]
    private GameObject achprefab;
    [SerializeField] private Transform achcontent;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private GameObject loadingpanel;

    private List<Sprite> achImagelist = new List<Sprite>();

    private FirebaseFirestore db;
    private FirebaseAuth auth;

    void Awake()
    {
        achImagelist = Utilities.avatarlist;
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;
        achprefab = Resources.Load<GameObject>($"Prefabs/UIPrefabs/achievement");
        GetAchievements();

    }

    private Task GetAchievements()
    {
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            var userId = auth.CurrentUser.UserId;
            var docref = db.Collection("users").Document(userId);
            var ss = await docref.GetSnapshotAsync();
            if (!ss.Exists)
            {
                infotext.text = "Can not access to your Player profile info.";
                return;
            }

            //var pp = ss.ConvertTo<PlayerProfile>();


            //if (pp == null)
            //{
            //    infotext.text = "Can not access to your Player profile info.";
            //    return;
            //}

            //var tasks = pp.Achievements.Select(async ach =>
            //{
            //    var achpre = Instantiate(achprefab, achcontent).transform;
            //    achpre.GetChild(0).GetComponent<Image>().sprite = achImagelist[ach.AchievementId];
            //    achpre.GetChild(1).GetComponent<TextMeshProUGUI>().text = Utilities.achievementinfolist[ach.AchievementId].Name;
            //    var max = Utilities.achievementinfolist[ach.AchievementId].Max;
            //    achpre.GetChild(2).GetComponent<TextMeshProUGUI>().text = ach.Progress >= max ? max + "/" + max : ach.Progress + "/" + max;
            //    achpre.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.achievementinfolist[ach.AchievementId].Description;
            //    achpre.GetChild(4).gameObject.SetActive(ach.Progress >= max);
            //});


            foreach (var ach in ss.GetValue<List<Achievement>>("Achievements"))
            {
                var achpre = Instantiate(achprefab, achcontent).transform;
                achpre.GetChild(0).GetComponent<Image>().sprite = achImagelist[ach.AchievementId];
                achpre.GetChild(1).GetComponent<TextMeshProUGUI>().text = Utilities.achievementinfolist[ach.AchievementId].Name;
                var max = Utilities.achievementinfolist[ach.AchievementId].Max;
                achpre.GetChild(2).GetComponent<TextMeshProUGUI>().text = ach.Progress >= max ? max + "/" + max : ach.Progress + "/" + max;
                achpre.GetChild(3).GetComponent<TextMeshProUGUI>().text = Utilities.achievementinfolist[ach.AchievementId].Description;
                achpre.GetChild(4).gameObject.SetActive(ach.Progress >= max);
            }

            //await Task.WhenAll(tasks);
            achcontent.transform.position = new Vector3(achcontent.transform.position.x, -5000f, 0);
        });
        return Task.CompletedTask;
    }
    public void Back() => SceneManager.LoadScene("MainMenu");

}
