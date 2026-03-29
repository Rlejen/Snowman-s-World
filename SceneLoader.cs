using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGame()
    {
        SceneManager.LoadScene("Game scene");
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("menuscene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}