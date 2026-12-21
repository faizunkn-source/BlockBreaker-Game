
using UnityEngine;

public class BallDetector : MonoBehaviour
{
    [SerializeField] private LifeManager lifeManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("Bola Jatuh!");

            if (lifeManager != null)
            {
                lifeManager.LoseLife();
            }

            BallController ball = other.GetComponent<BallController>();

            if (ball != null)
            {
                ball.ResetBall();
            }
        }
    }
}
