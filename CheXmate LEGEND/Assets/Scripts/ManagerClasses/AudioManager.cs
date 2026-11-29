using Assets.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource SFXAudioSource;
    public AudioClip assert_if_no_op;
    public static AudioManager Instance;
    public float sfx_level;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        assert_if_no_op = Resources.Load<AudioClip>($"Audio/SFXs/assert_if_no_op");
    }
    private void Start()
    {
        SFXAudioSource.loop = false;
    }
    private void PlaySFXClip(AudioClip clip, float sfxlevel)
    {
        SFXAudioSource.volume = Mathf.Clamp01(sfxlevel / 10f);
        SFXAudioSource.clip = clip;
        SFXAudioSource.Play();
    }
    public void PlaySFX_NoOpAssert(float sfxlevel)
    {
        PlaySFXClip(assert_if_no_op, sfxlevel);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        sfx_level = Utilities.GetSettings().SoundSettings.SoundtrackLevel;
        SFXAudioSource.volume = Mathf.Clamp01(sfx_level / 10f);
    }

    public void SetSFXLevel(int baseLevel) => SFXAudioSource.volume = Mathf.Clamp01(baseLevel / 10f);
}
