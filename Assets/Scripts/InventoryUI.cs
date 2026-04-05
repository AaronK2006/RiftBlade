using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    private bool isOpen = false;
    

    void Start()
    {
        inventoryPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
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