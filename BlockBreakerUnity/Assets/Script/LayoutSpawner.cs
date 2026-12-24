
using UnityEngine;

public class LayoutSpawner : MonoBehaviour
{
    [Header("Daftar Layout")]
    [SerializeField] private GameObject[] layouts;

    private GameObject lastSpawned;
    private int layoutIndex = 0;

    private float offsetAtasLayout;
    private bool sudahAdaAcuan = false;
    private bool waveSelesai = false;

    private void Start()
    {
        SpawnLayout();
    }

    private void Update()
    {
        if (lastSpawned == null || waveSelesai)
            return;

        BrickHealth[] bricks =
            lastSpawned.GetComponentsInChildren<BrickHealth>();

        // Semua brick sudah hancur
        if (bricks.Length == 0)
        {
            waveSelesai = true;

            Debug.Log("Semua brick hancur! Wave selesai.");

            // Tampilkan panel upgrade
            if (WaveManager.Instance != null)
            {
                WaveManager.Instance.CompleteWave();
            }
            else
            {
                Debug.LogError("WaveManager tidak ditemukan!");
            }
        }
    }

    public void LanjutWave()
    {
        if (!waveSelesai)
            return;

        if (lastSpawned != null)
        {
            Destroy(lastSpawned);
            lastSpawned = null;
        }

        waveSelesai = false;

        SpawnLayout();
    }

    private void SpawnLayout()
    {
        if (layouts == null || layouts.Length == 0)
        {
            Debug.LogError("Daftar Layout kosong!");
            return;
        }

        GameObject prefab = layouts[layoutIndex];

        lastSpawned = Instantiate(
            prefab,
            transform.position,
            Quaternion.identity
        );

        Collider2D[] colliders =
            lastSpawned.GetComponentsInChildren<Collider2D>();

        float posisiAtas = float.MinValue;

        foreach (Collider2D col in colliders)
        {
            if (col != null)
            {
                posisiAtas = Mathf.Max(
                    posisiAtas,
                    col.bounds.max.y
                );
            }
        }

        if (posisiAtas != float.MinValue)
        {
            if (!sudahAdaAcuan)
            {
                offsetAtasLayout =
                    posisiAtas - transform.position.y;

                sudahAdaAcuan = true;
            }
            else
            {
                float targetY =
                    transform.position.y + offsetAtasLayout;

                float selisihY = targetY - posisiAtas;

                lastSpawned.transform.position +=
                    Vector3.up * selisihY;
            }
        }

        Debug.Log("Layout muncul: " + prefab.name);

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.AddWave();
        }

        layoutIndex++;

        if (layoutIndex >= layouts.Length)
        {
            layoutIndex = 0;
        }
    }
}
