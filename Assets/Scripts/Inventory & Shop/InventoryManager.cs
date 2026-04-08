using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] itemSlots;
    [SerializeField] private GameObject lootPrefab;

    private StatModifier statModifier;
    private ChangePlayerUI playerVisuals;

    private void Start()
    {
        statModifier  = FindObjectOfType<StatModifier>();
        playerVisuals = FindObjectOfType<ChangePlayerUI>();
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
        bool isEquipment = itemSO.itemType == ItemType.Armor || itemSO.itemType == ItemType.Weapon;

        if (isEquipment)
        {
            // Apply effect immediately, place in first empty slot, never stack
            statModifier.Apply(itemSO);
            if (itemSO.itemType == ItemType.Armor)
                playerVisuals?.ApplyVisual(itemSO.visualLayerIndex);
            foreach (var slot in itemSlots)
            {
                if (slot.itemSO == null)
                {
                    slot.itemSO = itemSO;
                    slot.quantity = 1;
                    slot.UpdateUI();
                    return;
                }
            }
            return;
        }

        // Stack into existing slots up to maxStackSize
        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == itemSO && slot.quantity < itemSO.maxStackSize)
            {
                int space = itemSO.maxStackSize - slot.quantity;
                int toAdd = Mathf.Min(quantity, space);
                slot.quantity += toAdd;
                slot.UpdateUI();
                quantity -= toAdd;
                if (quantity <= 0) return;
            }
        }

        // Spill remaining into empty slots
        foreach (var slot in itemSlots)
        {
            if (quantity <= 0) return;
            if (slot.itemSO == null)
            {
                int toAdd = Mathf.Min(quantity, itemSO.maxStackSize);
                slot.itemSO = itemSO;
                slot.quantity = toAdd;
                slot.UpdateUI();
                quantity -= toAdd;
            }
        }
    }

    public void UseItem(InventorySlot slot)
    {
        if (slot.itemSO == null || slot.quantity <= 0) return;
        if (slot.itemSO.itemType == ItemType.Shard || slot.itemSO.itemType == ItemType.Gold) return;

        statModifier.Apply(slot.itemSO);
        ConsumeSlot(slot);
    }

    public void DropItem(InventorySlot slot)
    {
        if (slot.itemSO == null || slot.quantity <= 0 || lootPrefab == null) return;

        PlayerMovement player = FindObjectOfType<PlayerMovement>();
        Vector3 dropPos = player != null ? player.transform.position + Vector3.right : Vector3.zero;

        GameObject dropped = Instantiate(lootPrefab, dropPos, Quaternion.identity);
        Loot loot = dropped.GetComponent<Loot>();
        loot.itemSO = slot.itemSO;
        loot.quantity = 1;
        loot.sr.sprite = slot.itemSO.icon;

        slot.quantity--;
        if (slot.quantity <= 0) slot.itemSO = null;
        slot.UpdateUI();
    }

    private void ConsumeSlot(InventorySlot slot)
    {
        slot.quantity--;
        if (slot.quantity <= 0)
            slot.itemSO = null;
        slot.UpdateUI();
    }
}
