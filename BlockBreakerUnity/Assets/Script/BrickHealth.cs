
using UnityEngine;

public class BrickHealth : MonoBehaviour
{
    [Header("Difficulty Config")]
    [SerializeField] private DifficultyConfig difficultyConfig;

    [Header("HP Saat Ini")]
    [SerializeField] private int currentHP;

    [Header("Score")]
    [SerializeField] private int scoreValue = 10;

    private bool sudahHancur = false;

    private void Start()
    {
        if (difficultyConfig == null)
        {
            Debug.LogError(
                "DifficultyConfig kosong pada objek: " +
                gameObject.name,
                gameObject
            );

            return;
        }

        int wave = 1;

        if (WaveManager.Instance != null)
        {
            wave = Mathf.Max(
                0,
                WaveManager.Instance.CurrentWave
            );
        }

        currentHP = difficultyConfig.HitungHP(wave);

        Debug.Log(
            "Brick: " + gameObject.name +
            " | Wave: " + wave +
            " | HP: " + currentHP
        );
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || sudahHancur)
            return;

        currentHP -= damage;

        if (currentHP <= 0)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBrickBreak();

            HancurkanBrick();
        }
        else
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBrickHit();
        }

        Debug.Log(
            "Brick: " + gameObject.name +
            " | Damage: " + damage +
            " | HP tersisa: " + Mathf.Max(0, currentHP)
        );

        if (currentHP <= 0)
        {
            HancurkanBrick();
        }
    }

    private void HancurkanBrick()
    {
        if (sudahHancur)
            return;

        sudahHancur = true;

        Debug.Log("Brick hancur: " + gameObject.name);

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreValue);
        }
        else
        {
            Debug.LogError("ScoreManager.Instance tidak ditemukan!");
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            BallController ball =
                collision.gameObject.GetComponent<BallController>();

            if (ball != null)
            {
                TakeDamage(ball.GetDamage());
            }
        }
    }
}
