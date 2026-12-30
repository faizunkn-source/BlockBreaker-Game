
using UnityEngine;
using TMPro;
using System.Collections;

public class WaveAnnouncement : MonoBehaviour
{
    public static WaveAnnouncement Instance;

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text waveText;

    [Header("Pengaturan Waktu")]
    [SerializeField] private float durasiWave = 1.5f;
    [SerializeField] private float durasiReady = 0.5f;

    public bool SedangMenampilkan { get; private set; }
    public bool SelesaiTampil { get; private set; }

    private Coroutine announcementCoroutine;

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

        SelesaiTampil = false;
        SedangMenampilkan = false;

        panel.SetActive(false);
    }

    public void TampilkanWave(int wave)
    {
        SelesaiTampil = false;

        if (announcementCoroutine != null)
        {
            StopCoroutine(announcementCoroutine);
        }

        announcementCoroutine =
            StartCoroutine(TampilkanRoutine(wave));
    }

    private IEnumerator TampilkanRoutine(int wave)
    {
        SedangMenampilkan = true;

        panel.SetActive(true);
        waveText.text = "WAVE " + wave;

        yield return new WaitForSecondsRealtime(durasiWave);

        waveText.text = "GET READY!";

        yield return new WaitForSecondsRealtime(durasiReady);

        panel.SetActive(false);

        SedangMenampilkan = false;
        SelesaiTampil = true;

        announcementCoroutine = null;
    }
}
