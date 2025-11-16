using UnityEngine;
using System.Collections;

public class OrbSpawner : MonoBehaviour
{
    public GameObject blueOrbPrefab;
    public GameObject redOrbPrefab;
    public Transform spawnPoint;
    public Transform target;

    public float spawnInterval = 2f;
    public float orbSpeed = 2f;
    public float speedIncreaseRate = 0.2f;

    private int orbCount = 0;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnOrb();
            yield return new WaitForSeconds(spawnInterval);

            orbCount++;
            if (orbCount % 10 == 0)
            {
                orbSpeed += 0.5f;
                spawnInterval = Mathf.Max(0.5f, spawnInterval - 0.1f);
            }
        }
    }

    void SpawnOrb()
    {
        GameObject prefab = Random.value < 0.5f ? blueOrbPrefab : redOrbPrefab;
        GameObject orb = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        OrbMovement movement = orb.GetComponent<OrbMovement>();
        if (movement != null)
        {
            Vector3 randomizedTarget = target.position +
                new Vector3(Random.Range(-1f, 1f), Random.Range(-0.5f, 0.5f), 0f); // add some spread
            movement.Initialize(randomizedTarget, orbSpeed);
        }
    }
}
