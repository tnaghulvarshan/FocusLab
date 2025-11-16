using UnityEngine;

public class OrbMovement : MonoBehaviour
{
    private Vector3 start;
    private Vector3 target;
    private float speed;
    private float travelTime;
    private float lifeTime;

    // Adjustable wave ranges
    private float waveFreqX, waveAmpX;
    private float waveFreqY, waveAmpY;

    private float maxOffsetX = 3f;
    private float maxOffsetY = 2f;

    public void Initialize(Vector3 targetPos, float moveSpeed)
    {
        start = transform.position;
        target = targetPos;
        speed = moveSpeed;

        travelTime = 0f;
        lifeTime = Vector3.Distance(start, target) / speed;

        waveFreqX = Random.Range(2f, 4f);
        waveAmpX = Random.Range(1.0f, maxOffsetX);

        waveFreqY = Random.Range(1.5f, 2.5f);
        waveAmpY = Random.Range(0.5f, maxOffsetY);
    }

    void Update()
    {
        travelTime += Time.deltaTime;
        float progress = travelTime / lifeTime;

        if (progress >= 1f)
        {
            ScoreManager.instance.OrbMissed();
            Destroy(gameObject);
            return;
        }

        Vector3 basePosition = Vector3.Lerp(start, target, progress);

        // Spread stronger in middle of path
        float spreadPhase = Mathf.Clamp01((progress - 0.3f) / 0.6f);
        float spreadStrength = Mathf.Sin(spreadPhase * Mathf.PI);

        float waveX = Mathf.Sin(travelTime * waveFreqX) * waveAmpX * spreadStrength;
        float waveY = Mathf.Sin(travelTime * waveFreqY) * waveAmpY * spreadStrength;

        transform.position = basePosition + new Vector3(waveX, waveY, 0f);
    }
}
