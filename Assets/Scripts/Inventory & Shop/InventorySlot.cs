using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler // detects when we click something
{
    public ItemSO itemSO; // you need to reference the ItemSO class
    public int quantity;

    public Image itemImage; // update to the image
    public TMP_Text quantityText; // update to the quantity

    private InventoryManager inventoryManager;


    public void Start()
    {
        inventoryManager = GetComponentInParent<InventoryManager>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {Debug.Log("Clicked. Qty:" + quantity + " | Manager null : " + (inventoryManager == null));
        if (quantity > 0 && inventoryManager != null)
        {
            if (eventData.button ==
                PointerEventData.InputButton.Left) // if the button is equal to the clicker  ( left click)
            {
                inventoryManager.UseItem(this); //inventory manager reference --> we called in the inventory manager class with a reference variable adn now we use the reference variable to call the method
            }
        }
    }

    public void UpdateUI()
    {
        if (itemSO != null)
        {
            itemImage.sprite = itemSO.icon;
            itemImage.gameObject.SetActive(true);
            quantityText.text = quantity.ToString();
        }
        else
        {
            itemImage.gameObject.SetActive(false); // turn off image of the item
            quantityText.text = ""; // because there's nothing there

        }
    }

}





