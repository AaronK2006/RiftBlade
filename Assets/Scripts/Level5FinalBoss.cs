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
