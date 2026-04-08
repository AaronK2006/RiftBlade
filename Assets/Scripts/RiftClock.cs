using UnityEngine;

public class RiftClock : MonoBehaviour
{
    public int clockID = 0;
    public GameObject inactiveVisual;
    public GameObject activeVisual;

    private bool activated = false;

    private void Start()
    {
        RefreshState();
    }

    public void RefreshState()
    {
        if (Level1Manager.Instance != null)
        {
            activated = Level1Manager.Instance.IsClockActive(clockID);
        }

        UpdateVisuals();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (activated) return;

        if (Level1Manager.Instance != null)
        {
            bool success = Level1Manager.Instance.ActivateClock(clockID);

            if (success)
            {
                activated = true;
                UpdateVisuals();
            }
        }
    }

    private void UpdateVisuals()
    {
        if (inactiveVisual != null)
            inactiveVisual.SetActive(!activated);

        if (activeVisual != null)
            activeVisual.SetActive(activated);
    }
}