using UnityEngine;

public class Enemy1 : Enemy
{
    [Header("Follow Settings")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private float enemyFollowSpeed = 1.0f;

    new void Start()
    {
        base.Start();
        health = 60;
        if (playerRigidbody == null && playerTransform != null)
            playerRigidbody = playerTransform.GetComponent<Rigidbody2D>();
    }

    void Update() => Move();

    public override void Move()
    {
        if (playerTransform == null) return;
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