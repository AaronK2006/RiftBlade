using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
public class InventorySlot : MonoBehaviour
{
    public ItemSO itemSO; // you need to reference the ItemSO class
    public int quantity;

    public Image itemImage; // update to the image
    public TMP_Text quantityText; // update to the quantity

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





