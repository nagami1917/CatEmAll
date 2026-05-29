using UnityEngine;

public class EnemyFSM : MonoBehaviour
{
    // =========================
    // STATES
    // =========================
    public enum EnemyState
    {
        Chase,
        Attack,
        Dead
    }

    [Header("State")]
    public EnemyState currentState;

    // =========================
    // MOVEMENT
    // =========================
    [Header("Movement")]
    public float moveSpeed = 2f;

    // =========================
    // ATTACK
    // =========================
    [Header("Attack")]
    public int damage = 10;

    public float attackRange = 1.5f;

    public float attackCooldown = 1f;

    private float nextAttackTime;

    // =========================
    // HEALTH
    // =========================
    [Header("Health")]
    public int maxHealth = 5;

    private int currentHealth;

    // =========================
    // REFERENCES
    // =========================
    private Transform player;

    private Animator anim;

    // =========================
    // START
    // =========================
    void Start()
    {
        player =
            GameObject.FindGameObjectWithTag("Player").transform;

        anim = GetComponent<Animator>();

        currentHealth = maxHealth;

        currentState = EnemyState.Chase;
    }

    // =========================
    // UPDATE
    // =========================
    void Update()
    {
        switch (currentState)
        {
            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;

            case EnemyState.Dead:
                Dead();
                break;
        }
    }

    // =========================
    // CHASE
    // =========================
    void Chase()
    {
        if (player == null) return;

        anim.SetBool("isMoving", true);

        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );

        float distance =
            Vector2.Distance(
                transform.position,
                player.position
            );

        if (distance <= attackRange)
        {
            currentState = EnemyState.Attack;
        }
    }

    // =========================
    // ATTACK
    // =========================
    void Attack()
    {
        if (player == null) return;

        anim.SetBool("isMoving", false);

        float distance =
            Vector2.Distance(
                transform.position,
                player.position
            );

        // Go back to chase if player far
        if (distance > attackRange)
        {
            currentState = EnemyState.Chase;
            return;
        }

        // Attack cooldown
        if (Time.time >= nextAttackTime)
        {
            nextAttackTime =
                Time.time + attackCooldown;

            PlayerHealth playerHealth =
                player.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }

    // =========================
    // TAKE DAMAGE
    // =========================
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        Debug.Log("Enemy HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentState = EnemyState.Dead;
        }
    }

    // =========================
    // DEAD
    // =========================
    void Dead()
    {
        Destroy(gameObject);
    }
}