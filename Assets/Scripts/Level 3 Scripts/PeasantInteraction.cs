using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PeasantInteraction : MonoBehaviour
{
    [System.Serializable]
    public class DialogueStage
    {
        [TextArea(2, 4)]
        public string[] lines;
    }
    
    [Header("Dialogue")]
    [SerializeField] private List<DialogueStage> stages = new List<DialogueStage>();
    
    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject interactPrompt;

    [Header("Interaction")]
    [SerializeField] private Transform player;
    [SerializeField] private float interactionRange = 2f;
    
    private int currentLineIndex = 0;
    private bool isTalking = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        dialoguePanel.SetActive(false);
        interactPrompt.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float dist = Vector2.Distance(player.position, transform.position);
        bool inRange = dist <= interactionRange;
        
        if (!isTalking)
        {
            interactPrompt.SetActive(inRange);
        }
        else
        {
            interactPrompt.SetActive(false);
        }
        
        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("interacting");
            if (!isTalking)
                TryStartDialogue();
            else
                NextLine();
        }
    }
    
    private void TryStartDialogue()
    {
        currentLineIndex = 0;
        isTalking = true;

        dialoguePanel.SetActive(true);
        dialogueText.text = stages[0].lines[currentLineIndex];
    }

    private void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex >= stages[0].lines.Length)
        {
            EndDialogue();
            return;
        }

        dialogueText.text = stages[0].lines[currentLineIndex];
    }
    
    private void EndDialogue()
    {
        isTalking = false;
        dialoguePanel.SetActive(false);
    }
}
