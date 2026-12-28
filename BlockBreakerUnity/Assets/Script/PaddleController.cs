
using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleController : MonoBehaviour
{
    [Header("Pengaturan Paddle")]
    [SerializeField] private float moveSpeed = 8f;

    [Header("Batas Arena")]
    [SerializeField] private float batasKiri = -3.5f;
    [SerializeField] private float batasKanan = 3.5f;

    private Rigidbody2D rb;
    private Collider2D paddleCollider;

    private float movement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        paddleCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        movement = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
            {
                movement = -1f;
            }

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
            {
                movement = 1f;
            }
        }
    }

    private void FixedUpdate()
    {
        float speedMultiplier = 1f;

        if (PaddleUpgradeController.Instance != null)
        {
            speedMultiplier =
                PaddleUpgradeController.Instance.SpeedMultiplier;
        }

        float halfWidth = paddleCollider.bounds.extents.x;

        float minX = batasKiri + halfWidth;
        float maxX = batasKanan - halfWidth;

        float targetX = rb.position.x +
            movement * moveSpeed * speedMultiplier *
            Time.fixedDeltaTime;

        targetX = Mathf.Clamp(targetX, minX, maxX);

        rb.MovePosition(
            new Vector2(targetX, rb.position.y)
        );
    }
}
