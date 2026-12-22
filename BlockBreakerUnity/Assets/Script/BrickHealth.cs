
using UnityEngine;

public class BrickHealth : MonoBehaviour
{
    [Header("Difficulty Config")]
    [SerializeField] private DifficultyConfig difficultyConfig;

    [Header("HP Saat Ini")]
    [SerializeField] private int currentHP;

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

        // Mengambil hasil perhitungan dari DifficultyConfig
        currentHP = difficultyConfig.HitungHP(wave);

        Debug.Log(
            "Brick: " + gameObject.name +
            " | Wave: " + wave +
            " | HP: " + currentHP
        );
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        currentHP -= damage;

        Debug.Log(
            "Brick: " + gameObject.name +
            " | HP tersisa: " + currentHP
        );

        if (currentHP <= 0)
        {
            HancurkanBrick();
        }
    }

    private void HancurkanBrick()
    {
        Debug.Log("Brick hancur: " + gameObject.name);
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
