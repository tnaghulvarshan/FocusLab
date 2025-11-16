using UnityEngine;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;

    public void AddScore(int value)
    {
        score += value;
        scoreText.text = "Score: " + score;
    }

}
