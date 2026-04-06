using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{

    public InventorySlot[] itemSlots; // we're making an array for the item slots

    //the [] makes this inot a dropdown menu that can hold ALL OUR SLOTS
    private void Start()
    {
        Debug.Log("Inventory Manager start ran");
        foreach (var slot in itemSlots)
        {
            slot.UpdateUI();
        }
    }
    private void OnEnable() // subscribe and let the loot know we're listening
    {
        Debug.Log("Inventory Manager subscribed");
        Loot.OnItemLooted += AddItem; // lets 
    }

    private void OnDisable() // Unsubscribe when it isn't enabled
    {
        Loot.OnItemLooted -= AddItem;
    }

    public void AddItem(ItemSO itemSO, int quantity)
    {
        Debug.Log("AddItem Called");
        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == null)
            {
                slot.itemSO = itemSO;
                slot.quantity = quantity;
                slot.UpdateUI();
                return; // ending the loop
            }
            else
            {
                
            }
        }
    }
    
    public void UseItem(InventorySlot slot)
    {
        if (slot.itemSO != null && slot.quantity >= 0)
        {
            Debug.Log("Attempting to use:" + slot.itemSO.itemName);
        }
    }
}



    
