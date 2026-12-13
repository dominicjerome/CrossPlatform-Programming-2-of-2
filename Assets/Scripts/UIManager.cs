using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text timerText;
    [SerializeField] GameObject pauseButton;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject winPanel;
    [SerializeField] TMP_Text winText;
    [SerializeField] GameObject gameOverPanel;

    void Awake()
    {
        pausePanel.SetActive(false);
        winPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    public void ShowScore(int score, int total)
    {
        scoreText.text = $"Score: {score}/{total}";
    }

    public void ShowTime(float timeLeft)
    {
        timerText.text = $"Time: {Mathf.CeilToInt(timeLeft)}";
    }

    public void ShowPause(bool show)
    {
        pausePanel.SetActive(show);
        pauseButton.SetActive(!show);
    }

    public void ShowEndScreen(bool won, int score, float timeLeft)
    {
        pauseButton.SetActive(false);

        if (won)
        {
            winPanel.SetActive(true);
            winText.text = $"You win!\nScore: {score}\nTime left: {Mathf.CeilToInt(timeLeft)}s";
        }
        else
        {
            gameOverPanel.SetActive(true);
        }
    }
}
