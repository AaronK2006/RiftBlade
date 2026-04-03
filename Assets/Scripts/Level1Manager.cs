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
    }

    private void Update()
    {
        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            ResetLoop();
        }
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