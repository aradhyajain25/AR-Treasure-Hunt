using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using Vuforia;

public class VideoOverlayOnDetect : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject videoQuad; // Quad GameObject with Video Player
    public string nextSceneName = "PuzzleScene1";

    private bool videoStarted = false;  // Track if video started playing to avoid repeats

    void Start()
    {
        // Scale Quad to size of target image
        var targetSize = GetComponent<ImageTargetBehaviour>().GetSize();
        Vector3 quadScale = new Vector3(targetSize.x, targetSize.y, 0.01f);
        videoQuad.transform.localScale = quadScale;

        // Hide video overlay at start
        videoQuad.SetActive(false);
        videoPlayer.Stop();
        videoPlayer.loopPointReached += OnVideoEnd;

        // Subscribe to target found event
        var observer = GetComponent<DefaultObserverEventHandler>();
        if (observer != null)
            observer.OnTargetFound.AddListener(OnTargetFound);
    }

    // Called when target is detected
    void OnTargetFound()
    {
        if (!videoStarted)
        {
            videoQuad.SetActive(true);
            videoPlayer.Play();
            videoStarted = true;
        }
    }

    // Called when video finishes playing
    void OnVideoEnd(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
