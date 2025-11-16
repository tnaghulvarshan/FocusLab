using UnityEngine;

public class MenuSlicer : MonoBehaviour
{
    public GameObject menuPanel; // Assign StartMenu canvas in inspector

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lightsaber") || other.GetComponent<SaberBlade>() != null)
        {
            Debug.Log("Menu hit by saber");

            // Hide menu
            if (menuPanel != null)
                menuPanel.SetActive(false);

            // Start the game
            //ScoreManager.instance?.StartGame();
        }
    }
}
