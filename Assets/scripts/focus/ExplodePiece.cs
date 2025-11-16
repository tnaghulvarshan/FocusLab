using UnityEngine;

public class ExplodePiece : MonoBehaviour
{
    public float minForce = 2f;
    public float maxForce = 5f;
    public float lifetime = 3f;

    void Start()
    {
        // Get or add Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // Apply random force in all directions
        Vector3 randomForce = Random.onUnitSphere * Random.Range(minForce, maxForce);
        rb.AddForce(randomForce, ForceMode.Impulse);

        // Optional: Add random torque
        Vector3 randomTorque = Random.insideUnitSphere * Random.Range(1f, 3f);
        rb.AddTorque(randomTorque, ForceMode.Impulse);

        // Destroy after a short time
        Destroy(gameObject, lifetime);
    }
}
