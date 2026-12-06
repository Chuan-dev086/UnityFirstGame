using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 7f;
    public float damage = 10f;
    public float lifeTime = 3f;

    void Start()
    {
        // Auto-destroy bullet after lifetime expires
        Destroy(gameObject, lifeTime);

        // Propel bullet forward along its local right axis
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore collisions with enemies
        if (other.CompareTag("Enemy"))
            return;

        // Deal damage to player and destroy bullet on hit
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }

        // Destroy bullet when hitting walls or untagged obstacles
        if (other.CompareTag("Untagged") || other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
