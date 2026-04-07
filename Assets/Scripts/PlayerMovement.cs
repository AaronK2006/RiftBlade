using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement and Initial Position")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float startX, startY, startZ;

    [Header("Level-5 time rift (only runs in this scene)")]
    [SerializeField] private string level5SceneName = "Level-5";
    [Tooltip("Seconds per sub-level before forcing teleport to the next (5 min = 300).")]
    [SerializeField] private float subLevelTimeLimitSeconds = 300f;
    [Tooltip("Order = visit order 1→2→3→4. Gem tag must match a Tag on the gem collider (e.g. gem1).")]
    [SerializeField] private Level5SubZone[] level5Zones = new Level5SubZone[4];
    [SerializeField] private UnityEvent onAllGemsCollected;
    
    public float SpawnZ => startZ;

    private static readonly int IsMoving = Animator.StringToHash("isMoving");
    private static readonly int Dead = Animator.StringToHash("Death");
    private static readonly int Attacking = Animator.StringToHash("Attack");
    private static readonly int Hit = Animator.StringToHash("Hit");

    //Character Related
    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _movement;
    private Vector3 _startPosition;

    private int _xp;

    private Camera _cam;

    private bool _isRedKnight;
    private bool _isMetalKnight;
    private bool _isAttacking;

    private Color _initialColor;

    private List<Level5SubZone> _activeLevel5Zones;
    private int _currentLevel5Index;
    private float _level5TimerRemaining;
    private bool _level5TeleportActive;

    public SpriteRenderer GetSpriteRenderer() => _spriteRenderer;

    public void ModifySpeed(int delta) => moveSpeed += delta;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _startPosition = new Vector3(startX, startY, startZ);
        if (SceneManager.GetActiveScene().name == "Level-3")
        {
            transform.position = _startPosition;
        }
        else if (IsLevel5Scene() && level5Zones != null && level5Zones.Length > 0)
        {
            Vector2 p = level5Zones[0].teleportPosition;
            transform.position = new Vector3(p.x, p.y, startZ);
        }

        Level5 l5 = GetComponent<Level5>() ?? GetComponentInChildren<Level5>(true);
        if (l5 != null && l5.enabled && l5.AppliesToCurrentScene())
            transform.position = l5.GetRiftStartPosition(startZ);
        else
            transform.position = _startPosition;

        _cam = Camera.main;
        _initialColor = _spriteRenderer.color;
    }

    private void Start()
    {
        if (!IsLevel5Scene() || level5Zones == null || level5Zones.Length == 0)
            return;

        _activeLevel5Zones = new List<Level5SubZone>(level5Zones);
        _currentLevel5Index = 0;
        _level5TimerRemaining = subLevelTimeLimitSeconds;
        _level5TeleportActive = true;
    }

    private bool IsLevel5Scene()
    {
        return SceneManager.GetActiveScene().name == level5SceneName;
    }

    private void Update()
    {
        _movement.x = Input.GetAxisRaw("Horizontal");
        _movement.y = Input.GetAxisRaw("Vertical");

        bool isMoving = _movement.sqrMagnitude > 0.01f;
        _animator.SetBool(IsMoving, isMoving);

        if (_movement.x > 0)
            _spriteRenderer.flipX = false;
        else if (_movement.x < 0)
            _spriteRenderer.flipX = true;

        if (Input.GetKeyUp(KeyCode.B))
        {
            SetCostume("Base");
        }

        if (Input.GetKeyUp(KeyCode.N))
        {
            SetCostume("MetalKnight");
        }

        if (Input.GetKeyUp(KeyCode.M))
        {
            SetCostume("RedKnight");
        }

        if (_level5TeleportActive && _activeLevel5Zones != null && _activeLevel5Zones.Count > 0)
        {
            _level5TimerRemaining -= Time.deltaTime;
            if (_level5TimerRemaining <= 0f)
                Level5_OnTimeExpired();
        }

        if (!Input.GetMouseButtonUp(0)) return;
        Vector3 mouseWorldLocation = _cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldLocation.z = 0;
        _spriteRenderer.flipX = mouseWorldLocation.x < transform.position.x;
        _animator.SetTrigger(Attacking);
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _movement.normalized * moveSpeed;
    }

    private IEnumerator Respawn()
    {
        transform.position = _startPosition;
        Color c = _spriteRenderer.color;
        for (int i = 0; i < 2; i++)
        {
            for (float j = 0f; j < 0.9f; j += 0.1f)
            {
                c.a = j;
                _spriteRenderer.color = c;
                yield return new WaitForSeconds(0.05f);
            }
            for (float j = 0.9f; j > 0f; j -= 0.1f)
            {
                c.a = j;
                _spriteRenderer.color = c;
                yield return new WaitForSeconds(0.05f);
            }
        }
        c.a = 1f;
        _spriteRenderer.color = c;
    }

    public void DeathTrigger()
    {
        _animator.SetTrigger(Dead);
        StartCoroutine(Respawn());
    }

    public void RunHitAnimation()
    {
        _animator.SetTrigger(Hit);
    }

    private void SetCostume(string costume)
    {
        switch (costume)
        {
            case "Base":
                for (int i = 0; i < _animator.layerCount; i++)
                {
                    _animator.SetLayerWeight(i, _animator.GetLayerName(i) == "Base Layer" ? 1f : 0f);
                }
                transform.localScale = new Vector3(4f, 4f, 4f);
                break;
            case "MetalKnight":
                for (int i = 0; i < _animator.layerCount; i++)
                {
                    _animator.SetLayerWeight(i, _animator.GetLayerName(i) == "Upgrade 1 Layer" ? 1f : 0f);
                }
                transform.localScale = new Vector3(3.5f, 3.5f, 3.5f);
                break;
            case "RedKnight":
                for (int i = 0; i < _animator.layerCount; i++)
                {
                    _animator.SetLayerWeight(i, _animator.GetLayerName(i) == "Upgrade 2 Layer" ? 1f : 0f);
                }
                transform.localScale = new Vector3(3f, 3f, 3f);
                break;
        }
    }

    public void ToggleHitColor()
    {
        var currentColor = _spriteRenderer.color;
        _spriteRenderer.color = currentColor == Color.white ? _initialColor : Color.white;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (SceneManager.GetActiveScene().name == "Level-1")
        {
            if (other.CompareTag("Level2Portal"))
            {
                SceneManager.LoadScene("Level-2");
            }
        }
        if (SceneManager.GetActiveScene().name == "Level-3")
        {
            if (other.CompareTag("Level3InitialPortal"))
            {
                transform.position = new Vector3(23f, 1f, transform.position.z);
            }else if (other.CompareTag("Level3DestPortal"))
            {
                transform.position = new Vector3(18f, -15f, transform.position.z);
            }else if (other.CompareTag("Level3TransferPortal"))
            {
                SceneManager.LoadScene("Level-4");
            }
        }

        if (SceneManager.GetActiveScene().name == "Level-4")
        {
            if (other.CompareTag("Level4Portal"))
            {
                SceneManager.LoadScene("Level-5");
            }
        }
        if (!_level5TeleportActive || _activeLevel5Zones == null || _activeLevel5Zones.Count == 0)
            return;

        for (int i = 0; i < _activeLevel5Zones.Count; i++)
        {
            string tag = _activeLevel5Zones[i].gemTag;
            if (string.IsNullOrEmpty(tag))
                continue;
            if (!other.CompareTag(tag))
                continue;

            Level5_OnGemCollected(i, other.gameObject);
            return;
        }
    }

    private void Level5_OnTimeExpired()
    {
        if (_activeLevel5Zones == null || _activeLevel5Zones.Count == 0)
            return;

        Level5SubZone leftZone = _activeLevel5Zones[_currentLevel5Index];
        leftZone.onForcedToNextSubLevelResetThisZone?.Invoke();

        _currentLevel5Index = (_currentLevel5Index + 1) % _activeLevel5Zones.Count;
        Level5_MovePlayerToCurrentZone(clearVelocity: true);
        _level5TimerRemaining = subLevelTimeLimitSeconds;
    }

    private void Level5_OnGemCollected(int indexInActiveList, GameObject gemObject)
    {
        Destroy(gemObject);

        bool wasCurrent = indexInActiveList == _currentLevel5Index;
        _activeLevel5Zones.RemoveAt(indexInActiveList);

        if (_activeLevel5Zones.Count == 0)
        {
            _level5TeleportActive = false;
            onAllGemsCollected?.Invoke();
            return;
        }

        if (indexInActiveList < _currentLevel5Index)
            _currentLevel5Index--;

        if (wasCurrent)
        {
            _currentLevel5Index = Mathf.Clamp(_currentLevel5Index, 0, _activeLevel5Zones.Count - 1);
            Level5_MovePlayerToCurrentZone(clearVelocity: true);
        }

        _level5TimerRemaining = subLevelTimeLimitSeconds;
    }

    private void Level5_MovePlayerToCurrentZone(bool clearVelocity)
    {
        Vector2 p = _activeLevel5Zones[_currentLevel5Index].teleportPosition;
        transform.position = new Vector3(p.x, p.y, startZ);
        if (clearVelocity)
            _rb.linearVelocity = Vector2.zero;
    }

    [System.Serializable]
    public class Level5SubZone
    {
        public Vector2 teleportPosition;
        [Tooltip("Tag on the gem's GameObject (create tags gem1, gem2, … in Tag Manager).")]
        public string gemTag = "gem1";
        [Tooltip("Optional: wire spawners / enemies under this sub-level to reset when time runs out and the player is forced to the next zone.")]
        public UnityEvent onForcedToNextSubLevelResetThisZone;
    }
}
