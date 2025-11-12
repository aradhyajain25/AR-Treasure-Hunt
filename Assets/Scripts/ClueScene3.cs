using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using Vuforia;

public class ClueScene3 : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI riddleText;
    public TextMeshProUGUI sequenceText;
    
    [Header("AR Objects")]
    public GameObject glowingSphere;
    public GameObject fragment;
    
    [Header("Sphere Movement")]
    public float riseHeight = 0.1f; // 10cm upward movement
    public float riseSpeed = 0.05f; // Uniform velocity (meters per second)
    
    [Header("Wave Explosion")]
    public GameObject wavePrefab;
    public int waveCount = 5;
    public float waveSpeed = 2f;
    public float maxWaveSize = 0.5f;
    
    [Header("Audio")]
    public AudioSource riddleMusic;
    public AudioSource detectionMusic;
    
    [Header("Riddle Settings")]
    public string cintholRiddle = "I cleanse and protect, wrapped in a cube. Fresh and pure, I make you renewed.";
    
    [Header("Typewriter Effect (Optional)")]
    public bool useTypewriterEffect = false;
    public float typeSpeed = 0.05f;
    
    private bool sphereClicked = false;
    private bool detectionSequenceStarted = false;
    private ObserverBehaviour observerBehaviour;
    private bool targetDetected = false;
    private Vector3 originalSpherePosition; // NEW: Store original position
    
    void Start()
    {
        // Start riddle music immediately
        if (riddleMusic != null)
        {
            riddleMusic.Play();
            Debug.Log("Riddle music started");
        }
        
        // Show the cinthol box riddle
        riddleText.text = cintholRiddle;
        fragment.SetActive(false);
        sequenceText.gameObject.SetActive(false);
        glowingSphere.SetActive(false); // Hide sphere initially
        
        // Subscribe to Vuforia tracking
        observerBehaviour = GetComponent<ObserverBehaviour>();
        
        if (observerBehaviour)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
            Debug.Log("Subscribed to Multi Target tracking events");
        }
        else
        {
            Debug.LogError("ObserverBehaviour not found! Make sure script is on Multi Target.");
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
        if (!targetDetected)
        {
            targetDetected = true;
            Debug.Log("Cinthol box detected!");
            
            // Switch music
            if (riddleMusic != null)
            {
                riddleMusic.Stop();
            }
            
            if (detectionMusic != null)
            {
                detectionMusic.Play();
                Debug.Log("Detection music started");
            }
            
            // Show the glowing sphere and store its starting position
            glowingSphere.SetActive(true);
            originalSpherePosition = glowingSphere.transform.localPosition; // Store original position
        }
    }
    
    private void OnTrackingLost()
    {
        Debug.Log("Cinthol box lost!");
    }
    
    void Update()
    {
        // Check for tap/click on sphere
        if (!sphereClicked && glowingSphere.activeSelf)
        {
            CheckSphereClick();
        }
    }
    
    void CheckSphereClick()
    {
        // For mobile touch
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            CheckRaycast(Input.GetTouch(0).position);
        }
        
        // For Unity Editor mouse testing
        #if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            CheckRaycast(Input.mousePosition);
        }
        #endif
    }
    
    void CheckRaycast(Vector2 position)
    {
        Ray ray = Camera.main.ScreenPointToRay(position);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.gameObject == glowingSphere)
            {
                Debug.Log("Sphere clicked!");
                OnSphereClicked();
            }
        }
    }
    
    void OnSphereClicked()
    {
        if (!sphereClicked)
        {
            sphereClicked = true;
            StartCoroutine(SphereExplosionSequence());
        }
    }
