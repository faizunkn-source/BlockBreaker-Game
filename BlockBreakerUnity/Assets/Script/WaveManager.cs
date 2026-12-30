
using UnityEngine;
using TMPro;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Wave")]
    [SerializeField] private int currentWave = 0;
    [SerializeField] private int highestWave = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text waveText;

    public int CurrentWave => currentWave;
    public int HighestWave => highestWave;

    private void Awake()
    {
        Instance = this;

        currentWave = 0;
        highestWave = PlayerPrefs.GetInt("HighestWave", 0);

        UpdateWaveUI();
    }

    public void AddWave()
    {
        currentWave++;

        if (currentWave > highestWave)
        {
            highestWave = currentWave;

            PlayerPrefs.SetInt("HighestWave", highestWave);
            PlayerPrefs.Save();
        }

        UpdateWaveUI();

        // Tampilkan pengumuman wave baru
        if (WaveAnnouncement.Instance != null)
        {
            WaveAnnouncement.Instance.TampilkanWave(currentWave);
        }

        Debug.Log("Wave: " + currentWave);
    }

    private void UpdateWaveUI()
    {
        if (waveText != null)
        {
            waveText.text = "Wave: " + currentWave;
        }
    }

    public void CompleteWave()
    {
        Debug.Log("Wave selesai! Memilih upgrade...");

        if (UpgradeUI.Instance != null)
        {
            UpgradeUI.Instance.ShowUpgradePanel();
        }
    }

    // Reset wave ketika Restart atau Main Menu
    public void ResetWave()
    {
        currentWave = 0;

        UpdateWaveUI();

        Debug.Log("Wave berhasil direset.");
    }
}
