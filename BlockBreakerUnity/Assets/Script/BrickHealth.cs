
using UnityEngine;

public class BrickHealth : MonoBehaviour
{
    [Header("Pengaturan HP")]
    [SerializeField] private int initVal = 2;
    [SerializeField] private int currentWave = 0;

    [Header("HP Saat Ini")]
    [SerializeField] private int currentHP;

    [Header("Pengaturan Score")]
    [SerializeField] private int scoreValue = 10;

    private void Start()
    {
        HitungHP();
    }

    private void HitungHP()
    {
        float hasilHP = initVal * (1 + 0.15f * currentWave);

        currentHP = Mathf.Abs(Mathf.RoundToInt(hasilHP));

        Debug.Log("HP Brick: " + currentHP);
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        Debug.Log("HP Brick tersisa: " + currentHP);

        if (currentHP <= 0)
        {
            HancurkanBrick();
        }
    }

    private void HancurkanBrick()
    {
        Debug.Log("Brick hancur!");

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreValue);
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
