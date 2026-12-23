
using UnityEngine;

[CreateAssetMenu(
    fileName = "UpgradeData",
    menuName = "Game/Upgrade Data"
)]
public class UpgradeData : ScriptableObject
{
    [Header("Informasi Upgrade")]
    public string namaUpgrade;

    public Sprite ikon;

    [TextArea(3, 5)]
    public string deskripsi;

    [Header("Pengaturan Level")]
    public int levelMaks = 10;
}
