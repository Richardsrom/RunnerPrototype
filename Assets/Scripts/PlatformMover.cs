using UnityEngine;

public class PlatformMover : MonoBehaviour
{
    [SerializeField]
    private float speed = 10f;

    [SerializeField]
    private float spawnNextAtZ = 5f;

    [SerializeField]
    private float destroyAtZ = -15f;

    private PlatformSpawner platformSpawner;
    private bool hasSpawnedNextPlatform;

    void Awake()
    {
        platformSpawner = FindAnyObjectByType<PlatformSpawner>();
    }

    public void Initialize(PlatformSpawner spawner)
    {
        platformSpawner = spawner;
    }

    void Update()
    {
        transform.position += Vector3.back * speed * Time.deltaTime;

        if (!hasSpawnedNextPlatform && transform.position.z < spawnNextAtZ)
        {
            if (platformSpawner != null)
            {
                platformSpawner.SpawnPlatform();
                hasSpawnedNextPlatform = true;
            }
        }

        if (transform.position.z < destroyAtZ)
        {
            Destroy(gameObject);
        }
    }
}