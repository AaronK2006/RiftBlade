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
        "Impossible...",
        "I have lived through a thousand timelines, and in every one...",
        "..I had won.",
        "You think you've stopped this?.." ,
        "You've only delayed the inevitable fracture.",
        "The rifts were never mine to control....", 
        "they were always meant to consume everything,..",
        "including you.",
        "I simply chose to ride the wave rather than drown in it.",
        "Your father understood that, in the end.",
        "That is why I respected him enough to kill him myself.",
        "Go ahead, seal your little maze...",
        "but know that some cracks can never truly be closed."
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