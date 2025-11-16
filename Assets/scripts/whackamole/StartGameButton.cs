// StartGameButton.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameButton : MonoBehaviour
{
    public GameObject moleManager; // Assign MoleManager object in Inspector
    public AudioClip startSound;
    public GameObject hitEffectPrefab;
    public GameObject pauseMenuUI; // Assign your menu UI in Inspector

    private AudioSource audioSource;
    private bool gameRunning = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;

        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Hammer")) return;

        Debug.Log("Red button hit with hammer!");

        if (startSound != null)
        {
            audioSource.PlayOneShot(startSound);
        }

        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 1f);
        }

        if (!gameRunning)
        {
            // Show pause/play/exit menu instead of starting immediately
            if (pauseMenuUI != null)
                pauseMenuUI.SetActive(true);
        }
        else
        {
            // Pause the game (toggle off moleManager)
            if (moleManager != null)
                moleManager.SetActive(false);
            gameRunning = false;

            if (pauseMenuUI != null)
                pauseMenuUI.SetActive(true);
        }
    }

    // These methods can be hooked to buttons in your pauseMenuUI

    public void ResumeGame()
    {
        if (moleManager != null)
            moleManager.SetActive(true);
        gameRunning = true;

        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
    }

    public void ExitToMenu(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
