using UnityEngine;

public class Level1KeyPickup : MonoBehaviour
{
public int keyID = 0;

private void Start()
{
if (Level1Manager.Instance != null && Level1Manager.Instance.HasKey(keyID))
{
gameObject.SetActive(false);
}
}

private void OnTriggerEnter2D(Collider2D other)
{
if (!other.CompareTag("Player")) return;

if (Level1Manager.Instance != null)
{
Level1Manager.Instance.CollectKey(keyID);
}

gameObject.SetActive(false);
}
}
