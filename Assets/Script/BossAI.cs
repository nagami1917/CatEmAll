using UnityEngine;
using System.Collections;

public class BossAI : MonoBehaviour
{
    public enum BossPhase { Phase1, Phase2 }
    public BossPhase currentPhase = BossPhase.Phase1;

    [Header("References")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Movement")]
    public float phase1MoveSpeed = 3f;
    public float phase2MoveSpeed = 6f;
    public float chargeSpeed = 12f;
    public float chargeDuration = 0.4f;
    public float chargeCooldown = 3f;

    [Header("Shooting")]
    public float phase1FireRate = 2f;
    public float phase2FireRate = 0.8f;
    public float bulletForce = 10f;
    public int bulletsPerShot = 1;
    public float spreadAngle = 15f;

    [Header("Attack")]
    public float attackRange = 1.5f;
    public int chargeDamage = 30;
    public int bulletDamage = 20;
    public float detectionRange = 15f;

    private Transform player;
    private PlayerHealth playerHealth;
    private BossHealth bossHealth;
    private Rigidbody2D rb;
    private Animator animator;

    private float nextFireTime = 0f;
    private float nextChargeTime = 0f;
    private bool isCharging = false;
    private Vector2 chargeDirection;
    private float chargeTimer = 0f;

    private float currentMoveSpeed;
    private float currentFireRate;

    // Track last direction for idle
    private string lastDirection = "Right";

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bossHealth = GetComponent<BossHealth>();
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }

        SetPhase(BossPhase.Phase1);
    }

    void Update()
    {
        if (bossHealth == null || bossHealth.IsDead()) return;
        if (player == null) return;

        // Check phase transition at 50% HP
        if (currentPhase == BossPhase.Phase1 && bossHealth.HPPercent() <= 0.5f)
        {
            SetPhase(BossPhase.Phase2);
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist > detectionRange)
        {
            rb.linearVelocity = Vector2.zero;
            PlayIdle();
            return;
        }

        if (isCharging)
        {
            RunCharge();
            UpdateAnimation();
            return;
        }

        // Face player
        FacePlayer();

        // Shoot
        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + currentFireRate;
            Shoot();
        }

        // Phase 2 — charge attack
        if (currentPhase == BossPhase.Phase2 && Time.time >= nextChargeTime)
        {
            StartCharge();
        }
        else
        {
            // Move toward player
            Vector2 dir = (player.position - transform.position).normalized;
            rb.linearVelocity = dir * currentMoveSpeed;
        }

        // Melee damage on close contact
        if (dist <= attackRange)
        {
            if (playerHealth != null)
                playerHealth.TakeDamage(chargeDamage);
        }

        UpdateAnimation();
    }

    void UpdateAnimation()
    {
        if (animator == null) return;

        Vector2 velocity = rb.linearVelocity;
        bool isMoving = velocity.magnitude > 0.1f;

        if (!isMoving)
        {
            PlayIdle();
            return;
        }

        // Determine direction
        float x = velocity.x;
        float y = velocity.y;

        if (Mathf.Abs(x) > Mathf.Abs(y))
        {
            if (x > 0)
            {
                lastDirection = "Right";
                animator.Play("BossWalkRight");
            }
            else
            {
                lastDirection = "Left";
                animator.Play("BossWalkLeft");
            }
        }
        else
        {
            if (y > 0)
            {
                lastDirection = "Up";
                animator.Play("BossWalkUp");
            }
            else
            {
                lastDirection = "Down";
                animator.Play("BossWalkDown");
            }
        }
    }

    void PlayIdle()
    {
        if (animator == null) return;

        // Play idle matching last movement direction
        switch (lastDirection)
        {
            case "Right": animator.Play("BossIdleRight"); break;
            case "Left": animator.Play("BossIdleLeft"); break;
            case "Up": animator.Play("BossIdleUp"); break;
            case "Down": animator.Play("BossIdleDown"); break;
        }
    }

    void SetPhase(BossPhase phase)
    {
        currentPhase = phase;

        if (phase == BossPhase.Phase1)
        {
            currentMoveSpeed = phase1MoveSpeed;
            currentFireRate = phase1FireRate;
            bulletsPerShot = 1;
            Debug.Log("[Boss] Phase 1!");
        }
        else
        {
            currentMoveSpeed = phase2MoveSpeed;
            currentFireRate = phase2FireRate;
            bulletsPerShot = 3;
            Debug.Log("[Boss] Phase 2 - ENRAGED!");
        }
    }

    void FacePlayer()
    {
        if (firePoint == null) return;
        Vector2 dir = (player.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        if (bulletsPerShot == 1)
        {
            FireBullet(firePoint.rotation);
        }
        else
        {
            for (int i = 0; i < bulletsPerShot; i++)
            {
                float offset = (i - bulletsPerShot / 2) * spreadAngle;
                Quaternion rot = firePoint.rotation * Quaternion.Euler(0, 0, offset);
                FireBullet(rot);
            }
        }
    }

    void FireBullet(Quaternion rotation)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, rotation);
        Rigidbody2D bRb = bullet.GetComponent<Rigidbody2D>();
        if (bRb != null)
            bRb.linearVelocity = rotation * Vector2.up * bulletForce;

        Bullet b = bullet.GetComponent<Bullet>();
        if (b != null)
            b.damage = bulletDamage;
    }

    void StartCharge()
    {
        isCharging = true;
        chargeTimer = chargeDuration;
        nextChargeTime = Time.time + chargeCooldown;
        chargeDirection = (player.position - transform.position).normalized;
        Debug.Log("[Boss] Charging!");
    }

    void RunCharge()
    {
        chargeTimer -= Time.deltaTime;
        rb.linearVelocity = chargeDirection * chargeSpeed;

        if (chargeTimer <= 0f)
        {
            isCharging = false;
            rb.linearVelocity = Vector2.zero;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (playerHealth != null)
                playerHealth.TakeDamage(chargeDamage);
        }
    }

    bool HasParameter(string paramName, Animator anim)
    {
        foreach (AnimatorControllerParameter param in anim.parameters)
            if (param.name == paramName) return true;
        return false;
    }
}