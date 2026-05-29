using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 10;

    public float attackCooldown = 1f;

    private float nextAttackTime;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time >= nextAttackTime)
            {
                nextAttackTime =
                    Time.time + attackCooldown;

                PlayerHealth player =
                    collision.gameObject.GetComponent<PlayerHealth>();

                if (player != null)
                {
                    player.TakeDamage(damage);
                }
            }
        }
    }
}