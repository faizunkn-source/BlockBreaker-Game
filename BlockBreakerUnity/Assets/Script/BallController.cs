
using UnityEngine;
using UnityEngine.InputSystem;

public class BallController : MonoBehaviour
{
    [Header("Pengaturan")]
    public Transform paddle;
    public float ballSpeed = 8f;
    public float maxLaunchAngle = 15f;
    public float maxBounceAngle = 60f;
    public int damage = 1;

    private Rigidbody2D rb;
    private bool isLaunched = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ResetBall();
    }

    void Update()
    {
        if (!isLaunched)
        {
            transform.position = paddle.position + new Vector3(0, 0.4f, 0);

            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                LaunchBall();
            }
        }
    }

    void LaunchBall()
    {
        isLaunched = true;

        float angle = Random.Range(-maxLaunchAngle, maxLaunchAngle);

        Vector2 direction = new Vector2(
            Mathf.Sin(angle * Mathf.Deg2Rad),
            Mathf.Cos(angle * Mathf.Deg2Rad)
        );

        rb.linearVelocity = direction * ballSpeed;
    }

    void FixedUpdate()
    {
        if (isLaunched && rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * ballSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isLaunched) return;

        if (collision.gameObject.CompareTag("Paddle"))
        {
            float hitPosition =
                (transform.position.x - paddle.position.x) /
                (paddle.GetComponent<Collider2D>().bounds.extents.x);

            hitPosition = Mathf.Clamp(hitPosition, -1f, 1f);

            float angle = hitPosition * maxBounceAngle;

            Vector2 direction = new Vector2(
                Mathf.Sin(angle * Mathf.Deg2Rad),
                Mathf.Cos(angle * Mathf.Deg2Rad)
            );

            rb.linearVelocity = direction * ballSpeed;
        }
        else
        {
            Vector2 velocity = rb.linearVelocity.normalized;

            if (Mathf.Abs(velocity.y) < 0.35f)
            {
                velocity.y = Mathf.Sign(velocity.y) * 0.35f;
                velocity.x = Mathf.Sign(velocity.x) * 0.94f;

                rb.linearVelocity = velocity.normalized * ballSpeed;
            }
        }
    }

    public void ResetBall()
    {
        isLaunched = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = paddle.position + new Vector3(0, 0.4f, 0);
    }

    public int GetDamage()
    {
        return damage;
    }
}
