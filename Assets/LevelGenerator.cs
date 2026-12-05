using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Room Settings")]
    public GameObject wallPrefab;
    public int roomWidth = 15;
    public int roomHeight = 10;

    [Header("Obstacle Settings")]
    public GameObject obstaclePrefab;
    public int obstacleCount = 5;

    void Start()
    {
        GenerateRoom();
    }

    void GenerateRoom()
    {
        // top & bottom wall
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

        // right & left wall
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

        // obsatcle spawning
        int spawnedCount = 0;
        int maxAttempts = 100; // prevent ifinite loop , maximum try 100 times

        while (spawnedCount < obstacleCount && maxAttempts > 0)
        {
            // 核心修改1：使用整数，强制对齐网格
            int randomX = Random.Range(-roomWidth / 2 + 2, roomWidth / 2 - 1);
            int randomY = Random.Range(-roomHeight / 2 + 2, roomHeight / 2 - 1);

            Vector2 spawnPos = new Vector2(randomX, randomY);

            // 核心修改2：检查与玩家出生点(0,0)的距离
            // 如果距离太近（比如小于 3），就不在这里生成
            if (Vector2.Distance(spawnPos, Vector2.zero) < 3f)
            {
                maxAttempts--;
                continue; // 跳过这次循环，重新随机
            }

            // 生成障碍物，并把它作为 LevelGenerator 的子物体
            Instantiate(obstaclePrefab, spawnPos, Quaternion.identity, transform);

            spawnedCount++;
            maxAttempts--;
        }
    }
}
