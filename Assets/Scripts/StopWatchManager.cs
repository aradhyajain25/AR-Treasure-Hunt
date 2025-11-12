using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StopwatchManager : MonoBehaviour
{
    public static StopwatchManager Instance { get; private set; }
    
    [Header("Stopwatch UI")]
    public TextMeshProUGUI stopwatchText;
    
    [Header("Control Buttons")]
    public Button restartButton;
    public Button exitButton;
    
    [Header("Settings")]
    public bool isRunning = false;
    
    private float elapsedTime = 0f;
    private Canvas persistentCanvas;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("⏱️ Stopwatch Manager created");
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Create persistent UI
        CreatePersistentUI();
        
        // Subscribe to scene changes
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void CreatePersistentUI()
    {
        // Create canvas
        GameObject canvasGO = new GameObject("PersistentCanvas");
        canvasGO.transform.SetParent(transform);
        
        persistentCanvas = canvasGO.AddComponent<Canvas>();
        persistentCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        persistentCanvas.sortingOrder = 999;
        
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasGO.AddComponent<GraphicRaycaster>();
        
        // Create stopwatch text
        CreateStopwatchText(canvasGO);
        
        // Create restart button
        CreateRestartButton(canvasGO);
        
        // Create exit button
        CreateExitButton(canvasGO);
        
        // Hide initially
        persistentCanvas.gameObject.SetActive(false);
        
        Debug.Log("✅ Persistent UI created");
    }
    
    void CreateStopwatchText(GameObject parent)
    {
        GameObject textGO = new GameObject("StopwatchText");
        textGO.transform.SetParent(parent.transform);
        
        stopwatchText = textGO.AddComponent<TextMeshProUGUI>();
        stopwatchText.text = "00:00";
        stopwatchText.fontSize = 50;
        stopwatchText.color = Color.white;
        stopwatchText.alignment = TextAlignmentOptions.Center;
        stopwatchText.fontStyle = FontStyles.Bold;
        stopwatchText.outlineWidth = 0.2f;
        stopwatchText.outlineColor = Color.black;
        
        RectTransform rectTransform = stopwatchText.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 1f);
        rectTransform.anchorMax = new Vector2(0.5f, 1f);
        rectTransform.pivot = new Vector2(0.5f, 1f);
        rectTransform.anchoredPosition = new Vector2(0, -125);
        rectTransform.sizeDelta = new Vector2(200, 50);
    }
    
    void CreateRestartButton(GameObject parent)
    {
        // Create button GameObject
        GameObject buttonGO = new GameObject("RestartButton");
        buttonGO.transform.SetParent(parent.transform);
        
        // Add Image component for button background
        Image buttonImage = buttonGO.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.6f, 1f, 0.8f); // Blue semi-transparent
        
        // Add Button component
        restartButton = buttonGO.AddComponent<Button>();
        restartButton.onClick.AddListener(OnRestartClicked);
        
        // Position at middle left
        RectTransform rectTransform = buttonGO.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0f, 0.5f);
        rectTransform.anchorMax = new Vector2(0f, 0.5f);
        rectTransform.pivot = new Vector2(0f, 0.5f);
        rectTransform.anchoredPosition = new Vector2(20, 0);
        rectTransform.sizeDelta = new Vector2(150, 150);
        
        // Add icon/text
        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(buttonGO.transform);
        
        TextMeshProUGUI buttonText = textGO.AddComponent<TextMeshProUGUI>();
        buttonText.text = "Re"; // Restart symbol
        buttonText.fontSize = 70;
        buttonText.color = Color.white;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.fontStyle = FontStyles.Bold;
        
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }
    
    void CreateExitButton(GameObject parent)
    {
        // Create button GameObject
        GameObject buttonGO = new GameObject("ExitButton");
        buttonGO.transform.SetParent(parent.transform);
        
        // Add Image component
        Image buttonImage = buttonGO.AddComponent<Image>();
        buttonImage.color = new Color(1f, 0.2f, 0.2f, 0.8f); // Red semi-transparent
        
        // Add Button component
        exitButton = buttonGO.AddComponent<Button>();
        exitButton.onClick.AddListener(OnExitClicked);
        
        // Position at middle right
        RectTransform rectTransform = buttonGO.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(1f, 0.5f);
        rectTransform.anchorMax = new Vector2(1f, 0.5f);
        rectTransform.pivot = new Vector2(1f, 0.5f);
        rectTransform.anchoredPosition = new Vector2(-20, 0);
        rectTransform.sizeDelta = new Vector2(150, 150);
        
        // Add icon/text
        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(buttonGO.transform);
        
        TextMeshProUGUI buttonText = textGO.AddComponent<TextMeshProUGUI>();
        buttonText.text = "Exit"; // Exit/Close symbol
        buttonText.fontSize = 75;
        buttonText.color = Color.white;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.fontStyle = FontStyles.Bold;
        
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }
    
    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateStopwatchDisplay();
        }
    }
    
    void UpdateStopwatchDisplay()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        
        if (stopwatchText != null)
        {
            stopwatchText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
    
    public void StartTimer()
    {
        elapsedTime = 0f;
        isRunning = true;
        
        if (persistentCanvas != null)
        {
            persistentCanvas.gameObject.SetActive(true);
        }
        
        Debug.Log("⏱️ Stopwatch started");
    }
    
    public void StopTimer()
    {
        isRunning = false;
        Debug.Log($"⏱️ Stopwatch stopped at: {GetFormattedTime()}");
    }
    
    public void ResetTimer()
    {
        elapsedTime = 0f;
        isRunning = false;
        UpdateStopwatchDisplay();
        Debug.Log("🔄 Timer reset");
    }
    
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    
    public float GetElapsedTime()
    {
        return elapsedTime;
    }
    
    void OnRestartClicked()
    {
        Debug.Log("🔄 Restart button clicked");
        
        // Reset timer completely
        ResetTimer();
        
        // Hide UI
        if (persistentCanvas != null)
        {
            persistentCanvas.gameObject.SetActive(false);
        }
        
        // Load start screen
        SceneManager.LoadScene("StartScreen");
    }
    
    void OnExitClicked()
    {
        Debug.Log("🚪 Exit button clicked");
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"📍 Scene loaded: {scene.name}");
        
        // Hide UI on Start Screen
        if (scene.name == "StartScreen")
        {
            if (persistentCanvas != null)
            {
                persistentCanvas.gameObject.SetActive(false);
            }
            isRunning = false;
        }
        
        // Hide UI on Final Assembly (optional - you can keep buttons here too)
        else if (scene.name == "FinalAssembly")
        {
            StopTimer();
            
            // Keep buttons visible for restart/exit after completion
            // Or hide them by uncommenting:
            // if (persistentCanvas != null)
            // {
            //     persistentCanvas.gameObject.SetActive(false);
            // }
            
            Debug.Log($"🏁 Final time: {GetFormattedTime()}");
        }
        
        // Show UI on clue scenes
        else if (scene.name.Contains("ClueScene") && isRunning)
        {
            if (persistentCanvas != null)
            {
                persistentCanvas.gameObject.SetActive(true);
            }
        }
    }
    
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}

