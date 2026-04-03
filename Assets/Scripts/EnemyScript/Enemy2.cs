using UnityEngine;

public class Enemy2 : Enemy
{
    [Header("Follow Settings")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float enemyFollowSpeed = 1.5f;

    new void Start()
    {
        base.Start();
        health = 80;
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