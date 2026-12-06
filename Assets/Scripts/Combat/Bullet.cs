using UnityEngine;

// This script controls a bullet.
// The bullet moves forward, damages enemies, and destroys itself after some time.
public class Bullet : MonoBehaviour
{
    // How fast the bullet moves.
    public float speed = 15f;

    // How long the bullet exists before it is automatically destroyed.
    public float lifeTime = 2f;

    void Start()
    {
        // Schedule this bullet to be destroyed after 'lifeTime' seconds.
        Destroy(gameObject, lifeTime);

        // Give the bullet's Rigidbody2D a velocity so it moves forward using physics.
        // transform.right points along the bullet's local right direction.
        // Because the bullet is spawned with the player's rotation,
        // this makes the bullet travel in the direction the player is facing.
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * speed;
    }

    // This runs when the bullet enters another collider set as a trigger.
    // It is not bouncing logic. It handles hitting the player, enemies, or other objects.
    void OnTriggerEnter2D(Collider2D other)
    {
        // If the bullet touches the player, ignore it.
        // The bullet does not get destroyed and does not damage the player.
        if (other.CompareTag("Player"))
            return;

        // Check if the collided object is an enemy
        if (other.CompareTag("Enemy"))
        {
            // Apply damage and knockback if it's a melee enemy
            EnemyAI meleeEnemy = other.GetComponent<EnemyAI>();
            if (meleeEnemy != null)
            {
                meleeEnemy.TakeDamage(1, transform.right);
            }

            // Apply damage and knockback if it's a ranged enemy
            EnemyRangedAI rangedEnemy = other.GetComponent<EnemyRangedAI>();
            if (rangedEnemy != null)
            {
                rangedEnemy.TakeDamage(1, transform.right);
            }
        }

        // Destroy the bullet after hitting anything that is not the player.
        Destroy(gameObject);
    }
}
