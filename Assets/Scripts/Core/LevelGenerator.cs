using UnityEngine;

// This script generates a simple room with walls and random obstacles.
public class LevelGenerator : MonoBehaviour
{
    [Header("Room Settings")]
    // The wall object used to build the room border.
    public GameObject wallPrefab;

    // The width of the room.
    public int roomWidth = 15;

    // The height of the room.
    public int roomHeight = 10;

    [Header("Obstacle Settings")]
    // The obstacle object to place inside the room.
    public GameObject obstaclePrefab;

    // How many obstacles to spawn.
    public int obstacleCount = 5;

    void Start()
    {
        // Generate the room when the game starts.
        GenerateRoom();
    }

    void GenerateRoom()
    {
        // Create the top and bottom walls.
        for (int x = 0; x <= roomWidth; x++)
        {
            Instantiate(
                wallPrefab,
                new Vector3(x - roomWidth / 2, -roomHeight / 2, 0),
                Quaternion.identity,
                transform
            );

            Instantiate(
                wallPrefab,
                new Vector3(x - roomWidth / 2, roomHeight / 2, 0),
                Quaternion.identity,
                transform
            );
        }

        // Create the left and right walls.
        // Starts at y = 1 because the corners are already placed above.
        for (int y = 1; y < roomHeight; y++)
        {
            Instantiate(
                wallPrefab,
                new Vector3(-roomWidth / 2, y - roomHeight / 2, 0),
                Quaternion.identity,
                transform
            );

            Instantiate(
                wallPrefab,
                new Vector3(roomWidth / 2, y - roomHeight / 2, 0),
                Quaternion.identity,
                transform
            );
        }

        // Spawn random obstacles inside the room.
        int spawnedCount = 0;

        // Limit the number of attempts so the loop cannot run forever.
        int maxAttempts = 100;

        while (spawnedCount < obstacleCount && maxAttempts > 0)
        {
            // Use integers so obstacles line up with the grid.
            int randomX = Random.Range(-roomWidth / 2 + 2, roomWidth / 2 - 1);
            int randomY = Random.Range(-roomHeight / 2 + 2, roomHeight / 2 - 1);

            Vector2 spawnPos = new Vector2(randomX, randomY);

            // Do not spawn obstacles too close to the player's starting point.
            if (Vector2.Distance(spawnPos, Vector2.zero) < 3f)
            {
                maxAttempts--;
                continue; // Try another random position.
            }

            // Spawn the obstacle as a child of this LevelGenerator object.
            Instantiate(obstaclePrefab, spawnPos, Quaternion.identity, transform);

            spawnedCount++;
            maxAttempts--;
        }
    }
}
