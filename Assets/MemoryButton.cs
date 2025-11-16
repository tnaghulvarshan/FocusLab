using System.Collections;
using UnityEngine;

public class MemoryButton : MonoBehaviour
{
    private Renderer rend;
    private Color originalColor;

    [Header("Colors")]
    public Color sequenceBlinkColor = Color.yellow;
    public Color clickBlinkColor = Color.green;

    [Header("Durations")]
    public float blinkDuration = 0.5f;
    public float clickBlinkDuration = 0.25f;

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    // Called by GameManager to show sequence
    public IEnumerator Blink()
    {
        rend.material.color = sequenceBlinkColor;
        yield return new WaitForSeconds(blinkDuration);
        rend.material.color = originalColor;
    }

    // Called when user clicks this button
    private void OnMouseDown()
    {
        if (GameManager.Instance != null)
        {
            StartCoroutine(ClickBlink()); // visual feedback
            GameManager.Instance.OnPlayerClick(gameObject);
        }
    }

    private IEnumerator ClickBlink()
    {
        rend.material.color = clickBlinkColor;
        yield return new WaitForSeconds(clickBlinkDuration);
        rend.material.color = originalColor;
    }
}
