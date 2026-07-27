using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private GameManager gameManager;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<PlayerMovement>() == null)
        {
            return;
        }

        if (gameManager != null)
        {
            gameManager.GameOver();
        }
    }
}
