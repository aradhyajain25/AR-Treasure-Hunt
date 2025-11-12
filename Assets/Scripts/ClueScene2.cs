using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using Vuforia;

public class MatchboxClueController : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI riddleText;
    public TextMeshProUGUI sequenceText;
    
    [Header("AR Objects")]
    public GameObject glowingCube;
    public GameObject fragment;
    
    [Header("Audio")]
    public AudioSource backgroundMusic;
    
    [Header("Riddle Settings")]
    public string matchboxRiddle = "I hold tiny flames within, yet I'm not burning. Strike me right, and light will come.";
    
    [Header("Typewriter Effect (Optional)")]
    public bool useTypewriterEffect = false;
    public float typeSpeed = 0.05f;
    
    private bool cubeRevealed = false;
    private bool detectionSequenceStarted = false;
    private ObserverBehaviour observerBehaviour;
    
    void Start()
    {
        // Start music immediately when scene loads
        if (backgroundMusic != null)
        {
            backgroundMusic.Play();
            Debug.Log("Scene music started");
        }
        
        // Show the matchbox riddle
        riddleText.text = matchboxRiddle;
        fragment.SetActive(false);
        sequenceText.gameObject.SetActive(false);
        
        // Subscribe to Vuforia tracking
        observerBehaviour = GetComponent<ObserverBehaviour>();
        
        if (observerBehaviour)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
            Debug.Log("Subscribed to Vuforia tracking events");
        }
        else
        {
            Debug.LogError("ObserverBehaviour not found!");
        }
    }
    
    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        if (targetStatus.Status == Status.TRACKED || 
            targetStatus.Status == Status.EXTENDED_TRACKED)
        {
            OnTrackingFound();
        }
        else if (targetStatus.Status == Status.NO_POSE)
        {
            OnTrackingLost();
        }
    }
    
    private void OnTrackingFound()
    {
        Debug.Log("Matchbox detected!");
        
        // Start the detection sequence automatically when matchbox is found
        if (!detectionSequenceStarted)
        {
            detectionSequenceStarted = true;
            StartCoroutine(MatchboxDetectionSequence());
        }
    }
    
    private void OnTrackingLost()
    {
        Debug.Log("Matchbox lost!");
    }
    
    IEnumerator MatchboxDetectionSequence()
    {
        // Wait a moment to let user see the cube
        yield return new WaitForSeconds(1f);
        
        // Hide riddle and reveal fragment
        riddleText.gameObject.SetActive(false);
        yield return StartCoroutine(RevealFragment());
        
        // Show sequence text
        sequenceText.gameObject.SetActive(true);
        
        // Customize these messages for matchbox theme
        yield return StartCoroutine(ShowMessage("Fire core detected...", 3f));
        yield return StartCoroutine(ShowMessage("Analyzing thermal signature...", 1f));
        yield return StartCoroutine(ShowMessage("Flame essence extracted...", 1f));
        yield return StartCoroutine(ShowMessage("Engine restored by 25%.", 1f));
        
        // Load next scene
        StopMusicAndLoadScene();
    }
    
    IEnumerator RevealFragment()
    {
        float duration = 1f;
        float elapsed = 0f;
        Vector3 originalScale = glowingCube.transform.localScale;
        
        while (elapsed < duration)
        {
            glowingCube.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        glowingCube.SetActive(false);
        fragment.SetActive(true);
    }
    
    IEnumerator ShowMessage(string message, float duration)
    {
        if (useTypewriterEffect)
        {
            yield return StartCoroutine(TypewriterEffect(message));
        }
        else
        {
            sequenceText.text = message;
        }
        
        yield return new WaitForSeconds(duration);
    }
    
    IEnumerator TypewriterEffect(string fullText)
    {
        sequenceText.text = "";
        
        foreach (char c in fullText)
        {
            sequenceText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }
    
    void StopMusicAndLoadScene()
    {
        if (backgroundMusic != null && backgroundMusic.isPlaying)
        {
            backgroundMusic.Stop();
        }
        
        LoadNextScene();
    }
    
    void LoadNextScene()
    {
        SceneManager.LoadScene("ClueScene3"); // Change to your next scene name
    }
    
    void OnDestroy()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }
}
