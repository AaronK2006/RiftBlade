using System.Collections;
using TMPro;
using UnityEngine;

public class Level1Manager : MonoBehaviour
{
    public static Level1Manager Instance;

    [Header("Loop Settings")]
    public float loopDuration = 20f;
    private float timeLeft;

    [Header("Player References")]
    public Transform player;
    public Rigidbody2D playerRb;
    public Vector3 startPosition;
    private Vector3 checkpointPosition;

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text objectiveText;
    public TMP_Text messageText;

    [Header("State")]
    public bool swordFormed = false;
    public bool rewindUnlocked = false;

    private bool[] keysCollected = new bool[3];
    private bool[] clocksActivated = new bool[3];

    private Coroutine messageRoutine;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (player != null)
        {
            startPosition = player.position;
            checkpointPosition = startPosition;
        }

        timeLeft = loopDuration;
        UpdateObjective("Talk to the Elder.");
        UpdateTimerUI();
    }

    private void Update()
    {
        timeLeft -= Time.deltaTime;
        UpdateTimerUI();

        if (timeLeft <= 0f)
        {
            ResetLoop();
            ShowMessage("The forest loop rewinds...");
        }

        if (rewindUnlocked && Input.GetKeyDown(KeyCode.R))
        {
            ManualRewind();
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
            timerText.text = "Loop: " + Mathf.CeilToInt(timeLeft);
    }

    public void ResetLoop()
    {
        timeLeft = loopDuration;
        RespawnPlayer(checkpointPosition);
    }

    private void RespawnPlayer(Vector3 respawnPosition)
    {
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }

        if (player != null)
            player.position = respawnPosition;
    }

    public void SetCheckpoint(Vector3 newCheckpoint, string message = "")
    {
        checkpointPosition = newCheckpoint;
        timeLeft = loopDuration;

        if (!string.IsNullOrEmpty(message))
            ShowMessage(message);
    }

    public void UpdateObjective(string newObjective)
    {
        if (objectiveText != null)
            objectiveText.text = newObjective;
    }

    public bool HasKey(int keyID)
    {
        if (keyID < 0 || keyID >= keysCollected.Length) return false;
        return keysCollected[keyID];
    }

    public void CollectKey(int keyID)
    {
        if (keyID < 0 || keyID >= keysCollected.Length) return;
        if (keysCollected[keyID]) return;

        keysCollected[keyID] = true;
        ShowMessage("You found Winder Key " + (keyID + 1) + ".");

        if (AllKeysCollected())
        {
            swordFormed = true;
            UpdateObjective("All keys found. Restore the three Rift Clocks.");
        }
        else
        {
            UpdateObjective("Take the key to its matching Rift Clock.");
        }
    }

    public bool ActivateClock(int clockID)
    {
        if (clockID < 0 || clockID >= clocksActivated.Length) return false;
        if (clocksActivated[clockID]) return false;

        if (!HasKey(clockID))
        {
            ShowMessage("This Rift Clock needs its matching Winder Key.");
            return false;
        }

        clocksActivated[clockID] = true;
        SetCheckpoint(player.position, "Rift Clock " + (clockID + 1) + " restored.");

        return true;
    }

    public bool AllKeysCollected()
    {
        return keysCollected[0] && keysCollected[1] && keysCollected[2];
    }

    public bool AllClocksActivated()
    {
        return clocksActivated[0] && clocksActivated[1] && clocksActivated[2];
    }

    public void UnlockRewind()
    {
        if (!rewindUnlocked)
        {
            rewindUnlocked = true;
            ShowMessage("Rewind unlocked. Press R to rewind.");
        }
    }

    public void ManualRewind()
    {
        timeLeft = loopDuration;
        RespawnPlayer(checkpointPosition);
        ShowMessage("You used the Winder Key.");
    }

    public void ShowMessage(string message, float duration = 3f)
    {
        Debug.Log(message);

        if (messageText != null)
        {
            messageText.text = message;

            if (messageRoutine != null)
                StopCoroutine(messageRoutine);

            messageRoutine = StartCoroutine(ClearMessageAfterDelay(duration));
        }
    }

    private IEnumerator ClearMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (messageText != null)
            messageText.text = "";
    }
}