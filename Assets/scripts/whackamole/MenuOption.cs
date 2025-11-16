using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuOption : MonoBehaviour
{
    public enum MenuAction { Play, Pause, Exit }
    public MenuAction action;

    public GameObject menuPanel;  // Assign this in the Inspector!

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hammer"))
        {
            Debug.Log("Menu option triggered: " + action);
            switch (action)
            {
                case MenuAction.Play:
                    ResumeGame();
                    break;
                case MenuAction.Pause:
                    PauseGame();
                    break;
                case MenuAction.Exit:
                    ExitGame();
                    break;
            }
        }
    }


    void ResumeGame()
    {
        Time.timeScale = 1f;
        if (menuPanel != null)
            menuPanel.SetActive(false);
        else
            Debug.LogWarning("Menu panel not assigned!");
    }

    void PauseGame()
    {
        Time.timeScale = 0f;
        if (menuPanel != null)
            menuPanel.SetActive(true);
        else
            Debug.LogWarning("Menu panel not assigned!");
    }

    void ExitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("startScene");  // Ensure this scene is added to Build Settings!
    }
}
