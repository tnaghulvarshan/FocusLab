using UnityEngine;

public class SaberBlade : MonoBehaviour
{
    public enum SaberColor { Blue, Red }
    public SaberColor saberColor;
    public GameObject brokenOrbPrefab;
    public AudioSource slashSound;

    private void OnTriggerEnter(Collider other)
    {

        Debug.Log("Collided with: " + other.name + " | Tag: " + other.tag); // Debug info
        if (other.CompareTag("StartMenu"))
        {
            ScoreManager.instance.StartGame();
            other.gameObject.SetActive(false);
        }

        if (other.CompareTag("BlueOrb") || other.CompareTag("RedOrb"))
        {
            Debug.Log("Hit orb with correct tag");

            // Play slash sound
            if (slashSound != null)
                slashSound.Play();

            // Spawn broken orb visual
            if (brokenOrbPrefab != null)
                Instantiate(brokenOrbPrefab, other.transform.position, other.transform.rotation);

            // Destroy the orb
            Destroy(other.gameObject);

            // Get reference to ScoreManager
            ScoreManager gm = FindObjectOfType<ScoreManager>();
            if (gm != null)
            {
                // Determine match
                bool isMatch =
                    (saberColor == SaberColor.Blue && other.CompareTag("BlueOrb")) ||
                    (saberColor == SaberColor.Red && other.CompareTag("RedOrb"));

                Debug.Log("Is correct match: " + isMatch);

                if (isMatch)
                    gm.ChangeScore(+1);      // Correct color = +1 point
                else
                    gm.LoseLife();           // Wrong color = -1 life
            }
        }
    }
}
