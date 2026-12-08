using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public float timeLimit = 300f;

    private float timeRemaining;
    private bool finished;

    void Start()
    {
        timeRemaining = timeLimit;
        UpdateTimerText();
    }

    void Update()
    {
        if (finished)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            finished = true;
            UpdateTimerText();
            NavigationController.SetRetryScene(SceneManager.GetActiveScene().buildIndex);
            SceneManager.LoadScene("GameOver");
            return;
        }

        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    public void Finish()
    {
        finished = true;
        timerText.color = Color.yellow;
    }
}