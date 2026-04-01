using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("isMoving");
    private static readonly int IsHigher = Animator.StringToHash("isHigher");
    private static readonly int Dead = Animator.StringToHash("Death");
    private static readonly int Attacking = Animator.StringToHash("Attack");
    private static readonly int Hit = Animator.StringToHash("Hit");
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private GameObject changeMenu;

    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _movement;
    private bool isHigher = false;
    private Vector3 _startPosition;
    [SerializeField] private float startX, startY, startZ;
    private int _xp;
    private bool isAttacking;
    private Camera _cam;

    private void Awake()
    {
        changeMenu.SetActive(false);
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _startPosition = new Vector3(startX, startY, startZ);
        transform.position = _startPosition;
        _cam = Camera.main;
        
    }


    private void Update()
    {
        _movement.x = Input.GetAxisRaw("Horizontal");
        _movement.y = Input.GetAxisRaw("Vertical");
        // _animator.SetBool(IsHigher, isHigher);

        bool isMoving = _movement.sqrMagnitude > 0.01f;
        _animator.SetBool(IsMoving, isMoving);

        if (_movement.x > 0)
            _spriteRenderer.flipX = false;
        else if (_movement.x < 0)
            _spriteRenderer.flipX = true;

        if (Input.GetKeyUp(KeyCode.Tab))
        {
            isHigher = true;
            changeMenu.SetActive(true);
            Time.timeScale = 0f;
        }
        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            DeathTrigger();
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
        yield return new WaitForSeconds(isHigher ? 0.0f : 1.5f);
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
}
