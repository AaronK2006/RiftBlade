using UnityEngine;

public class Level1NPCTrigger : MonoBehaviour
{
public int npcID = 0;

[TextArea(3, 6)]
public string clueText;

public bool unlockRewind = false;
public bool setCheckpoint = true;
public bool oneTimeOnly = true;

private bool used = false;

private void OnTriggerEnter2D(Collider2D other)
{
if (!other.CompareTag("Player")) return;
if (used && oneTimeOnly) return;

if (Level1Manager.Instance != null)
{
if (unlockRewind)
Level1Manager.Instance.rewindUnlocked = true;

if (setCheckpoint)
Level1Manager.Instance.SetCheckpoint(transform.position);

Level1Manager.Instance.RegisterNPC(npcID, clueText);
}

used = true;
}
}
