using System.Collections;
using UnityEngine;

// Requires: GuardHealth, Rigidbody2D (Gravity Scale=0, Freeze Z), Collider2D, Animator, SpriteRenderer
public class GuardController : MonoBehaviour
{
    // ── Animator hashes ────────────────────────────────────────────────────
    private static readonly int MovingState = Animator.StringToHash("MovingState");
    private static readonly int Attack1     = Animator.StringToHash("Attack1");
    private static readonly int Attack2     = Animator.StringToHash("Attack2");
    private static readonly int FallTrigger = Animator.StringToHash("Fall");
    private const int Idle = 0, Walk = 1, Run = 2;

    // ── Patrol ─────────────────────────────────────────────────────────────
    [Header("Patrol")]
    [SerializeField] private GuardWaypoint[] waypoints;
    [SerializeField] private bool  randomOrder     = false;
    [SerializeField] private float moveSpeed       = 2f;
    [SerializeField] private float arrivalDistance = 0.3f;

    // ── Detection ──────────────────────────────────────────────────────────
    [Header("Detection")]
    [SerializeField] private float detectionTime   = 2f;

    // ── Swarm / Chase ──────────────────────────────────────────────────────
    [Header("Swarm / Chase")]
    [SerializeField] private float swarmMoveSpeed  = 3.5f;
    [SerializeField] private float attackRange     = 1.2f;
    [SerializeField] private int   attackDamage    = 10;
    [SerializeField] private float attackCooldown  = 1.5f;
    [SerializeField] private float attackHitDelay  = 0.3f;
    [SerializeField] private float lostSightTimeout = 4f;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float     attackRadius = 0.8f;
    [SerializeField] private LayerMask playerLayer;

    // ── Obstacle avoidance ─────────────────────────────────────────────────
    [Header("Obstacle Avoidance")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float stuckThreshold = 1.5f;
    [SerializeField] private float phaseDuration  = 1.2f;

    // ── References ─────────────────────────────────────────────────────────
    [Header("References")]
    [SerializeField] private GuardFOV       fov;
    [SerializeField] private SpriteRenderer spriteRenderer;

    // ── Runtime ────────────────────────────────────────────────────────────
    private enum State { Patrol, LookAround, Alert, Swarm, Dead }
    private State       _state              = State.Patrol;
    private int         _waypointIndex      = 0;
    private float       _detectionTimer     = 0f;
    private float       _lostSightTimer     = 0f;
    private bool        _lookRoutineRunning = false;
    private bool        _useAttack2Next     = false;
    private bool        _isAttacking        = false;
    private Transform   _playerTransform;
    private Animator    _animator;
    private Rigidbody2D _rb;
    private Collider2D  _col;

    // Wall avoidance
    private Vector2 _wallNormal   = Vector2.zero;
    private bool    _touchingWall = false;
    private float   _contactTimer = 0f;
    private bool    _phasing      = false;

    private Vector2 _desiredVelocity;

    // ── Lifecycle ──────────────────────────────────────────────────────────
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rb       = GetComponent<Rigidbody2D>();
        _col      = GetComponent<Collider2D>();

        var health = GetComponent<GuardHealth>();
        if (health != null) health.OnDeath += OnDeath;
    }

    private void OnEnable()
    {
        SwarmManager.OnSwarmTriggered += OnSwarmTriggered;
        SwarmManager.OnSwarmEnded     += OnSwarmEnded;
    }

    private void OnDisable()
    {
        SwarmManager.OnSwarmTriggered -= OnSwarmTriggered;
        SwarmManager.OnSwarmEnded     -= OnSwarmEnded;
    }

    private void Start()
    {
        _playerTransform = GameObject.FindWithTag("Player")?.transform;
        Debug.Log($"[Guard] {name} — waypoints:{waypoints.Length} rb:{(_rb != null ? "OK" : "MISSING")} fov:{(fov != null ? "OK" : "MISSING")}");
        if (waypoints.Length == 0) Debug.LogWarning($"[Guard] {name}: no waypoints assigned.");
        if (_rb  == null) Debug.LogError($"[Guard] {name}: Rigidbody2D missing.");
        if (fov  == null) Debug.LogError($"[Guard] {name}: GuardFOV not assigned.");
    }

