using UnityEngine;
using TMPro;

public class ScoreMole : MonoBehaviour
{
    public int score = 0;
    public int highScore = 0;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    private void Start()
    {
        // Load saved high score
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateUI();
    }

    // Add to the score
    public void AddScore(int amount)
    {
        score += amount;

        // Check and update high score
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateUI();
    }

    // Subtract from score but clamp to 0
    public void SubtractScore(int amount)
    {
        score = Mathf.Max(score - amount, 0);
        Debug.Log("Score after subtracting: " + score);
        UpdateUI();
    }


    // Reset current score (not high score)
    public void ResetScore()
    {
        score = 0;
        UpdateUI();
    }

    // Update both score and high score UI
    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (highScoreText != null)
            highScoreText.text = "High Score: " + highScore;
    }
}
