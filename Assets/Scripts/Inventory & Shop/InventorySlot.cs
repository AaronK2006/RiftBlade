using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public ItemSO itemSO;
    public int quantity;

    public Image itemImage;
    public TMP_Text quantityText;

    private InventoryManager inventoryManager;

    void Start()
    {
        // search all parents up the chain for InventoryManager
        inventoryManager = GetComponentInParent<InventoryManager>(true);

        if (inventoryManager == null)
            Debug.LogError("InventoryManager not found for slot: " + gameObject.name);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (quantity <= 0 || inventoryManager == null || itemSO == null) return;

        // Equipment items are permanent — block click
        if (itemSO.itemType == ItemType.Armor || itemSO.itemType == ItemType.Sword) return;

        inventoryManager.UseItem(this);
    }

    public void UpdateUI()
    {
        if (itemSO != null)
        {
            itemImage.sprite = itemSO.icon;
            itemImage.gameObject.SetActive(true);
            bool isEquipment = itemSO.itemType == ItemType.Armor || itemSO.itemType == ItemType.Sword;
            quantityText.text = isEquipment ? "" : quantity.ToString();
        }
        else
        {
            itemImage.gameObject.SetActive(false);
            quantityText.text = "";
        }
    }
}