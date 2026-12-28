
using UnityEngine;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Daftar Upgrade")]
    public List<UpgradeData> semuaUpgrade;

    private Dictionary<UpgradeData, int> levelUpgrade =
        new Dictionary<UpgradeData, int>();

    private void Awake()
    {
        Instance = this;
        ResetUpgrade();
    }

    public void ResetUpgrade()
    {
        levelUpgrade.Clear();

        foreach (UpgradeData upgrade in semuaUpgrade)
        {
            if (upgrade != null &&
                !levelUpgrade.ContainsKey(upgrade))
            {
                levelUpgrade.Add(upgrade, 0);
            }
        }
    }

    public int GetLevel(UpgradeData upgrade)
    {
        if (levelUpgrade.ContainsKey(upgrade))
            return levelUpgrade[upgrade];

        return 0;
    }

    public void UpgradeLevel(UpgradeData upgrade)
    {
        if (!levelUpgrade.ContainsKey(upgrade))
            return;

        int levelLama = levelUpgrade[upgrade];

        if (levelLama >= upgrade.levelMaks)
            return;

        // Naikkan level
        levelUpgrade[upgrade]++;

        int levelBaru = levelUpgrade[upgrade];

        // Jalankan efek upgrade
        
    switch (upgrade.efekUpgrade)
    {
        case UpgradeEffect.ExtraLife:

            if (LifeManager.Instance != null)
            {
                LifeManager.Instance.AddLives(levelBaru);
            }
            break;

        case UpgradeEffect.PaddleWide:

            if (PaddleUpgradeController.Instance != null)
            {
                PaddleUpgradeController.Instance.ApplyWide(levelBaru);
            }
            break;

        case UpgradeEffect.PaddleSpeed:

            if (PaddleUpgradeController.Instance != null)
            {
                PaddleUpgradeController.Instance.ApplySpeed(levelBaru);
            }
            break;

        case UpgradeEffect.BallDamage:

            if (BallController.Instance != null)
            {
                BallController.Instance.ApplyDamageUpgrade(levelBaru);
            }
            break;

        case UpgradeEffect.BallSpeed:

            if (BallController.Instance != null)
            {
                BallController.Instance.ApplySpeedUpgrade(levelBaru);
            }
            break;
    }

    }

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
