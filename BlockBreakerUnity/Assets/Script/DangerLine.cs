
using UnityEngine;
using UnityEngine.UI;

public class DangerLine : MonoBehaviour
{
    [Header("Referensi")]
    [SerializeField] private Image garis;

    [Header("Pengaturan Jarak")]
    [SerializeField] private float jarakPeringatan = 4f;

    [Header("Pengaturan Kedipan")]
    [SerializeField] private float kedipanLambat = 0.7f;
    [SerializeField] private float kedipanCepat = 0.15f;

    [Header("Warna")]
    [SerializeField] private Color warnaBahaya = Color.red;

    private float timer;
    private bool sedangMerah;

    private void Start()
    {
        if (garis == null)
        {
            Debug.LogError("Image DangerLine belum dipasang!");
            enabled = false;
            return;
        }

        garis.enabled = false;
    }

    private void Update()
    {
        LayoutMover[] layouts =
            FindObjectsByType<LayoutMover>(
                FindObjectsSortMode.None
            );

        float jarakTerdekat = float.MaxValue;

        foreach (LayoutMover layout in layouts)
        {
            if (layout == null || !layout.isActiveAndEnabled)
                continue;

            float jarak = layout.JarakKeBatas(
                layout.GameOverY
            );

            if (jarak >= 0 && jarak < jarakTerdekat)
            {
                jarakTerdekat = jarak;
            }
        }

        // Belum ada Brick yang mendekati garis
        if (jarakTerdekat > jarakPeringatan)
        {
            garis.enabled = false;
            timer = 0f;
            sedangMerah = false;
            return;
        }

        // Hitung tingkat bahaya
        float tingkatBahaya =
            1f - Mathf.Clamp01(
                jarakTerdekat / jarakPeringatan
            );

        // Semakin dekat, semakin cepat berkedip
        float interval = Mathf.Lerp(
            kedipanLambat,
            kedipanCepat,
            tingkatBahaya
        );

        garis.enabled = true;

        timer += Time.unscaledDeltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            sedangMerah = !sedangMerah;

            garis.color = sedangMerah
                ? warnaBahaya
                : Color.clear;
        }
    }
}
