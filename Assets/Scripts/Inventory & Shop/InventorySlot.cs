using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public ItemSO itemSO;
    public int quantity;

    public Image itemImage;
    public TMP_Text quantityText;

    private InventoryManager inventoryManager;
    private Canvas _canvas;
    private GameObject _dragIcon;

    void Start()
    {
        inventoryManager = GetComponentInParent<InventoryManager>(true);
        _canvas = GetComponentInParent<Canvas>();

        if (inventoryManager == null)
            Debug.LogError("InventoryManager not found for slot: " + gameObject.name);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (quantity <= 0 || inventoryManager == null || itemSO == null) return;

        // Equipment stays in inventory — effect already applied on pickup
        if (itemSO.itemType == ItemType.Armor || itemSO.itemType == ItemType.Weapon) return;

        inventoryManager.UseItem(this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (itemSO == null || quantity <= 0 || _canvas == null) return;

        // Create a floating icon that follows the cursor
        _dragIcon = new GameObject("DragIcon");
        _dragIcon.transform.SetParent(_canvas.transform, false);
        _dragIcon.transform.SetAsLastSibling();

        var img = _dragIcon.AddComponent<Image>();
        img.sprite = itemSO.icon;
        img.raycastTarget = false;

        var rt = _dragIcon.GetComponent<RectTransform>();
        rt.sizeDelta = itemImage.rectTransform.sizeDelta;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_dragIcon == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvas.GetComponent<RectTransform>(),
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPos);

        _dragIcon.GetComponent<RectTransform>().localPosition = localPos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (_dragIcon != null)
        {
            Destroy(_dragIcon);
            _dragIcon = null;
        }

        if (itemSO == null) return;

        // Drop to world if released outside any inventory slot
        bool droppedOnInventory = eventData.pointerEnter != null &&
                                  eventData.pointerEnter.GetComponentInParent<InventoryManager>() != null;

        if (!droppedOnInventory)
            inventoryManager.DropItem(this);
    }

    public void UpdateUI()
    {
        if (itemSO != null)
        {
            itemImage.sprite = itemSO.icon;
            itemImage.gameObject.SetActive(true);
            bool isEquipment = itemSO.itemType == ItemType.Armor || itemSO.itemType == ItemType.Weapon;
            quantityText.text = isEquipment ? "" : quantity.ToString();
        }
        else
        {
            itemImage.gameObject.SetActive(false);
            quantityText.text = "";
        }
    }
}
