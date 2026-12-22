
using UnityEngine;

[CreateAssetMenu(
    fileName = "DifficultyConfig",
    menuName = "Game/Difficulty Config"
)]
public class DifficultyConfig : ScriptableObject
{
    [Header("Pengaturan HP Brick")]
    public int initValHP = 2;
    public float k = 0.15f;

    [Header("Pengaturan Kecepatan Layout")]
    public float speedTurunAwal = 0.3f;
    public float kenaikanSpeedPerWave = 0.03f;

    // Rumus perhitungan HP Brick
    public int HitungHP(int currentWave)
    {
        float hasilHP = initValHP * (1 + k * currentWave);

        return Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(hasilHP)));
    }

    // Rumus perhitungan kecepatan Layout
   
    public float HitungSpeed(int wave)
    {
        return speedTurunAwal *
            (1 + kenaikanSpeedPerWave * (wave - 1));
    }

}
