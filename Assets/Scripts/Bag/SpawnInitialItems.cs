using UnityEngine;

public class SpawnInitialItems : MonoBehaviour
{
    [SerializeField] private GameObject[] itemPrefabs;
    [SerializeField] private int initialCount = 1;

    private Collider2D spawnArea;

    [SerializeField] private LayerMask obstacleMask = ~0;
    [SerializeField] private int maxSpawnAttempts = 10;
    [SerializeField] private float padding = 0.05f;

    void Start()
    {
        spawnArea = GetComponent<Collider2D>();

        if (spawnArea == null)
        {
            return;
        }

        for (int i = 0; i < initialCount; i++)
        {
            SpawnAtRandomPoint();
        }
        GetComponent<Collider2D>().enabled = false; // Disable the collider after spawning items
    }

    private void SpawnAtRandomPoint()
    {
        // Pick one random prefab from the list
        if (itemPrefabs == null || itemPrefabs.Length == 0)
            return;

        GameObject item = itemPrefabs[Random.Range(0, itemPrefabs.Length)];

        if (item == null)
            return;

        Collider2D prefabCollider = item.GetComponent<Collider2D>() ?? item.GetComponentInChildren<Collider2D>();
        float rad = 0.5f + padding;
        if (prefabCollider != null)
        {
            rad = prefabCollider.bounds.extents.magnitude + padding;
        }

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector2 newSpawn = GetRandomPointInCollider(spawnArea);

            // Check for overlaps excluding the spawn area itself
            Collider2D[] overlaps = Physics2D.OverlapCircleAll(newSpawn, rad, obstacleMask);
            bool hasValidOverlap = false;

            foreach (Collider2D col in overlaps)
            {
                // Ignore the spawn area container itself
                if (col != spawnArea)
                {
                    hasValidOverlap = true;
                    break;
                }
            }

            if (!hasValidOverlap)
            {
                Instantiate(item, newSpawn, Quaternion.identity);
                break;
            }
        }
    }

    private Vector2 GetRandomPointInCollider(Collider2D collider)
    {
        Bounds bounds = collider.bounds;
        Vector2 randomPoint = new Vector2(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y)
        );

        while (!collider.bounds.Contains(randomPoint))
        {
            randomPoint = new Vector2(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y)
            );
        }

        return randomPoint;
    }
}
