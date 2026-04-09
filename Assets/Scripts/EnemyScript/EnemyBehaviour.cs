using System.Collections;
using System.Collections.Generic;
using Level_3_Scripts;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class EnemyBehaviour : MonoBehaviour
{
   [Header("Necessary Reference")]
   [SerializeField] private Transform playerObj;
   [SerializeField] private PlayerXP playerXp;
   [SerializeField] private Loot shard;
   
   [Header("Attack Settings")]
   [SerializeField] private float attackRadius = 3f;
   [SerializeField] private int attackDamage = 5;
   [SerializeField] private float attackCooldown = 2f;
   [SerializeField] private float stopDistance = 0.8f;
   [SerializeField] private float detectionRadius = 4f;
   [SerializeField] private float moveSpeed = 1.5f;
   [SerializeField] private int xp = 10;
   [SerializeField] private LayerMask playerLayer;

   [Header("Attack Origin")]
   [SerializeField] private Transform attackPoint;
   
   private static readonly int TriggerAttack = Animator.StringToHash("EnemyAttack");
   private static readonly int Hit = Animator.StringToHash("EnemyHit");
   private static readonly int IsMoving = Animator.StringToHash("isMoving");
   private Animator _animator;
   private SpriteRenderer _spriteRenderer;
   private Rigidbody2D _rb;
   private bool _isAttacking;
   private bool _isMoving;
   private bool _isTargetingPlayer;
   private readonly HashSet<Collider2D> _hitColliders = new();
   
   private bool _playerInRange;

   private void Awake()
   {
      _animator = GetComponent<Animator>();
      _spriteRenderer = GetComponent<SpriteRenderer>();
      _rb = GetComponent<Rigidbody2D>();

      if (playerObj == null)
      {
         playerObj = GameObject.FindGameObjectWithTag("Player").transform;
      }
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
         _isMoving = true;
      }
      else
      {
         _isMoving = false;
         if (!_isAttacking)
         {
            
            StartCoroutine(AttackPattern());
         }
      }
      
      _animator.SetBool(IsMoving, _isMoving);
   }
   
   private void FixedUpdate()
   {
      if (playerObj == null) return;
      if (!_isMoving) return;
      Vector2 direction = ((Vector2)playerObj.position - _rb.position).normalized;
      Vector2 newPos = _rb.position + direction * moveSpeed * Time.fixedDeltaTime;

      _rb.MovePosition(newPos);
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
   
   public void EnemyDeath()
   {
      Destroy(gameObject);
      playerXp.AddXp(xp);

      if (SceneManager.GetActiveScene().name == "Level-3")
      {
         Instantiate(shard, transform.position, transform.rotation);
      }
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
