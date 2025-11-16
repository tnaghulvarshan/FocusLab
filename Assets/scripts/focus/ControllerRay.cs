
using UnityEngine;

public class ControllerRay : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public float maxDistance = 10f;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        Vector3 endPoint = ray.origin + ray.direction * maxDistance;

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            endPoint = hit.point;
        }

        lineRenderer.SetPosition(0, ray.origin);
        lineRenderer.SetPosition(1, endPoint);
    }
}
