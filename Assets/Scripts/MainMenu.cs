using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("HintScene1"); // Replace with your AR scene name
        // Application.Quit();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
