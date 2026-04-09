using UnityEngine;
using TMPro;

public class NPCInteraction : MonoBehaviour
{
    [Header("Interaction")]
    public float interactionRadius = 4f;

    [Header("Dialogue")]
    [TextArea(2, 5)]
    [SerializeField] private string[] dialogue;  // set per-NPC in Inspector

    [Header("Screen Prompt")]
    public GameObject screenPrompt;
    public TextMeshProUGUI screenPromptText;

    [Header("World Dialogue Bubble")]
    public GameObject worldBubble;
    public TextMeshProUGUI worldBubbleText;

    [SerializeField] private NPCMovement npcMovement;

    private Transform _player;
    private int  _currentLine   = 0;
    private bool _inRange       = false;
    private bool _dialogueActive = false;
    private bool _hasSpoken     = false;

    private void Start()
    {
        _player = GameObject.FindWithTag("Player")?.transform;

        if (npcMovement == null)
            npcMovement = GetComponent<NPCMovement>() ?? GetComponentInChildren<NPCMovement>(true);

        if (screenPrompt != null) screenPrompt.SetActive(false);
        if (worldBubble  != null) worldBubble.SetActive(false);
    }

    private void Update()
    {
        if (_player == null || _hasSpoken) return;

        _inRange = Vector2.Distance(transform.position, _player.position) <= interactionRadius;

        // Show/hide prompt when entering/leaving range
        if (_inRange && !_dialogueActive)
        {
            if (screenPrompt != null) screenPrompt.SetActive(true);
            if (screenPromptText != null) screenPromptText.text = "Press E to talk";
        }
        else if (!_inRange && !_dialogueActive)
        {
            if (screenPrompt != null) screenPrompt.SetActive(false);
        }

        // Leave range mid-dialogue — pause it
        if (!_inRange && _dialogueActive)
        {
            PauseDialogue();
            return;
        }

        if (!_inRange) return;

        // E to start or advance dialogue
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!_dialogueActive)
                StartDialogue();
            else
                NextLine();
        }
    }

    private void StartDialogue()
    {
        if (dialogue == null || dialogue.Length == 0)
        {
            Debug.LogWarning($"[NPCInteraction] {name}: no dialogue lines set.");
            return;
        }

        _currentLine    = 0;
        _dialogueActive = true;

        if (screenPromptText != null) screenPromptText.text = "Press E to continue";
        if (worldBubble      != null) worldBubble.SetActive(true);
        if (worldBubbleText  != null) worldBubbleText.text = dialogue[_currentLine];
    }

    private void PauseDialogue()
    {
        _dialogueActive = false;
        if (screenPrompt != null) screenPrompt.SetActive(false);
        if (worldBubble  != null) worldBubble.SetActive(false);
    }

    private void NextLine()
    {
        _currentLine++;
        if (_currentLine < dialogue.Length)
        {
            if (worldBubbleText != null) worldBubbleText.text = dialogue[_currentLine];
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        _dialogueActive = false;
        _hasSpoken      = true;

        if (screenPrompt != null) screenPrompt.SetActive(false);
        if (worldBubble  != null) worldBubble.SetActive(false);

        if (npcMovement != null) npcMovement.UnlockMovement();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