// using UnityEngine;
// using TMPro;
// using UnityEngine.SceneManagement;

// public class StopwatchManager : MonoBehaviour
// {
//     public static StopwatchManager Instance { get; private set; }
    
//     [Header("Stopwatch UI")]
//     public TextMeshProUGUI stopwatchText;
    
//     [Header("Settings")]
//     public bool isRunning = false;
    
//     private float elapsedTime = 0f;
//     private Canvas stopwatchCanvas;
    
//     void Awake()
//     {
//         // Singleton pattern - only one instance
//         if (Instance == null)
//         {
//             Instance = this;
//             DontDestroyOnLoad(gameObject); // Persist across scenes
//             Debug.Log("⏱️ Stopwatch Manager created");
//         }
//         else
//         {
//             Destroy(gameObject);
//             return;
//         }
        
//         // Create stopwatch UI
//         CreateStopwatchUI();
        
//         // Subscribe to scene changes
//         SceneManager.sceneLoaded += OnSceneLoaded;
//     }
    
//     void CreateStopwatchUI()
//     {
//         // Create canvas
//         GameObject canvasGO = new GameObject("StopwatchCanvas");
//         canvasGO.transform.SetParent(transform);
        
//         stopwatchCanvas = canvasGO.AddComponent<Canvas>();
//         stopwatchCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
//         stopwatchCanvas.sortingOrder = 999; // On top of everything
        
