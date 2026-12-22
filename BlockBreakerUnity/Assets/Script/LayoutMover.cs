
using UnityEngine;

public class LayoutMover : MonoBehaviour
{
    [Header("Difficulty Config")]
    [SerializeField] private DifficultyConfig difficultyConfig;

    [Header("Pengaturan Gerakan")]
    [SerializeField] private float delayGerak = 0.2f;

    [Header("Batas Game Over")]
    [SerializeField] private float gameOverY = -4f;

    private float moveSpeed;
    private float waktuSpawn;
    private bool sudahGameOver = false;

    private Collider2D[] brickColliders;

    private void Start()
    {
        waktuSpawn = Time.time;

        brickColliders =
            GetComponentsInChildren<Collider2D>();

        if (difficultyConfig == null)
        {
            Debug.LogError(
                "DifficultyConfig belum dipasang pada: " +
                gameObject.name
            );

            enabled = false;
            return;
        }

        int wave = 1;

        if (WaveManager.Instance != null)
        {
            wave = Mathf.Max(
                1,
                WaveManager.Instance.CurrentWave
            );
        }

        // Hitung kecepatan berdasarkan Wave
        moveSpeed = difficultyConfig.HitungSpeed(wave);

        // Tampilkan informasi kecepatan di Console
        Debug.Log(
            "===== DIFFICULTY INFO =====\n" +
            "Layout: " + gameObject.name + "\n" +
            "Wave: " + wave + "\n" +
            "Speed Turun: " + moveSpeed.ToString("F3") + "\n" +
            "Kenaikan Speed: " +
            ((wave - 1) * difficultyConfig.kenaikanSpeedPerWave * 100)
                .ToString("F1") + "%\n" +
            "==========================="
        );
    }

    private void Update()
    {
        if (sudahGameOver)
            return;

        if (Time.time < waktuSpawn + delayGerak)
            return;

        transform.position +=
            Vector3.down * moveSpeed * Time.deltaTime;

        float posisiPalingBawah = float.MaxValue;

        foreach (Collider2D col in brickColliders)
        {
            if (col != null)
            {
                posisiPalingBawah = Mathf.Min(
                    posisiPalingBawah,
                    col.bounds.min.y
                );
            }
        }

        if (posisiPalingBawah <= gameOverY)
        {
            sudahGameOver = true;

            GameOverManager manager =
                FindFirstObjectByType<GameOverManager>();

            if (manager != null)
            {
                manager.GameOver();
            }
        }
    }
}
