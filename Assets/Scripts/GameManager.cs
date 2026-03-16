using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Stats")]
    public int score = 0;
    public int lives = 3;
    public bool gameOver = false;
    public bool hasWon = false;

    [Header("Win Condition")]
    public int winningScore = 30;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public GameObject gameOverText;
    public GameObject restartText;
    public GameObject winText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateUI();

        if (gameOverText != null) gameOverText.SetActive(false);
        if (restartText != null) restartText.SetActive(false);
        if (winText != null) winText.SetActive(false);
    }

    private void Update()
    {
        if ((gameOver || hasWon) && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void AddScore(int amount)
    {
        if (gameOver || hasWon) return;

        score += amount;
        UpdateUI();

        if (score >= winningScore)
        {
            WinGame();
        }
    }

    public void LoseLife(int amount)
    {
        if (gameOver || hasWon) return;

        lives -= amount;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameOver = true;

        if (gameOverText != null) gameOverText.SetActive(true);
        if (restartText != null) restartText.SetActive(true);

        Time.timeScale = 0f;
    }

    void WinGame()
    {
        hasWon = true;

        if (winText != null) winText.SetActive(true);
        if (restartText != null) restartText.SetActive(true);

        Time.timeScale = 0f;
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (livesText != null) livesText.text = "Lives: " + lives;
    }
}