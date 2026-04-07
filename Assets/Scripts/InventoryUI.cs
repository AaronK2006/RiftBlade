using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    public bool isOpen = false;

    void Start()
    {
        inventoryPanel.SetActive(false);
    }

    void Update()
    {
        // toggle open/close on shift press
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (isOpen) CloseInventory();
            else OpenInventory();
        }
    }

    void OpenInventory()
    {
        isOpen = true;
        inventoryPanel.SetActive(true);
    }

    void CloseInventory()
    {
        isOpen = false;
        inventoryPanel.SetActive(false);
    }
}