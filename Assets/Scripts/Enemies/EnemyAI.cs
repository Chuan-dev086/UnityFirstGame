using System.Collections; // Required for IEnumerator and coroutines.
using UnityEngine;

// This script controls a simple 2D enemy that:
// 1. Finds the player when the game starts
// 2. Moves toward the player
// 3. Stops and attacks when close enough
// 4. Gets knocked back and flashes red when damaged
// 5. Dies when its health reaches zero
public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Settings")]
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
    private float nextAttackTime = 0f;

    // The coin prefab that will be spawned when this enemy dies.
    public GameObject coinPrefab;

    // A reference to the player's Transform.
    private Transform player;

    // A reference to the player's health script.
    private PlayerHealth playerHealth;

    // The Rigidbody2D used for movement.
    private Rigidbody2D rb;

    // Used to change the enemy's color when it is hit.
    private SpriteRenderer spriteRenderer;

    // The enemy's normal color, saved so it can be restored after flashing.
    private Color originalColor;

    [Header("Hit Feedback Settings")]
    // Speed applied when knocked back by a bullet.
    public float knockbackForce = 5f;

    // How long the knockback lasts in seconds.
    public float knockbackDuration = 0.15f;

    // How long the red hit flash lasts in seconds.
    public float flashDuration = 0.1f;

    // Event invoked when this enemy dies so spawners can track remaining enemies without scene lookups.
    public event System.Action OnDied;

    // How much longer the enemy should be knocked back.
    // When this is greater than 0, normal movement is temporarily disabled.
    private float knockbackTimer = 0f;

    // The direction the enemy is pushed when it gets hit.
    private Vector2 knockbackDir;

    // Prevents Die() and OnDied from running more than once when hit multiple times in one frame.
    private bool isDead = false;

    void Start()
    {
        // Get the Rigidbody2D component attached to this enemy.
        rb = GetComponent<Rigidbody2D>();

        // Get the SpriteRenderer so we can change the enemy's color.
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Save the enemy's original color before any flashing happens.
        originalColor = spriteRenderer.color;

        // Find the player in the scene.
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            // Save the player's position.
            player = playerObj.transform;

            // Get the player's health script so the enemy can damage the player.
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    void FixedUpdate()
    {
        // Stop moving if the player is missing or inactive (for example, after dying).
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // If the enemy is currently being knocked back...
        if (knockbackTimer > 0)
        {
            // Reduce the remaining knockback time.
            knockbackTimer -= Time.fixedDeltaTime;

            // Push the enemy backward.
            rb.linearVelocity = knockbackDir * knockbackForce;

            // Skip normal movement and attacking while knocked back.
            return;
        }

        // Calculate the distance between the enemy and the player.
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // If the player is far away, move toward the player.
        if (distanceToPlayer > stopDistance)
        {
            // Get the direction from the enemy to the player.
            Vector2 direction = (player.position - transform.position).normalized;

            // Move toward the player.
            rb.linearVelocity = direction * moveSpeed;

            // Rotate the enemy to face the player.
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            // The enemy is close enough, so stop moving.
            rb.linearVelocity = Vector2.zero;

            // Attack if the cooldown has finished and the player has health.
            if (Time.time >= nextAttackTime && playerHealth != null)
            {
                // Damage the player.
                playerHealth.TakeDamage(attackDamage);

                // Set when the enemy can attack again.
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    // This method is called when the enemy takes damage.
    // hitDirection is the direction the bullet was traveling.
    public void TakeDamage(float damage, Vector2 hitDirection)
    {
        if (isDead)
            return;

        // Reduce the enemy's health.
        health -= damage;

        // Save the direction the enemy should be pushed.
        knockbackDir = hitDirection;

        // Start a short knockback effect.
        knockbackTimer = knockbackDuration;

        // Start the red flash effect.
        StartCoroutine(FlashRed());

        // Print the remaining health for debugging.
        Debug.Log("Enemy took damage! Remaining HP:" + health);

        // If health is zero or below, the enemy dies.
        if (health <= 0)
        {
            Die();
        }
    }

    // This coroutine makes the enemy flash red briefly when hit.
    IEnumerator FlashRed()
    {
        // Change the enemy's color to red.
        spriteRenderer.color = Color.red;

        // Wait for flashDuration seconds.
        yield return new WaitForSeconds(flashDuration);

        // Restore the enemy's original color.
        spriteRenderer.color = originalColor;
    }

    // Handles what happens when the enemy dies.
    void Die()
    {
        if (isDead)
            return;
        isDead = true;

        // Drop a coin at the enemy's position if a coin prefab is assigned.
        if (coinPrefab != null)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }

        // Print a debug message.
        Debug.Log("Enemy Die!");

        // Notify listeners (e.g., EnemySpawner) that this enemy has died.
        OnDied?.Invoke();

        // Remove the enemy from the scene.
        Destroy(gameObject);
    }
}
