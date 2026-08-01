using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreText;

    [SerializeField]
    private TMP_Text gameOverText;

    [SerializeField]
    private float startingWorldSpeed = 10f;

    [SerializeField]
    private float speedIncreasePerSecond = 0.25f;

    private int score;
    private bool isGameOver;
    private float elapsedRunTime;

    public float CurrentWorldSpeed =>
        startingWorldSpeed + elapsedRunTime * speedIncreasePerSecond;

    private void Start()
    {
        Time.timeScale = 1f;
        UpdateScoreUI();

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isGameOver)
        {
            elapsedRunTime += Time.deltaTime;
            return;
        }

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        Debug.Log("Game Over");

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }

        Time.timeScale = 0f;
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
