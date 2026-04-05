using UnityEngine;

public class Enemy4 : Enemy
{
    [Header("Follow Settings")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float enemyFollowSpeed = 1.0f;

    new void Start()
    {
        base.Start();
        health = 120;
    }

    void Update() => Move();

    public override void Move()
    {
        if (playerTransform == null) return;

        if (playerTransform.position.x > transform.position.x &&
            playerTransform.position.y > transform.position.y) return;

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