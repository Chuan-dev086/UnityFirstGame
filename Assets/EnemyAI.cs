using UnityEngine;
using UnityEngine.UIElements;

// This script controls a simple 2D enemy that:
// 1. Finds the player when the game starts
// 2. Moves toward the player
// 3. Stops when it gets close
// 4. Attacks the player when close enough
// 5. Takes damage and dies when its health reaches zero
public class EnemyAI : MonoBehaviour
{
    [Header("Emeny Setting")]
    // How fast the enemy moves toward the player.
    public float moveSpeed = 2.5f;

    // How much health the enemy has.
    public float health = 3f;

    // The enemy stops moving when it is this close to the player.
    public float stopDistance = 0.8f;

    [Header("Attack Setting")]
    // How much damage the enemy deals to the player per attack.
    public float attackDamage = 10f;

    // How many seconds the enemy must wait between attacks.
    public float attackCooldown = 1f;

    // The next time the enemy is allowed to attack.
    // The enemy can attack again only when Time.time reaches this value.
    private float nextAttackTime = 0f;

    // A reference to the player's Transform, used to know where the player is.
    private Transform player;

    // A reference to the player's health script.
    // The enemy uses this to damage the player when it is close enough.
    private PlayerHealth playerHealth;

    // The Rigidbody2D lets us move the enemy using Unity's physics system.
    private Rigidbody2D rb;

    // Start() runs once before the first frame update.
    void Start()
    {
        // Get the Rigidbody2D component attached to this enemy.
        rb = GetComponent<Rigidbody2D>();

        // Find the GameObject that has the "Player" tag.
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        // If a player object was found, save its Transform and PlayerHealth component.
        if (playerObj != null)
        {
            // Store the player's position so the enemy knows where to move.
            player = playerObj.transform;

            // Get the PlayerHealth script from the player.
            // This lets the enemy call TakeDamage() on the player later.
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    // FixedUpdate() runs at a fixed rate and is used for physics movement.
    void FixedUpdate()
    {
        // Only move or attack if we successfully found the player.
        if (player != null)
        {
            // Calculate how far the enemy is from the player.
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            // If the player is farther away than the stop distance,
            // the enemy should move toward the player.
            if (distanceToPlayer > stopDistance)
            {
                // Find the direction from the enemy to the player.
                // normalized makes the direction vector have a length of 1.
                Vector2 direction = (player.position - transform.position).normalized;

                // Move the enemy toward the player at the set speed.
                rb.linearVelocity = direction * moveSpeed;

                // Calculate the angle needed to face the player.
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                // Rotate the enemy so it faces the direction it is moving.
                transform.rotation = Quaternion.Euler(0, 0, angle);
            }
            else
            {
                // The enemy is close enough, so stop moving.
                rb.linearVelocity = Vector2.zero;

                // Attack only if:
                // 1. Enough time has passed since the last attack.
                // 2. The player has a PlayerHealth component.
                if (Time.time >= nextAttackTime && playerHealth != null)
                {
                    // Damage the player.
                    playerHealth.TakeDamage(attackDamage);

                    // Set the next time the enemy is allowed to attack.
                    // For example, if attackCooldown is 1 second,
                    // the enemy cannot attack again for 1 second.
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
        }
    }

    // This method can be called by another script to damage the enemy.
    public void TakeDamage(float damage)
    {
        // Reduce the enemy's health by the amount of damage received.
        health -= damage;

        // Print the remaining health to the Unity Console for debugging.
        Debug.Log("Enemy took damage! Remaining HP:" + health);

        // If health is zero or below, the enemy should die.
        if (health <= 0)
        {
            Die();
        }
    }

    // This method handles the enemy's death.
    void Die()
    {
        // Print a message to the Console for debugging.
        Debug.Log("Enemy Die!");

        // Remove the enemy from the scene.
        Destroy(gameObject);
    }
}
