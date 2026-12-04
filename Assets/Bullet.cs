using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 15f; // the bullet speed
    public float lifeTime = 2f; // the lifespan of bullet, destroy after 2 seconds

    void Start()
    {
        Destroy(gameObject, lifeTime); // when game start will detroy itself after 2 seconds

        GetComponent<Rigidbody2D>().linearVelocity = transform.right * speed; // 【核心修改】：不用 transform.Translate 了，直接赋予刚体一个向前的物理速度
        // transform.right 就是物体现在的正前方（也就是指向鼠标的方向）
    }

    // the bouncing logic
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            return;

        if (other.CompareTag("Enemy"))
        {
            EnemyAI enemy = other.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(1);
            }
        }
        Destroy(gameObject);
    }
}
