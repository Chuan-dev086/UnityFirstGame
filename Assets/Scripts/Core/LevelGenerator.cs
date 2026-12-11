using System.Collections.Generic; // Required for HashSet.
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

    // Half size in whole tiles. Walls sit at x = -HalfWidth and +HalfWidth (same for y),
    // so the room is always symmetric around (0,0). With an even width the room
    // ends up one tile wider (e.g. 16 -> 17 tiles), because it needs a center tile.
    public int HalfWidth => roomWidth / 2;
    public int HalfHeight => roomHeight / 2;

    // Floor area inside the walls.
    // ponytail: assumes 1x1 wall tiles centered on whole numbers; add a tileSize field if that changes.
    // Use this for spawning things inside the room.
    public Vector2 InnerMin { get; private set; }
    public Vector2 InnerMax { get; private set; }

    // Full room including the walls. Use this for the camera.
    public Vector2 OuterMin { get; private set; }
    public Vector2 OuterMax { get; private set; }

    void Awake()
    {
        // Calculated in Awake so other scripts can read the bounds in their Start().
        InnerMin = new Vector2(-HalfWidth + 0.5f, -HalfHeight + 0.5f);
        InnerMax = new Vector2(HalfWidth - 0.5f, HalfHeight - 0.5f);
        OuterMin = new Vector2(-HalfWidth - 0.5f, -HalfHeight - 0.5f);
        OuterMax = new Vector2(HalfWidth + 0.5f, HalfHeight + 0.5f);
    }

    void Start()
    {
        // Generate the room when the game starts.
        GenerateRoom();
    }

    void GenerateRoom()
    {
        // Create the top and bottom walls (including the 4 corners).
        for (int x = -HalfWidth; x <= HalfWidth; x++)
        {
            Instantiate(wallPrefab, new Vector3(x, -HalfHeight, 0), Quaternion.identity, transform);
            Instantiate(wallPrefab, new Vector3(x, HalfHeight, 0), Quaternion.identity, transform);
        }

        // Create the left and right walls.
        // Skips the top and bottom rows because the corners are already placed above.
        for (int y = -HalfHeight + 1; y < HalfHeight; y++)
        {
            Instantiate(wallPrefab, new Vector3(-HalfWidth, y, 0), Quaternion.identity, transform);
            Instantiate(wallPrefab, new Vector3(HalfWidth, y, 0), Quaternion.identity, transform);
        }

        // Grid cells that already have an obstacle, so two never stack on the same tile.
        HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();

        // Spawn random obstacles inside the room.
        int spawnedCount = 0;

        // Limit the number of attempts so the loop cannot run forever.
        int maxAttempts = 100;

        while (spawnedCount < obstacleCount && maxAttempts > 0)
        {
            // Use integers so obstacles line up with the grid.
            int randomX = Random.Range(-HalfWidth + 2, HalfWidth - 1);
            int randomY = Random.Range(-HalfHeight + 2, HalfHeight - 1);

            Vector2 spawnPos = new Vector2(randomX, randomY);

            // Do not spawn obstacles too close to the player's starting point,
            // or on a tile that already has an obstacle.
            if (Vector2.Distance(spawnPos, Vector2.zero) < 3f
                || !occupied.Add(new Vector2Int(randomX, randomY)))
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
