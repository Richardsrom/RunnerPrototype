using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField]
    private int scoreValue = 10;

    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() == null)
        {
            return;
        }

        if (gameManager != null)
        {
            gameManager.AddScore(scoreValue);
        }

        Destroy(gameObject);
    }
}
