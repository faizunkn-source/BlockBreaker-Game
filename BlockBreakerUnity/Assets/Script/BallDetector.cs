
using UnityEngine;

public class BallDetector : MonoBehaviour
{
    [Header("Life Manager")]
    [SerializeField] private LifeManager lifeManager;

    [Header("Screen Shake")]
    [SerializeField] private float shakeDuration = 0.12f;
    [SerializeField] private float shakeStrength = 0.06f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("Bola Jatuh!");

            // Screen Shake
            if (ScreenShake.Instance != null)
            {
                ScreenShake.Instance.Shake(
                    shakeDuration,
                    shakeStrength
                );
            }

            // Kurangi nyawa
            if (lifeManager != null)
            {
                lifeManager.LoseLife();
            }

            // Reset bola
            BallController ball =
                other.GetComponent<BallController>();

            if (ball != null)
            {
                ball.ResetBall();
            }
        }
    }
}
