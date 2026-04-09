using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackReach = 1.2f;
    [SerializeField] public int attackDamage = 1;
    [SerializeField] private float attackCooldown = 0.35f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Attack Origin")]
    [SerializeField] private Transform attackPoint;
    
    [Header("Reference File")]
    [SerializeField] private PlayerXP playerXp;

    private float _scaledDefenseAmt;
    private int _scaledAttackDamage;
    public InventoryUI inventoryUI;
    
    private Animator _animator;
    private bool _isAttacking;
    private readonly HashSet<Collider2D> _hitColliders = new();

// called by InventoryManager to permanently or temporarily change damage
    public void SetAttackDamage(int value)
    {
        attackDamage = value;
    }
    
    private static readonly int TriggerAttack = Animator.StringToHash("Attack");
    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    
    void Update()
    {
        _scaledDefenseAmt = 1.2f * (playerXp.Level - 1);
        _scaledAttackDamage = attackDamage * playerXp.Level;

        // block attack while inventory is open
        if (Input.GetMouseButtonDown(0) && !_isAttacking && !inventoryUI.isOpen)
            StartCoroutine(AttackPattern());

        if (Input.GetKeyUp(KeyCode.O)) playerXp.AddXp(2.5f);
        if (Input.GetKeyUp(KeyCode.P)) playerXp.RemoveXp(2.5f);
    }

    private IEnumerator AttackPattern()
{
    _isAttacking = true;
    _hitColliders.Clear();
    _animator.SetTrigger(TriggerAttack);
    
    yield return new WaitForSeconds(0.1f);
    
    Debug.Log("Checking for hits at: " + attackPoint.position + " reach: " + attackReach);
    
    var hits = Physics2D.OverlapCircleAll(attackPoint.position, attackReach, enemyLayer);
    Debug.Log("Hits found: " + hits.Length);
    
    foreach (Collider2D hit2D in hits)
    {
        Debug.Log("Hit object: " + hit2D.gameObject.name + " layer: " + hit2D.gameObject.layer);
        var enemy = hit2D.GetComponentInParent<EnemyHealth>();
        Debug.Log("EnemyHealth found: " + (enemy != null));
        if (enemy != null) enemy.TakeDamage(_scaledAttackDamage);
    }
    
    yield return new WaitForSeconds(attackCooldown - 0.1f);
    _isAttacking = false;
}

    public void CheckForHits()
    {
        if (inventoryUI != null && inventoryUI.isOpen) return;
    
        var hits = Physics2D.OverlapCircleAll(attackPoint.position, attackReach, enemyLayer);
        foreach (Collider2D hit2D in hits)
        {
            if (_hitColliders.Contains(hit2D)) continue;
            _hitColliders.Add(hit2D);
            var enemy = hit2D.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(_scaledAttackDamage);

        }
    }
    
    private void OnDrawGizmosSelected()
    {

        if (attackPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(attackPoint.position, attackReach);
        }
    }
}
