
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [Header("Pause Panel")]
    [SerializeField] private GameObject pausePanel;

    [Header("Upgrade Panel")]
    [SerializeField] private GameObject upgradePanel;

    [Header("Scene")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool isPaused = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Jangan buka Pause ketika panel Upgrade aktif
            if (upgradePanel != null && upgradePanel.activeInHierarchy)
                return;

            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        // Cegah pause ketika memilih upgrade
        if (upgradePanel != null && upgradePanel.activeInHierarchy)
            return;

        isPaused = true;

        pausePanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Game Paused");
    }

    public void Resume()
    {
        isPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("Game Resumed");
    }

    public void Restart()
    {
        ResetGameData();

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void MainMenu()
    {
        ResetGameData();

        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }

    private void ResetGameData()
    {
        // Reset Upgrade
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.ResetUpgrade();
        }

        // Reset Nyawa
        if (LifeManager.Instance != null)
        {
            LifeManager.Instance.ResetLives();
        }

        // Reset Score
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        // Reset Wave
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.ResetWave();
        }

        Debug.Log("Semua data permainan berhasil direset.");
    }
}
