using UnityEngine;

public class SphereSpawner : MonoBehaviour
{
    [Header("Prefab Settings")]
    public GameObject spherePrefab;

    [Header("Spawn Position")]
    public Vector3 spawnPosition = new Vector3(0, 1, 0);

    void Update()
    {
        // Check if Spacebar is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Spawn the sphere prefab
            GameObject spawnedSphere = Instantiate(
                spherePrefab,
                spawnPosition,
                Quaternion.identity);

            // Destroy after 3 seconds
            Destroy(spawnedSphere, 3f);
        }
    }
}