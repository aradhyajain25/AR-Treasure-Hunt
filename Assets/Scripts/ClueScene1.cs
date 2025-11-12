using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using Vuforia;  // Important for Vuforia

public class ClueScene1 : MonoBehaviour  // Remove the ITrackableEventHandler interface
{
    [Header("UI Elements")]
    public TextMeshProUGUI riddleText;
    public TextMeshProUGUI sequenceText;
    
    [Header("AR Objects")]
    public GameObject glowingCube;
    public GameObject fragment;
    
    [Header("Audio")]
    public AudioSource backgroundMusic;
    
    [Header("Typewriter Effect (Optional)")]
    public bool useTypewriterEffect = false;
    public float typeSpeed = 0.05f;
    
    private bool cubeRevealed = false;
    private bool musicStarted = false;
    private ObserverBehaviour observerBehaviour;
    
    void Start()
    {
        riddleText.text = "I hold worlds of words, yet I never speak.";
        fragment.SetActive(false);
        sequenceText.gameObject.SetActive(false);
        
        // Get the ObserverBehaviour component (this is on the Image Target)
        observerBehaviour = GetComponent<ObserverBehaviour>();
        
        if (observerBehaviour)
        {
            // Subscribe to the tracking status changed event
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
            Debug.Log("Subscribed to Vuforia tracking events");
        }
        else
        {
            Debug.LogError("ObserverBehaviour not found! Make sure this script is attached to the Image Target.");
        }
    }
    
    // This method is called by Vuforia when tracking status changes
    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        Debug.Log($"Target status changed: {targetStatus.Status}");
        
        // Check if the target is being tracked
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
        // Start playing music when image is detected (only once)
        if (backgroundMusic != null && !musicStarted)
        {
            backgroundMusic.Play();
            musicStarted = true;
            Debug.Log("Image detected! Music started.");
        }
    }
    
    private void OnTrackingLost()
    {
        // Optional: Handle when image is lost
        Debug.Log("Image lost!");
    }
    
    public void OnCubeTapped()
    {
        if (!cubeRevealed)
        {
            StartCoroutine(ObjectDetectionSequence());
            cubeRevealed = true;
        }
    }
    
    IEnumerator ObjectDetectionSequence()
    {
        // Step 1: Hide riddle and reveal fragment
        riddleText.gameObject.SetActive(false);
        yield return StartCoroutine(RevealFragment());
        
        // Step 2: Show sequence text
        sequenceText.gameObject.SetActive(true);
        
        // Message 1: "Core located, initiating assembly..." - 5 seconds
        yield return StartCoroutine(ShowMessage("Core located, initiating assembly...", 2f));
        
        // Message 2: "Locating closest intelligent species..." - 5 seconds
        yield return StartCoroutine(ShowMessage("Locating closest intelligent species...", 2f));
        
        // Message 3: "Finding engine..." - 1 second
        yield return StartCoroutine(ShowMessage("Finding engine...", 1f));

        // Message 4: "Engine Located..." - 1 second
        yield return StartCoroutine(ShowMessage("Engine Located...", 1f));
        
        yield return StartCoroutine(ShowMessage("Triangulating coordinates...", 1f));
        yield return StartCoroutine(ShowMessage("...", 1f));
        yield return StartCoroutine(ShowMessage("Decrypting...", 1f));
        yield return StartCoroutine(ShowMessage("Hi!!! This is Quill !!!", 2f));
        yield return StartCoroutine(ShowMessage("I was lost in wars of the world", 2f));
        yield return StartCoroutine(ShowMessage("Thanks for restoring my core!!!", 2f));
        yield return StartCoroutine(ShowMessage("In order for me to regenerate and gain my spacial powers...", 2f));
        yield return StartCoroutine(ShowMessage("You must find the remaining pieces of my engine", 2f));
        yield return StartCoroutine(ShowMessage("Decrypting location ...", 1f));
        yield return StartCoroutine(ShowMessage("Good Luck!!!", 1f));
        
        // Step 3: Stop music and load next scene
        StopMusicAndLoadScene();
    }
    
    IEnumerator RevealFragment()
    {
        // Split cube animation (simple scale down)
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
        // Display message (with or without typewriter effect)
        if (useTypewriterEffect)
        {
            yield return StartCoroutine(TypewriterEffect(message));
        }
        else
        {
            sequenceText.text = message;
        }
        
        // Wait for specified duration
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
        // Stop the music before loading next scene
        if (backgroundMusic != null && backgroundMusic.isPlaying)
        {
            backgroundMusic.Stop();
        }
        
        LoadNextScene();
    }
    
    void LoadNextScene()
    {
        // Load scene by name
        SceneManager.LoadScene("ClueScene2");  // Replace with your actual scene name
    }
    
    void OnDestroy()
    {
        // Unsubscribe from Vuforia events to prevent memory leaks
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }
}
