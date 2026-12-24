
using UnityEngine;
using System.Collections.Generic;

public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI Instance;

    [Header("Panel Upgrade")]
    public GameObject panelUpgrade;

    [Header("Kartu Upgrade")]
    public UpgradeCard[] kartuUpgrade;

    private void Awake()
    {
        Instance = this;

        panelUpgrade.SetActive(false);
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

        Time.timeScale = 0f;
    }

    // Ketika pemain memilih upgrade
    private void PilihUpgrade(UpgradeData data)
    {
        UpgradeManager.Instance.UpgradeLevel(data);

        panelUpgrade.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("Upgrade dipilih: " + data.namaUpgrade);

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
