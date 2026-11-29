using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using UnityEngine.AddressableAssets;

namespace Assets.Scripts
{
    public class SoundtrackPlayer : MonoBehaviour
    {
        public List<AudioClip> playlist;
        private int currentIndex;
        private AudioSource musicSource;
        private GameObject musicanimationobj;
        private Coroutine playlistCoroutine;
        public static SoundtrackPlayer Instance;
        public float soundtracklevel;

        private void Awake()
        {
            musicSource = GetComponent<AudioSource>();
            musicanimationobj = Resources.Load<GameObject>($"Prefabs/UIPrefabs/musicanimation");
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        public void StartSoundtrack()
        {
            if (playlistCoroutine == null)
            {
                playlistCoroutine = StartCoroutine(PlaySoundtrack());
            }
        }
        private IEnumerator PlaySoundtrack()
        {
            playlist = Utilities.GetSoundtrack();
            if (playlist == null || playlist.Count <= 0) yield break;
            soundtracklevel = Utilities.GetSettings().SoundSettings.SoundtrackLevel;
            while (true)
            {
                musicSource.volume = Mathf.Clamp01(soundtracklevel / 10f);
                var clip = playlist[currentIndex];
                musicSource.clip = clip;
                ShowMusicSpawnObj(clip);
                musicSource.Play();

                yield return new WaitForSecondsRealtime(musicSource.clip.length);

                currentIndex = (currentIndex + 1) % playlist.Count;
            }
        }
        public void StopSoundtrack()
        {
            if (playlistCoroutine != null)
            {
                StopCoroutine(playlistCoroutine);
                playlistCoroutine = null;
            }
            playlist = null;
            musicSource.Stop();
            currentIndex = 0;
        }

        private void ShowMusicSpawnObj(AudioClip clip)
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();
            var musicanimation = Instantiate(musicanimationobj, canvas.transform);
            musicanimation.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = clip.name;
            StartCoroutine(WaitAndProceed(() =>
            {
                Destroy(musicanimation);
            }, 4f));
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
                soundtracklevel = Utilities.GetSettings().SoundSettings.SoundtrackLevel;
            musicSource.volume = Mathf.Clamp01(soundtracklevel / 10f);
            if (/*scene.name == "Game" || */scene.name == "SoundtrackScene")
            {
                StopSoundtrack();
            }
            else
            {
                StartSoundtrack();
            }
        }
     
        IEnumerator WaitAndProceed(Action action, float time = 1f)
        {
            yield return new WaitForSecondsRealtime(time);
            action.Invoke();
        }

        public void NextSong()
        {
            currentIndex++;
            if(currentIndex >= playlist.Count) currentIndex = 0;

            musicSource.clip = playlist[currentIndex];
            ShowMusicSpawnObj(playlist[currentIndex]);
            musicSource.Play();
        }
        public void PreviousSong()
        {
            currentIndex--;
            if (currentIndex <= 0) currentIndex = playlist.Count - 1;

            musicSource.clip = playlist[currentIndex];
            ShowMusicSpawnObj(playlist[currentIndex]);
            musicSource.Play();
        }

        public void Pause_UnPause()
        {
            if(musicSource.isPlaying) musicSource.Pause();
            else musicSource.UnPause();
        }

        public void ChangeLoopType(GameObject oneImage)
        {
            musicSource.loop = !musicSource.loop;
            oneImage.SetActive(!oneImage.activeSelf);
        }

        public void ReMix(GameObject randomizeIcon)
        {
            StopSoundtrack();
            randomizeIcon.SetActive(!randomizeIcon.activeSelf);
            StartSoundtrack();
        }

        public bool IsLoop() => musicSource.loop;
        public string GetSongInfo() => musicSource.clip.name.Trim();
        public void SetSoundtrackLevel(int baseLevel) => musicSource.volume = Mathf.Clamp01(baseLevel / 10f);
    }
}
