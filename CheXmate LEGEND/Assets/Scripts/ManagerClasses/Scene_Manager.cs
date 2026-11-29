using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_Manager : MonoBehaviour
{
    public void NextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void NextSceneAtIndex(int index)
    {
        SceneManager.LoadScene(index);
    }
    public void Mute()
    {
        if (AudioListener.volume <= 0) AudioListener.volume = 1;
        else if (AudioListener.volume >= 1) AudioListener.volume = 0;
    }
    public void StartOfflineMode()
    {
        PlayerPrefs.SetInt("isonline", 0);
        SceneManager.LoadScene(1);
    }
    public void StartOnlineMode()
    {
        PlayerPrefs.SetInt("isonline", 1);
        SceneManager.LoadScene(2);
    }
    public void BackScene()
    {
        SceneManager.LoadScene(0);
    }
}