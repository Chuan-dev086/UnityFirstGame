using System.Collections;
using UnityEngine;

// This script spawns enemies repeatedly around the spawner.
public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    // Enemy prefabs to pick from at random (e.g. melee Enemy and MageEnemy).
    [SerializeField] private GameObject[] enemyPrefabs;

    // How many seconds to wait between each spawn.
    public float spawnInterval = 2f;

    // How far from the spawner enemies can appear.
    public float spawnRadius = 6f;

    // World-space safe inner area of the room (current 15x10 room) where enemies may spawn.
    [SerializeField] private Vector2 spawnBoundsMin = new Vector2(-6f, -3.5f);
    [SerializeField] private Vector2 spawnBoundsMax = new Vector2(6f, 3.5f);

    // Radius checked around a candidate point; must be clear of walls/obstacles.
    [SerializeField] private float spawnCheckRadius = 0.6f;

    // Layers that block spawning (walls and obstacles).
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Level Loop Settings")]
    public int enemiesToSpawn = 5; // Number of enemies to spawn in this room.

    public GameObject portalPrefab; // Portal that appears after the room is cleared.

    private int enemiesAlive = 0; // Tracks how many enemies are still alive.

    // The portal should not appear until this becomes false.
    // True while enemies are still being spawned.
    private bool isSpawning = true;

    void Start()
    {
        // Start the repeating spawn loop.
        StartCoroutine(SpawnRoutine());
    }

    // Spawns all enemies one by one, with a delay between each spawn.
    IEnumerator SpawnRoutine()
    {
        // Spawn enemies until the required amount is reached.
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            // Stop spawning once the player has died.
            if (RunState.IsGameOver)
                yield break;

            // Spawn one enemy.
            SpawnEnemy();

            // Wait before spawning the next enemy.
            yield return new WaitForSeconds(spawnInterval);
        }

        // All enemies have now been spawned.
        isSpawning = false;

        // Check if the room is already cleared.
        // This handles the case where all enemies die before spawning finishes.
        CheckRoomCleared();
    }

    void SpawnEnemy()
    {
        // Stop if no enemy prefabs were assigned.
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
            return;

        // Pick a random enemy type; skip empty array slots.
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (enemyPrefab == null)
            return;

        // Pick a random free point inside the room's safe area.
        Vector3 spawnPosition = GetValidSpawnPosition();

        // Create the enemy with no rotation and subscribe to its death event.
        GameObject enemyObj = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemiesAlive++;

        EnemyAI meleeEnemy = enemyObj.GetComponent<EnemyAI>();
        if (meleeEnemy != null)
        {
            meleeEnemy.OnDied += OnEnemyDied;
        }

        EnemyRangedAI rangedEnemy = enemyObj.GetComponent<EnemyRangedAI>();
        if (rangedEnemy != null)
        {
            rangedEnemy.OnDied += OnEnemyDied;
        }
    }

    // Samples random points in the safe bounds and returns the first one not overlapping walls/obstacles.
    // Falls back to the room center, which LevelGenerator keeps free of obstacles (3-unit radius).
    Vector2 GetValidSpawnPosition()
    {
        const int maxAttempts = 15;
        for (int i = 0; i < maxAttempts; i++)
        {
            Vector2 candidatePos = new Vector2(
                Random.Range(spawnBoundsMin.x, spawnBoundsMax.x),
                Random.Range(spawnBoundsMin.y, spawnBoundsMax.y)
            );

            if (Physics2D.OverlapCircle(candidatePos, spawnCheckRadius, obstacleLayer) == null)
                return candidatePos;
        }

        return Vector2.zero;
    }

    // Called when an enemy dies.
    public void OnEnemyDied()
    {
        // Reduce the number of enemies still alive.
        enemiesAlive--;

        // Check whether all enemies are now defeated.
        CheckRoomCleared();
    }

    // Spawns the portal when the room is cleared.
    void CheckRoomCleared()
    {
        // Only spawn the portal if:
        // - enemies have finished spawning
        // - no enemies are left alive
        // - a portal prefab is assigned
        if (!isSpawning && enemiesAlive <= 0 && portalPrefab != null)
        {
            Debug.Log("Room cleared! Spawning portal.");

            // Spawn the portal at the center of the room.
            Instantiate(portalPrefab, Vector3.zero, Quaternion.identity);

            // Clear the reference so the portal cannot spawn more than once.
            portalPrefab = null;
        }
    }

    // Draws the spawn radius in the Scene view when this object is selected.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
