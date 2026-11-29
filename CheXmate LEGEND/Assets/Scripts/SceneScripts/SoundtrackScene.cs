using Assets.Scripts;
using Google.MiniJSON;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundtrackScene : MonoBehaviour
{
    [SerializeField] private GameObject songPrefab;
    [SerializeField] private Transform songContent;
    [SerializeField] private Button tgrandomize;

    private Sprite ontoggleimg;
    private Sprite offtoggleimg;

    private void Awake()
    {
        ontoggleimg = Resources.Load<Sprite>("Images/Icons/onicon");
        offtoggleimg = Resources.Load<Sprite>("Images/Icons/officon");
    }

    private void Start()
    {
        tgrandomize.onClick.RemoveAllListeners();
        tgrandomize.onClick.AddListener(() => { Toggle(tgrandomize.image); });
        tgrandomize.image.sprite = Utilities.GetSettings().SoundSettings.Randomize ? ontoggleimg : offtoggleimg;
        ListSongs();
    }

    private void ListSongs()
    {
        foreach (Transform child in songContent)
            Destroy(child.gameObject);
        var songs = Utilities.GetSongs();
        Debug.Log(songs.Count);

        for (int i = 0; songs.Count > i; i++)
        {
            var song = songs[i];
            var friendpre = Instantiate(songPrefab, songContent).transform;
            var frt = friendpre.transform;
            frt.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
            frt.GetChild(0).GetComponent<Button>().onClick.AddListener(() => { UpSong(frt); });

            frt.GetChild(1).GetComponent<Button>().onClick.RemoveAllListeners();
            frt.GetChild(1).GetComponent<Button>().onClick.AddListener(() => { DownSong(frt); });

            frt.GetChild(2).GetComponent<TextMeshProUGUI>().text = song.AuthorName + " - " + song.SongName;

            var tg = frt.GetChild(3).GetComponent<Button>();
            tg.image.sprite = song.IsActive ? ontoggleimg : offtoggleimg;
            tg.onClick.RemoveAllListeners();
            tg.onClick.AddListener(() => { Toggle(tg.image); });

        }
        songContent.transform.position = new Vector3(songContent.transform.position.x, -5000f, 0);
    }
    private void Toggle(Image image) => image.sprite = image.sprite == ontoggleimg ? offtoggleimg : ontoggleimg;
    private void UpSong(Transform song)
    {
        int index = song.GetSiblingIndex();

        if (index > 0)
        {
            song.SetSiblingIndex(index - 1);
        }
    }
    private void DownSong(Transform song)
    {
        int index = song.GetSiblingIndex();

        if (index < songContent.childCount - 1)
        {
            song.SetSiblingIndex(index + 1);
        }
    }

    public void Back()
    {
        var songs = new List<Song>();
        for (int i = 0; songContent.childCount > i; i++)
        {
            var songpre = songContent.GetChild(i);
            var songtext = songpre.GetChild(2).GetComponent<TextMeshProUGUI>().text.Split("-");
            var authorname = songtext[0].Trim();
            var songname = songtext[1].Trim();
            var isactive = songpre.GetChild(3).GetComponent<Button>().image.sprite == ontoggleimg;
            songs.Add(new Song
            {
                Index = i,
                SongName = songname,
                AuthorName = authorname,
                IsActive = isactive
            });
        }
        Utilities.SetSongs(songs);

        var settings = Utilities.GetSettings();
        settings.SoundSettings.Randomize = tgrandomize.image.sprite == ontoggleimg;
        Utilities.SetSettings(settings);

        SceneManager.LoadScene("Settings");
    }

}

[Serializable]
public class Song
{
    public int Index;
    public string SongName;
    public string AuthorName;
    public bool IsActive;
}
[Serializable]
public class SongsRoot
{
    public List<Song> Songs;
}