using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletForce = 15f;
    public float fireRate = 0.2f;
    private float nextFireTime;

    [Header("Q Skill - Rapid Fire")]
    public float skillDuration = 5f;
    public float skillCooldown = 10f;
    public float skillBulletForce = 35f;
    public float skillFireRate = 0.05f;

    [Header("Skill Effect")]
    public GameObject rapidFireEffect;  // drag RapidFireEffect here

    private bool skillActive = false;
    private float skillEndTime = 0f;
    private float skillCooldownEndTime = 0f;
    private float currentBulletForce;
    private float currentFireRate;

    private Animator animator;

    void Start()
    {
        currentBulletForce = bulletForce;
        currentFireRate = fireRate;
        animator = GetComponent<Animator>();

        // Make sure effect is hidden at start
        if (rapidFireEffect != null)
            rapidFireEffect.SetActive(false);
    }

    void Update()
    {
        HandleSkill();
        Aim();
        Shoot();
    }

    void HandleSkill()
    {
        // Press Q to activate
        if (Input.GetKeyDown(KeyCode.Q) && Time.time >= skillCooldownEndTime && !skillActive)
        {
            ActivateSkill();
        }

        // Check if skill is over
        if (skillActive && Time.time >= skillEndTime)
        {
            DeactivateSkill();
        }
    }

    void ActivateSkill()
    {
        skillActive = true;
        skillEndTime = Time.time + skillDuration;
        skillCooldownEndTime = Time.time + skillDuration + skillCooldown;
        currentBulletForce = skillBulletForce;
        currentFireRate = skillFireRate;

        Debug.Log("rapidFireEffect is: " + (rapidFireEffect == null ? "NULL" : "assigned")); // ADD THIS

        if (rapidFireEffect != null)
            rapidFireEffect.SetActive(true);

        if (animator != null)
            animator.SetBool("RapidFire", true);

        Debug.Log("[Skill] Rapid Fire ACTIVATED!");
    }
    void DeactivateSkill()
    {
        skillActive = false;

        currentBulletForce = bulletForce;
        currentFireRate = fireRate;

        // Hide effect
        if (rapidFireEffect != null)
            rapidFireEffect.SetActive(false);

        // Stop animation
        if (animator != null)
            animator.SetBool("RapidFire", false);

        Debug.Log("[Skill] Rapid Fire ended.");
    }

    void Aim()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePos - firePoint.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    void Shoot()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + currentFireRate;
            GameObject bullet = Instantiate(
                bulletPrefab,
                firePoint.position,
                firePoint.rotation
            );
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = firePoint.up * currentBulletForce;
            }
        }
    }

    public bool IsSkillActive() => skillActive;
    public float SkillCooldownRemaining() => Mathf.Max(0f, skillCooldownEndTime - Time.time);
    public float SkillTimeRemaining() => Mathf.Max(0f, skillEndTime - Time.time);
}