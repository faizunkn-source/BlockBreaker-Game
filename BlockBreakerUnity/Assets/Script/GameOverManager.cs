
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("Panel Game Over")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Tampilan Score")]
    [SerializeField] private TMP_Text currentScoreText;
    [SerializeField] private TMP_Text currentWaveText;
    [SerializeField] private TMP_Text highestScoreText;
    [SerializeField] private TMP_Text highestWaveText;

    private void Start()
    {
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);

        if (AudioManager.Instance != null)
        AudioManager.Instance.PlayGameOver();

        currentScoreText.text =
            "Score: " + ScoreManager.Instance.totalScore;

        currentWaveText.text =
            "Wave: " + WaveManager.Instance.CurrentWave;

        highestScoreText.text =
            "Highest Score: " + ScoreManager.Instance.highScore;

        highestWaveText.text =
            "Highest Wave: " + WaveManager.Instance.HighestWave;

        Time.timeScale = 0f;
    }

    public void GameOver()
    {
        ShowGameOver();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Kembali ke Main Menu
    public void BackToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}
