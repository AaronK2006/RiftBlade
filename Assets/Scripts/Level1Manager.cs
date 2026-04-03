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
}