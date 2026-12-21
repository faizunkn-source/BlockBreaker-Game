
using UnityEngine;

public class LayoutMover : MonoBehaviour
{
    [Header("Pengaturan Gerakan")]
    [SerializeField] private float moveSpeed = 0.09f;
    [SerializeField] private float delayGerak = 0.2f;

    [Header("Batas Game Over")]
    [SerializeField] private float gameOverY = -4f;

    private bool sudahGameOver = false;
    private float waktuSpawn;
    private Collider2D[] brickColliders;

    private void Start()
    {
        waktuSpawn = Time.time;

        brickColliders =
            GetComponentsInChildren<Collider2D>();
    }

    private void Update()
    {
        if (sudahGameOver)
            return;

        // Tunggu sebentar setelah layout muncul
        if (Time.time < waktuSpawn + delayGerak)
            return;

        // Gerakkan seluruh layout ke bawah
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
