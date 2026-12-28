
using UnityEngine;
using UnityEngine.InputSystem;

public class BallController : MonoBehaviour
{
    public static BallController Instance;

    [Header("Pengaturan")]
    public Transform paddle;
    public float ballSpeed = 8f;
    public float maxLaunchAngle = 15f;
    public float maxBounceAngle = 60f;
    public int damage = 1;

    private Rigidbody2D rb;
    private bool isLaunched = false;

    private float baseBallSpeed = 8f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        ballSpeed = baseBallSpeed;
        damage = 1;

        ResetBall();
    }

    void Update()
    {
        if (!isLaunched)
        {
            if (paddle != null)
            {
                transform.position = paddle.position +
                    new Vector3(0, 0.4f, 0);
            }

            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                LaunchBall();
            }
        }
    }

    void LaunchBall()
    {
        if (isLaunched || rb == null) return;

        isLaunched = true;

        float angle = Random.Range(
            -maxLaunchAngle,
            maxLaunchAngle
        );

        Vector2 direction = new Vector2(
            Mathf.Sin(angle * Mathf.Deg2Rad),
            Mathf.Cos(angle * Mathf.Deg2Rad)
        );

        rb.linearVelocity = direction * ballSpeed;
    }

    void FixedUpdate()
    {
        if (isLaunched &&
            rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * ballSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isLaunched || rb == null) return;

        if (collision.gameObject.CompareTag("Paddle"))
        {
            float hitPosition =
                (transform.position.x - paddle.position.x) /
                paddle.GetComponent<Collider2D>().bounds.extents.x;

            hitPosition = Mathf.Clamp(
                hitPosition,
                -1f,
                1f
            );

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

                rb.linearVelocity =
                    velocity.normalized * ballSpeed;
            }
        }
    }

    // =========================
    // BALL DAMAGE UPGRADE
    // =========================

    public void ApplyDamageUpgrade(int level)
    {
        if (level <= 2)
        {
            damage = 1;
        }
        else if (level <= 5)
        {
            damage = 2;
        }
        else if (level <= 8)
        {
            damage = 3;
        }
        else
        {
            damage = 4;
        }

        Debug.Log(
            "Ball Damage Level: " + level +
            " | Damage: " + damage
        );
    }

    public int GetDamage()
    {
        return damage;
    }

    // =========================
    // BALL SPEED UPGRADE
    // =========================

    public void ApplySpeedUpgrade(int level)
    {
        // Tambah kecepatan 10% setiap level
        ballSpeed = baseBallSpeed *
            (1f + (level * 0.1f));

        Debug.Log(
            "Ball Speed Level: " + level +
            " | Speed: " + ballSpeed
        );

        if (rb != null && isLaunched)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * ballSpeed;
        }
    }

    // =========================
    // RESET BALL
    // =========================

    public void ResetBall()
    {
        isLaunched = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (paddle != null)
        {
            transform.position = paddle.position +
                new Vector3(0, 0.4f, 0);
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
