using UnityEngine;

public class ChronoTimerInteract : MonoBehaviour
{
private bool playerInside = false;

private void OnTriggerEnter2D(Collider2D other)
{
if (!other.CompareTag("Player")) return;

playerInside = true;

if (Level1Manager.Instance != null)
{
Level1Manager.Instance.ShowMessage("Press E to repair the Chrono Timer.");
}
}

private void OnTriggerExit2D(Collider2D other)
{
if (!other.CompareTag("Player")) return;
playerInside = false;
}

private void Update()
{
if (playerInside && Input.GetKeyDown(KeyCode.E))
{
if (Level1Manager.Instance != null)
{
Level1Manager.Instance.FixChronoTimer();
}
}
}
}
