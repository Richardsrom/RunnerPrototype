using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private PlatformSpawner platformSpawner;

    [SerializeField]
    private TMP_Text scoreText;

    private int score;

    void Start()
    {
        platformSpawner.SpawnPlatform();
        UpdateScoreUI();
    }

    public void GameOver()
    {
        Debug.Log("Game Over");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void AddScore(int amount)
    {
        score += amount;

        UpdateScoreUI();

        Debug.Log($"Score: {score}");
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }
}
