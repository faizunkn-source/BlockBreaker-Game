
using UnityEngine;
using TMPro;

public class MainMenuHighScore : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text highScoreText;

    private void Start()
    {
        UpdateHighScore();
    }

    public void UpdateHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        highScoreText.text = "HIGH SCORE:" + highScore;
    }
}
