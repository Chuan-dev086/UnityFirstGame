using System.Collections;
using UnityEngine;

public class EnemyRangedAI : MonoBehaviour
{
    [Header("Mage Attributes")]
    public float moveSpeed = 2f;
    public float health = 3f;
    public float preferredDistance = 5f;
    public float retreatDistance = 3f;

    [Header("Open Fire Settings")]
    public GameObject bulletPrefab;
    public float fireRate = 2f;
    private float nextFireTime = 0f;

    private Transform player;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    public GameObject coinPrefab;

    private float knockbackTimer = 0f;
    private Vector2 knockbackDir;

    // Prevents Die() and OnDied from running more than once when hit multiple times in one frame.
    private bool isDead = false;

    void Start()
    {
        // Cache components and initial sprite color
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        // Locate player by tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        // Stop aiming and shooting once dead or when the player is missing/inactive (PlayerHealth uses SetActive(false)).
        if (isDead || player == null || !player.gameObject.activeInHierarchy)
            return;

        // Rotate to face the player
        Vector2 lookDir = player.position - transform.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Fire at fixed intervals
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        // Stop moving when the player is missing or inactive, same as EnemyAI.
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Apply knockback override if stunned
        if (knockbackTimer > 0)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = knockbackDir * 5f;
            return;
        }

        // Maintain optimal combat range (approach, retreat, or hold)
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        Vector2 direction = (player.position - transform.position).normalized;

        if (distanceToPlayer > preferredDistance)
        {
            rb.linearVelocity = direction * moveSpeed;
        }
        else if (distanceToPlayer < retreatDistance)
        {
            rb.linearVelocity = -direction * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void Shoot()
    {
        // Spawn bullet facing current rotation
        if (bulletPrefab != null)
        {
            Instantiate(bulletPrefab, transform.position, transform.rotation);
        }
    }

    public void TakeDamage(float damage, Vector2 hitDirection)
    {
        if (isDead)
            return;

        // Reduce health, trigger knockback and hit flash
        health -= damage;
        knockbackDir = hitDirection;
        knockbackTimer = 0.15f;
        StartCoroutine(FlashRed());

        if (health <= 0)
            Die();
    }

    IEnumerator FlashRed()
    {
        // Briefly tint sprite red for hit feedback
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }

    // Event invoked when this enemy dies so spawners can track remaining enemies without scene lookups.
    public event System.Action OnDied;

    void Die()
    {
        if (isDead)
            return;
        isDead = true;

        // Notify listeners (e.g., EnemySpawner) that this enemy has died.
        OnDied?.Invoke();

        if (coinPrefab != null)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