[Header("Info Panel")]
public GameObject infoPanel; // Drag your Canvas here
public InfoPanelAnimator infoPanelAnimator;
    IEnumerator SphereExplosionSequence()
    {
        // Hide riddle text
        riddleText.gameObject.SetActive(false);
        
        // NEW: Move sphere upward with uniform velocity
        yield return StartCoroutine(MoveSphereUpward());
        
        // Create explosion waves at the new position
        yield return StartCoroutine(CreateWaveExplosion());
        
        // Hide sphere
        glowingSphere.SetActive(false);

        // Reveal fragment
        fragment.SetActive(true);
        // New 
        if (infoPanelAnimator != null)
        {
            infoPanelAnimator.ShowPanel();
            yield return new WaitForSeconds(2f); // Display panel for 2 seconds
        }
        // Show sequence text
        sequenceText.gameObject.SetActive(true);
        
        // Display text messages
        yield return StartCoroutine(ShowMessage("Aqua core identified...", 2f));
        yield return StartCoroutine(ShowMessage("Scanning molecular structure...", 2f));
        yield return StartCoroutine(ShowMessage("Cleansing energy extracted...", 2f));
        yield return StartCoroutine(ShowMessage("Fragment 3 secured!!!", 1f));
        yield return StartCoroutine(ShowMessage("Decrypting...", 1f));
        yield return StartCoroutine(ShowMessage("Planetary core remains... Search Initiated", 2f));
        
        // Load next scene
        StopMusicAndLoadScene();
    }
    
    // NEW: Smooth upward movement with constant velocity
    IEnumerator MoveSphereUpward()
    {
        Vector3 startPos = glowingSphere.transform.localPosition;
        Vector3 targetPos = startPos + Vector3.up * riseHeight;
        
        // Calculate duration based on distance and speed (distance = speed × time, so time = distance / speed)
        float distance = Vector3.Distance(startPos, targetPos);
        float duration = distance / riseSpeed;
        
        float elapsed = 0f;
        
        Debug.Log($"Moving sphere upward by {riseHeight}m over {duration} seconds");
        
        while (elapsed < duration)
        {
            // Move at constant velocity using Lerp with linear time
            glowingSphere.transform.localPosition = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Ensure final position is reached
        glowingSphere.transform.localPosition = targetPos;
        
        Debug.Log("Sphere reached target position");
    }
    
    IEnumerator CreateWaveExplosion()
    {
        if (wavePrefab == null)
        {
            Debug.LogWarning("Wave prefab not assigned!");
            yield break;
        }
        
        // Use current sphere position (after it moved up)
        Vector3 spherePosition = glowingSphere.transform.position;
        
        Debug.Log($"Creating {waveCount} waves from position: {spherePosition}");
        
        // Create multiple waves with delay
        for (int i = 0; i < waveCount; i++)
        {
            GameObject wave = Instantiate(wavePrefab, spherePosition, Quaternion.identity);
            wave.transform.parent = transform; // Parent to Multi Target
            
            Debug.Log($"Wave {i + 1} spawned");
            
            StartCoroutine(ExpandAndFadeWave(wave));
            
            yield return new WaitForSeconds(0.2f); // Delay between waves
        }
        
        // Wait for all waves to finish
        yield return new WaitForSeconds(2f);
    }
    
    IEnumerator ExpandAndFadeWave(GameObject wave)
    {
        Vector3 startScale = wave.transform.localScale;
        Vector3 endScale = Vector3.one * maxWaveSize;
        
        Renderer waveRenderer = wave.GetComponent<Renderer>();
        
        if (waveRenderer == null)
        {
            Debug.LogError("Wave has no Renderer component!");
            Destroy(wave);
            yield break;
        }
        
        Material waveMaterial = new Material(waveRenderer.material); // Create instance to avoid shared material issues
        waveRenderer.material = waveMaterial;
        
        Color startColor = waveMaterial.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0); // Fade to transparent
        
        float duration = waveSpeed;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            
            // Expand
            wave.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            
            // Fade out
            waveMaterial.color = Color.Lerp(startColor, endColor, t);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Destroy wave after animation
        Destroy(wave);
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
        if (detectionMusic != null && detectionMusic.isPlaying)
        {
            detectionMusic.Stop();
        }
        
        LoadNextScene();
    }
    
    void LoadNextScene()
    {
        SceneManager.LoadScene("ClueScene4"); // Change to your next scene name
    }
    
    void OnDestroy()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }
}
