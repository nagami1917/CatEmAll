using UnityEngine;
public class EnemyHealth : MonoBehaviour
{
    public int health = 5;
    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Enemy HP: " + health);
        if (health <= 0)
        {
            Debug.Log("Enemy died, dropping XP");  // ADD THIS
            GetComponent<EnemyXPDrop>()?.DropXP();
            Destroy(gameObject);
        }
    }
}