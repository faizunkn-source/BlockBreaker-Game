
using UnityEngine;
using System.Collections;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance;

    [Header("Pengaturan Getar")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeStrength = 0.15f;

    private Vector3 posisiAwalKamera;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        posisiAwalKamera = transform.localPosition;
    }

    public void Shake()
    {
        Shake(shakeDuration, shakeStrength);
    }

    public void Shake(float duration, float strength)
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.localPosition = posisiAwalKamera;
        }

        shakeCoroutine = StartCoroutine(
            ShakeRoutine(duration, strength)
        );
    }

    private IEnumerator ShakeRoutine(float duration, float strength)
    {
        float waktu = 0f;

        while (waktu < duration)
        {
            Vector2 offset =
                Random.insideUnitCircle * strength;

            transform.localPosition =
                posisiAwalKamera +
                new Vector3(offset.x, offset.y, 0f);

            waktu += Time.unscaledDeltaTime;

            yield return null;
        }

        transform.localPosition = posisiAwalKamera;
        shakeCoroutine = null;
    }
    
}
