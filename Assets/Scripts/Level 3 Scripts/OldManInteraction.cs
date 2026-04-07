using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [System.Serializable]
    public class DialogueStage
    {
        [TextArea(2, 4)]
        public string[] lines;

        public int requiredKills = 0;

        public bool requireNPCInArea = false;
        public Vector2 areaMin;
        public Vector2 areaMax;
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

    private int currentStageIndex = 0;
    private int currentLineIndex = 0;
    private bool isTalking = false;

    // Replace this with your own kill tracker reference
    public int killCount = 0;

    private void Start()
    {
        dialoguePanel.SetActive(false);
        interactPrompt.SetActive(false);
        Debug.Log("screenPrompt: " + interactPrompt);
        Debug.Log("dialoguePanel: " + dialoguePanel);
        Debug.Log("dialogueText: " + dialogueText);
        Debug.Log("player: " + player);
    }

    private void Update()
    {
        float dist = Vector2.Distance(player.position, transform.position);
        bool inRange = dist <= interactionRange;

        // Debug.Log($"dist={dist}, inRange={inRange}, isTalking={isTalking}");

        if (!isTalking)
        {
            interactPrompt.SetActive(inRange && HasUnlockedStage());

            if (inRange && HasUnlockedStage())
            {
                Debug.Log("Prompt should be visible now");
            }
        }
        else
        {
            interactPrompt.SetActive(false);
        }

        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Pressed E in range");

            if (!isTalking)
                TryStartDialogue();
            else
                NextLine();
        }
    }

    private void TryStartDialogue()
    {
        int unlockedStage = GetHighestUnlockedStage();

        if (unlockedStage < 0)
            return;

        currentStageIndex = unlockedStage;
        currentLineIndex = 0;
        isTalking = true;

        dialoguePanel.SetActive(true);
        dialogueText.text = stages[currentStageIndex].lines[currentLineIndex];
    }

    private void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex >= stages[currentStageIndex].lines.Length)
        {
            EndDialogue();
            return;
        }

        dialogueText.text = stages[currentStageIndex].lines[currentLineIndex];
    }

    private void EndDialogue()
    {
        isTalking = false;
        dialoguePanel.SetActive(false);

        // Move to next stage only if the player just finished the current one
        if (currentStageIndex < stages.Count - 1)
        {
            currentStageIndex++;
        }
    }

    private bool HasUnlockedStage()
    {
        return GetHighestUnlockedStage() >= 0;
    }

    private int GetHighestUnlockedStage()
    {
        int highest = -1;

        for (int i = 0; i < stages.Count; i++)
        {
            if (IsStageUnlocked(stages[i]))
            {
                highest = i;
            }
            else
            {
                break;
            }
        }

        return highest;
    }

    private bool IsStageUnlocked(DialogueStage stage)
    {
        if (killCount < stage.requiredKills)
            return false;

        if (stage.requireNPCInArea && !IsInsideArea(transform.position, stage.areaMin, stage.areaMax))
            return false;

        return true;
    }

    private bool IsInsideArea(Vector2 position, Vector2 min, Vector2 max)
    {
        return position.x >= min.x && position.x <= max.x &&
               position.y >= min.y && position.y <= max.y;
    }

    private void OnDrawGizmosSelected()
    {
        if (stages == null) return;

        Gizmos.color = Color.yellow;

        foreach (DialogueStage stage in stages)
        {
            if (!stage.requireNPCInArea) continue;

            Vector3 center = new Vector3(
                (stage.areaMin.x + stage.areaMax.x) * 0.5f,
                (stage.areaMin.y + stage.areaMax.y) * 0.5f,
                0f
            );

            Vector3 size = new Vector3(
                Mathf.Abs(stage.areaMax.x - stage.areaMin.x),
                Mathf.Abs(stage.areaMax.y - stage.areaMin.y),
                0f
            );

            Gizmos.DrawWireCube(center, size);
        }
    }
}