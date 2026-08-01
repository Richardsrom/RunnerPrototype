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
    private GameManager gameManager;
    private bool hasSpawnedNextPlatform;

    void Awake()
    {
        platformSpawner = FindAnyObjectByType<PlatformSpawner>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    public void Initialize(PlatformSpawner spawner)
    {
        platformSpawner = spawner;
    }

    void Update()
    {
        float currentSpeed = speed;

        if (gameManager != null)
        {
            currentSpeed = gameManager.CurrentWorldSpeed;
        }

        transform.position += Vector3.back * currentSpeed * Time.deltaTime;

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
