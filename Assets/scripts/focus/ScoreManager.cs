using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score = 0;
    public int lives = 3;
    private float playTime = 0f;
    public TextMeshProUGUI missedOrbsText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI highScoreText;         // Display during gameplay
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalHighScoreText;    // On game over screen
    public TextMeshProUGUI playTimeText;

    private bool isGameOver = false;
    private int missedOrbs = 0;
    private const string HighScoreKey = "FocusHighScore"; // KEY UPDATED HERE

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        LoadHighScore();
        UpdateUI();
    }

    void Update()
    {
        if (!isGameOver)
            playTime += Time.deltaTime;
    }

    public void ChangeScore(int amount)
    {
        score = Mathf.Max(0, score + amount);
        UpdateUI();
    }

    public void StartGame()
    {
        score = 0;
        lives = 3;
        playTime = 0f;
        isGameOver = false;

        UpdateUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("Game started.");
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void OrbMissed()
    {
        missedOrbs++;
        ChangeScore(-2);
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (livesText != null)
            livesText.text = "Lives: " + lives;

        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (highScoreText != null)
            highScoreText.text = "High Score: " + highScore;
    }

    void GameOver()
    {
        isGameOver = true;

        int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (score > savedHighScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, score);
            PlayerPrefs.Save();
            savedHighScore = score;
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + score;

        if (finalHighScoreText != null)
            finalHighScoreText.text = "High Score: " + savedHighScore;

        if (missedOrbsText != null)
            missedOrbsText.text = "Missed Orbs: " + missedOrbs;

        if (playTimeText != null)
        {
            int minutes = Mathf.FloorToInt(playTime / 60);
            int seconds = Mathf.FloorToInt(playTime % 60);
            playTimeText.text = $"Time: {minutes:D2}:{seconds:D2}";
        }

        Time.timeScale = 0f;
    }

    void LoadHighScore()
    {
        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (highScoreText != null)
            highScoreText.text = "High Score: " + highScore;
    }

    public void ReplayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool GameIsOver()
    {
        return isGameOver;
    }
}