    private void Update()
    {
        if (_state == State.Dead) return;
        _desiredVelocity = Vector2.zero;

        switch (_state)
        {
            case State.Patrol: UpdatePatrol(); break;
            case State.Alert:  UpdateAlert();  break;
            case State.Swarm:  UpdateSwarm();  break;
        }
    }

    private void FixedUpdate()
    {
        if (_rb != null)
            _rb.linearVelocity = _desiredVelocity;
    }

    // ── Obstacle avoidance ─────────────────────────────────────────────────

    private void OnCollisionStay2D(Collision2D col)
    {
        if (_phasing) return;
        if ((obstacleLayer.value & (1 << col.gameObject.layer)) == 0) return;

        _wallNormal   = col.GetContact(0).normal;
        _touchingWall = true;
        _contactTimer += Time.fixedDeltaTime;

        if (_contactTimer >= stuckThreshold)
            StartCoroutine(PhaseThrough());
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        if ((obstacleLayer.value & (1 << col.gameObject.layer)) == 0) return;
        _touchingWall = false;
        _wallNormal   = Vector2.zero;
        _contactTimer = 0f;
    }

    private IEnumerator PhaseThrough()
    {
        _phasing      = true;
        _contactTimer = 0f;
        if (_col != null) _col.enabled = false;
        yield return new WaitForSeconds(phaseDuration);
        if (_col != null) _col.enabled = true;
        _phasing      = false;
        _touchingWall = false;
        _wallNormal   = Vector2.zero;
    }

    // Projects desired direction onto wall surface — no oscillation
    private Vector2 Steer(Vector2 dir, float speed)
    {
        if (dir == Vector2.zero) return Vector2.zero;
        if (_phasing) return dir * speed;

        if (_touchingWall && _wallNormal != Vector2.zero)
        {
            Vector2 slide = dir - Vector2.Dot(dir, _wallNormal) * _wallNormal;
            return slide.sqrMagnitude > 0.001f ? slide.normalized * speed : Vector2.zero;
        }

        return dir * speed;
    }

    // ── Patrol ─────────────────────────────────────────────────────────────

    private void UpdatePatrol()
    {
        if (waypoints.Length == 0 || _lookRoutineRunning) return;

        if (fov != null && fov.DetectedPlayer != null)
        {
            _animator.SetInteger(MovingState, Idle);
            _state = State.Alert;
            return;
        }

        Vector2 dir = (Vector2)(waypoints[_waypointIndex].transform.position - transform.position);

        if (dir.magnitude <= arrivalDistance)
        {
            _animator.SetInteger(MovingState, Idle);
            StartCoroutine(LookAroundAt(waypoints[_waypointIndex]));
            return;
        }

        _animator.SetInteger(MovingState, Walk);
        _desiredVelocity = Steer(dir.normalized, moveSpeed);
        FaceDirection(dir.normalized);
        AlignFOV(dir.normalized);
    }

    // ── Look Around ────────────────────────────────────────────────────────

    private IEnumerator LookAroundAt(GuardWaypoint wp)
    {
        _lookRoutineRunning = true;
        _state = State.LookAround;
        _animator.SetInteger(MovingState, Idle);

        foreach (float targetAngle in wp.lookAngles)
        {
            float elapsed    = 0f;
            float startAngle = fov != null ? fov.transform.eulerAngles.z : 0f;

            while (elapsed < wp.lookDuration)
            {
                if (_state == State.Alert || _state == State.Swarm || _state == State.Dead)
                { _lookRoutineRunning = false; yield break; }

                elapsed += Time.deltaTime;
                float a = Mathf.LerpAngle(startAngle, targetAngle, elapsed / wp.lookDuration);
                if (fov != null) fov.transform.rotation = Quaternion.Euler(0f, 0f, a);
                spriteRenderer.flipX = Mathf.Cos(a * Mathf.Deg2Rad) < 0f;

                if (fov != null && fov.DetectedPlayer != null)
                { _state = State.Alert; _lookRoutineRunning = false; yield break; }

                yield return null;
            }
        }

        float waited = 0f;
        while (waited < wp.waitTime)
        {
            if (_state == State.Alert || _state == State.Swarm || _state == State.Dead)
            { _lookRoutineRunning = false; yield break; }

            waited += Time.deltaTime;

            if (fov != null && fov.DetectedPlayer != null)
            { _state = State.Alert; _lookRoutineRunning = false; yield break; }

            yield return null;
        }

        _lookRoutineRunning = false;
        _state = State.Patrol;
        AdvanceWaypoint();
    }