//         canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
//         canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
//         // Create text
//         GameObject textGO = new GameObject("StopwatchText");
//         textGO.transform.SetParent(canvasGO.transform);
        
//         stopwatchText = textGO.AddComponent<TextMeshProUGUI>();
//         stopwatchText.text = "00:00";
//         stopwatchText.fontSize = 50;
//         stopwatchText.color = Color.white;
//         stopwatchText.alignment = TextAlignmentOptions.Center;
        
//         // Add outline for readability
//         stopwatchText.fontStyle = FontStyles.Bold;
//         stopwatchText.outlineWidth = 0.2f;
//         stopwatchText.outlineColor = Color.black;
        
//         // Position at top center
//         RectTransform rectTransform = stopwatchText.GetComponent<RectTransform>();
//         rectTransform.anchorMin = new Vector2(0.5f, 1f);
//         rectTransform.anchorMax = new Vector2(0.5f, 1f);
//         rectTransform.pivot = new Vector2(0.5f, 1f);
//         rectTransform.anchoredPosition = new Vector2(0, -125);// Position from the top
//         rectTransform.sizeDelta = new Vector2(200, 50);
        
//         // Hide initially
//         stopwatchCanvas.gameObject.SetActive(false);
        
//         Debug.Log("✅ Stopwatch UI created");
//     }
    
//     void Update()
//     {
//         if (isRunning)
//         {
//             elapsedTime += Time.deltaTime;
//             UpdateStopwatchDisplay();
//         }
//     }
    
//     void UpdateStopwatchDisplay()
//     {
//         int minutes = Mathf.FloorToInt(elapsedTime / 60f);
//         int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        
//         if (stopwatchText != null)
//         {
//             stopwatchText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
//         }
//     }
    
//     public void StartTimer()
//     {
//         elapsedTime = 0f;
//         isRunning = true;
        
//         if (stopwatchCanvas != null)
//         {
//             stopwatchCanvas.gameObject.SetActive(true);
//         }
        
//         Debug.Log("⏱️ Stopwatch started");
//     }
    
//     public void StopTimer()
//     {
//         isRunning = false;
//         Debug.Log($"⏱️ Stopwatch stopped at: {GetFormattedTime()}");
//     }
    
//     public string GetFormattedTime()
//     {
//         int minutes = Mathf.FloorToInt(elapsedTime / 60f);
//         int seconds = Mathf.FloorToInt(elapsedTime % 60f);
//         return string.Format("{0:00}:{1:00}", minutes, seconds);
//     }
    
//     public float GetElapsedTime()
//     {
//         return elapsedTime;
//     }
    
//     void OnSceneLoaded(Scene scene, LoadSceneMode mode)
//     {
//         Debug.Log($"📍 Scene loaded: {scene.name}");
        
//         // Hide stopwatch on Start Screen
//         if (scene.name == "StartScreen")
//         {
//             if (stopwatchCanvas != null)
//             {
//                 stopwatchCanvas.gameObject.SetActive(false);
//             }
//             isRunning = false;
//         }
        
//         // Hide stopwatch on Final Assembly
//         if (scene.name == "FinalAssembly")
//         {
//             StopTimer();
            
//             if (stopwatchCanvas != null)
//             {
//                 stopwatchCanvas.gameObject.SetActive(false);
//             }
            
//             Debug.Log($"🏁 Final time: {GetFormattedTime()}");
//         }
        
//         // Show stopwatch on clue scenes
//         if (scene.name.Contains("ClueScene") && isRunning)
//         {
//             if (stopwatchCanvas != null)
//             {
//                 stopwatchCanvas.gameObject.SetActive(true);
//             }
//         }
//     }
    
//     void OnDestroy()
//     {
//         SceneManager.sceneLoaded -= OnSceneLoaded;
//     }
// }
