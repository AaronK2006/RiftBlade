using UnityEngine;
using System.Collections;

public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] itemSlots;

    private void Start()
    {
        foreach (var slot in itemSlots)
            slot.UpdateUI();
    }

    private void OnEnable()
    {
        Loot.OnItemLooted += AddItem;
    }

    private void OnDisable()
    {
        Loot.OnItemLooted -= AddItem;
    }

    public void AddItem(ItemSO itemSO, int quantity)
    {
        // First: stack into an existing slot with the same item
        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == itemSO)
            {
                slot.quantity += quantity;
                slot.UpdateUI();
                return;
            }
        }
        // Then: fill the first empty slot
        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == null)
            {
                slot.itemSO = itemSO;
                slot.quantity = quantity;
                slot.UpdateUI();
                return;
            }
        }
    }

    public void UseItem(InventorySlot slot)
    {
        if (slot.itemSO == null || slot.quantity <= 0) return;

        Debug.Log("Using: " + slot.itemSO.itemName);

        PlayerHealth player = FindObjectOfType<PlayerHealth>();
        PlayerAttack attack = FindObjectOfType<PlayerAttack>();

        switch (slot.itemSO.itemType)
        {
            case ItemType.Consumable:
                if (player != null)
                    player.Heal(slot.itemSO.currentHealth);
                ConsumeSlot(slot);
                break;

            case ItemType.Armor:
                if (player != null)
                    player.IncreaseMaxHealth(slot.itemSO.maxHealth);
                ConsumeSlot(slot);
                break;

            case ItemType.Sword:
                if (attack != null)
                    attack.SetAttackDamage(attack.attackDamage + slot.itemSO.damage);
                ConsumeSlot(slot);
                break;

            case ItemType.StrengthPotion:
                if (attack != null)
                    StartCoroutine(TemporaryDamageBoost(attack, slot.itemSO.damage, slot.itemSO.duration));
                ConsumeSlot(slot);
                break;
           
        }
    }

    private void ConsumeSlot(InventorySlot slot)
    {
        slot.quantity--;
        if (slot.quantity <= 0)
            slot.itemSO = null;
        slot.UpdateUI();
    }

    private IEnumerator TemporaryDamageBoost(PlayerAttack attack, int bonusDamage, float duration)
    {
        attack.SetAttackDamage(attack.attackDamage + bonusDamage);
        yield return new WaitForSeconds(duration);
        attack.SetAttackDamage(attack.attackDamage - bonusDamage);
    }
}