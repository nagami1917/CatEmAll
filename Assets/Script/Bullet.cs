using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;

    private Vector2 direction;

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
    }

    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Hit enemy
        if (other.CompareTag("Enemy"))
        {
            // Try EnemyAI first
            EnemyAI enemy = other.GetComponent<EnemyAI>();
            if (enemy != null)
                enemy.TakeDamage(damage);

            // Try BossHealth
            BossHealth boss = other.GetComponent<BossHealth>();
            if (boss != null)
                boss.TakeDamage(damage);

            Destroy(gameObject);
        }
        // Hit player (for boss bullets)
        if (other.CompareTag("Player"))
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null)
                ph.TakeDamage(damage);
            Destroy(gameObject);
        }
        // Hit wall or ground
        if (other.CompareTag("Ground") || other.CompareTag("Collision"))
        {
            Destroy(gameObject);
        }
    }
}