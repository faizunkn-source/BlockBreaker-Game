
using UnityEngine;

public class PaddleUpgradeController : MonoBehaviour
{
    public static PaddleUpgradeController Instance;

    [Header("Pengaturan Paddle Wide")]
    [SerializeField] private float tambahanLebar = 0.15f;

    [Header("Pengaturan Paddle Speed")]
    [SerializeField] private float tambahanKecepatan = 0.10f;

    private Vector3 ukuranAwal;

    public float SpeedMultiplier { get; private set; } = 1f;

    private void Awake()
    {
        Instance = this;
        ukuranAwal = transform.localScale;
    }

    public void ApplyWide(int level)
    {
        float lebar = ukuranAwal.x + (tambahanLebar * level);

        transform.localScale = new Vector3(
            lebar,
            ukuranAwal.y,
            ukuranAwal.z
        );

        Debug.Log("Paddle Wide Level: " + level);
    }

    public void ApplySpeed(int level)
    {
        SpeedMultiplier = 1f + (tambahanKecepatan * level);

        Debug.Log("Paddle Speed Multiplier: " + SpeedMultiplier);
    }

    public void ResetPaddleUpgrade()
    {
        transform.localScale = ukuranAwal;
        SpeedMultiplier = 1f;
    }
}
