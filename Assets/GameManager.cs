using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public List<GameObject> buttons;
    private List<int> sequence = new List<int>();
    private int playerIndex = 0;
    private int currentLevel = 1;
    private bool inputEnabled = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        if (buttons.Count == 0)
        {
            GameObject[] found = GameObject.FindGameObjectsWithTag("MemoryButton");
            buttons.AddRange(found);
            Debug.Log("✅ Buttons found: " + buttons.Count);
        }
    }

    void Start()
    {
        StartCoroutine(StartLevel());
    }

    IEnumerator StartLevel()
    {
        inputEnabled = false;
        yield return new WaitForSeconds(1f);

        AddToSequence();

        yield return StartCoroutine(ShowSequence());

        inputEnabled = true;
    }

    void AddToSequence()
    {
        int rand = Random.Range(0, buttons.Count);
        sequence.Add(rand);
    }

    IEnumerator ShowSequence()
    {
        for (int i = 0; i < sequence.Count; i++)
        {
            GameObject btn = buttons[sequence[i]];
            MemoryButton memoryButton = btn.GetComponent<MemoryButton>();

            if (memoryButton != null)
            {
                yield return StartCoroutine(memoryButton.Blink());
                yield return new WaitForSeconds(0.2f);
            }
        }

        playerIndex = 0;
    }

    public void OnPlayerClick(GameObject clickedButton)
    {
        if (!inputEnabled) return;

        int clickedIndex = buttons.IndexOf(clickedButton);

        if (clickedIndex == sequence[playerIndex])
        {
            playerIndex++;
            if (playerIndex >= sequence.Count)
            {
                currentLevel++;
                StartCoroutine(StartLevel());
            }
        }
        else
        {
            Debug.Log("❌ Incorrect! Restarting Level 1");
            sequence.Clear();
            currentLevel = 1;
            StartCoroutine(StartLevel());
        }
    }
}
