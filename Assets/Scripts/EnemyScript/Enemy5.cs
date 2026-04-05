using UnityEngine;

public class Enemy5 : Enemy
{
    [Header("Follow Settings")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float enemyFollowSpeed = 3.0f;

    new void Start()
    {
        base.Start();
        health = 150;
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