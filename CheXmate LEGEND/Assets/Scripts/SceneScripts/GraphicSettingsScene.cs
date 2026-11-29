using Assets.Scripts;
using Firebase.Auth;
using Firebase.Firestore;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GraphicSettingsScene : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown fpsdropdown;
    [SerializeField] private TMP_Dropdown graphicsqualitydropdown;
    [SerializeField] private TextMeshProUGUI infotext;
    [SerializeField] private GameObject loadingpanel;
    private FirebaseFirestore db;
    private FirebaseAuth auth;
    private void Awake()
    {
        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
    }
    void Start()
    {
        infotext.text = "If you change the 'Graphic Settings', please restart the game for enable the settings.";
        try
        {
            var settings = Utilities.GetSettings();

            int index = fpsdropdown.options.FindIndex(option => option.text.Trim() == settings.GraphicSettings.FPS.ToString());
            if (index >= 0) fpsdropdown.SetValueWithoutNotify(index);

            graphicsqualitydropdown.SetValueWithoutNotify(settings.GraphicSettings.GraphicsQuality);
        }

        catch
        {
            infotext.text = "Error! If you have not an account, please sign in before set graphic settings.";
        }

    }

    public void Back() 
    {
        SetGraphicSettings();
        SceneManager.LoadScene("StartScreen");
    }

    public void SetGraphicSettings()
    {
        var fpsValue = int.Parse(fpsdropdown.options[fpsdropdown.value].text);
        var grqphiscquality = graphicsqualitydropdown.value;
        var settings = Utilities.GetSettings();
        settings.GraphicSettings.FPS = fpsValue;
        settings.GraphicSettings.GraphicsQuality = grqphiscquality;
        Utilities.SetSettings(settings);
    }
}
