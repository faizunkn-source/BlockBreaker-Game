
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCard : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text namaText;
    public TMP_Text levelText;
    public TMP_Text deskripsiText;
    public Image iconImage;
    public Button pilihButton;

    private UpgradeData upgradeData;
    private System.Action<UpgradeData> onPilih;

    
    public void Setup(
        UpgradeData data,
        int level,
        System.Action<UpgradeData> callback)
    {
        if (data == null)
        {
            Debug.LogError("UpgradeData kosong pada " + gameObject.name);
            return;
        }

        Debug.Log(
            gameObject.name +
            " menerima upgrade: " + data.namaUpgrade
        );

        upgradeData = data;
        onPilih = callback;

        namaText.text = data.namaUpgrade;
        levelText.text = "Level " + level +
                        " → " + (level + 1);

        deskripsiText.text = data.deskripsi;

        iconImage.sprite = data.ikon;
        iconImage.enabled = data.ikon != null;

        pilihButton.onClick.RemoveAllListeners();

        pilihButton.onClick.AddListener(() =>
        {
            onPilih?.Invoke(upgradeData);
        });
    }

}