    private void AdvanceWaypoint()
    {
        if (randomOrder && waypoints.Length > 1)
        {
            int next = _waypointIndex;
            while (next == _waypointIndex) next = Random.Range(0, waypoints.Length);
            _waypointIndex = next;
        }
        else
            _waypointIndex = (_waypointIndex + 1) % waypoints.Length;
    }

    // ── Alert ──────────────────────────────────────────────────────────────

    private void UpdateAlert()
    {
        if (fov == null || fov.DetectedPlayer == null)
        {
            _detectionTimer = 0f;
            _animator.SetInteger(MovingState, Idle);
            _state = State.Patrol;
            return;
        }

        _animator.SetInteger(MovingState, Idle);
        Vector2 toPlayer = (fov.DetectedPlayer.position - transform.position).normalized;
        FaceDirection(toPlayer);
        AlignFOV(toPlayer);

        _detectionTimer += Time.deltaTime;
        if (_detectionTimer >= detectionTime)
        {
            _detectionTimer = 0f;
            SwarmManager.Instance?.TriggerSwarm(fov.DetectedPlayer);
        }
    }

    // ── Swarm ──────────────────────────────────────────────────────────────

    private void OnSwarmTriggered(Transform player)
    {
        if (_state == State.Dead) return;
        _playerTransform    = player;
        _state              = State.Swarm;
        _detectionTimer     = 0f;
        _lostSightTimer     = 0f;
        _isAttacking        = false;
        _lookRoutineRunning = false;
        StopAllCoroutines();
        _animator.SetTrigger(FallTrigger);
    }

    private void OnSwarmEnded()
    {
        if (_state == State.Dead) return;
        _state       = State.Patrol;
        _isAttacking = false;
        _animator.SetInteger(MovingState, Idle);
    }

    private void UpdateSwarm()
    {
        if (_playerTransform == null) return;

        if (fov != null && fov.DetectedPlayer == null)
        {
            _lostSightTimer += Time.deltaTime;
            if (_lostSightTimer >= lostSightTimeout)
            {
                _state = State.Patrol;
                _animator.SetInteger(MovingState, Idle);
                _lostSightTimer = 0f;
                return;
            }
        }
        else
        {
            _lostSightTimer  = 0f;
            _playerTransform = fov.DetectedPlayer;
        }

        float   dist     = Vector2.Distance(transform.position, _playerTransform.position);
        Vector2 toPlayer = (_playerTransform.position - transform.position).normalized;

        FaceDirection(toPlayer);
        AlignFOV(toPlayer);

        if (dist > attackRange)
        {
            _animator.SetInteger(MovingState, Run);
            _desiredVelocity = Steer(toPlayer, swarmMoveSpeed);
        }
        else if (!_isAttacking)
        {
            _animator.SetInteger(MovingState, Idle);
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        _isAttacking = true;
        _animator.SetTrigger(_useAttack2Next ? Attack2 : Attack1);
        _useAttack2Next = !_useAttack2Next;

        yield return new WaitForSeconds(attackHitDelay);
        CheckForHits();

        yield return new WaitForSeconds(Mathf.Max(0f, attackCooldown - attackHitDelay));
        _isAttacking = false;
    }

    // Called by AttackRoutine or directly from an animation event
    public void CheckForHits()
    {
        if (_playerTransform == null) return;

        if (attackPoint != null)
        {
            var hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, playerLayer);
            foreach (var hit in hits)
                hit.GetComponent<PlayerHealth>()?.TakeDamage(attackDamage);
        }
        else
        {
            _playerTransform.GetComponent<PlayerHealth>()?.TakeDamage(attackDamage);
        }
    }

    // ── Death ──────────────────────────────────────────────────────────────

    private void OnDeath()
    {
        _state = State.Dead;
        StopAllCoroutines();
        _lookRoutineRunning = false;
        _isAttacking        = false;
        _desiredVelocity    = Vector2.zero;
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
        _animator.SetInteger(MovingState, Idle);
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private void FaceDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > 0.01f)
            spriteRenderer.flipX = dir.x < 0f;
    }

    private void AlignFOV(Vector2 dir)
    {
        if (fov != null) fov.transform.right = dir;
    }
}
