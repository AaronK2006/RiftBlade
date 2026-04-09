using System;
using UnityEngine;

// Separate from EnemyHealth so the guard can use its own animator parameter names.
// PlayerAttack.CheckForHits also checks for this component.
public class GuardHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 20;

    private int      _health;
    private Animator _animator;

    private static readonly int HitTrigger  = Animator.StringToHash("Hit");
    private static readonly int DeadTrigger = Animator.StringToHash("Dead");

    // GuardController listens to this to stop all behaviour on death
    public event Action OnDeath;

    private void Awake()
    {
        _health   = maxHealth;
        _animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (_health <= 0) return;

        _animator.SetTrigger(HitTrigger);
        _health -= damage;

        if (_health <= 0)
        {
            _health = 0;
            _animator.SetTrigger(DeadTrigger);

            var col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            OnDeath?.Invoke();
            Destroy(gameObject, 2f);
        }
    }
}
