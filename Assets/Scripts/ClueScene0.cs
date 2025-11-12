using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ClueScene0 : MonoBehaviour
{
    [Header("UI Elements")]
    public Button startButton;
    public TextMeshProUGUI titleText;
    
    [Header("Animation")]
    public bool animateTitle = true;
    public float titlePulseSpeed = 2f;
    
    void Start()
    {
        // Add click listener to button
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClicked);
            Debug.Log("✅ Start button configured");
        }
    }
    
    void Update()
    {
        // Animate title text
        if (animateTitle && titleText != null)
        {
            float pulse = 1 + Mathf.Sin(Time.time * titlePulseSpeed) * 0.05f;
            titleText.rectTransform.localScale = Vector3.one * pulse;
        }
    }
    
    void OnStartButtonClicked()
    {
        Debug.Log("🎮 Starting game...");
        
        // Initialize stopwatch timer
        StopwatchManager.Instance.StartTimer();
        
        // Load first scene
        SceneManager.LoadScene("ClueScene1");
    }
}
