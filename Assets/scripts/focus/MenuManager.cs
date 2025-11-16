using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject gameMenuCanvas;  // drag your Canvas (GameMenu) here
    public GameObject gameElements;    // optional, enable gameplay objects here

    public void StartGame()
    {
        gameMenuCanvas.SetActive(false);
        gameElements.SetActive(true); // optional, if you want to enable orb spawner etc.
        Time.timeScale = 1f; // in case you paused game with Time.timeScale = 0
    }
}
