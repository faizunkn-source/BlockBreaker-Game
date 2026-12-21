
using UnityEngine;

public class LayoutSpawner : MonoBehaviour
{
    [Header("Daftar Layout")]
    [SerializeField] private GameObject[] layouts;

    private GameObject lastSpawned;
    private int layoutIndex = 0;

    private float offsetAtasLayout;
    private bool sudahAdaAcuan = false;

    private void Start()
    {
        SpawnLayout();
    }

    private void Update()
    {
        if (lastSpawned == null)
            return;

        BrickHealth[] bricks =
            lastSpawned.GetComponentsInChildren<BrickHealth>();

        // Tunggu sampai semua Brick hancur
        if (bricks.Length == 0)
        {
            Destroy(lastSpawned);
            lastSpawned = null;

            SpawnLayout();
        }
    }

    private void SpawnLayout()
    {
        if (layouts == null || layouts.Length == 0)
            return;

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

        // Samakan posisi atas semua layout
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
