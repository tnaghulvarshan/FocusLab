using UnityEngine;
using TMPro;
using System.Collections;

public class MoleManager : MonoBehaviour
{
    public Mole[] moles;
    public float spawnInterval = 1.5f;
    private float difficultyTimer = 0f;
    private float difficultyInterval = 30f;
    private float minInterval = 0.4f;

    public float roundDuration = 10f; // Set this in Inspector or here
    private float roundTimer;

    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel;

    private bool isGameOver = false;
    private bool gameStarted = false;

    private Coroutine timerCoroutine;

    private void Start()
    {
        UpdateTimerUI(roundDuration);
    }

    private void Update()
    {
        if (!gameStarted || isGameOver) return;

        // Handle difficulty increase every 30 seconds
        difficultyTimer += Time.deltaTime;
        if (difficultyTimer >= difficultyInterval)
        {
            difficultyTimer = 0f;
            spawnInterval = Mathf.Max(minInterval, spawnInterval - 0.2f);
            RestartSpawning();
        }
    }
    public int missedCount = 0;
    public TextMeshProUGUI missedText;

    public void AddMissed()
    {
        missedCount++;
        UpdateMissedUI();
    }

    private void UpdateMissedUI()
    {
        if (missedText != null)
        {
            missedText.text = "Missed: " + missedCount;
        }
    }

    public void StartGame()
    {
        if (gameStarted || isGameOver) return;

        gameStarted = true;
        isGameOver = false;
        roundTimer = roundDuration;
        difficultyTimer = 0f;

        UpdateTimerUI(roundTimer);
        StartSpawning();

        if (timerCoroutine != null)
            StopCoroutine(timerCoroutine);

        timerCoroutine = StartCoroutine(TimerCountdown());
        Debug.Log("Game Started!");
    }

    private IEnumerator TimerCountdown()
    {
        while (roundTimer > 0f)
        {
            yield return new WaitForSeconds(1f);
            roundTimer--;

            UpdateTimerUI(roundTimer);

            if (roundTimer <= 0f)
            {
                GameOver();
                yield break;
            }
        }
    }

    private void UpdateTimerUI(float time)
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.CeilToInt(time).ToString() + "s";
        }
    }

    private void PopRandomMole()
    {
        if (moles == null || moles.Length == 0) return;

        int moleCount = Random.Range(1, 3);
        for (int i = 0; i < moleCount; i++)
        {
            int index = Random.Range(0, moles.Length);
            if (moles[index] != null)
                moles[index].PopUp();
        }
    }

    private void StartSpawning()
    {
        CancelInvoke(nameof(PopRandomMole));
        InvokeRepeating(nameof(PopRandomMole), 1f, spawnInterval);
    }

    private void RestartSpawning()
    {
        CancelInvoke(nameof(PopRandomMole));
        StartSpawning();
    }

    private void GameOver()
    {
        isGameOver = true;
        CancelInvoke(nameof(PopRandomMole));

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("Game Over!");
    }
}
