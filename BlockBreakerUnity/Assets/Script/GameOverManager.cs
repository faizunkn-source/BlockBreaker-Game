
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

    private bool sudahGameOver = false;

    public bool SudahGameOver => sudahGameOver;

    private void Start()
    {
        Time.timeScale = 1f;

        sudahGameOver = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        // Cegah Game Over dipanggil berulang kali
        if (sudahGameOver)
            return;

        sudahGameOver = true;

        ShowGameOver();
    }

    private void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOver();

        if (ScoreManager.Instance != null)
        {
            currentScoreText.text =
                "Score: " + ScoreManager.Instance.totalScore;

            highestScoreText.text =
                "Highest Score: " + ScoreManager.Instance.highScore;
        }

        if (WaveManager.Instance != null)
        {
            currentWaveText.text =
                "Wave: " + WaveManager.Instance.CurrentWave;

            highestWaveText.text =
                "Highest Wave: " + WaveManager.Instance.HighestWave;
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}
