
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

    [Header("Batas Tembok")]
    [SerializeField] private Collider2D leftWall;
    [SerializeField] private Collider2D rightWall;

    [Header("Pengaturan Pantulan")]
    [SerializeField] private float minVerticalSpeed = 0.35f;

    private Rigidbody2D rb;
    private Collider2D ballCollider;
    private Collider2D paddleCollider;

    private bool isLaunched = false;
    private float baseBallSpeed = 8f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ballCollider = GetComponent<Collider2D>();

        if (paddle != null)
            paddleCollider = paddle.GetComponent<Collider2D>();

        rb.collisionDetectionMode =
            CollisionDetectionMode2D.Continuous;

        rb.interpolation =
            RigidbodyInterpolation2D.Interpolate;

        ballSpeed = baseBallSpeed;
        damage = 1;

        ResetBall();
    }

    void Update()
    {
        if (!isLaunched)
        {
            // Bola tetap menempel pada Paddle
            if (paddle != null)
            {
                transform.position = paddle.position +
                    new Vector3(0, 0.4f, 0);
            }

            // Tunggu Wave Announcement selesai
            if (WaveAnnouncement.Instance == null)
                return;

            if (!WaveAnnouncement.Instance.SelesaiTampil)
                return;

            // Izinkan peluncuran setelah pengumuman selesai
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

        // Pastikan pengumuman sudah selesai
        if (WaveAnnouncement.Instance == null ||
            !WaveAnnouncement.Instance.SelesaiTampil)
            return;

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
        if (!isLaunched || rb == null) return;

        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * ballSpeed;
        }

        CheckWallBounds();
    }

    void CheckWallBounds()
    {
        if (ballCollider == null) return;

        float radius = ballCollider.bounds.extents.x;
        Vector2 position = rb.position;
        Vector2 velocity = rb.linearVelocity;

        if (leftWall != null)
        {
            float batasKiri =
                leftWall.bounds.max.x + radius;

            if (position.x < batasKiri)
            {
                position.x = batasKiri;

                if (velocity.x < 0)
                    velocity.x = Mathf.Abs(velocity.x);
            }
        }

        if (rightWall != null)
        {
            float batasKanan =
                rightWall.bounds.min.x - radius;

            if (position.x > batasKanan)
            {
                position.x = batasKanan;

                if (velocity.x > 0)
                    velocity.x = -Mathf.Abs(velocity.x);
            }
        }

        rb.position = position;
        rb.linearVelocity = velocity;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isLaunched || rb == null) return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBallBounce();

        if (collision.gameObject.CompareTag("Paddle"))
        {
            ContactPoint2D contact = collision.GetContact(0);

            if (contact.normal.y < 0.5f)
            {
                Vector2 reflected = Vector2.Reflect(
                    rb.linearVelocity.normalized,
                    contact.normal
                );

                reflected.y = Mathf.Abs(reflected.y);

                rb.linearVelocity =
                    reflected.normalized * ballSpeed;
            }
            else
            {
                if (paddleCollider == null) return;

                float hitPosition =
                    (transform.position.x - paddle.position.x) /
                    paddleCollider.bounds.extents.x;

                hitPosition = Mathf.Clamp(hitPosition, -1f, 1f);

                float angle = hitPosition * maxBounceAngle;

                Vector2 direction = new Vector2(
                    Mathf.Sin(angle * Mathf.Deg2Rad),
                    Mathf.Cos(angle * Mathf.Deg2Rad)
                );

                rb.linearVelocity = direction * ballSpeed;
            }
        }
        else
        {
            Vector2 velocity = rb.linearVelocity.normalized;

            if (Mathf.Abs(velocity.y) < minVerticalSpeed)
            {
                velocity.y = Mathf.Sign(velocity.y) *
                    minVerticalSpeed;

                if (Mathf.Abs(velocity.x) < 0.01f)
                    velocity.x = 0.5f;

                rb.linearVelocity =
                    velocity.normalized * ballSpeed;
            }
        }
    }

    // BALL DAMAGE UPGRADE
    public void ApplyDamageUpgrade(int level)
    {
        if (level <= 2)
            damage = 1;
        else if (level <= 5)
            damage = 2;
        else if (level <= 8)
            damage = 3;
        else
            damage = 4;

        Debug.Log("Ball Damage Level: " + level +
                  " | Damage: " + damage);
    }

    public int GetDamage()
    {
        return damage;
    }

    // BALL SPEED UPGRADE
    public void ApplySpeedUpgrade(int level)
    {
        ballSpeed = baseBallSpeed *
            (1f + (level * 0.1f));

        Debug.Log("Ball Speed Level: " + level +
                  " | Speed: " + ballSpeed);

        if (rb != null && isLaunched)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * ballSpeed;
        }
    }

    // RESET BALL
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
            Instance = null;
    }
}
