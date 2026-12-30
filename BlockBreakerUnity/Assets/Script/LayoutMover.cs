
using UnityEngine;

public class LayoutMover : MonoBehaviour
{
    [Header("Difficulty Config")]
    [SerializeField] private DifficultyConfig difficultyConfig;

    [Header("Pengaturan Gerakan")]
    [SerializeField] private float delayGerak = 0f;

    [Header("Batas Game Over")]
    [SerializeField] private float gameOverY = -4f;

    [Header("Screen Shake")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeStrength = 0.12f;

    private float moveSpeed;
    private float waktuSpawn;

    private bool sudahGameOver = false;
    private bool gerakanSudahDimulai = false;

    private Collider2D[] brickColliders;
    private SpriteRenderer[] brickRenderers;

    // Posisi batas Game Over
    public float GameOverY => gameOverY;

    private void Awake()
    {
        brickColliders =
            GetComponentsInChildren<Collider2D>(true);

        brickRenderers =
            GetComponentsInChildren<SpriteRenderer>(true);

        SetBrickVisible(false);
    }

    private void Start()
    {
        waktuSpawn = Time.time;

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

        moveSpeed = difficultyConfig.HitungSpeed(wave);

        Debug.Log(
            "===== DIFFICULTY INFO =====\n" +
            "Layout: " + gameObject.name + "\n" +
            "Wave: " + wave + "\n" +
            "Speed: " + moveSpeed.ToString("F3") + "\n" +
            "==========================="
        );
    }

    private void Update()
    {
        if (sudahGameOver)
            return;

        // Cek apakah Game Over sudah dipicu sistem lain
        GameOverManager manager =
            FindFirstObjectByType<GameOverManager>();

        if (manager != null && manager.SudahGameOver)
        {
            sudahGameOver = true;
            return;
        }

        // Tunggu pengumuman selesai
        if (!gerakanSudahDimulai)
        {
            if (WaveAnnouncement.Instance == null)
                return;

            if (!WaveAnnouncement.Instance.SelesaiTampil)
                return;

            SetBrickVisible(true);

            gerakanSudahDimulai = true;

            waktuSpawn = Time.time;
        }

        // Delay sebelum Brick bergerak
        if (Time.time < waktuSpawn + delayGerak)
            return;

        // Gerakkan Layout ke bawah
        transform.position +=
            Vector3.down * moveSpeed * Time.deltaTime;

        // Periksa posisi Brick paling bawah
        float posisiPalingBawah = HitungPosisiPalingBawah();

        if (posisiPalingBawah == float.MaxValue)
            return;

        // Game Over ketika Brick menyentuh garis
        if (posisiPalingBawah <= gameOverY)
        {
            Debug.Log(
                "BRICK MENYENTUH DEATH LINE! " +
                "Posisi: " + posisiPalingBawah.ToString("F3") +
                " | Batas: " + gameOverY.ToString("F3")
            );

            JalankanGameOver();
        }
    }

    // Menghitung posisi Brick paling bawah
    private float HitungPosisiPalingBawah()
    {
        float posisiPalingBawah = float.MaxValue;

        foreach (Collider2D col in brickColliders)
        {
            if (col != null && col.enabled)
            {
                posisiPalingBawah = Mathf.Min(
                    posisiPalingBawah,
                    col.bounds.min.y
                );
            }
        }

        return posisiPalingBawah;
    }

    // Menghitung jarak Brick ke garis peringatan
    public float JarakKeBatas(float garisY)
    {
        float posisiPalingBawah = HitungPosisiPalingBawah();

        if (posisiPalingBawah == float.MaxValue)
            return float.MaxValue;

        return posisiPalingBawah - garisY;
    }

    // Menjalankan Game Over
    private void JalankanGameOver()
    {
        if (sudahGameOver)
            return;

        sudahGameOver = true;

        if (ScreenShake.Instance != null)
        {
            ScreenShake.Instance.Shake(
                shakeDuration,
                shakeStrength
            );
        }

        GameOverManager manager =
            FindFirstObjectByType<GameOverManager>();

        if (manager != null)
        {
            manager.GameOver();
        }
        else
        {
            Debug.LogError(
                "GameOverManager tidak ditemukan!"
            );
        }
    }

    // Menampilkan atau menyembunyikan Brick
    private void SetBrickVisible(bool visible)
    {
        foreach (SpriteRenderer sr in brickRenderers)
        {
            if (sr != null)
            {
                sr.enabled = visible;
            }
        }
    }
}
