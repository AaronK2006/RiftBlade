using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Level_3_Scripts
{
    public class OldManInteraction : MonoBehaviour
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
        private int _lastCompletedStage = -1;
        private bool _sameStage = false;
        private int _unlockedStage;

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

            Debug.Log($"dist={dist}, inRange={inRange}, isTalking={isTalking}");

            if (!isTalking)
            {
                interactPrompt.SetActive(inRange && HasUnlockedStage() && !IsSameStage());
            }
            else
            {
                interactPrompt.SetActive(false);
            }

            if (IsSameStage())
            {
                TryFollowPlayer();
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
            _unlockedStage = GetHighestUnlockedStage();

            if (_unlockedStage < 0)
                return;
            
            if (IsSameStage())
                return;

            currentStageIndex = _unlockedStage;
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
            _lastCompletedStage = currentStageIndex;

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
            int _highest = -1;
            
            for (int i = 0; i < stages.Count; i++)
            {
                if (IsStageUnlocked(stages[i]))
                {
                    _highest = i;
                }
                else
                {
                    break;
                }
            }
            return _highest;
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

        private bool IsSameStage()
        {
            return _unlockedStage == _lastCompletedStage;
        }

        private void TryFollowPlayer()
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, interactionRange * Time.deltaTime);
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
}