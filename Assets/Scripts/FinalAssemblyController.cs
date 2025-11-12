using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FinalAssemblyController : MonoBehaviour
{
    [Header("Fragments")]
    public GameObject fragment1;
    public GameObject fragment2;
    public GameObject fragment3;
    public GameObject fragment4;
    
    [Header("Camera Movement")]
    public Camera mainCamera;
    public Vector3 cameraStartPosition = new Vector3(0, 0, -20);
    public Vector3 cameraEndPosition = new Vector3(0, 0, -3);
    public float cameraMoveDuration = 10f;
    
    [Header("UI")]
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI congratulationsText;
    public CanvasGroup overlayCanvasGroup;
    
    [Header("Audio")]
    public AudioSource assemblyMusic;
    public AudioSource victorySound;
    
    [Header("Scene Messages")]
    public string[] assemblyMessages = new string[]
    {
        "Fragment 1: Knowledge Core - Secured",
        "Fragment 2: Energy Signature - Integrated",
        "Fragment 3: Purity Matrix - Synchronized",
        "Fragment 4: Champion Spirit - Active",
        "All fragments assembled...",
        "System initialization complete!"
    };
    
    public float messageDuration = 2.5f;
    
    [Header("Animation Settings")]
    public float fadeInDuration = 2f;
    public float levitateSpeed = 1f;
    public float rotationSpeed = 50f;
    
    [Header("Congratulations Effect")]
    public string congratsMessage = "CONGRATULATIONS!\nMission Complete!";
    public float congratsDisplayTime = 5f;
    
    private GameObject[] fragments;
    
    void Start()
    {
        fragments = new GameObject[] { fragment1, fragment2, fragment3, fragment4 };
        
        // Set camera to start position
        if (mainCamera != null)
        {
            mainCamera.transform.position = cameraStartPosition;
            Debug.Log($"📷 Camera starting at: {cameraStartPosition}");
        }
        else
        {
            Debug.LogError("❌ Main Camera not assigned!");
        }
        
        if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.alpha = 1;
        }
        
        if (congratulationsText != null)
        {
            congratulationsText.gameObject.SetActive(false);
        }
        
        if (assemblyMusic != null)
        {
            assemblyMusic.Play();
        }
        
        StartCoroutine(AssemblySequence());
    }
    
    void Update()
    {
        foreach (GameObject frag in fragments)
        {
            if (frag != null && frag.activeSelf)
            {
                frag.transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
                frag.transform.Rotate(Vector3.right * (rotationSpeed * 0.5f) * Time.deltaTime);
                
                float newY = frag.transform.position.y + Mathf.Sin(Time.time * levitateSpeed) * 0.003f;
                frag.transform.position = new Vector3(
                    frag.transform.position.x,
                    newY,
                    frag.transform.position.z
                );
            }
        }
    }
    
    IEnumerator AssemblySequence()
    {
        Debug.Log("🎆 Final Assembly Sequence Started");
        
        yield return StartCoroutine(FadeFromWhite());
        
        // Start camera movement in parallel
        StartCoroutine(MoveCameraToFragments());
        
        yield return new WaitForSeconds(1f);
        
        foreach (string message in assemblyMessages)
        {
            if (messageText != null)
            {
                messageText.text = message;
                yield return StartCoroutine(AnimateTextAppear(messageText));
            }
            
            yield return new WaitForSeconds(messageDuration);
            
            if (messageText != null)
            {
                yield return StartCoroutine(AnimateTextDisappear(messageText));
            }
        }
        
        yield return new WaitForSeconds(1f);
        
        yield return StartCoroutine(ConvergeFragments());
        
        yield return new WaitForSeconds(1f);
        
        yield return StartCoroutine(ShowCongratulations());
        
        yield return new WaitForSeconds(congratsDisplayTime);
        ExitGame();
    }
    
    IEnumerator MoveCameraToFragments()
    {
        Debug.Log("🎥 Camera moving closer...");
        
        if (mainCamera == null)
        {
            Debug.LogError("❌ Main Camera not assigned!");
            yield break;
        }
        
        float elapsed = 0f;
        Vector3 startPos = mainCamera.transform.position;
        
        while (elapsed < cameraMoveDuration)
        {
            float t = elapsed / cameraMoveDuration;
            float easedT = Mathf.SmoothStep(0, 1, t);
            
            mainCamera.transform.position = Vector3.Lerp(startPos, cameraEndPosition, easedT);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        mainCamera.transform.position = cameraEndPosition;
        Debug.Log("✅ Camera reached final position");
    }
    
    IEnumerator FadeFromWhite()
    {
        Debug.Log("⚪ Fading from white...");
        
        float elapsed = 0f;
        
        while (elapsed < fadeInDuration)
        {
            float t = elapsed / fadeInDuration;
            
            if (overlayCanvasGroup != null)
            {
                overlayCanvasGroup.alpha = Mathf.Lerp(1, 0, t);
            }
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.alpha = 0;
        }
        
        Debug.Log("✅ Fade complete - fragments visible");
    }
    
    IEnumerator AnimateTextAppear(TextMeshProUGUI textElement)
    {
        Color startColor = textElement.color;
        startColor.a = 0;
        textElement.color = startColor;
        
        float duration = 0.5f;
        float elapsed = 0f;
        
        textElement.rectTransform.localScale = Vector3.one * 0.8f;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            
            Color newColor = textElement.color;
            newColor.a = Mathf.Lerp(0, 1, t);
            textElement.color = newColor;
            
            textElement.rectTransform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one, t);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        Color finalColor = textElement.color;
        finalColor.a = 1;
        textElement.color = finalColor;
        textElement.rectTransform.localScale = Vector3.one;
    }
    
    IEnumerator AnimateTextDisappear(TextMeshProUGUI textElement)
    {
        Color startColor = textElement.color;
        
        float duration = 0.3f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            
            Color newColor = textElement.color;
            newColor.a = Mathf.Lerp(1, 0, t);
            textElement.color = newColor;
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        Color finalColor = textElement.color;
        finalColor.a = 0;
        textElement.color = finalColor;
    }
    
    IEnumerator ConvergeFragments()
    {
        Debug.Log("🔄 Converging fragments to center...");
        
        Vector3 centerPosition = Vector3.zero;
        float duration = 2f;
        float elapsed = 0f;
        
        Vector3[] startPositions = new Vector3[fragments.Length];
        for (int i = 0; i < fragments.Length; i++)
        {
            if (fragments[i] != null)
            {
                startPositions[i] = fragments[i].transform.position;
            }
        }
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            
            for (int i = 0; i < fragments.Length; i++)
            {
                if (fragments[i] != null)
                {
                    fragments[i].transform.position = Vector3.Lerp(startPositions[i], centerPosition, t);
                    fragments[i].transform.localScale = Vector3.Lerp(fragments[i].transform.localScale, Vector3.one * 0.2f, t);
                }
            }
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        Debug.Log("✅ Fragments merged!");
        
        yield return StartCoroutine(FlashEffect());
    }
    
    IEnumerator FlashEffect()
    {
        if (overlayCanvasGroup != null)
        {
            overlayCanvasGroup.alpha = 1;
            yield return new WaitForSeconds(0.2f);
            overlayCanvasGroup.alpha = 0;
            yield return new WaitForSeconds(0.1f);
            overlayCanvasGroup.alpha = 1;
            yield return new WaitForSeconds(0.2f);
            overlayCanvasGroup.alpha = 0;
        }
    }
    
    IEnumerator ShowCongratulations()
    {
        Debug.Log("🎉 Showing congratulations!");
        
        if (congratulationsText != null)
        {
            congratulationsText.gameObject.SetActive(true);
            congratulationsText.text = congratsMessage;
            
            if (victorySound != null)
            {
                victorySound.Play();
            }
            
            Color startColor = congratulationsText.color;
            startColor.a = 0;
            congratulationsText.color = startColor;
            congratulationsText.rectTransform.localScale = Vector3.zero;
            
            float duration = 1f;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                float t = elapsed / duration;
                
                Color newColor = congratulationsText.color;
                newColor.a = Mathf.Lerp(0, 1, t);
                congratulationsText.color = newColor;
                
                float scale = EaseOutBounce(t);
                congratulationsText.rectTransform.localScale = Vector3.one * scale;
                
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            Color finalColor = congratulationsText.color;
            finalColor.a = 1;
            congratulationsText.color = finalColor;
            congratulationsText.rectTransform.localScale = Vector3.one;
            
            StartCoroutine(PulseCongratulations());
        }
    }
    
    IEnumerator PulseCongratulations()
    {
        float pulseTime = congratsDisplayTime;
        float elapsed = 0f;
        
        while (elapsed < pulseTime)
        {
            float pulse = 1 + Mathf.Sin(Time.time * 3f) * 0.1f;
            congratulationsText.rectTransform.localScale = Vector3.one * pulse;
            
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
    
    float EaseOutBounce(float t)
    {
        if (t < 0.36363f)
        {
            return 7.5625f * t * t;
        }
        else if (t < 0.72727f)
        {
            return 7.5625f * (t -= 0.54545f) * t + 0.75f;
        }
        else if (t < 0.90909f)
        {
            return 7.5625f * (t -= 0.81818f) * t + 0.9375f;
        }
        else
        {
            return 7.5625f * (t -= 0.95454f) * t + 0.984375f;
        }
    }
    
    void ExitGame()
    {
        Debug.Log("👋 Exiting game...");
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
