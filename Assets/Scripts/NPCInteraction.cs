using UnityEngine;
using TMPro;

public class NPCInteraction : MonoBehaviour
{
    public float interactionRadius = 4f;
    private Transform player;
    private bool hasSpoken = false;

    [Header("Screen Prompt")]
    public GameObject screenPrompt;
    public TextMeshProUGUI screenPromptText;

    [Header("World Dialogue Bubble")]
    public GameObject worldBubble;
    public TextMeshProUGUI worldBubbleText;

    private string[] dialogue = new string[]
    {
        "...You look just like him.",
        "Your father passed through here years ago.",
        "Time itself is fracturing. The Yarg stir in the rifts.",
        "Follow the rifts and seal them before the Yarg merge them.",
        "Go. Before the next loop begins."
    };

    private int currentLine = 0;
    private bool inRange = false;
    private bool dialogueActive = false;
    private bool hasStarted = false; // tracks if dialogue was ever opened

    [Tooltip("If empty, resolved from this object or children in Start.")]
    [SerializeField] private NPCMovement npcMovement;

    void Start()
    {
        
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj == null)
        {
            Debug.Log("No Player Found");
        }
        if (playerObj != null)
            player = playerObj.transform;

        if (npcMovement == null)
            npcMovement = GetComponent<NPCMovement>() ?? GetComponentInChildren<NPCMovement>(true);

        screenPrompt.SetActive(false);
        worldBubble.SetActive(false);

        if (screenPromptText != null)
            screenPromptText.text = "Press E to continue";
        
        Debug.Log($"screenPrompt self={screenPrompt.activeSelf}, inHierarchy={screenPrompt.activeInHierarchy}", this);
        Debug.Log($"worldBubble self={worldBubble.activeSelf}, inHierarchy={worldBubble.activeInHierarchy}", this);
    }

    void Update()
    {
        if (!player || hasSpoken) return;
        
        float distance = Vector2.Distance(transform.position, player.position);
        inRange = distance <= interactionRadius;

        if (inRange && !dialogueActive)
        {
            
            ResumeDialogue(); // resume wherever we left off
        }
        else if (!inRange && dialogueActive)
        {
            PauseDialogue(); // just hide, don't reset
        }

        if (dialogueActive && Input.GetKeyDown(KeyCode.E))
        {
            NextLine();
        }
    }

    void ResumeDialogue()
    {
        dialogueActive = true;
        hasStarted = true;

        screenPromptText.text = "Press E to continue";
        screenPrompt.SetActive(true);
        worldBubble.SetActive(true);
        worldBubbleText.text = dialogue[currentLine];
    }

    void PauseDialogue()
    {
        dialogueActive = false;
        screenPrompt.SetActive(false);
        worldBubble.SetActive(false);
    }

    void NextLine()
    {
        currentLine++;
        if (currentLine < dialogue.Length)
        {
            worldBubbleText.text = dialogue[currentLine];
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        dialogueActive = false;
        hasSpoken = true;
        screenPrompt.SetActive(false);
        worldBubble.SetActive(false);

        if (npcMovement != null)
            npcMovement.UnlockMovement();
    }
}