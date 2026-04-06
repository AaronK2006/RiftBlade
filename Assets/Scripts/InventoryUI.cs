using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    public static bool isOpen = false;
    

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
        Time.timeScale = 0;
    }

    void CloseInventory()
    {
        isOpen = false;
        inventoryPanel.SetActive(false);
        Time.timeScale = 1;
    }
}