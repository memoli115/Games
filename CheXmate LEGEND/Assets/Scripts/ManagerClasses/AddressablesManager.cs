using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AddressablesManager : MonoBehaviour
{
    public static AddressablesManager Instance;

    // Müzik listesi
    public static List<AudioClip> Soundtrack = new List<AudioClip>();
    private AsyncOperationHandle<IList<AudioClip>> soundtrackHandle;
    private TextMeshProUGUI infotext;

    // Güvenli kilit sistemi: İndirme veya yükleme devam ederken mükerrer işlem yapılmasını önler.
    private bool isOperating = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // ⚠️ DİKKAT: Caching.ClearCache() BURADAN KALDIRILDI!
        // Oyunu her açtığında indirilen paketlerin silinmesini engelledik.

        // Firebase URL Düzeltici
        Addressables.InternalIdTransformFunc = location =>
        {
            string url = location.InternalId;

            if (url.StartsWith("https://firebasestorage.googleapis.com"))
            {
                // 1. Çift slash hatasını temizle (/o// -> /o/)
                url = url.Replace("/o//", "/o/");

                // 2. Unity'nin eklediği fazla '/' işaretini temizle (%2F/ -> %2F)
                url = url.Replace("%2F/", "%2F");

                // 3. Düz /o/Android/ şeklinde geldiyse Firebase formatına çevir
                url = url.Replace("/o/Android/", "/o/Android%2F");

                // 4. En sona ?alt=media parametresini ekle
                if (!url.Contains("?alt=media"))
                {
                    url += "?alt=media";
                }
            }

            return url;
        };
    }

    private void Start()
    {
        // Önce Addressables sistemini başlatıyoruz, ardından güncel kataloğu çekiyoruz.
        Addressables.InitializeAsync().Completed += (initHandle) =>
        {
            if (initHandle.Status == AsyncOperationStatus.Succeeded)
            {
                Debug.Log("Addressables initialized. Checking for catalog updates...");
                CheckAndUpdateCatalogs();
            }
            else
            {
                Debug.LogError("Addressables can not initialize. Check your Internet or URL paths!");
            }
        };
    }

    private void CheckAndUpdateCatalogs()
    {
        Addressables.CheckForCatalogUpdates().Completed += (checkHandle) =>
        {
            if (checkHandle.Status == AsyncOperationStatus.Succeeded && checkHandle.Result.Count > 0)
            {
                Addressables.UpdateCatalogs(checkHandle.Result).Completed += (updateHandle) =>
                {
                    Debug.Log("Catalog updated successfully from server.");
                    ProceedAfterInitialization();
                };
            }
            else
            {
                Debug.Log("No catalog updates found or offline. Using cached catalog.");
                ProceedAfterInitialization();
            }
        };
    }

    private async void ProceedAfterInitialization()
    {
        if (PlayerPrefs.GetInt("soundtrackloaded", 0) == 1)
        {
            await SetSoundtrack();
        }
    }

    //public void ReleaseAssetsByLabel(string label, TextMeshProUGUI info)
    //{
    //    if (isOperating) return;
    //    StartCoroutine(ReleaseAssetsByLabelCoroutine(label, info));
    //}
    //private IEnumerator ReleaseAssetsByLabelCoroutine(string label, TextMeshProUGUI info)
    //{
    //    isOperating = true;
    //    infotext = info;
    //    infotext.text = "Deleting data...";

    //    // 1. C# tarafındaki listeyi temizle
    //    Soundtrack.Clear();

    //    // 2. AudioSource'ların kilidini kaldır
    //    AudioSource[] allAudioSources = FindObjectsByType<AudioSource>();
    //    foreach (var source in allAudioSources)
    //    {
    //        if (source != null)
    //        {
    //            source.Stop();
    //            source.clip = null;
    //        }
    //    }

    //    // 3. RAM'deki handle'ı serbest bırak
    //    if (soundtrackHandle.IsValid())
    //    {
    //        Addressables.Release(soundtrackHandle);
    //        Debug.Log("Assets released from RAM.");
    //    }

    //    // 4. Unity'nin paketleri bellekten düşürmesi için 2 frame bekle
    //    yield return null;
    //    yield return null;

    //    // 5. Unused asset'leri temizle
    //    yield return Resources.UnloadUnusedAssets();

    //    // 6. Diskteki cache'i sil (Metod void döndüğü için doğrudan çağırıyoruz)
    //    Addressables.ClearDependencyCacheAsync(label);

    //    // 7. İşlemi tamamla
    //    PlayerPrefs.SetInt(label.ToLower() + "loaded", 0);
    //    ShowInfoNotification(infotext, $"{label} data deleted");
    //    Debug.Log($"'{label}' cache cleared successfully from disk.");

    //    isOperating = false;
    //}
    //public void DownloadAddressablesByLabel(string label, TextMeshProUGUI infotext)
    //{
    //    if (isOperating) return;
    //    StartCoroutine(DownloadAddressablesByLabelCoroutine(label, infotext));
    //}

    //IEnumerator DownloadAddressablesByLabelCoroutine(string label, TextMeshProUGUI info)
    //{
    //    infotext = info;
    //    isOperating = true;
    //    infotext.text = "Checking download size...";

    //    // 1. ADIM: İndirme boyutunu kontrol et.
    //    var sizeHandle = Addressables.GetDownloadSizeAsync(label);
    //    yield return sizeHandle;

    //    if (sizeHandle.Status != AsyncOperationStatus.Succeeded)
    //    {
    //        infotext.text = "Failed to get download size.";
    //        isOperating = false;
    //        yield break;
    //    }

    //    // Eğer dosya zaten cihazda önbelleğe alınmışsa
    //    if (sizeHandle.Result <= 0)
    //    {
    //        ShowInfoNotification(infotext,"Assets already cached. Loading immediately.",2f);
    //        PlayerPrefs.SetInt(label.ToLower() + "loaded", 1);
    //        SetSoundtrack();
    //        isOperating = false;
    //        yield break;
    //    }

    //    infotext.text = $"Downloading: {(sizeHandle.Result / 1048576f).ToString("F2")} MB";

    //    // 2. ADIM: Gerçek indirmeyi başlat
    //    var downloadHandle = Addressables.DownloadDependenciesAsync(label);

    //    while (!downloadHandle.IsDone)
    //    {
    //        infotext.text = $"Downloading: %{(downloadHandle.PercentComplete * 100f).ToString("F0")}";
    //        yield return null;
    //    }

    //    // 3. ADIM: İndirme sonucunu kontrol et
    //    if (downloadHandle.Status == AsyncOperationStatus.Succeeded)
    //    {
    //        PlayerPrefs.SetInt(label.ToLower() + "loaded", 1);
    //        ShowInfoNotification(infotext, $"{label} data downloaded");
    //        SetSoundtrack();
    //    }
    //    else
    //    {
    //        string exceptionMessage = downloadHandle.OperationException != null ? downloadHandle.OperationException.Message : "Unknown Error";
    //        infotext.text = "Download Failed: " + exceptionMessage;
    //        Debug.LogError("Addressables Download Failed: " + exceptionMessage);
    //    }

    //    Addressables.Release(downloadHandle);
    //    isOperating = false;
    //}

    //public void SetSoundtrack()
    //{
    //    // Eğer zaten yüklenmişse tekrar yükleyip hafızayı şişirme
    //    if (Soundtrack.Count > 0 && Soundtrack.All(clip => clip != null))
    //    {
    //        Debug.Log("Soundtracks already loaded in memory.");
    //        return;
    //    }

    //    // Eski handle varsa temizle
    //    if (soundtrackHandle.IsValid())
    //    {
    //        Addressables.Release(soundtrackHandle);
    //    }

    //    soundtrackHandle = Addressables.LoadAssetsAsync<AudioClip>("Soundtrack", null);

    //    soundtrackHandle.Completed += handle =>
    //    {
    //        if (handle.Status == AsyncOperationStatus.Succeeded)
    //        {
    //            Soundtrack = handle.Result.Where(clip => clip != null).ToList();
    //            Debug.Log($"Successfully loaded {Soundtrack.Count} tracks.");
    //        }
    //        else
    //        {
    //            Debug.LogError("Failed to load assets from bundle: " + (handle.OperationException != null ? handle.OperationException.Message : "Unknown Error"));
    //        }
    //    };
    //}
    public async Task ReleaseAssetsByLabel(string label, TextMeshProUGUI info)
    {
        if (isOperating)
            return;

        isOperating = true;
        infotext = info;

        try
        {
            infotext.text = "Deleting data...";

            // 1. C# tarafındaki listeyi temizle
            Soundtrack.Clear();

            // 2. AudioSource'ları temizle
            AudioSource[] allAudioSources = FindObjectsByType<AudioSource>();

            foreach (var source in allAudioSources)
            {
                if (source == null) continue;

                source.Stop();
                source.clip = null;
            }

            // 3. RAM'deki assetleri serbest bırak
            if (soundtrackHandle.IsValid())
            {
                Addressables.Release(soundtrackHandle);
                Debug.Log("Assets released from RAM.");
            }

            // 4. Bir frame bekle
            await Task.Yield();
            await Task.Yield();

            // 5. Unused assetleri temizle
            await Resources.UnloadUnusedAssets();

            // 6. Disk cache'ini sil
            var clearHandle = Addressables.ClearDependencyCacheAsync(label,false);
            await clearHandle.Task;
            Addressables.Release(clearHandle);

            // 7. PlayerPrefs
            PlayerPrefs.SetInt(label.ToLower() + "loaded", 0);

            ShowInfoNotification(infotext, $"{label} data deleted");

            Debug.Log($"'{label}' cache cleared successfully from disk.");
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            ShowInfoNotification(infotext, "Failed to delete data");
        }
        finally
        {
            isOperating = false;
        }
    }
    public async Task DownloadAddressablesByLabel(string label, TextMeshProUGUI info)
    {
        if (isOperating)
            return;

        isOperating = true;
        infotext = info;

        try
        {
            infotext.text = "Checking download size...";

            var sizeHandle = Addressables.GetDownloadSizeAsync(label);
            await sizeHandle.Task;

            if (sizeHandle.Status != AsyncOperationStatus.Succeeded)
            {
                infotext.text = "Failed to get download size.";
                return;
            }

            if (sizeHandle.Result <= 0)
            {
                ShowInfoNotification(infotext, "Assets already cached. Loading immediately.", 2f);
                PlayerPrefs.SetInt(label.ToLower() + "loaded", 1);

                await SetSoundtrack();

                return;
            }

            infotext.text = $"Downloading {(sizeHandle.Result / 1048576f):F2} MB";

            var downloadHandle = Addressables.DownloadDependenciesAsync(label);

            while (!downloadHandle.IsDone)
            {
                infotext.text = $"Downloading %{downloadHandle.PercentComplete * 100f:F0}";
                await Task.Yield();
            }

            if (downloadHandle.Status == AsyncOperationStatus.Succeeded)
            {
                PlayerPrefs.SetInt(label.ToLower() + "loaded", 1);
                ShowInfoNotification(infotext, $"{label} data downloaded");

                await SetSoundtrack();
            }

            Addressables.Release(downloadHandle);
        }
        finally
        {
            isOperating = false;
        }
    }
    public async Task SetSoundtrack()
    {
        if (Soundtrack.Count > 0 && Soundtrack.All(c => c != null))
            return;

        if (soundtrackHandle.IsValid())
            Addressables.Release(soundtrackHandle);

        soundtrackHandle = Addressables.LoadAssetsAsync<AudioClip>("Soundtrack", null);

        await soundtrackHandle.Task;

        if (soundtrackHandle.Status == AsyncOperationStatus.Succeeded)
        {
            Soundtrack = soundtrackHandle.Result.Where(c => c != null).ToList();
        }
    }

    // DİĞER SCRIPTLER (Utilities/SoundtrackPlayer) İÇİN GÜVENLİ GETTER
    public static List<AudioClip> GetSafeSoundtracks()
    {
        if (Soundtrack == null) return new List<AudioClip>();
        // Silinmiş (Destroy edilmiş) objeleri listeden süzüp güvenli liste döner
        return Soundtrack.Where(clip => clip != null).ToList();
    }

    private void ShowInfoNotification(TextMeshProUGUI infotext, string message, float time = 1f)
    {
        if (infotext == null || infotext.IsDestroyed()) return;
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