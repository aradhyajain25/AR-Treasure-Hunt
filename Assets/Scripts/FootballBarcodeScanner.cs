using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using Vuforia;
using UnityEngine.UI;

public class FootballBarcodeScanner : MonoBehaviour
{
    [Header("UI - Screen Space")]
    public TextMeshProUGUI riddleText;
    
    [Header("UI - World Space Panel")]
    public GameObject infoPanelObject;
    public TextMeshProUGUI panelTitleText;
    public TextMeshProUGUI panelStatusText;
    public TextMeshProUGUI panelSequenceText;
    
    [Header("AR Objects")]
    public GameObject fragmentObject;
    
    [Header("Audio")]
    public AudioSource riddleMusic;
    public AudioSource detectionMusic;
    
    [Header("Riddle Settings")]
    public string footballRiddle = "I'm round, I roll, a game of goals. Scan my box to make me whole.";
    
    [Header("Barcode Settings")]
    public string correctBarcodeData = "";
    
    [Header("Panel Animations")]
    public bool enablePanelBounce = true;
    public bool enableTextFade = true;
    public bool enablePanelGlow = true;
    public bool enableTextShake = true;
    
    [Header("Finale Effect")]
    public float sphereGrowSpeed = 3f;
    public float screenFadeSpeed = 2f;
    
    [Header("Panel Messages")]
    public string[] sequenceMessages = new string[]
    {
        "Football signature detected...",
        "Analyzing sports data...",
        "Champion energy confirmed...",
        "Fragment 4 secured!"
    };
    
    public float messageDuration = 2.5f;
    
    private bool barcodeScanned = false;
    private ObserverBehaviour observerBehaviour;
    private CanvasGroup panelCanvasGroup;
    
    void Start()
    {
        Debug.Log("=== Football Barcode Scene Started ===");
        
        if (riddleMusic != null)
        {
            riddleMusic.Play();
            Debug.Log("✅ Riddle music playing");
        }
        
        if (riddleText != null)
        {
            riddleText.text = footballRiddle;
        }
        
        if (infoPanelObject != null)
        {
            infoPanelObject.SetActive(false);
            Debug.Log("✅ Panel found and hidden");
            
            panelCanvasGroup = infoPanelObject.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = infoPanelObject.AddComponent<CanvasGroup>();
            }
        }
        else
        {
            Debug.LogError("❌ infoPanelObject not found!");
        }
        
        if (fragmentObject != null)
        {
            fragmentObject.SetActive(false);
            Debug.Log("✅ Fragment found and hidden");
        }
        else
        {
            Debug.LogError("❌ fragmentObject not found!");
        }
        
        observerBehaviour = GetComponent<ObserverBehaviour>();
        
