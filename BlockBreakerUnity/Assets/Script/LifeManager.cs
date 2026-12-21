
using UnityEngine;
using TMPro;

public class LifeManager : MonoBehaviour
{
    [Header("Pengaturan Nyawa")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private int currentLives;

    [Header("UI")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private GameObject gameOverPanel;

    private void Start()
    {
        currentLives = maxLives;

        gameOverPanel.SetActive(false);

        UpdateLivesUI();
    }

    public void LoseLife()
    {
        currentLives--;

        Debug.Log("Nyawa tersisa: " + currentLives);

        UpdateLivesUI();

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + currentLives;
        }
    }

    private void GameOver()
    {
        Debug.Log("GAME OVER!");

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}
