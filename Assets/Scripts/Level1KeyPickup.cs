using UnityEngine;

public class Level1KeyPickup : MonoBehaviour
{
public int keyID = 0;

private SpriteRenderer spriteRenderer;
private Collider2D triggerCollider;

private void Awake()
{
spriteRenderer = GetComponent<SpriteRenderer>();
triggerCollider = GetComponent<Collider2D>();
}

private void Start()
{
RefreshState();
}

public void RefreshState()
{
bool collected = false;

if (Level1Manager.Instance != null)
{
collected = Level1Manager.Instance.HasKey(keyID);
}

if (spriteRenderer != null)
{
spriteRenderer.enabled = !collected;
}

if (triggerCollider != null)
{
triggerCollider.enabled = !collected;
}
}

private void OnTriggerEnter2D(Collider2D other)
{
if (!other.CompareTag("Player")) return;

if (Level1Manager.Instance != null)
{
Level1Manager.Instance.CollectKey(keyID);
}

if (spriteRenderer != null)
{
spriteRenderer.enabled = false;
}

if (triggerCollider != null)
{
triggerCollider.enabled = false;
}
}
}
