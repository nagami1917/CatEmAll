using UnityEngine;
public class HealingItem : Item
{
    [Header("Healing")]
    public int healAmount = 30;
    private PlayerHealth playerHealth;

    public override void UseItem()
    {
        if (playerHealth == null)
            playerHealth = Object.FindFirstObjectByType<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogWarning("[HealingItem] PlayerHealth not found!");
            return;
        }

        if (playerHealth.currentHP >= playerHealth.maxHP)
        {
            Debug.Log("[HealingItem] Already at full health!");
            return;
        }

        playerHealth.Heal(healAmount);
        RemoveFromStack(1);
        Debug.Log($"[HealingItem] Healed {healAmount} HP!");
    }
}