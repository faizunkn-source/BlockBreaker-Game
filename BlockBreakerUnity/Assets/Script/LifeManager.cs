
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

    [Header("Game Over")]
    [SerializeField] private GameOverManager gameOverManager;

    private bool sudahGameOver = false;

    public int CurrentLives => currentLives;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentLives = maxLives;
        sudahGameOver = false;

        Time.timeScale = 1f;

        UpdateLivesUI();
    }

    public void LoseLife()
    {
        if (sudahGameOver) return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBallFall();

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
        if (amount <= 0 || sudahGameOver) return;

        currentLives += amount;

        Debug.Log("Extra Life: +" + amount);
        Debug.Log("Total nyawa: " + currentLives);

        UpdateLivesUI();
    }

    // Reset nyawa
    public void ResetLives()
    {
        currentLives = maxLives;
        sudahGameOver = false;

        UpdateLivesUI();

        Debug.Log("Nyawa berhasil direset: " + currentLives);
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
        if (sudahGameOver) return;

        sudahGameOver = true;

        Debug.Log("GAME OVER!");

        if (gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
        else
        {
            Debug.LogError("GameOverManager belum dihubungkan!");
        }
    }
}
