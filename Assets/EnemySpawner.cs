using System.Collections;
using UnityEngine;

// This script spawns enemies repeatedly around the spawner.
public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    // The enemy object that will be spawned.
    public GameObject enemyPrefab;

    // How many seconds to wait between each spawn.
    public float spawnInterval = 2f;

    // How far from the spawner enemies can appear.
    public float spawnRadius = 6f;

    void Start()
    {
        // Start the repeating spawn loop.
        StartCoroutine(SpawnRoutine());
    }

    // This coroutine spawns enemies forever with a delay between each one.
    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            Debug.Log("Spawner spawning");
            // Spawn one enemy.
            SpawnEnemy();

            // Wait before spawning the next enemy.
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnEnemy()
    {
        // Stop if no enemy prefab was assigned.
        if (enemyPrefab == null)
            return;

        // Pick a random point inside a circle.
        Vector2 randomPos = Random.insideUnitCircle * spawnRadius;

        // Place the enemy at that point, relative to the spawner.
        Vector3 spawnPosition = transform.position + new Vector3(randomPos.x, randomPos.y, 0);

        // Create the enemy with no rotation.
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    // Draws the spawn radius in the Scene view when this object is selected.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
