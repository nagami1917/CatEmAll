using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    // ─── FSM States ───────────────────────────────────────────────
    public enum EnemyState { Chase, Attack, Dodge, Retreat, Dead }
    public EnemyState currentState = EnemyState.Chase;

    // ─── HP Tiers ─────────────────────────────────────────────────
    enum HPState { High, Medium, Low }

    HPState GetHPState()
    {
        float pct = (float)currentHealth / maxHealth;
        if (pct > 0.65f) return HPState.High;
        if (pct > 0.30f) return HPState.Medium;
        return HPState.Low;
    }

    // ─── References ───────────────────────────────────────────────
    private Transform player;
    private PlayerHealth playerHealth;
    private Rigidbody2D rb;

    // ─── Stats ────────────────────────────────────────────────────
    public float moveSpeed = 3f;
    public float attackRange = 1.5f;
    public float chaseRange = 5f;
    public float dodgeSpeed = 6f;
    public float dodgeDuration = 0.3f;
    public float bulletDetectRange = 4f;
    public int maxHealth = 5;
    private int currentHealth;

    // ─── Attack ───────────────────────────────────────────────────
    private float attackCooldown = 1f;
    private float lastAttackTime = 0f;

    // ─── Dodge ────────────────────────────────────────────────────
    private bool isDodging = false;
    private float dodgeTimer = 0f;
    private Vector2 dodgeDir = Vector2.zero;
    private float dodgeCooldown = 2f;
    private float lastDodgeTime = -999f;

    // ─── Patrol ───────────────────────────────────────────────────
    public float patrolRadius = 3f;
    public float patrolWaitTime = 2f;
    private Vector2 patrolTarget;
    private float patrolTimer = 0f;
    private bool hasPatrolTarget = false;

    // ─── Q-Learning ───────────────────────────────────────────────
    // 6 states: Far/Near × High/Medium/Low HP
    // 4 actions: 0=Chase  1=Attack  2=Dodge  3=Retreat
    private float[,] qTable = new float[6, 4];

    private float learningRate = 0.1f;
    private float discountFactor = 0.9f;
    private float epsilon = 0.3f;

    private int lastState = 0;
    private int lastAction = 0;

    // ─────────────────────────────────────────────────────────────
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        patrolTimer = patrolWaitTime;
    }

    void Update()
    {
        if (player == null)
        {
            GameObject obj = GameObject.FindWithTag("Player");
            if (obj == null) return;
            player = obj.transform;
            playerHealth = obj.GetComponent<PlayerHealth>();
        }

        if (currentState == EnemyState.Dead) return;

        // ── Finish active dodge first ─────────────────────────────
        if (isDodging)
        {
            RunDodge();
            return;
        }

        // ── Patrol if player out of range ─────────────────────────
        if (!CanSeePlayer())
        {
            Patrol();
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);
        HPState hp = GetHPState();
        int state = GetState(dist, hp);
        int action;

        // ── Reactive bullet dodge ─────────────────────────────────
        if (IsBulletNearby() && Time.time >= lastDodgeTime + dodgeCooldown)
        {
            TriggerDodge();
            qTable[lastState, lastAction] += 8f;
            return;
        }

        // ── FSM: behavior range locked by HP tier ─────────────────
        switch (hp)
        {
            case HPState.High:
                action = ChooseAction(state, 0, 1);
                break;

            case HPState.Medium:
                action = ChooseAction(state, 0, 2);
                break;

            default: // Low
                action = ChooseAction(state, 2, 3);
                break;
        }

        ApplyAction(action, dist, hp);

        // ── Reward ────────────────────────────────────────────────
        float reward = GetReward(action, dist, hp);

        // ── Q Update ──────────────────────────────────────────────
        float dist2 = Vector2.Distance(transform.position, player.position);
        int nextState = GetState(dist2, GetHPState());
        float maxNextQ = GetMaxQ(nextState);
        float oldQ = qTable[lastState, lastAction];

        qTable[lastState, lastAction] = oldQ + learningRate *
            (reward + discountFactor * maxNextQ - oldQ);

        lastState = state;
        lastAction = action;
    }

    // ─── Patrol ───────────────────────────────────────────────────
    void Patrol()
    {
        currentState = EnemyState.Chase;

        if (!hasPatrolTarget)
        {
            patrolTimer -= Time.deltaTime;
            rb.linearVelocity = Vector2.zero;

            if (patrolTimer <= 0f)
            {
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                patrolTarget = (Vector2)transform.position + randomDir * patrolRadius;
                hasPatrolTarget = true;
            }
            return;
        }

        // Move toward patrol target at half speed
        Vector2 dir = (patrolTarget - (Vector2)transform.position).normalized;
        float dist = Vector2.Distance(transform.position, patrolTarget);
        rb.linearVelocity = dir * (moveSpeed * 0.5f);

        // Reached target — wait then pick a new one
        if (dist < 0.2f)
        {
            hasPatrolTarget = false;
            patrolTimer = patrolWaitTime;
        }
    }

    // ─── Line of Sight + Range Check ──────────────────────────────
    bool CanSeePlayer()
    {
        float dist = Vector2.Distance(transform.position, player.position);
        if (dist > chaseRange) return false;

        Vector2 dirToPlayer = (player.position - transform.position).normalized;
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            dirToPlayer,
            chaseRange,
            LayerMask.GetMask("Wall")
        );

        if (hit.collider != null) return false;

        return true;
    }

    // ─── Bullet Detection ─────────────────────────────────────────
    bool IsBulletNearby()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            bulletDetectRange
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Bullet"))
                return true;
        }
        return false;
    }

    // ─── Trigger Dodge ────────────────────────────────────────────
    void TriggerDodge()
    {
        currentState = EnemyState.Dodge;
        isDodging = true;
        dodgeTimer = dodgeDuration;
        lastDodgeTime = Time.time;

        Vector2 toPlayer = (player.position - transform.position).normalized;
        dodgeDir = new Vector2(-toPlayer.y, toPlayer.x);
        if (Random.value > 0.5f) dodgeDir = -dodgeDir;
    }

    // ─── Run Active Dodge ─────────────────────────────────────────
    void RunDodge()
    {
        dodgeTimer -= Time.deltaTime;
        rb.linearVelocity = dodgeDir * dodgeSpeed;

        if (dodgeTimer <= 0f)
        {
            isDodging = false;
            rb.linearVelocity = Vector2.zero;
        }
    }

    // ─── Get State Index ──────────────────────────────────────────
    int GetState(float dist, HPState hp)
    {
        bool near = dist <= attackRange;
        if (hp == HPState.High && !near) return 0;
        if (hp == HPState.High && near) return 1;
        if (hp == HPState.Medium && !near) return 2;
        if (hp == HPState.Medium && near) return 3;
        if (hp == HPState.Low && !near) return 4;
        return 5;
    }

    // ─── Choose Action (bounded epsilon-greedy) ───────────────────
    int ChooseAction(int state, int minAction, int maxAction)
    {
        if (Random.value < epsilon)
            return Random.Range(minAction, maxAction + 1);

        int best = minAction;
        float bestVal = qTable[state, minAction];

        for (int i = minAction + 1; i <= maxAction; i++)
        {
            if (qTable[state, i] > bestVal)
            {
                bestVal = qTable[state, i];
                best = i;
            }
        }
        return best;
    }

    // ─── Apply Action → FSM ───────────────────────────────────────
    void ApplyAction(int action, float dist, HPState hp)
    {
        switch (action)
        {
            case 0: // Chase
                currentState = EnemyState.Chase;
                Vector2 dir = (player.position - transform.position).normalized;
                rb.linearVelocity = dir * moveSpeed;
                break;

            case 1: // Attack
                currentState = EnemyState.Attack;
                rb.linearVelocity = Vector2.zero;
                if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldown)
                {
                    lastAttackTime = Time.time;
                    if (playerHealth != null)
                        playerHealth.TakeDamage(10);
                }
                break;

            case 2: // Dodge
                if (Time.time >= lastDodgeTime + dodgeCooldown)
                {
                    TriggerDodge();
                }
                else
                {
                    currentState = EnemyState.Retreat;
                    Vector2 away = (transform.position - player.position).normalized;
                    rb.linearVelocity = away * moveSpeed;
                }
                break;

            case 3: // Retreat
                currentState = EnemyState.Retreat;
                Vector2 runDir = (transform.position - player.position).normalized;
                rb.linearVelocity = runDir * moveSpeed;
                break;
        }
    }

    // ─── Reward Signal ────────────────────────────────────────────
    float GetReward(int action, float dist, HPState hp)
    {
        float reward = 0f;

        switch (action)
        {
            case 0: // Chase
                reward += dist > attackRange ? 1f : -1f;
                break;

            case 1: // Attack
                reward += dist <= attackRange ? 10f : -5f;
                if (hp == HPState.Low) reward -= 8f;
                break;

            case 2: // Dodge
                reward += hp != HPState.High ? 8f : -3f;
                break;

            case 3: // Retreat
                reward += hp != HPState.High ? 5f : -2f;
                break;
        }

        return reward;
    }

    // ─── Max Q helper ─────────────────────────────────────────────
    float GetMaxQ(int state)
    {
        float max = qTable[state, 0];
        for (int i = 1; i < 4; i++)
            if (qTable[state, i] > max) max = qTable[state, i];
        return max;
    }

    // ─── Take Damage ──────────────────────────────────────────────
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        qTable[lastState, lastAction] -= 5f;

        if (currentHealth <= 0)
        {
            currentState = EnemyState.Dead;
            qTable[lastState, lastAction] -= 100f;
            GetComponent<EnemyXPDrop>()?.DropXP();
            CoinSystem.Instance?.AddCoins(2); // ADD THIS LINE
            gameObject.SetActive(false);
        }
    }
    // ─── Debug Gizmos ─────────────────────────────────────────────
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, bulletDetectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);
    }
}