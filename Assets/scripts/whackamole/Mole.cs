using UnityEngine;

public class Mole : MonoBehaviour
{
    private Vector3 startPos;
    public float popHeight = 1f;
    public float popDuration = 1f;
    private bool isUp = false;

    public AudioClip whackSound;
    private AudioSource audioSource;
    public GameObject whackEffectPrefab;

    private void Start()
    {
        startPos = transform.localPosition;

        // Setup audio
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    public void PopUp()
    {
        if (isUp) return;
        isUp = true;

        float randomDuration = Random.Range(0.6f, 0.8f); // unpredictability!
        transform.localPosition = startPos + Vector3.up * popHeight;
        Invoke("Hide", randomDuration);
    }

    public void Hide()
    {
        transform.localPosition = startPos;

        if (isUp)
        {
            // If missed
            ScoreMole score = FindObjectOfType<ScoreMole>();
            if (score != null)
                score.SubtractScore(2);

            MoleManager manager = FindObjectOfType<MoleManager>();
            if (manager != null)
                manager.AddMissed();
        }

        isUp = false;
    }

    public void Whack()
    {
        if (!isUp) return;

        // Sound
        if (whackSound != null)
            audioSource.PlayOneShot(whackSound);

        // Particles
        if (whackEffectPrefab != null)
        {
            GameObject fx = Instantiate(whackEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 1f);
        }

        isUp = false;
        transform.localPosition = startPos;

        ScoreMole score = FindObjectOfType<ScoreMole>();
        if (score != null)
            score.AddScore(1);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hammer"))
        {
            Debug.Log("Mole hit!");
            Whack();
        }
    }
}
