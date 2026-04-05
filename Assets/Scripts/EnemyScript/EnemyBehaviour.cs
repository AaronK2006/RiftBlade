using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class EnemyBehaviour : MonoBehaviour
{
   [Header("Necessary Reference")]
   [SerializeField] private Transform playerObj;
   
   [Header("Attack Settings")]
   [SerializeField] private float attackRadius = 3f;
   [SerializeField] private int attackDamage = 5;
   [SerializeField] private float attackCooldown = 2f;
   [SerializeField] private float stopDistance = 0.8f;
   [SerializeField] private float detectionRadius = 4f;
   [SerializeField] private float moveSpeed = 1.5f;
   [SerializeField] private LayerMask playerLayer;

   [Header("Attack Origin")]
   [SerializeField] private Transform attackPoint;
   
   private static readonly int Hit = Animator.StringToHash("EnemyHit");
   private Animator _animator;
   private SpriteRenderer _spriteRenderer;
   private Rigidbody2D _rb;
   private bool _isAttacking;
   private readonly HashSet<Collider2D> _hitColliders = new();
   private static readonly int TriggerAttack = Animator.StringToHash("EnemyAttack");
   private bool _playerInRange;

   private void Awake()
   {
      _animator = GetComponent<Animator>();
      _spriteRenderer = GetComponent<SpriteRenderer>();
      _rb = GetComponent<Rigidbody2D>();
   }
   
   public SpriteRenderer GetSpriteRenderer()
   {
      return _spriteRenderer;
   }
   
   
   private void Update()
   {
      float distanceToPlayer = Vector2.Distance(transform.position, playerObj.position);

      _playerInRange = distanceToPlayer <= detectionRadius * transform.lossyScale.x;

      if (!_playerInRange)
         return;

      FacePlayer();

      if (distanceToPlayer > stopDistance)
      {
         MoveTowardsPlayer();
      }
      else
      {
         if (!_isAttacking)
         {
            StartCoroutine(AttackPattern());
         }
      }
   }

   private IEnumerator AttackPattern()
   {
      _isAttacking = true;
      _hitColliders.Clear();
      _animator.SetTrigger(TriggerAttack);
      yield return new WaitForSeconds(attackCooldown);
        
      _isAttacking = false;
   }
   
   public void CheckForHits()
   {
      Debug.Log("Checking for hits");
      var hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius * transform.lossyScale.x, playerLayer);

      foreach (Collider2D hit2D in hits)
      {
         if (_hitColliders.Contains(hit2D))
            continue;
         _hitColliders.Add(hit2D);
         Debug.Log(hit2D.transform.name);
         PlayerHealth player = hit2D.GetComponent<PlayerHealth>();
            
         if (player != null)
         {
            player.TakeDamage(attackDamage);
         }
      }
   }

   private void MoveTowardsPlayer()
   {
      transform.position = Vector2.MoveTowards(
         transform.position,
         playerObj.position,
         moveSpeed * Time.deltaTime);
   }

   private void FacePlayer()
   {
      if (playerObj.position.x < transform.position.x)
         _spriteRenderer.flipX = true;
      else if (playerObj.position.x > transform.position.x)
         _spriteRenderer.flipX = false;
   }
   
   private void OnDrawGizmosSelected()
   {
      float scaledDetectionRadius = detectionRadius;
      float scaledAttackRadius = attackRadius;

      Gizmos.color = Color.magenta;
      Gizmos.DrawWireSphere(transform.position, scaledDetectionRadius);

      if (attackPoint != null)
      {
         Gizmos.color = Color.cyan;
         Gizmos.DrawWireSphere(attackPoint.position, scaledAttackRadius);
      }
   }
}
