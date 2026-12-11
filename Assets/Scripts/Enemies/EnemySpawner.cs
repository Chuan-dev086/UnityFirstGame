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

    // Radius checked around a candidate point; must be clear of walls/obstacles.
    [SerializeField] private float spawnCheckRadius = 0.6f;

    // The room's spawn area comes from here.
    private LevelGenerator levelGenerator;
    private Transform player;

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
        levelGenerator = FindFirstObjectByType<LevelGenerator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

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

        // Pick a random free point inside the room. If none is found, skip this spawn.
        if (!GetValidSpawnPosition(out Vector2 spawnPosition))
            return;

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

    // Samples random points inside the room and returns the first one that is
    // clear of walls/obstacles and not too close to the player.
    // Returns false if every attempt fails (never falls back to the room center).
    bool GetValidSpawnPosition(out Vector2 position)
    {
        position = Vector2.zero;
        if (levelGenerator == null)
            return false;

        // Keep the enemy's whole check circle inside the floor area.
        Vector2 min = levelGenerator.InnerMin + Vector2.one * spawnCheckRadius;
        Vector2 max = levelGenerator.InnerMax - Vector2.one * spawnCheckRadius;

        const int maxAttempts = 15;
        for (int i = 0; i < maxAttempts; i++)
        {
            Vector2 candidatePos = new Vector2(
                Random.Range(min.x, max.x),
                Random.Range(min.y, max.y)
            );

            if (player != null
                && Vector2.Distance(candidatePos, player.position) < 3f)
                continue;

            if (Physics2D.OverlapCircle(candidatePos, spawnCheckRadius, obstacleLayer) != null)
                continue;

            position = candidatePos;
            return true;
        }

        return false;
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
