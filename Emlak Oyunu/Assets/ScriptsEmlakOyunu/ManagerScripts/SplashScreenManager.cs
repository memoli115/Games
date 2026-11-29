using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScreenManager:MonoBehaviour
{
    [SerializeField] private Button btnStart;
    private void Awake()
    {
        btnStart.onClick.RemoveAllListeners();
        btnStart.onClick.AddListener(() => SceneManager.LoadScene("StartGame"));
    }
}
