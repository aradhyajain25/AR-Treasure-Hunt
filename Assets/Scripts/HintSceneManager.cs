using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class HintSceneManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public Button startSearchingButton;
    public GameObject videoUIObject;

    void Start()
    {
        startSearchingButton.gameObject.SetActive(false); // Hide at start
        videoPlayer.loopPointReached += OnVideoEnd; // Show button after video
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        videoUIObject.SetActive(false); // Hide video
        startSearchingButton.gameObject.SetActive(true); // Show button
    }

    public void OnStartSearchingClicked()
    {
        SceneManager.LoadScene("SearchScene1"); // Loads next scene
    }
}
