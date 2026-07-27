using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject platformPrefab;

    [SerializeField]
    private Vector3 spawnPosition = new Vector3(6.57f, 0f, 22.23f);

    [SerializeField]
    private int initialPlatformCount = 4;

    [SerializeField]
    private float platformSpacing = 5f;

    [SerializeField]
    private GameObject obstaclePrefab;

    [SerializeField, Range(0f, 1f)]
    private float obstacleSpawnChance = 0.4f;

    [SerializeField]
    private float obstacleHeight = 1f;

    [SerializeField]
    private float obstacleHorizontalOffset = -1.25f;

    private GameObject lastSpawnedPlatform;

    private void Start()
    {
        Vector3 currentSpawnPosition = spawnPosition;

        for (int i = 0; i < initialPlatformCount; i++)
        {
            CreatePlatform(currentSpawnPosition);
            currentSpawnPosition += Vector3.forward * platformSpacing;
        }
    }

    public void SpawnPlatform()
    {
        Vector3 newSpawnPosition = spawnPosition;

        if (lastSpawnedPlatform != null)
        {
            newSpawnPosition = lastSpawnedPlatform.transform.position
                + Vector3.forward * platformSpacing;
        }

        CreatePlatform(newSpawnPosition);
    }

    private void CreatePlatform(Vector3 position)
    {
        GameObject newPlatform = Instantiate(
            platformPrefab,
            position,
            Quaternion.identity
        );

        lastSpawnedPlatform = newPlatform;

        PlatformMover mover = newPlatform.GetComponent<PlatformMover>();

        if (mover != null)
        {
            mover.Initialize(this);
        }

        TrySpawnObstacle(newPlatform, position);
    }

    private void TrySpawnObstacle(GameObject platform, Vector3 platformPosition)
    {
        if (obstaclePrefab == null || Random.value > obstacleSpawnChance)
        {
            return;
        }

        GameObject obstacle = Instantiate(
            obstaclePrefab,
            platformPosition + new Vector3(
                obstacleHorizontalOffset,
                obstacleHeight,
                0f
            ),
            Quaternion.identity
        );

        obstacle.transform.SetParent(platform.transform, true);
    }
}
