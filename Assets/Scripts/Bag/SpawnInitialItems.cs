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
    }

    private void SpawnAtRandomPoint()
    {
        foreach (var item in itemPrefabs)
        {
            if (item == null)
                continue;

            bool spawned = false; //please stop spawning if it shouldnt ;-;

            
            Collider prefabCollider = item.GetComponent<Collider>() ?? item.GetComponentInChildren<Collider>();
            float rad = 0.5f + padding; // fallback radius
            if (prefabCollider != null)
            {
                rad = prefabCollider.bounds.extents.magnitude + padding;
            }

            for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
            {
                Vector3 newSpawn = GetRandomPointInCollider(spawnArea);

                Collider[] overlaps = Physics.OverlapSphere(newSpawn, rad, obstacleMask);
                if (overlaps.Length == 0)
                {
                    Instantiate(item, newSpawn, Quaternion.identity);
                    spawned = true;
                    break;
                }
            }
        }
    }

    private Vector3 GetRandomPointInCollider(Collider2D collider)
    {
        Bounds bounds = collider.bounds; //since when was it this ez to get bounds...
        Vector3 randomPoint = new Vector3(Random.Range(bounds.min.x, bounds.max.x),Random.Range(bounds.min.y, bounds.max.y),Random.Range(bounds.min.z, bounds.max.z));

        while (!collider.bounds.Contains(randomPoint))
        {
            randomPoint = new Vector3(Random.Range(bounds.min.x, bounds.max.x),Random.Range(bounds.min.y, bounds.max.y),Random.Range(bounds.min.z, bounds.max.z));
        }

        return randomPoint;
    }
}
