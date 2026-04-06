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
        if (Input.GetKey(KeyCode.LeftShift))
        {
            OpenInventory();
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            CloseInventory();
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