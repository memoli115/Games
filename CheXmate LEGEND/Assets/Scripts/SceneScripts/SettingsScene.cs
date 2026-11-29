using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Assets.Scripts.SceneScripts
{
    public class SettingsScene : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI infotext;
        [SerializeField] private TMP_Dropdown fpsdropdown;
        [SerializeField] private TMP_Dropdown graphicsqualitydropdown;
        [SerializeField] private Slider sfxlevelslider;
        [SerializeField] private Slider soundtracklevelslider;
        [SerializeField] private Button checkanimtoggle;
        [SerializeField] private GameObject loadingpanel;
        [SerializeField] private GameObject doublecheck;
        [SerializeField] private Button btngosoundtranck;
        [SerializeField] private Button btnsoundtrackdelete;
        [SerializeField] private Button btnsoundtrackdownload;
        [SerializeField] private TextMeshProUGUI downloadsountrackdatatext;
        [SerializeField] private Transform settingscontent;
        private Sprite ontoggleimg;
        private Sprite offtoggleimg;
        private void Awake()
        {
            ontoggleimg = Resources.Load<Sprite>("Images/Icons/onicon");
            offtoggleimg = Resources.Load<Sprite>("Images/Icons/officon");
        }
        void Start()
        {
            infotext.text = "If you change the 'Graphic Settings', please restart the game for enable the settings.";
            checkanimtoggle.onClick.RemoveAllListeners();
            checkanimtoggle.onClick.AddListener(() => { Toggle(checkanimtoggle.image); });

            sfxlevelslider.onValueChanged.RemoveAllListeners();
            sfxlevelslider.onValueChanged.AddListener((val) => { SetSFXLevel(val); });

            soundtracklevelslider.onValueChanged.RemoveAllListeners();
            soundtracklevelslider.onValueChanged.AddListener((val) => { SetSoudtrackLevel(val); });

            var settings = Utilities.GetSettings();

            int index = fpsdropdown.options.FindIndex(option => option.text.Trim() == settings.GraphicSettings.FPS.ToString());
            if (index >= 0) fpsdropdown.SetValueWithoutNotify(index);

            graphicsqualitydropdown.SetValueWithoutNotify(settings.GraphicSettings.GraphicsQuality);
            sfxlevelslider.value = settings.SoundSettings.SFXLevel;
            soundtracklevelslider.value = settings.SoundSettings.SoundtrackLevel;
            checkanimtoggle.image.sprite = settings.AnimationSettings.CheckAnimation ? ontoggleimg : offtoggleimg;
            if (!PlayerPrefs.HasKey("soundtrackloaded")) PlayerPrefs.SetInt("soundtrackloaded", 0);
            settingscontent.transform.position = new Vector3(settingscontent.transform.position.x, -5000f, 0);
            RefreshDownloadDataUI();

        }

        private void RefreshDownloadDataUI()
        {
            var soundtrackisloaded = PlayerPrefs.GetInt("soundtrackloaded") == 1;
            btngosoundtranck.interactable = soundtrackisloaded;
            btnsoundtrackdownload.gameObject.SetActive(!soundtrackisloaded);
            btnsoundtrackdelete.gameObject.SetActive(soundtrackisloaded);
            downloadsountrackdatatext.text = !soundtrackisloaded ? "Download Soundtrack Data" : "Delete Soundtrack Data";
        }

        public void DownloadSoundtrackData()
        {
            infotext.gameObject.SetActive(true);
            Utilities.ShowDoubleCheck(doublecheck,
                () =>
                {
                    btnsoundtrackdownload.interactable = true;
                },
            () =>
            {
                try
                {
                    Utilities.RunWithLoadingAsync(loadingpanel, async () =>
                    {
                        btnsoundtrackdownload.interactable = false;
                        await AddressablesManager.Instance.DownloadAddressablesByLabel("Soundtrack", infotext);

                        RefreshDownloadDataUI();
                        SoundtrackPlayer.Instance.StopSoundtrack();
                        btnsoundtrackdownload.interactable = true;
                    });
                }
                catch
                {
                    ShowInfoNotification(infotext, "Data download failed");
                    btnsoundtrackdownload.interactable = true;
                }
            }, "Do you want to download Soundtrack Data?");
        }
        public void DeleteSoundtrackData()
        {

            infotext.gameObject.SetActive(true);
            Utilities.ShowDoubleCheck(doublecheck,
                () =>
                {
                    btnsoundtrackdelete.interactable = true;
                }, () =>
            {
                try
                {
                    Utilities.RunWithLoadingAsync(loadingpanel, async () =>
                    {
                        btnsoundtrackdelete.interactable = false;
                        await AddressablesManager.Instance.ReleaseAssetsByLabel("Soundtrack", infotext);

                        RefreshDownloadDataUI();
                        SoundtrackPlayer.Instance.StopSoundtrack();
                        btnsoundtrackdelete.interactable = true;
                    });
                }
                catch
                {
                    ShowInfoNotification(infotext, "Data delete failed");
                    btnsoundtrackdelete.interactable = true;
                }
            }, "Do you want to delete Soundtrack Data?");
        }

        public void SetSoudtrackLevel(float level)
        {
            SoundtrackPlayer.Instance.gameObject.GetComponent<AudioSource>().volume = Mathf.Clamp01(level / 10.0f);
        }
        public void SetSFXLevel(float level)
        {
            //SoundtrackPlayer.Instance.gameObject.GetComponent<AudioSource>().volume = Mathf.Clamp01(level / 10.0f);
        }

        public void Toggle(Image image) => image.sprite = image.sprite == ontoggleimg ? offtoggleimg : ontoggleimg;
        public void Back()
        {
            SaveSettingsData();
            SceneManager.LoadScene("MainMenu");
        }

        private void SaveSettingsData()
        {
            var randomize = Utilities.GetSettings().SoundSettings.Randomize;
            var settings = new Settings
            {
                GraphicSettings = new GraphicSettings { FPS = int.Parse(fpsdropdown.options[fpsdropdown.value].text),GraphicsQuality = graphicsqualitydropdown.value },
                SoundSettings = new SoundSettings { SFXLevel = (int)sfxlevelslider.value, SoundtrackLevel = (int)soundtracklevelslider.value, Randomize = randomize },
                AnimationSettings = new AnimationSettings { CheckAnimation = checkanimtoggle.image.sprite == ontoggleimg },
            };
            Utilities.SetSettings(settings);
        }

        public void RouteScene(string scenename)
        {
            SaveSettingsData();
            SceneManager.LoadScene(scenename);
        }
        private void ShowInfoNotification(TextMeshProUGUI infotext, string message, float time = 1f)
        {
            if (infotext == null) return;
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
    }
}
[System.Serializable]
public class Settings
{
    public GraphicSettings GraphicSettings;
    public SoundSettings SoundSettings;
    public AnimationSettings AnimationSettings;
}

[System.Serializable]
public class GraphicSettings
{
    public int FPS;
    public int GraphicsQuality;
}

[System.Serializable]
public class SoundSettings
{
    public int SFXLevel;
    public int SoundtrackLevel;
    public bool Randomize;
}

[System.Serializable]
public class AnimationSettings
{
    public bool CheckAnimation;
}

[System.Serializable]
public class Root
{
    public Settings Settings;
}
