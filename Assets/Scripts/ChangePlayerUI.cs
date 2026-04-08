using UnityEngine;

public class ChangePlayerUI : MonoBehaviour
{
    [SerializeField] private GameObject changeMenu;
    [SerializeField] private InventoryManager inventoryManager;
    [Tooltip("Drag the Player GameObject here")]
    [SerializeField] private Animator playerAnimator;

    private static readonly int RedChosen = Animator.StringToHash("redChosen");
    private bool redChosen = false;

    public void Awake()
    {
        // Fall back to same-object animator if not assigned
        if (playerAnimator == null)
            playerAnimator = GetComponent<Animator>();
    }

    private void Start()
    {
        // Re-apply armor visual on scene load / respawn
        RefreshFromInventory();
    }

    // ── Character selection (existing) ─────────────────────────────────────

    public void ClickRed()
    {
        redChosen = true;
        playerAnimator.SetBool(RedChosen, redChosen);
    }

    public void ClickGray()
    {
        redChosen = false;
        playerAnimator.SetBool(RedChosen, redChosen);
    }

    public void ChoosePlayer()
    {
        changeMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    // ── Armor visual upgrade ───────────────────────────────────────────────

    // Called by InventoryManager when armor is picked up
    public void ApplyVisual(int layerIndex)
    {
        if (playerAnimator == null)
        {
            Debug.LogError("[ChangePlayerUI] playerAnimator is null — assign the Player's Animator in the Inspector.");
            return;
        }

        Debug.Log($"[ChangePlayerUI] ApplyVisual({layerIndex}) — layers: {playerAnimator.layerCount}");

        // Reset all upgrade layers (skip base layer 0)
        for (int i = 1; i < playerAnimator.layerCount; i++)
            playerAnimator.SetLayerWeight(i, 0f);

        if (layerIndex > 0 && layerIndex < playerAnimator.layerCount)
            playerAnimator.SetLayerWeight(layerIndex, 1f);
        else
            Debug.LogWarning($"[ChangePlayerUI] layerIndex {layerIndex} is out of range or 0 — nothing applied.");
    }

    // Scans inventory and re-applies the correct layer (handles respawn / reload)
    private void RefreshFromInventory()
    {
        if (inventoryManager == null)
        {
            Debug.LogWarning("[ChangePlayerUI] inventoryManager not assigned — can't refresh visual on load.");
            return;
        }
        foreach (var slot in inventoryManager.itemSlots)
        {
            if (slot.itemSO != null && slot.itemSO.itemType == ItemType.Armor && slot.itemSO.visualLayerIndex > 0)
            {
                ApplyVisual(slot.itemSO.visualLayerIndex);
                return;
            }
        }
    }
}
