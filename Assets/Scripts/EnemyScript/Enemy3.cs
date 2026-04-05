using UnityEngine;

public class Enemy3 : Enemy
{
    [Header("Follow Settings")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private float enemyFollowSpeed = 4.0f;
    private const float SpeedEpsilon = 0.0001f;

    new void Start()
    {
        base.Start();
        health = 100;
        if (playerRigidbody == null && playerTransform != null)
            playerRigidbody = playerTransform.GetComponent<Rigidbody2D>();
    }

    void Update() => Move();

    public override void Move()
    {
        if (playerTransform == null) return;

        float playerSpeed = playerRigidbody != null ? playerRigidbody.linearVelocity.magnitude : 0f;
        if (playerSpeed < SpeedEpsilon) return;

        float maxDistanceDelta = enemyFollowSpeed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, maxDistanceDelta);
    }

    public override void Attack()
    {
        // TODO: attack logic
    }

    public override void TakeDamage(int damage) => base.TakeDamage(damage);
    public override void Die() => base.Die();
}