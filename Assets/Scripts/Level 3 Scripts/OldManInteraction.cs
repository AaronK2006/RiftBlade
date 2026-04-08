using System;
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
        
        [Header("Boss")]
        [SerializeField] private GameObject bossObj;

        private int currentStageIndex = 0;
        private int currentLineIndex = 0;
        private bool isTalking = false;
        private int _lastCompletedStage = -1;
        private bool _sameStage = false;
        private int _unlockedStage;
        
        private Rigidbody2D _rb;

        // Replace this with your own kill tracker reference
        public int killCount = 0;

        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            dialoguePanel.SetActive(false);
            interactPrompt.SetActive(false);
            Debug.Log("screenPrompt: " + interactPrompt);
            Debug.Log("dialoguePanel: " + dialoguePanel);
            Debug.Log("dialogueText: " + dialogueText);
            Debug.Log("player: " + player);
            Debug.Log(stages.Count);
        }

        private void Update()
        {
            float dist = Vector2.Distance(player.position, transform.position);
            bool inRange = dist <= interactionRange;
            

            if (!isTalking)
            {
                interactPrompt.SetActive(inRange && HasUnlockedStage() && !IsSameStage());
            }
            else
            {
                interactPrompt.SetActive(false);
            }

            if (_lastCompletedStage >= 0)
                TryFollowPlayer(true);

            if (inRange && Input.GetKeyDown(KeyCode.E))
            {
                if (!isTalking)
                    TryStartDialogue();
                else
                    NextLine();
            }
        }

        private void TryStartDialogue()
        {
            _unlockedStage = GetNextUnlockedStage();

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
            bool wasLastStage = currentStageIndex == stages.Count - 1;
            
            _lastCompletedStage = currentStageIndex;
            if (wasLastStage)
            {
                Destroy(gameObject);
            }
        }

        private bool HasUnlockedStage()
        {
            return GetNextUnlockedStage() >= 0;
        }

        private int GetNextUnlockedStage()
        {
            int nextStage = _lastCompletedStage + 1;
            if (nextStage < 0 || nextStage >= stages.Count)
                return -1;

            return IsStageUnlocked(stages[nextStage]) ? nextStage : -1;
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
            return GetNextUnlockedStage() == _lastCompletedStage;
        }

        private void TryFollowPlayer(bool enable)
        {
            if (enable)
            {
                transform.position = Vector2.MoveTowards(transform.position, player.position, 5f * Time.deltaTime);
                var tooFar = Vector2.Distance(transform.position, player.position) > 6f;
                if (tooFar)
                {
                    _rb.linearVelocity = Vector2.zero;
                    _rb.angularVelocity = 0f;
                    transform.position = player.position;
                }
            }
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

        private void OnDestroy()
        {
            bossObj.SetActive(true);
        }

        public void AddKill()
        {
            killCount++;
            Debug.Log(killCount);
        }
    }
}