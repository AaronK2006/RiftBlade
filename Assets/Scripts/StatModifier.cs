using System.Collections;
using UnityEngine;

// Central stat modifier — called by InventoryManager when any item is used
public class StatModifier : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerMovement playerMovement;

    // Called by InventoryManager for every usable item
    public void Apply(ItemSO item)
    {
        if (item.isTemporary)
            StartCoroutine(TemporaryBuff(item));
        else
            ApplyPermanent(item);
    }

    private void ApplyPermanent(ItemSO item)
    {
        if (item.currentHealth != 0) playerHealth.Heal(item.currentHealth);
        if (item.maxHealth != 0)     playerHealth.IncreaseMaxHealth(item.maxHealth);
        if (item.damage != 0)        playerAttack.SetAttackDamage(playerAttack.attackDamage + item.damage);
        if (item.speed != 0)         playerMovement.ModifySpeed(item.speed);
    }

    // Applies all stats, then reverts damage and speed after duration.
    // currentHealth (heal) and maxHealth changes are intentionally not reverted.
    private IEnumerator TemporaryBuff(ItemSO item)
    {
        if (item.currentHealth != 0) playerHealth.Heal(item.currentHealth);
        if (item.maxHealth != 0)     playerHealth.IncreaseMaxHealth(item.maxHealth);
        if (item.damage != 0)        playerAttack.SetAttackDamage(playerAttack.attackDamage + item.damage);
        if (item.speed != 0)         playerMovement.ModifySpeed(item.speed);

        yield return new WaitForSeconds(item.duration);

        if (item.damage != 0) playerAttack.SetAttackDamage(playerAttack.attackDamage - item.damage);
        if (item.speed != 0)  playerMovement.ModifySpeed(-item.speed);
    }
}
