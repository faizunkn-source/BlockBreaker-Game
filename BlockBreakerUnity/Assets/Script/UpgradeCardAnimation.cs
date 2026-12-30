
using System.Collections;
using UnityEngine;

public class UpgradeCardAnimation : MonoBehaviour
{
    [Header("Animasi Kartu")]
    [SerializeField] private float delayMuncul = 0f;
    [SerializeField] private float durasiAnimasi = 0.3f;

    [Header("Ukuran Kartu")]
    [SerializeField] private Vector3 ukuranAwal = Vector3.zero;
    [SerializeField] private Vector3 ukuranAkhir = Vector3.one;

    private RectTransform rectTransform;
    private Coroutine animasiCoroutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        if (animasiCoroutine != null)
            StopCoroutine(animasiCoroutine);

        rectTransform.localScale = ukuranAwal;

        animasiCoroutine = StartCoroutine(AnimasiMuncul());
    }

    private IEnumerator AnimasiMuncul()
    {
        // Delay sebelum kartu muncul
        float waktuTunggu = 0f;

        while (waktuTunggu < delayMuncul)
        {
            waktuTunggu += Time.unscaledDeltaTime;
            yield return null;
        }

        // Animasi membesar
        float waktu = 0f;

        while (waktu < durasiAnimasi)
        {
            waktu += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                waktu / durasiAnimasi
            );

            // Ease Out Back
            float c1 = 1.70158f;
            float c3 = c1 + 1f;

            float easing = 1f +
                c3 * Mathf.Pow(progress - 1f, 3f) +
                c1 * Mathf.Pow(progress - 1f, 2f);

            rectTransform.localScale = Vector3.LerpUnclamped(
                ukuranAwal,
                ukuranAkhir,
                easing
            );

            yield return null;
        }

        rectTransform.localScale = ukuranAkhir;

        animasiCoroutine = null;
    }
}
