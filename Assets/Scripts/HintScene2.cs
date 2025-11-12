using UnityEngine;
using UnityEngine.SceneManagement;

public class HintScene2 : MonoBehaviour
{
    public string sceneToLoad = "SearchScene2"; // Change as needed
    public void LoadScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
