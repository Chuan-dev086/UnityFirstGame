using UnityEngine;

// This script keeps track of the player's health.
// Other scripts can call TakeDamage() to hurt the player.
public class PlayerHealth : MonoBehaviour
{
    [Header("HP Settings")]
    // The maximum health the player can have.
    public float maxHealth = 100f;

    // The player's current health.
    // This is private so other scripts cannot change it directly.
    private float currentHealth;

    // Start() runs once when the game starts.
    void Start()
    {
        // At the beginning, the player has full health.
        currentHealth = maxHealth;
    }

    // This method is public, so other scripts can call it.
    // "damageAmount" is how much health the player should lose.
    public void TakeDamage(float damageAmount)
    {
        // Subtract the damage from the player's current health.
        currentHealth -= damageAmount;

        // Print the remaining health to the Unity Console.
        // This is useful for testing and debugging.
        Debug.Log("Player hit ! HP:" + currentHealth);

        // If health reaches zero or below, the player dies.
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // This method handles what happens when the player dies.
    void Die()
    {
        // Print a message to the Console to show the game is over.
        Debug.Log("Player Die! Game Over!");

        // Hide and disable the player GameObject.
        // This also stops its scripts and collisions from running.
        gameObject.SetActive(false);
    }
}
