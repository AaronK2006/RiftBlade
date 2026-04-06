using TMPro;
using UnityEngine;

public class Level1ElderInteract : MonoBehaviour
{
[Header("UI")]
public GameObject promptPanel;
public GameObject scrollPanel;
public TMP_Text messageText;

[Header("Dialogue")]
[TextArea(4, 8)]
public string elderMessage;

[Header("Interaction")]
public KeyCode interactKey = KeyCode.E;

[Header("Progress Effects")]
public bool unlockRewind = true;
public bool setCheckpoint = true;
public bool updateObjective = true;

private bool playerInRange = false;
private bool alreadyUsed = false;
private bool scrollOpen = false;

private void Start()
{
if (promptPanel != null)
promptPanel.SetActive(false);

if (scrollPanel != null)
scrollPanel.SetActive(false);
}

private void Update()
{
if (!playerInRange) return;

if (Input.GetKeyDown(interactKey))
{
if (!scrollOpen)
OpenDialogue();
else
CloseDialogue();
}
}

private void OnTriggerEnter2D(Collider2D other)
{
if (!other.CompareTag("Player")) return;

playerInRange = true;

if (promptPanel != null)
promptPanel.SetActive(true);
}

private void OnTriggerExit2D(Collider2D other)
{
if (!other.CompareTag("Player")) return;

playerInRange = false;

if (promptPanel != null)
promptPanel.SetActive(false);

CloseDialogue();
}

private void OpenDialogue()
{
scrollOpen = true;

if (promptPanel != null)
promptPanel.SetActive(false);

if (scrollPanel != null)
scrollPanel.SetActive(true);

if (messageText != null)
messageText.text = elderMessage;

if (!alreadyUsed && Level1Manager.Instance != null)
{
if (unlockRewind)
Level1Manager.Instance.rewindUnlocked = true;

if (setCheckpoint)
Level1Manager.Instance.SetCheckpoint(transform.position);

if (updateObjective)
Level1Manager.Instance.UpdateObjective("Search for the first Winder Key.");
}

alreadyUsed = true;
}

private void CloseDialogue()
{
scrollOpen = false;

if (scrollPanel != null)
scrollPanel.SetActive(false);

if (playerInRange && promptPanel != null)
promptPanel.SetActive(true);
}
}
