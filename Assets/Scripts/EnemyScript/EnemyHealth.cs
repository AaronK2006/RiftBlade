using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    
    private Animator _animator;
    private static readonly int Hit = Animator.StringToHash("EnemyHit");
    private static readonly int Death = Animator.StringToHash("EnemyDeath");

    public void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        _animator.SetTrigger(Hit);
        maxHealth -= damage;
        if (maxHealth <= 0)
        {
            _animator.SetTrigger(Death);
        }
    }

    private void Killed()
    {
        Destroy(gameObject);
    }
}
