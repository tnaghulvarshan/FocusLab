using UnityEngine;

public class RedButtonToggle : MonoBehaviour
{
    public MoleManager moleManager;
    public GameObject gameController; // Assign in inspector

    private bool gameStarted = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hammer") && !gameStarted)
        {
            // Ensure it's active
            if (!gameController.activeSelf)
                gameController.SetActive(true);

            moleManager.StartGame();
            gameStarted = true;
            Debug.Log("Game started via red button");
        }
    }
}
