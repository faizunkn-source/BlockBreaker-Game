
using UnityEngine;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Daftar Upgrade")]
    public List<UpgradeData> semuaUpgrade;

    // Menyimpan level masing-masing upgrade
    private Dictionary<UpgradeData, int> levelUpgrade =
        new Dictionary<UpgradeData, int>();

    private void Awake()
    {
        Instance = this;

        ResetUpgrade();
    }

    // Mengatur semua level menjadi 0
    public void ResetUpgrade()
    {
        levelUpgrade.Clear();

        foreach (UpgradeData upgrade in semuaUpgrade)
        {
            if (upgrade != null && !levelUpgrade.ContainsKey(upgrade))
            {
                levelUpgrade.Add(upgrade, 0);
            }
        }
    }

    // Mengambil level upgrade
    public int GetLevel(UpgradeData upgrade)
    {
        if (levelUpgrade.ContainsKey(upgrade))
        {
            return levelUpgrade[upgrade];
        }

        return 0;
    }

    // Menaikkan level upgrade
    public void UpgradeLevel(UpgradeData upgrade)
    {
        if (!levelUpgrade.ContainsKey(upgrade))
            return;

        int level = levelUpgrade[upgrade];

        if (level < upgrade.levelMaks)
        {
            levelUpgrade[upgrade]++;
        }
    }

    // Mengambil 3 upgrade secara acak
    public List<UpgradeData> GetRandomUpgrade()
    {
        List<UpgradeData> tersedia =
            new List<UpgradeData>();

        foreach (UpgradeData upgrade in semuaUpgrade)
        {
            if (upgrade != null &&
                GetLevel(upgrade) < upgrade.levelMaks)
            {
                tersedia.Add(upgrade);
            }
        }

        List<UpgradeData> hasil =
            new List<UpgradeData>();

        while (hasil.Count < 3 && tersedia.Count > 0)
        {
            int index = Random.Range(0, tersedia.Count);

            hasil.Add(tersedia[index]);
            tersedia.RemoveAt(index);
        }

        return hasil;
    }
}
