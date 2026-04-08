using System.Collections;
using TMPro;
using UnityEngine;

public class Level1Manager : MonoBehaviour
{
    public static Level1Manager Instance;

    [Header("Loop Settings")]
    public float loopDuration = 120f;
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

    [Header("Ending")]
    public GameObject fatherGhost;
    public GameObject exitPortal;

    [Header("State")]
    public bool rewindUnlocked = false;
    public bool swordFormed = false;
    public bool chronoFixed = false;

    private bool[] npcTalked = new bool[3];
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

        if (fatherGhost != null)
            fatherGhost.SetActive(false);

        if (exitPortal != null)
            exitPortal.SetActive(false);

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
        }

        if (rewindUnlocked && Input.GetKeyDown(KeyCode.R))
        {
            ManualRewind();
        }
    }

    private void UpdateTimerUI()
{
    if (timerText != null)
    {
        int totalSeconds = Mathf.CeilToInt(timeLeft);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = string.Format("Loop: {0}:{1:00}", minutes, seconds);
    }
}

    public void ResetLoop()
{
    timeLeft = loopDuration;
    ResetLoopProgress();
    RefreshLevelObjects();
    RespawnPlayer(checkpointPosition);
    ShowMessage("The forest loop rewinds...");
}

    public void ManualRewind()
{
    timeLeft = loopDuration;
    ResetLoopProgress();
    RefreshLevelObjects();
    RespawnPlayer(checkpointPosition);
    ShowMessage("Try Again!");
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

    public void RefreshLevelObjects()
{
    Level1KeyPickup[] keys = FindObjectsByType<Level1KeyPickup>(FindObjectsSortMode.None);
    foreach (Level1KeyPickup key in keys)
    {
        key.RefreshState();
    }

    RiftClock[] clocks = FindObjectsByType<RiftClock>(FindObjectsSortMode.None);
    foreach (RiftClock clock in clocks)
    {
        clock.RefreshState();
    }

    if (exitPortal != null)
        exitPortal.SetActive(false);
}

    public void ResetLoopProgress()
{
    for (int i = 0; i < keysCollected.Length; i++)
    {
        keysCollected[i] = false;
    }

    for (int i = 0; i < clocksActivated.Length; i++)
    {
        clocksActivated[i] = false;
    }

    swordFormed = false;
    chronoFixed = false;

    UpdateObjective("Find the first Winder Key.");
}

    public void SetCheckpoint(Vector3 newCheckpoint, string message = "")
    {
        checkpointPosition = newCheckpoint;
        timeLeft = loopDuration;

        if (!string.IsNullOrEmpty(message))
            ShowMessage(message);
    }

    public void UnlockRewind()
    {
        if (!rewindUnlocked)
        {
            rewindUnlocked = true;
            ShowMessage("Rewind unlocked. Press R to rewind to your latest checkpoint.");
        }
    }

    public void RegisterNPC(int npcID, string clueText)
    {
        if (npcID >= 0 && npcID < npcTalked.Length)
            npcTalked[npcID] = true;

        ShowMessage(clueText);
    }

    public bool HasKey(int keyID)
    {
        if (keyID < 0 || keyID >= keysCollected.Length) return false;
        return keysCollected[keyID];
    }

    public bool IsClockActive(int clockID)
    {
        if (clockID < 0 || clockID >= clocksActivated.Length) return false;
        return clocksActivated[clockID];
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
            ShowMessage("The three keys resonate like parts of one blade.");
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

// Enforce order: Clock 2 requires Clock 1 first, Clock 3 requires Clock 2 first
if (clockID > 0 && !clocksActivated[clockID - 1])
{
ShowMessage("You must restore the previous Rift Clock first.");
return false;
}

clocksActivated[clockID] = true;
SetCheckpoint(player.position, "Rift Clock " + (clockID + 1) + " restored.");

if (AllClocksActivated())
{
UpdateObjective("All Rift Clocks restored. Return to the Chrono Timer.");
}
else
{
UpdateObjective("Find the next Winder Key.");
}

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

    public void FixChronoTimer()
    {
        if (!AllClocksActivated())
        {
            ShowMessage("The Chrono Timer is still unstable.");
            return;
        }

        chronoFixed = true;
        UpdateObjective("The portal is open. Step through.");
        ShowMessage("The Chrono Timer has been restored.");

        if (fatherGhost != null)
            fatherGhost.SetActive(true);

        if (exitPortal != null)
            exitPortal.SetActive(true);
    }

    public void UpdateObjective(string newObjective)
    {
        if (objectiveText != null)
            objectiveText.text = newObjective;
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