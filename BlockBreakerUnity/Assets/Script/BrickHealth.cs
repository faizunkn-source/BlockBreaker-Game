
using UnityEngine;
using System.Collections;

public class BrickHealth : MonoBehaviour
{
    [Header("Difficulty Config")]
    [SerializeField] private DifficultyConfig difficultyConfig;

    [Header("HP Saat Ini")]
    [SerializeField] private int currentHP;

    [Header("Score")]
    [SerializeField] private int scoreValue = 10;

    [Header("Brick Destroy Particle")]
    [SerializeField] private ParticleSystem brickDestroyEffect;

    [Header("Brick Flash Effect")]
    [SerializeField] private float flashDuration = 0.08f;

    [Header("Brick Shake Effect")]
    [SerializeField] private float shakeDuration = 0.08f;
    [SerializeField] private float shakeStrength = 0.04f;

    private SpriteRenderer spriteRenderer;
    private Color warnaAsli;

    private Vector3 posisiAwal;

    private Coroutine flashCoroutine;
    private Coroutine shakeCoroutine;

    private bool sudahHancur = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            warnaAsli = spriteRenderer.color;
        }

        posisiAwal = transform.localPosition;
    }

    private void Start()
    {
        if (difficultyConfig == null)
        {
            Debug.LogError(
                "DifficultyConfig kosong pada objek: " +
                gameObject.name,
                gameObject
            );

            return;
        }

        int wave = 1;

        if (WaveManager.Instance != null)
        {
            wave = Mathf.Max(
                0,
                WaveManager.Instance.CurrentWave
            );
        }

        currentHP = difficultyConfig.HitungHP(wave);

        Debug.Log(
            "Brick: " + gameObject.name +
            " | Wave: " + wave +
            " | HP: " + currentHP
        );
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || sudahHancur)
            return;

        currentHP -= damage;

        Debug.Log(
            "Brick: " + gameObject.name +
            " | Damage: " + damage +
            " | HP tersisa: " + Mathf.Max(0, currentHP)
        );

        if (currentHP <= 0)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBrickBreak();

            HancurkanBrick();
        }
        else
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBrickHit();

            // Brick Flash
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(FlashBrick());

            // Brick Shake
            if (shakeCoroutine != null)
                StopCoroutine(shakeCoroutine);

            shakeCoroutine = StartCoroutine(ShakeBrick());
        }
    }

    private void HancurkanBrick()
    {
        if (sudahHancur)
            return;

        sudahHancur = true;

        Debug.Log("Brick hancur: " + gameObject.name);

        SpawnDestroyParticle();

        // Tambahkan Score
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreValue);
        }
        else
        {
            Debug.LogError("ScoreManager.Instance tidak ditemukan!");
        }

        Destroy(gameObject);
    }

    private void SpawnDestroyParticle()
    {
        if (brickDestroyEffect == null)
        {
            Debug.LogError("Particle prefab belum dipasang!");
            return;
        }

        ParticleSystem effect = Instantiate(
            brickDestroyEffect,
            transform.position,
            Quaternion.identity
        );

        if (spriteRenderer != null)
        {
            var main = effect.main;
            main.startColor = spriteRenderer.color;
        }

        effect.Emit(12);
    }

    private IEnumerator FlashBrick()
    {
        if (spriteRenderer == null)
            yield break;

        spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(flashDuration);

        spriteRenderer.color = warnaAsli;

        flashCoroutine = null;
    }

    private IEnumerator ShakeBrick()
    {
        float waktu = 0f;

        while (waktu < shakeDuration)
        {
            float x = Random.Range(
                -shakeStrength,
                shakeStrength
            );

            float y = Random.Range(
                -shakeStrength,
                shakeStrength
            );

            transform.localPosition = posisiAwal +
                new Vector3(x, y, 0f);

            waktu += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = posisiAwal;

        shakeCoroutine = null;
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
