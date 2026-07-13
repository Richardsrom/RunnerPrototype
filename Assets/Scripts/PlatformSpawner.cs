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

    void Start()
    {
        for (int i = 0; i < initialPlatformCount; i++)
        {
            Vector3 initialPosition = spawnPosition + Vector3.forward * platformSpacing * i;
            CreatePlatform(initialPosition);
        }
    }

    public void SpawnPlatform()
    {
        CreatePlatform(spawnPosition);
    }

    private void CreatePlatform(Vector3 position)
    {
        GameObject newPlatform = Instantiate(
            platformPrefab,
            position,
            Quaternion.identity
        );

        PlatformMover mover = newPlatform.GetComponent<PlatformMover>();

        if (mover != null)
        {
            mover.Initialize(this);
        }
    }
}
