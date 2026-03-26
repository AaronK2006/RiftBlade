using UnityEngine;

public class Enemy3 : Enemy
{
    [Header("Follow Settings")]
    [Tooltip("The player Transform the enemy should move toward.")]
    [SerializeField] private Transform playerTransform;

    // Keep this reference if you want to optionally stop when the player stops.
    [Tooltip("Optional: player Rigidbody2D used to read current movement speed.")]
    [SerializeField] private Rigidbody2D playerRigidbody;

    [Tooltip("How fast the enemy follows toward the player (units per second).")]
    [SerializeField] private float enemyFollowSpeed = 4.0f;

    private const float SpeedEpsilon = 0.0001f;

    void Start()
    {
        // If only the Transform is assigned, try to grab Rigidbody2D automatically.
        if (playerRigidbody == null && playerTransform != null)
            playerRigidbody = playerTransform.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Move();
    }

    public override void Move()
    {
        if (playerTransform == null)
            return;

        // Always follow indefinitely with a constant speed.
        float maxDistanceDelta = enemyFollowSpeed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, maxDistanceDelta);

        
        //stop if the player is basically not moving.
        float playerSpeed = 0f;
        if (playerRigidbody != null)
            playerSpeed = playerRigidbody.linearVelocity.magnitude;

        if (playerSpeed < SpeedEpsilon)
            return;
        
    }

    public override void TakeDamage(int damage)
    {
        // Implement health management logic for Enemy1
    }

    public override void Die()
    {
        // Implement death logic for Enemy1
    }

    public override void Attack()
    {
        // Implement attack logic for Enemy1
    }

}