        if (observerBehaviour)
        {
            observerBehaviour.OnTargetStatusChanged += OnBarcodeStatusChanged;
            Debug.Log("✅ Subscribed to barcode detection");
        }
    }
    
    private void OnBarcodeStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        if (targetStatus.Status == Status.TRACKED || 
            targetStatus.Status == Status.EXTENDED_TRACKED)
        {
            OnBarcodeDetected(behaviour);
        }
    }
    
    private void OnBarcodeDetected(ObserverBehaviour behaviour)
    {
        if (!barcodeScanned)
        {
            string barcodeData = behaviour.TargetName;
            
            Debug.Log($"🎯 Barcode detected: {barcodeData}");
            
            bool isCorrect = string.IsNullOrEmpty(correctBarcodeData) || 
                            barcodeData.Contains(correctBarcodeData);
            
            if (isCorrect)
            {
                barcodeScanned = true;
                StartCoroutine(BarcodeSuccessSequence(barcodeData));
            }
            else
            {
                Debug.Log("❌ Wrong barcode");
                StartCoroutine(ShowWrongBarcodeMessage());
            }
        }
    }
    
    IEnumerator BarcodeSuccessSequence(string barcodeData)
    {
        Debug.Log("✅ Starting success sequence...");
        
        if (riddleText != null)
        {
            riddleText.gameObject.SetActive(false);
        }
        
        if (riddleMusic != null)
        {
            riddleMusic.Stop();
            riddleMusic.volume = 0; // Set volume to 0 as backup
            Debug.Log("⏹️ Riddle music stopped");
        }
        
        if (detectionMusic != null)
        {
            detectionMusic.Play();
            Debug.Log("▶️ Detection music playing");
        }
        
        if (fragmentObject != null)
        {
            fragmentObject.SetActive(true);
            Debug.Log("✅ Fragment shown in world space");
        }
        
        if (infoPanelObject != null)
        {
            infoPanelObject.SetActive(true);
            yield return StartCoroutine(AnimatePanelIn());
            Debug.Log("✅ Panel shown in world space");
        }
        
        if (panelTitleText != null)
        {
            panelTitleText.text = "FRAGMENT 4";
            
            if (enableTextFade)
            {
                yield return StartCoroutine(AnimateTextAppear(panelTitleText));
            }
        }
        
        if (panelStatusText != null)
        {
            panelStatusText.text = $"Football Core\nCode: {barcodeData}";
            
            if (enableTextFade)
            {
                yield return StartCoroutine(AnimateTextAppear(panelStatusText));
            }
        }
        
        yield return new WaitForSeconds(1f);
        
        if (panelSequenceText != null)
        {
            foreach (string message in sequenceMessages)
            {
                panelSequenceText.text = message;
                
                if (enableTextFade)
                {
                    yield return StartCoroutine(AnimateTextPulse(panelSequenceText, messageDuration));
                }
                else
                {
                    yield return new WaitForSeconds(messageDuration);
                }
            }
        }
        
        yield return new WaitForSeconds(1f);
        
        Debug.Log("🌟 Starting finale effect...");
        
        if (enablePanelBounce)
        {
            yield return StartCoroutine(AnimatePanelOut());
        }
        
        yield return new WaitForSeconds(0.5f);
        
        yield return StartCoroutine(FinaleEffect());
        
        StopMusicAndLoadScene();
    }
    
    IEnumerator FinaleEffect()
    {
        Debug.Log("💥 Finale: Sphere transformation starting...");
        
        // Create overlay first (but transparent)
        GameObject overlayGO = new GameObject("WhiteOverlay");
        Canvas overlayCanvas = overlayGO.AddComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = overlayGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        
        RectTransform overlayRect = overlayGO.GetComponent<RectTransform>();
        overlayRect.offsetMax = Vector2.zero;
        overlayRect.offsetMin = Vector2.zero;
        
        UnityEngine.UI.Image overlayImage = overlayGO.AddComponent<UnityEngine.UI.Image>();
        overlayImage.color = Color.white;
        
        CanvasGroup overlayCanvasGroup = overlayGO.AddComponent<CanvasGroup>();
        overlayCanvasGroup.alpha = 0; // Start transparent
        
        if (fragmentObject != null)
        {
            Renderer fragmentRenderer = fragmentObject.GetComponent<Renderer>();
            if (fragmentRenderer != null)
            {
                Material fragmentMat = new Material(fragmentRenderer.material);
                fragmentRenderer.material = fragmentMat;
                
                // Step 1: Sphere goes black instantly
                fragmentMat.color = Color.black;
                Debug.Log("⚫ Sphere turned black");
                
                yield return new WaitForSeconds(0.5f);
                
                // Step 2: Sphere glows brighter AND grows while screen fades
                float glowDuration = sphereGrowSpeed;
                float elapsed = 0f;
                
                Vector3 startScale = fragmentObject.transform.localScale;
                Vector3 maxScale = startScale * 20f; // Your 20x size
                
                while (elapsed < glowDuration)
                {
                    float t = elapsed / glowDuration;
                    
                    // Grow in size
                    fragmentObject.transform.localScale = Vector3.Lerp(startScale, maxScale, t);
                    
                    // Glow brighter
                    float glowIntensity = Mathf.Lerp(0, 3f, t);
                    Color glowColor = Color.white * glowIntensity;
                    glowColor.a = 1;
                    fragmentMat.color = glowColor;
                    
                    if (fragmentMat.HasProperty("_Emission"))
                    {
                        fragmentMat.SetFloat("_Emission", glowIntensity);
                    }
                    
                    // SYNCHRONIZED: Screen fades as sphere grows
                    overlayCanvasGroup.alpha = Mathf.Lerp(0, 1, t);
                    
                    elapsed += Time.deltaTime;
                    yield return null;
                }
                
                Debug.Log("🔆 Sphere fully glowing and reached max size");
            }
        }
        
        // Screen is already white, wait a bit then load scene
        overlayCanvasGroup.alpha = 1;
        yield return new WaitForSeconds(1f);
        
        Destroy(overlayGO);
        
        Debug.Log("⚪ Screen faded to white - loading next scene");
    }
    
    IEnumerator FadeScreenToWhite()
    {
        GameObject overlayGO = new GameObject("WhiteOverlay");
        Canvas overlayCanvas = overlayGO.AddComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = overlayGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        
        RectTransform overlayRect = overlayGO.GetComponent<RectTransform>();
        overlayRect.offsetMax = Vector2.zero;
        overlayRect.offsetMin = Vector2.zero;
        
        UnityEngine.UI.Image overlayImage = overlayGO.AddComponent<UnityEngine.UI.Image>();
        overlayImage.color = Color.white;
        
        CanvasGroup overlayCanvasGroup = overlayGO.AddComponent<CanvasGroup>();
        overlayCanvasGroup.alpha = 0;
        
        float fadeDuration = screenFadeSpeed;
        float elapsed = 0f;
        
        while (elapsed < fadeDuration)
        {
            float t = elapsed / fadeDuration;
            overlayCanvasGroup.alpha = Mathf.Lerp(0, 1, t);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        overlayCanvasGroup.alpha = 1;
        Debug.Log("✅ Screen completely white");
        
        yield return new WaitForSeconds(1f);
        
        Destroy(overlayGO);
    }
    
    IEnumerator AnimatePanelIn()
    {
        Vector3 targetScale = infoPanelObject.transform.localScale;
        infoPanelObject.transform.localScale = Vector3.zero;
        
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0;
        }
        
        float duration = 0.6f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            
            float easedT = EaseOutBounce(t);
            infoPanelObject.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, easedT);
            
            if (panelCanvasGroup != null)
            {
                panelCanvasGroup.alpha = Mathf.Lerp(0, 1, t);
            }
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        infoPanelObject.transform.localScale = targetScale;
        if (panelCanvasGroup != null) panelCanvasGroup.alpha = 1;
    }
    
    IEnumerator AnimatePanelOut()
    {
        Vector3 startScale = infoPanelObject.transform.localScale;
        float startAlpha = panelCanvasGroup != null ? panelCanvasGroup.alpha : 1;
        
        float duration = 0.5f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            
            infoPanelObject.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            
            if (panelCanvasGroup != null)
            {
                panelCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0, t);
            }
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        infoPanelObject.transform.localScale = Vector3.zero;
        if (panelCanvasGroup != null) panelCanvasGroup.alpha = 0;
    }
    
    IEnumerator AnimateTextAppear(TextMeshProUGUI textElement)
    {
        Color startColor = textElement.color;
        Vector3 startScale = textElement.rectTransform.localScale;
        
        Color targetColor = startColor;
        targetColor.a = 1;
        
        float duration = 0.4f;
        float elapsed = 0f;
        
        textElement.color = new Color(startColor.r, startColor.g, startColor.b, 0);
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
        
        textElement.color = targetColor;
        textElement.rectTransform.localScale = Vector3.one;
    }
    
    IEnumerator AnimateTextPulse(TextMeshProUGUI textElement, float duration)
    {
        Color originalColor = textElement.color;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            
            if (enableTextFade)
            {
                float pulse = Mathf.Sin(t * Mathf.PI * 2) * 0.2f;
                Color newColor = originalColor;
                newColor.a = Mathf.Clamp01(1 + pulse);
                textElement.color = newColor;
            }
            
            float scalePulse = 1 + Mathf.Sin(t * Mathf.PI * 2) * 0.05f;
            textElement.rectTransform.localScale = Vector3.one * scalePulse;
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        textElement.color = originalColor;
        textElement.rectTransform.localScale = Vector3.one;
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
    
    IEnumerator ShowWrongBarcodeMessage()
    {
        if (riddleText != null)
        {
            string originalText = riddleText.text;
            Color originalColor = riddleText.color;
            
            riddleText.text = "Wrong barcode! Try the football box.";
            riddleText.color = Color.red;
            
            Vector3 originalPosition = riddleText.rectTransform.localPosition;
            float shakeAmount = 10f;
            float shakeDuration = 0.3f;
            float elapsed = 0f;
            
            while (elapsed < shakeDuration)
            {
                float randomX = Random.Range(-shakeAmount, shakeAmount);
                float randomY = Random.Range(-shakeAmount, shakeAmount);
                riddleText.rectTransform.localPosition = originalPosition + new Vector3(randomX, randomY, 0);
                
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            riddleText.rectTransform.localPosition = originalPosition;
            
            yield return new WaitForSeconds(2f);
            
            riddleText.text = originalText;
            riddleText.color = originalColor;
        }
        
        barcodeScanned = false;
    }
    
    void StopMusicAndLoadScene()
    {
        if (detectionMusic != null)
        {
            detectionMusic.Stop();
        }
        
        LoadNextScene();
    }
    
    void LoadNextScene()
    {
        SceneManager.LoadScene("FinalAssembly");
    }
    
    void OnDestroy()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnBarcodeStatusChanged;
        }
    }
}
