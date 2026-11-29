using Photon.Voice.Unity;
using UnityEngine;
using UnityEngine.UI;

public class VoiceController : MonoBehaviour
{
    [Header("Microphone")]
    [SerializeField] private Button btnToggleMic;
    [SerializeField] private Sprite micOpen; // Mikrofon simgesi (Ýsteðe baðlý)
    [SerializeField] private Sprite micClose; // Mikrofon simgesi (Ýsteðe baðlý)

    [Header("Speaker")]
    [SerializeField] private Button btnToggleSpk;
    [SerializeField] private Sprite spkOpen; // Mikrofon simgesi (Ýsteðe baðlý)
    [SerializeField] private Sprite spkClose; // Mikrofon simgesi (Ýsteðe baðlý)

    private Recorder voiceRecorder;
    private AudioListener audioListener;
    private bool isMuted = false;
    private bool isSpeakerMuted = false;

    void Start()
    {
        // Sahnedeki Recorder'ý bul
        voiceRecorder = FindAnyObjectByType<Recorder>();
        audioListener = FindAnyObjectByType<AudioListener>();

        if (btnToggleMic != null)
        {
            btnToggleMic.onClick.RemoveAllListeners();
            btnToggleMic.onClick.AddListener(ToggleMicrophone);
        }

        if (btnToggleSpk != null)
        {
            btnToggleSpk.onClick.RemoveAllListeners();
            btnToggleSpk.onClick.AddListener(ToggleSpeaker);
        }
    }

    public void ToggleMicrophone()
    {
        if (voiceRecorder == null) return;

        isMuted = !isMuted;
        voiceRecorder.TransmitEnabled = !isMuted;

        if (btnToggleMic.transform.GetChild(0) != null)
        {
            btnToggleMic.transform.GetChild(0).GetComponent<Image>().sprite = isMuted ? micClose : micOpen;
        }

        Debug.Log(isMuted ? "Mikrofon Kapatýldý (Mute)" : "Mikrofon Açýldý");
    }

    public void ToggleSpeaker()
    {
        // Sahnedeki tüm karþý oyuncu hoparlörlerini bul
        Speaker[] allSpeakers = FindObjectsByType<Speaker>();
        
        if(allSpeakers == null) return;

        isSpeakerMuted = !isSpeakerMuted;

        foreach (Speaker sp in allSpeakers)
        {
            sp.GetComponent<AudioSource>().mute = isSpeakerMuted;
        }

        if (btnToggleSpk.transform.GetChild(0) != null)
        {
            btnToggleSpk.transform.GetChild(0).GetComponent<Image>().sprite = isSpeakerMuted ? spkClose : spkOpen;
        }

        Debug.Log(isSpeakerMuted ? "Karþý tarafýn sesi susturuldu" : "Karþý tarafýn sesi açýldý");
    }
}