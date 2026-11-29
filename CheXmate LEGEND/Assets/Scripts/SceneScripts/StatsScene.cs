using Assets.Scripts;
using Firebase.Auth;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StatsScene : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI totalscore;
    [SerializeField] List<TextMeshProUGUI> vsaistats;
    [SerializeField] List<TextMeshProUGUI> pvpstats;
    [SerializeField] private GameObject loadingpanel;

    FirebaseAuth auth;

    private void Awake()
    {
        auth = FirebaseAuth.DefaultInstance;
    }
    private void Start()
    {
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            var stats = await Utilities.GetPlayerStats(auth.CurrentUser.UserId);
            totalscore.text = stats.totalScore.ToString();
            for (int i = 0; i < 9; i++)
            {
                vsaistats[i].text = i == 3 || i == 8 ? stats.vsaistats[i].ToString() : ((int)stats.vsaistats[i]).ToString();
                pvpstats[i].text = i == 3 || i == 8 ? stats.pvpstats[i].ToString() : ((int)stats.pvpstats[i]).ToString();
            }
        });
    }
    public void Back() => SceneManager.LoadScene("MainMenu");
}
