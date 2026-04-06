using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float startX, startY, startZ;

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

    public float SpawnZ => startZ;

    public SpriteRenderer GetSpriteRenderer()
    {
        return _spriteRenderer;
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _startPosition = new Vector3(startX, startY, startZ);

        Level5 l5 = GetComponent<Level5>() ?? GetComponentInChildren<Level5>(true);
        if (l5 != null && l5.enabled && l5.AppliesToCurrentScene())
            transform.position = l5.GetRiftStartPosition(startZ);
        else
            transform.position = _startPosition;

        _cam = Camera.main;
        _initialColor = _spriteRenderer.color;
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
}
