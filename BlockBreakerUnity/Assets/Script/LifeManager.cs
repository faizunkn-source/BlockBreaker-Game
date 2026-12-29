
using UnityEngine;
using TMPro;

public class LifeManager : MonoBehaviour
{
    public static LifeManager Instance;

    [Header("Pengaturan Nyawa")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private int currentLives;

    [Header("UI")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private GameObject gameOverPanel;

    public int CurrentLives => currentLives;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentLives = maxLives;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateLivesUI();
    }

    public void LoseLife()
    {
        currentLives = Mathf.Max(0, currentLives - 1);

        Debug.Log("Nyawa tersisa: " + currentLives);

        UpdateLivesUI();

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    // Menambahkan nyawa dari upgrade
    public void AddLives(int amount)
    {
        if (amount <= 0) return;

        currentLives += amount;

        Debug.Log("Extra Life: +" + amount);
        Debug.Log("Total nyawa: " + currentLives);

        UpdateLivesUI();
    }

    // Reset nyawa
    public void ResetLives()
    {
        currentLives = maxLives;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateLivesUI();

        Debug.Log("Nyawa berhasil direset: " + currentLives);
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "Lives:" + currentLives;
        }
    }

    private void GameOver()
    {
        Debug.Log("GAME OVER!");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}
