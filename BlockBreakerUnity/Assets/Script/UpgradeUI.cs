
using UnityEngine;
using System.Collections.Generic;

public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI Instance;

    [Header("Panel Upgrade")]
    public GameObject panelUpgrade;

    [Header("Kartu Upgrade")]
    public UpgradeCard[] kartuUpgrade;

    private BallController ballController;

    private void Awake()
    {
        Instance = this;

        panelUpgrade.SetActive(false);
    }

    private void Start()
    {
        ballController = FindFirstObjectByType<BallController>();

        if (ballController == null)
        {
            Debug.LogError("BallController tidak ditemukan!");
        }
    }

    // Menampilkan panel upgrade
    public void ShowUpgradePanel()
    {
        List<UpgradeData> pilihan =
            UpgradeManager.Instance.GetRandomUpgrade();

        if (pilihan.Count == 0)
        {
            Debug.Log("Semua upgrade sudah mencapai level maksimal!");

            Time.timeScale = 1f;
            return;
        }

        panelUpgrade.SetActive(true);

        for (int i = 0; i < kartuUpgrade.Length; i++)
        {
            if (i < pilihan.Count)
            {
                UpgradeData data = pilihan[i];

                int level =
                    UpgradeManager.Instance.GetLevel(data);

                kartuUpgrade[i].gameObject.SetActive(true);

                kartuUpgrade[i].Setup(
                    data,
                    level,
                    PilihUpgrade
                );
            }
            else
            {
                kartuUpgrade[i].gameObject.SetActive(false);
            }
        }

        // Pause game saat panel upgrade muncul
        Time.timeScale = 0f;
    }

    // Ketika pemain memilih upgrade
    private void PilihUpgrade(UpgradeData data)
    {
        // Terapkan upgrade
        UpgradeManager.Instance.UpgradeLevel(data);

        if (AudioManager.Instance != null)
        AudioManager.Instance.PlayUpgradeSelect();

        Debug.Log("Upgrade dipilih: " + data.namaUpgrade);

        // Tutup panel upgrade
        panelUpgrade.SetActive(false);

        // Lanjutkan waktu game
        Time.timeScale = 1f;

        // Reset bola ke atas paddle
        if (ballController != null)
        {
            ballController.ResetBall();

            Debug.Log("Bola kembali ke paddle!");
        }
        else
        {
            Debug.LogError("BallController tidak ditemukan!");
        }

        // Lanjutkan wave
        LayoutSpawner spawner =
            FindFirstObjectByType<LayoutSpawner>();

        if (spawner != null)
        {
            spawner.LanjutWave();
        }
        else
        {
            Debug.LogError("LayoutSpawner tidak ditemukan!");
        }
    }
}
