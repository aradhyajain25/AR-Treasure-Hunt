using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PuzzleInputManager : MonoBehaviour
{
    public TMP_InputField answerInput;
    public TextMeshProUGUI timerText;      // Add this line
    public string correctAnswer = "-0.4";  // Model answer
    public string nextSceneName = "HintScene2";

    private float timeRemaining = 70f;
    private bool timerIsRunning = true;

    void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                int minutes = Mathf.FloorToInt(timeRemaining / 60);
                int seconds = Mathf.FloorToInt(timeRemaining % 60);
                timerText.text = $"{minutes:00}:{seconds:00}";
            }
            else
            {
                timerIsRunning = false;
                timerText.text = "00:00";
                Application.Quit(); // Or handle timeout however you want
            }
        }
    }

    public void OnSubmit()
    {
        var userAns = answerInput.text.Trim();
        if (userAns == correctAnswer)
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Application.Quit();
        }
    }
}
