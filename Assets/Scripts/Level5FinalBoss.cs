using TMPro;
using UnityEngine;

public class Level5FinalBoss : MonoBehaviour
{
    
    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject interactPrompt;

    [Header("Interaction")]
    [SerializeField] private Transform player;
    [SerializeField] private float interactionRange = 2f;
    
    private bool _isTalking = false;
    private bool _dialogueActive = false;
    private bool _hasStarted;
    private bool _hasSpoken;
    private int _currentLine = 0;
    
    public string[] dialogue = new string[]
    {
        "...You look just like him.",
        "Your father passed through here years ago.",
        "Time itself is fracturing. The Yarg stir in the rifts.",
        "Follow the rifts and seal them before the Yarg merge them.",
        "Go. Before the next loop begins."
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialoguePanel.SetActive(false);
        interactPrompt.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (_hasSpoken) return;
        float dist = Vector2.Distance(player.position, transform.position);
        bool inRange = dist <= interactionRange;

        interactPrompt.SetActive(!_isTalking && inRange);

        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!_isTalking)
                ResumeDialogue();
            else
                NextLine();
        }
        
    }
    
    void ResumeDialogue()
    {
        _isTalking = true;
        _hasStarted = true;
        
        interactPrompt.SetActive(true);
        dialoguePanel.SetActive(true);
        dialogueText.text = dialogue[_currentLine];
    }

    void PauseDialogue()
    {
        _isTalking = false;
        interactPrompt.SetActive(false);
        dialoguePanel.SetActive(false);
    }

    void NextLine()
    {
        _currentLine++;
        if (_currentLine < dialogue.Length)
        {
            dialogueText.text = dialogue[_currentLine];
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        _isTalking = false;
        _hasSpoken = true;
        interactPrompt.SetActive(false);
        dialoguePanel.SetActive(false);
    }
}
