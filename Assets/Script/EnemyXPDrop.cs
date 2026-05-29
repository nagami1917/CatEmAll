using UnityEngine;

/// <summary>
/// Attach this to each Enemy GameObject.
/// When the enemy dies, it calls GainXP on the player.
/// Hook this into wherever your enemy currently dies (e.g. TakeDamage / Die method).
/// </summary>
public class EnemyXPDrop : MonoBehaviour
{
    [Header("XP Reward")]
    [SerializeField] private float xpReward = 25f;
    [SerializeField] private bool scaleWithPlayerLevel = true; // optional: give slightly more XP at higher levels

    private static PlayerLevelSystem playerLevelSystem;

    private void Awake()
    {
        // Cache the reference once (static so all enemies share it)
        if (playerLevelSystem == null)
            playerLevelSystem = Object.FindFirstObjectByType<PlayerLevelSystem>();
    }

    /// <summary>
    /// Call this from your existing enemy Die() or death method.
    /// Example: GetComponent<EnemyXPDrop>().DropXP();
    /// </summary>
    public void DropXP()
    {
        if (playerLevelSystem == null)
        {
            Debug.LogWarning("[EnemyXPDrop] PlayerLevelSystem not found in scene!");
            return;
        }

        float finalXP = xpReward;

        // Optional: scale reward slightly so high-level players still find weaker
        // enemies worth killing (gives at least 50% of base reward)
        if (scaleWithPlayerLevel)
        {
            int playerLevel = playerLevelSystem.CurrentLevel;
            // Reduce XP for enemies much weaker than player
            // (you can remove this if you want flat XP always)
            finalXP = Mathf.Max(xpReward * 0.5f, xpReward);
        }

        playerLevelSystem.GainXP(finalXP);
        Debug.Log($"[EnemyXPDrop] {gameObject.name} dropped {finalXP} XP");
    }

    // ── If your enemy already has a Die() method, add one line ──
    // Example — find your enemy health/death script and add:
    //
    //   private EnemyXPDrop xpDrop;
    //
    //   void Start() {
    //       xpDrop = GetComponent<EnemyXPDrop>();
    //   }
    //
    //   void Die() {
    //       xpDrop?.DropXP();   // ← add this line
    //       Destroy(gameObject);
    //   }
}