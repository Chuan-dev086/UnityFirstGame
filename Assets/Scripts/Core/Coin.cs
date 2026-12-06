using UnityEngine;

// This script makes a coin move toward the player when close enough,
// then disappear when the player touches it.
public class Coin : MonoBehaviour
{
    [Header("Coin Settings")]
    // How much this coin is worth.
    public int coinValue = 1;

    // How close the player must be before the coin starts moving toward them.
    public float magnetRadius = 3f;

    // How fast the coin moves toward the player.
    public float magnetSpeed = 10f;

    // Reference to the player's position.
    private Transform player;

    // Becomes true once the player enters the magnet radius.
    private bool isMagnetized = false;

    void Start()
    {
        // Find the player object by its tag.
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        // Stop if no player was found.
        if (player == null)
            return;

        // Check the distance between the coin and the player.
        float distance = Vector2.Distance(transform.position, player.position);

        // Start attracting the coin when the player is close enough.
        if (distance <= magnetRadius)
        {
            isMagnetized = true;
        }

        // Move the coin toward the player after it has been magnetized.
        if (isMagnetized)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                magnetSpeed * Time.deltaTime
            );
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // If the player touches the coin, collect it.
        if (other.CompareTag("Player"))
        {
            // Add the coin's value to the player's stats if the PlayerStats component exists.
            other.GetComponent<PlayerStats>()?.AddCoins(coinValue);

            // Remove the coin from the scene.
            Destroy(gameObject);
        }
    }
}
