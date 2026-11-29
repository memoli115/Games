using UnityEngine;
using UnityEngine.SceneManagement;

public class Friends:MonoBehaviour
{
    public void SceneRouter(string scenename) => SceneManager.LoadScene(scenename);
    public void Back() => SceneManager.LoadScene("MainMenu");
}
